using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Common;
using static UnityEngine.RuleTile.TilingRuleOutput;
using System.Threading;



//я уже тебе расписал по шагам как должна выглядеть игра: Моя цель: 
//1.спавнить две команды кораблей 2. направить их друг на друга 
//3. сделать так чтобы они выстрелили 
//3. каждый корабль начинает уклоняться от выстрела и улетает в сторону в течение 3-х секунд 
//4. снова ищет ближайшего врага 5. Поворачивается в его сторону, стреляет. 
//6. Если поблизости в него летит снаряд, то корабль снова уклоняется и летит в бок 3 секунды. И так по кругу. 
//7. Все корабли должны уклоняться от всех препятствий в своём радиусе.





namespace SpaceShooter
{
    //МОЙ ОКОНЧАТЕЛЬНЫЙ ВАРИАНТ!!!!
    [RequireComponent(typeof(SpaceShip))]

public class AI_Spawner : Movable_Abstract
{
    public float spacing = 2.0f;

    public float aINavigationAngular;
    public float aINavigationLinear;
    [SerializeField] private float aIEvadeRayLength;

    [Range(0.0f, 5.0f)]
    [SerializeField] private float aIRandomSelectMovePointTime;

    [SerializeField] private float aIFindNewTargetTime;

    public Projectile projectile;
    public AIPointPatrol_For_Two_teams patrolPointTwoTeams;

    public List<SpaceShip> m_Team1;
    public List<SpaceShip> m_Team2;

    private bool allShipsAreCreated = false;

    private int count = 0;
    private bool shipCanShoot = false;

    List<SpaceShip> list = new List<SpaceShip>();
   

    private bool startOnMoving = false;
    private bool puk = false;

    //private bool startOnTurningToNewTarget = false;

    private Player player;
    private SpaceShip enemy;

    public AI_Spawner(List<SpaceShip> firstTeam, List<SpaceShip> secondTeam, Projectile m_Projectile, AIPointPatrol_For_Two_teams m_PatrolPointTwoTeams,
        float m_NavigationLinear, float m_NavigationAngular, float m_EvadeRayLength)
    {
        projectile = m_Projectile;
        patrolPointTwoTeams = m_PatrolPointTwoTeams;
        aINavigationLinear = m_NavigationLinear;
        aINavigationAngular = m_NavigationAngular;
        aIEvadeRayLength = m_EvadeRayLength;
        m_Team1 = firstTeam;
        m_Team2 = secondTeam;
            Debug.Log($" {patrolPointTwoTeams.RadiusTwoTeams}");
        }

    public override void CleanTheList()
    {
        void CleanShips(List<SpaceShip> ships)
        {
            foreach (var ship in ships)
            {
                if (ship == null) continue;
                ship.EventOnDeath.RemoveAllListeners();
            }
            ships.Clear();
        }

        CleanShips(m_Team1);
        CleanShips(m_Team2);
        CleanShips(list);
    }

    public override void SpawnTeam(SpaceShip prefab, int count, int m_Team_Id, int value)
    {
        for (int i = 0; i < count; i++)
        {
            var ship = Object.Instantiate(prefab);
            PutShipIntoRandomPlace(ship);
            ship.AddAmmo(value);
            ship.AddEnergy(value);

            var tc = ship.GetComponent<AI_Team_Id>();
            tc.TeamId = m_Team_Id;

            if (tc.TeamId == 0) m_Team1.Add(ship);
            else m_Team2.Add(ship);

            list.Add(ship);

            // поддерживаем чистоту списков
            ship.EventOnDeath.AddListener(() =>
            {
                m_Team1.Remove(ship);
                m_Team2.Remove(ship);
                list.Remove(ship);
            });
        }
    }

    public void PutShipIntoRandomPlace(SpaceShip ship)
    {
        const float minDistance = 1f;   // минимальная дистанция между кораблями и от центра
        const int maxAttempts = 20;
        
        float radiusTwoTeams = patrolPointTwoTeams.RadiusTwoTeams;
        Vector3 center = patrolPointTwoTeams.transform.position;
            Debug.Log($"Radius at spawn: {patrolPointTwoTeams.RadiusTwoTeams}");

            for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector2 inside = Random.insideUnitCircle * radiusTwoTeams;
            Vector3 candidate = center + new Vector3(inside.x, inside.y, 0f);

            bool valid = Vector3.Distance(candidate, center) >= minDistance;

            if (valid)
            {
                foreach (var other in list)
                {
                    if (other == null) continue;
                    if ((candidate - other.transform.position).sqrMagnitude < minDistance * minDistance)
                    { valid = false; break; }
                }
            }

            if (valid)
            {
                ship.transform.position = candidate;
                return;
            }
        }

        // fallback — равномерно по окружности возле центра
        float ang = Random.Range(0f, Mathf.PI * 2f);
        float shell = Mathf.Max(radiusTwoTeams * 0.8f, minDistance + 2f);
        ship.transform.position = center + new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f) * shell;
    }


        public override void MakeShipsTurnToNewTarget()
        {
            if (list.Count == 0) return;


            //if (!m_TurnToNewEnemyDelay.IsFinished)
            //{
            //    return;
            //}
            //else
            //{
                // Разворачиваем обе команды
                FaceClosestEnemy(m_Team1, m_Team2);
                FaceClosestEnemy(m_Team2, m_Team1);
            //}
        }



      


        // Развернуть союзников к ближайшим врагам (без индексов и дубликатов)
        private void FaceClosestEnemy(List<SpaceShip> allies, List<SpaceShip> enemies)
        {
            if (!m_TurnToNewEnemyDelay.IsFinished) return;
            if (allies == null || enemies == null) return;
          
                foreach (var me in allies)
                {
                if (me == null) continue;

                if (me.state == ShipState.Evading) continue;

                Rigidbody2D rb = me.GetComponent<Rigidbody2D>();
                    if (rb == null) continue;

                    // Найти ближайшего врага
                    SpaceShip closest = null;
                    float best = float.PositiveInfinity;
                    Vector3 myPos = me.transform.position;

                    foreach (var foe in enemies)
                    {
                        if (foe == null) continue;
                        float d2 = (foe.transform.position - myPos).sqrMagnitude;
                        if (d2 < best)
                        {
                            best = d2;
                            closest = foe;
                        }
                    }

                    if (closest == null) continue;

                    // Направление на цель
                    Vector2 dir = (closest.transform.position - me.transform.position).normalized;

                    // Вычисляем нужный угол
                    float targetZ = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;

                    // Плавный поворот через Rigidbody2D
                    float rotationSpeed = 200f;
                    float newZ = Mathf.MoveTowardsAngle(rb.rotation, targetZ, rotationSpeed * Time.fixedDeltaTime);
                    rb.MoveRotation(newZ);

                    // Проверяем, насколько корабль повернут к цели
                    float angleDifference = Mathf.Abs(Mathf.DeltaAngle(rb.rotation, targetZ));
                    if (angleDifference < 1f) // если угол меньше 5 градусов
                    {
                        Turret turret = me.GetComponentInChildren<Turret>();
                        if (turret != null && turret.CanFire)
                    {
                        me.Fire(TurretMode.Primary);
                        me.Fire(TurretMode.Third);
                       
                    }
                }
                    // Debug-линия
                    Debug.DrawRay(me.transform.position, dir * 10f, Color.red);
            }
           
               
        }


      

        public override void CheckAndEvadeProjectiles()
        {
           
            Debug.Log($"Лобовое столкновение! danger=");
            // Получаем все активные снаряды
            Projectile[] allProjectiles = Object.FindObjectsOfType<Projectile>();
            Debug.Log($"Найдено снарядов: {allProjectiles.Length}");


            if (allProjectiles == null || allProjectiles.Length == 0) return;

          
               
            
                // Перебираем все корабли обеих команд
                foreach (SpaceShip ship in m_Team1.Concat(m_Team2))
            {
                

                    if (ship == null) continue;



                    Rigidbody2D rb = ship.GetComponent<Rigidbody2D>();
                    if (rb == null) continue;

                    Projectile closestProj = null;
                    float closestDist = Mathf.Infinity;

                    // 1️⃣ Ищем ближайший снаряд, который не принадлежит кораблю
                    foreach (Projectile proj in allProjectiles)
                    {
                        if (proj == null) continue;
                        if (proj.Owner == ship) continue;

                        float distance = Vector2.Distance(proj.transform.position, ship.transform.position);
                        if (distance < closestDist)
                        {
                            closestDist = distance;
                            closestProj = proj;
                        }
                    }


                    if (closestProj == null)
                {
                    // Если угроз нет, возвращаем корабль в атакующее состояние
                    if (ship.state == ShipState.Evading)
                        ship.state = ShipState.Attacking;
                    continue;
                }



                    Vector2 toShip = (ship.transform.position - closestProj.transform.position).normalized;
                    Vector2 forward = ship.transform.up;
                    Vector2 projVel = closestProj.transform.up;
                    float danger = Vector2.Dot(projVel, toShip);

                    if (danger > 0.5f)
                    {
                    // Есть угроза — меняем состояние и уклоняемся
                    ship.state = ShipState.Evading;
                    Vector2 evadeDir = new Vector2(-toShip.y, toShip.x).normalized;
                        // (это вектор, перпендикулярный направлению "от снаряда к кораблю")

                        float targetAngle = Mathf.Atan2(evadeDir.y, evadeDir.x) * Mathf.Rad2Deg - 90f;
                        float rotationSpeed = 200f;
                        float newZ = Mathf.MoveTowardsAngle(rb.rotation, targetAngle, rotationSpeed * Time.fixedDeltaTime);
                        rb.MoveRotation(newZ);

                        // Двигаем корабль немного вперед по направлению evadeDir
                        float evadeSpeed = 2f; // настрой по вкусу
                        rb.MovePosition(rb.position + evadeDir * evadeSpeed * Time.fixedDeltaTime);
                    Evade(ship);
                    }
                    else
                    {
                    // Угроза миновала — возвращаемся в атакующее состояние
                    if (ship.state == ShipState.Evading)
                        ship.state = ShipState.Attacking;
                    }
                

               

                //Vector2 evadeDir = new Vector2(-toShip.y, toShip.x).normalized;
                ////if (Random.value < 0.5f)
                ////    evadeDir = -evadeDir; // случайно вправо или влево

                //float targetAngle = Mathf.Atan2(evadeDir.y, evadeDir.x) * Mathf.Rad2Deg - 90f;

                //if (rb != null)
                //{
                //    float newAngle = Mathf.MoveTowardsAngle(rb.rotation, targetAngle, 400f * Time.fixedDeltaTime);
                //    if(newAngle != null) Debug.Log($"*************{newAngle}****************");
                //    rb.MoveRotation(newAngle);
                //}

            }
            
        }


        public void Evade(SpaceShip ship)
        {
            if (ship == null) return;

            Collider2D myCollider = ship.GetComponent<Collider2D>();
            if (myCollider == null) return;

            float rayLength = 10f; // расстояние проверки
            Vector3 startPos = ship.transform.position + ship.transform.up * (myCollider.bounds.extents.y + 0.1f);

            // Пускаем луч вперед
            RaycastHit2D hit = Physics2D.Raycast(startPos, ship.transform.up, rayLength, LayerMask.GetMask("Obstacles"));

            Debug.DrawRay(startPos, ship.transform.up * rayLength, Color.yellow); // для отладки

            if (hit.collider != null)
            {
                // Препятствие впереди — выбираем направление уклонения
                // случайно влево или вправо
                Vector3 evadeDir = (Random.value < 0.5f) ? -ship.transform.right : ship.transform.right;

                // Цель уклонения немного вперед и в сторону
                Vector3 evadeTarget = ship.transform.position + evadeDir * 3f + ship.transform.up * 2f;

                // Устанавливаем новое направление движения
                m_MovePosition = evadeTarget;

                // Можно добавить плавный поворот:
                Rigidbody2D rb = ship.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    float targetZ = Mathf.Atan2(evadeDir.y, evadeDir.x) * Mathf.Rad2Deg - 90f;
                    float newZ = Mathf.MoveTowardsAngle(rb.rotation, targetZ, 300f * Time.fixedDeltaTime);
                    rb.MoveRotation(newZ);
                }
            }
        }





        //public override void ShipsKeepOnMoving()
        //{
        //    if (!startOnMoving) return;
        //    foreach (SpaceShip ship in m_Team1.Concat(m_Team2))
        //    {
        //        if (ship != null)
        //        {
        //            ship.ThrustControl = 0.08f;
        //        }
        //    }
        //}




        //   public override void CheckAndEvadeProjectiles()
        //{
        //    // Получаем все активные снаряды
        //    Projectile[] allProjectiles = Object.FindObjectsOfType<Projectile>();
        //    if (allProjectiles == null) return;
        //    foreach (SpaceShip ship in m_Team1.Concat(m_Team2))
        //    {
        //        if (ship == null) continue;

        //        Rigidbody2D rb = ship.GetComponent<Rigidbody2D>();
        //        if (rb == null) continue;

        //        Projectile closestProj = null;
        //        float closestDist = Mathf.Infinity;

        //        // 1️⃣ Ищем ближайший снаряд
        //        foreach (Projectile proj in allProjectiles)
        //        {
        //            if (proj == null) continue;
        //            if (proj.Owner == ship) continue;

        //            float distance = Vector2.Distance(proj.transform.position, ship.transform.position);
        //            if (distance < closestDist)
        //            {
        //                closestDist = distance;
        //                closestProj = proj;
        //            }
        //        }


        //        if (closestProj != null)
        //        {
        //            Rigidbody2D projRb = closestProj.GetComponent<Rigidbody2D>();
        //            if (projRb == null) continue;

        //            Vector2 projDir = projRb.velocity.normalized;
        //            Vector2 shipDir = ship.transform.up;

        //            if (projDir == shipDir) ship.MaxAngularVelocity = 100.0f;
        //        }



        //        // 2️⃣ Если нашли угрозу
        //        if (closestProj != null && closestDist < 10f)
        //        {
        //            Rigidbody2D projRb = closestProj.GetComponent<Rigidbody2D>();
        //            // Направление движения снаряда (нормализованное)
        //            Vector2 projDir = projRb.velocity.normalized;

        //            // Направление от снаряда к кораблю
        //            Vector2 toShip = ((Vector2)ship.transform.position - (Vector2)closestProj.transform.position).normalized;

        //            // Направление, куда "смотрит" корабль
        //            Vector2 shipDir = ship.transform.up;

        //            // Скалярное произведение для определения опасности
        //            float danger = Vector2.Dot(projDir, toShip);

        //            // 3️⃣ Если снаряд действительно летит в сторону корабля
        //            if (danger > 0.5f)
        //            {
        //                // 4️⃣ Вектор уклонения — перпендикулярен направлению на снаряд
        //                Vector2 evadeDir = new Vector2(-toShip.y, toShip.x).normalized;
        //                if (Random.value < 0.5f)
        //                    evadeDir = -evadeDir; // случайно влево или вправо

        //                // 5️⃣ Поворачиваем корабль в эту сторону
        //                float targetAngle = Mathf.Atan2(evadeDir.y, evadeDir.x) * Mathf.Rad2Deg - 90f;
        //                float newAngle = Mathf.MoveTowardsAngle(rb.rotation, targetAngle, 300f * Time.fixedDeltaTime);
        //                rb.MoveRotation(newAngle);

        //                // 6️⃣ Немного ускоряемся, чтобы реально "уходить"
        //                ship.ThrustControl = 0.5f;

        //                // 🔍 Для отладки — зелёный луч направления уклонения
        //                Debug.DrawRay(ship.transform.position, evadeDir * 2f, Color.green);
        //            }
        //            else
        //            {
        //                // Если нет опасности — просто летим прямо
        //                ship.ThrustControl = 0.05f;
        //            }
        //        }
        //    }
        //}








        //// 3. Проверка: летит ли снаряд прямо на корабль
        //float danger = Vector2.Dot(projDir, toShip); // от -1 до 1
        //                                             // Если снаряд летит почти прямо в корабль (угол меньше ~25°)
        //if (danger > 0.9f)
        //{
        //    // 4. Уклонение: поворот на 90°
        //    Vector2 evadeDir = new Vector2(-toShip.y, toShip.x); // +90 градусов
        //    if (Random.value < 0.5f) evadeDir = -evadeDir;       // иногда -90

        //    // 5. Рассчитываем целевой угол
        //    float targetZ = Mathf.Atan2(evadeDir.y, evadeDir.x) * Mathf.Rad2Deg - 90f;

        //    // 6. Плавный поворот
        //    float rotationSpeed = 200f;
        //    float newZ = Mathf.MoveTowardsAngle(rb.rotation, targetZ, rotationSpeed * Time.fixedDeltaTime);
        //    rb.MoveRotation(newZ);
        //}





        //if (Mathf.Abs(danger) > 0.9f)
        //{
        //    //Перпендикулярный вектор (на 90°)
        //    Vector2 evadeDir = new Vector2(-toShip.y, toShip.x); // поворот на +90°
        //    if (Random.value < 0.5f) evadeDir = -evadeDir; // иногда поворот в другую сторону

        //    // Вычисляем угол для Rigidbody2D
        //    float targetZ = Mathf.Atan2(evadeDir.y, evadeDir.x) * Mathf.Rad2Deg - 90f;

        //    // Плавный поворот через Rigidbody2D
        //    float rotationSpeed = 200f;
        //    float newZ = Mathf.MoveTowardsAngle(rb.rotation, targetZ, rotationSpeed * Time.fixedDeltaTime);
        //    rb.MoveRotation(newZ);





        // 4️⃣ Немного ускоряемся для реального уклонения
        //ship.ThrustControl = 0.5f;
        //}
        //else
        //{
        //    Vector2 newPoint = Random.onUnitSphere * patrolPoint.Radius + patrolPoint.transform.position;
        //    m_MovePosition = newPoint;
        //    AI_ActionControlShip(ship, m_MovePosition);
        //    Evade(ship);
        //}

        //public void AI_ActionControlShip(SpaceShip ship, Vector2 movePos)
        //{
        //    Vector2 dir = (movePos - (Vector2)ship.transform.position).normalized;

        //    // Вычисляем нужный угол
        //    float targetZ = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        //    Rigidbody2D rb = ship.GetComponent<Rigidbody2D>();
        //    // Плавный поворот через Rigidbody2D
        //    float rotationSpeed = 200f;
        //    float newZ = Mathf.MoveTowardsAngle(rb.rotation, targetZ, rotationSpeed * Time.fixedDeltaTime);
        //    rb.MoveRotation(newZ);




        //    float angle = ComputeAliginTorqueNormalized(movePos, ship.transform);

        //    float distance = Vector2.Distance(ship.transform.position, movePos);
        //    float angularSpeed = aINavigationAngular;

        //    if (distance < 2f) // если очень близко
        //        angularSpeed *= 0.3f; // замедляем поворот



        //    // плавное управление поворотом
        //    float targetTorque = Mathf.Clamp(angle * angularSpeed, -1f, 1f);
        //    //Эта строка вычисляет, с какой силой крутить объект (и в какую сторону),
        //    //чтобы он развернулся к цели, но ограничивает это вращение диапазоном [-1, 1],
        //    //чтобы не было слишком резкого или "бесконечного" значения.

        //    //ship.ThrustControl = 0.05f;




        //    //m_NavigationAngular - это поле, доступное в инспекторе, в котором настраивается "скорость" поворота корабля.
        //    //    //Если не умножать на это значение, корабль поворачиваться не будет.

        //    if (distance < 2f)
        //        targetTorque = 0f; // не крутиться, если цель почти прямо

        //    // сглаживаем переход, чтобы убрать дёргания
        //    ship.TorqueControl = Mathf.Lerp(ship.TorqueControl, targetTorque, Time.deltaTime * 5f);
        //}






        //}

    }
}


    