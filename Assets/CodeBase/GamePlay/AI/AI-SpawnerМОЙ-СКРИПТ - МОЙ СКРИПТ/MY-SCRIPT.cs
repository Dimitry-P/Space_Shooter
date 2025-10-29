//using Common;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using System;
//using Unity.VisualScripting;
//using SpaceShooter;
//using static UnityEngine.RuleTile.TilingRuleOutput;
//using static UnityEngine.GraphicsBuffer;
//using UnityEngine.U2D;
//using TMPro;
//using System.Xml.Linq;
//using System.Linq;
//using static UnityEngine.UI.GridLayoutGroup;
//using UnityEngine.XR;
//using UnityEngine.UIElements;



//namespace SpaceShooter
//{
//    [RequireComponent(typeof(SpaceShip))]
//    public class AI_Spawner : Movable_Abstract
//    {
//        public float spacing = 2.0f;

//        public float aINavigationAngular;
//        public float aINavigationLinear;
//        [SerializeField] private float aIEvadeRayLength;

//        [Range(0.0f, 5.0f)]
//        [SerializeField] private float aIRandomSelectMovePointTime;
//        //[Range(0.0f, 5.0f)] Ч добавл€ет ползунок в инспекторе, позвол€€ выбрать значение от 0 до 5.

//        [SerializeField] private float aIFindNewTargetTime;

//        public Projectile projectile;

//        public AIPointPatrol_For_Two_teams patrolPoint;

//        public List<SpaceShip> m_Team1;
//        public List<SpaceShip> m_Team2;

//        public AI_Team_Id teamComponent;

//        private bool allShipsAreCreated = false;

//        private int count = 0;

//        private bool shipCanShoot = false;

//        List<SpaceShip> list = new List<SpaceShip>();

//        private UnityEngine.Transform target;

//        private bool startOnMoving = false; 

//        private bool startOnSeekingEnemies = false; 

//        private bool startOnTurningToNewTarget = false; 

//        private Player player;

//        private SpaceShip enemy;


//        public AI_Spawner(List<SpaceShip> firstTeam, List<SpaceShip> secondTeam, Projectile m_Projectile, AIPointPatrol_For_Two_teams m_PatrolPoint,
//          float m_NavigationLinear, float m_NavigationAngular, float m_EvadeRayLength)
//        {
//            projectile = m_Projectile;
//            patrolPoint = m_PatrolPoint;
//            aINavigationLinear = m_NavigationLinear;
//            aINavigationAngular = m_NavigationAngular;
//            aIEvadeRayLength = m_EvadeRayLength;
//            m_Team1 = firstTeam;
//            m_Team2 = secondTeam;
//        }

//        public override void CleanTheList()
//        {
//            void CleanShips(List<SpaceShip> ships)
//            {
//                foreach (var ship in ships)
//                {
//                    if (ship == null) continue;

//                    // ѕолностью очищаем все слушатели
//                    ship.EventOnDeath.RemoveAllListeners();
//                }
//                ships.Clear();
//            }

//            CleanShips(m_Team1);
//            CleanShips(m_Team2);
//            CleanShips(list);
//        }


//        public override void SpawnTeam(SpaceShip prefab, int count, int m_Team_Id, int value)
//        {
//            for (int i = 0; i < count; i++)
//            {
//                // —оздаЄм корабль
//                SpaceShip spaceShip = UnityEngine.Object.Instantiate(prefab);
//                //spaceShip.EventOnDeath.AddListener(Player.Instance.OnShipDeath);
//                PutShipIntoRandomPlace(spaceShip);
//                spaceShip.AddAmmo(value);
//                spaceShip.AddEnergy(value);
//                teamComponent = spaceShip.GetComponent<AI_Team_Id>();
//                teamComponent.TeamId = m_Team_Id;
//                if (teamComponent.TeamId == 0) m_Team1.Add(spaceShip);
//                if (teamComponent.TeamId == 1) m_Team2.Add(spaceShip);
//                list.Add(spaceShip);
//            }
//        }


//        public void PutShipIntoRandomPlace(SpaceShip ship)
//        {

//            float minDistance = 8f;   // минимальна€ дистанци€ между корабл€ми
//            int maxAttempts = 10;       // чтобы избежать бесконечного цикла

//            // ќпредел€ем расширенные границы камеры
//            float radius = patrolPoint.Radius;
           
//            for (int attempt = 0; attempt < maxAttempts; attempt++)
//            {
//                // —лучайна€ точка в зоне
//                Vector3 candidate = new Vector3(
//                    UnityEngine.Random.Range(-radius, radius),
//                    UnityEngine.Random.Range(-radius, radius),
//                    0f
//                );

//                bool valid = true;
               
//                // ѕровер€ем рассто€ние до других кораблей
//                foreach (var target in list)
//                {
//                    if (target == null) continue;
//                    if (target == ship) continue; // не сравниваем с самим собой

//                    if (Vector3.Distance(candidate, target.transform.position) < minDistance)
//                    {
//                        valid = false;
//                        break;
//                    }
//                    // ѕровер€ем рассто€ние до игрока
//                    if (Vector3.Distance(candidate, patrolPoint.transform.position) < minDistance)
//                    {
//                        valid = false;
//                        break;
//                    }
//                }
//                // ≈сли позици€ подошла Ч размещаем корабль и выходим
//                if (valid)
//                {
//                    ship.transform.position = candidate;
//                    return;
//                }
//            }
//            //// ≈сли за maxAttempts не нашли место Ч оставл€ем корабль в центре
//            //ship.transform.position = patrolPoint.transform.position + new Vector3(Random.Range(11f,11f), System.Random.Range(11f, 11f), 0);
//            float radiusOfCircle = 10f;
//            float angle = UnityEngine.Random.Range(0f, 2f * Mathf.PI);

//            Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radiusOfCircle;

//            ship.transform.position = patrolPoint.transform.position + offset;
//        }

       


//        public override void MakeShipsTurnToTarget()
//        {
//            if (list.Count == 0) return;

//            foreach (var target in list)
//            {
//                if (teamComponent.TeamId == 0) m_Team1.Add(target);
//                if (teamComponent.TeamId == 1) m_Team2.Add(target);
//            }

//            for (int i = 0; i < 3; i++)
//            {
//                Vector3 dir1 = m_Team2[i].transform.position - m_Team1[i].transform.position;
//                float angle1 = Mathf.Atan2(dir1.y, dir1.x) * Mathf.Rad2Deg;
//                m_Team1[i].transform.rotation = Quaternion.Euler(0, 0, angle1 - 90f);

//                Vector3 dir2 = m_Team1[i].transform.position - m_Team2[i].transform.position;
//                float angle2 = Mathf.Atan2(dir2.y, dir2.x) * Mathf.Rad2Deg;
//                m_Team2[i].transform.rotation = Quaternion.Euler(0, 0, angle2 - 90f);
//            }
//        }

//        public override void MakeShipsTurnToNewTarget()
//        {
//            if (list.Count == 0) return;
//            if (!startOnTurningToNewTarget) return;

//            if(m_TurnToNewEnemyDelay.IsFinished == true)
//            {
//                    for (int i = 0; i < 3; i++)
//                    {
//                        if (m_Team1[i] == null) continue;

//                    bool isInsidePatrolZone = (patrolPoint.transform.position - m_Team1[i].transform.position).sqrMagnitude < patrolPoint.Radius * patrolPoint.Radius;
//                    if (isInsidePatrolZone == false)
//                    {
//                        m_Team1[i].transform.position = patrolPoint.transform.position;
//                    }
//                    else
//                    {

//                        Vector3 closestEnemyPos = Vector3.zero;
//                        float minDistance = Mathf.Infinity;
//                        for (int a = 0; a < 3; a++)
//                        {
//                            if (m_Team2[a] == null) continue;
//                            float distance = Vector3.Distance(m_Team1[i].transform.position, m_Team2[a].transform.position);
//                            if (distance < minDistance)
//                            {
//                                minDistance = distance;              // обновл€ем минимальную дистанцию
//                                closestEnemyPos = m_Team2[a].transform.position;    // переписываем вектор на позицию ближайшего врага
//                            }

//                            float angle1 = Mathf.Atan2(closestEnemyPos.y, closestEnemyPos.x) * Mathf.Rad2Deg;
//                            m_Team2[a].transform.rotation = Quaternion.Euler(0, 0, angle1 - 90f);
//                        }
//                    }

//                        if (m_Team2[i] == null) continue;

//                        bool isInsidePatrolZone2 = (patrolPoint.transform.position - m_Team2[i].transform.position).sqrMagnitude < patrolPoint.Radius * patrolPoint.Radius;
//                        if (isInsidePatrolZone2 == false)
//                        {
//                            m_Team2[i].transform.position = patrolPoint.transform.position;
//                        }
//                        else
//                        {

//                            Vector3 closestEnemyPos2 = Vector3.zero;
//                            float minDistance2 = Mathf.Infinity;
//                            for (int a = 0; a < 3; a++)
//                            {
//                                if (m_Team1[a] == null) continue;
//                                float distance2 = Vector3.Distance(m_Team2[i].transform.position, m_Team1[a].transform.position);
//                                if (distance2 < minDistance2)
//                                {
//                                    minDistance2 = distance2;              // обновл€ем минимальную дистанцию
//                                    closestEnemyPos2 = m_Team1[a].transform.position;    // переписываем вектор на позицию ближайшего врага
//                                }

//                                float angle2 = Mathf.Atan2(closestEnemyPos2.y, closestEnemyPos2.x) * Mathf.Rad2Deg;
//                                m_Team1[a].transform.rotation = Quaternion.Euler(0, 0, angle2 - 90f);
//                            }
//                        }
//                    }
//                    m_TurnToNewEnemyDelay.Start(ai_TurnToNewEnemyDelay);
//            }
//        }




//        public override void ActionFire2()
//        {
//            if(m_ShootDelay.IsFinished == true)
//            {
//                foreach (SpaceShip AI_Ship_Itself in m_Team1)
//                {
//                    AI_Ship_Itself.ThrustControl = 0;
//                    if (AI_Ship_Itself == null) continue;
//                    Turret turret = AI_Ship_Itself.GetComponentInChildren<Turret>();
//                    if (turret != null && turret.CanFire)
//                    {
//                        AI_Ship_Itself.Fire(TurretMode.Primary);
//                    }
//                }
//                foreach (SpaceShip AI_Ship_Itself in m_Team2)
//                {
//                    AI_Ship_Itself.ThrustControl = 0;
//                    if (AI_Ship_Itself == null) continue;
//                    Turret turret = AI_Ship_Itself.GetComponentInChildren<Turret>();
//                    if (turret != null && turret.CanFire)
//                    {
//                        AI_Ship_Itself.Fire(TurretMode.Third);
//                    }
//                }
//                m_ShootDelay.Start(ai_ShootDelay);
//                startOnMoving = true;
//                startOnTurningToNewTarget = true;
//            }
//        }
        

//        public override void ShipsKeepOnMoving()
//        {
//            if (startOnMoving)
//            {
//                foreach (SpaceShip ship in m_Team1.Concat(m_Team2))
//                {
//                    if (ship != null)
//                    {
//                        ship.ThrustControl = 1f;
//                    }
//                }
//            }
//        }

       

//        //private Vector2 directionToProjectile;


//        public override void CheckAndEvadeProjectiles()
//        {
//            Projectile[] allProjectiles = UnityEngine.Object.FindObjectsOfType<Projectile>();

//            foreach (SpaceShip ship in m_Team1.Concat(m_Team2))
//            {
//                if (ship == null) continue;

//                Collider2D myCollider = ship.GetComponent<Collider2D>();
//                if (myCollider == null) continue;

//                Vector3 startPos = ship.transform.position + ship.transform.up * (myCollider.bounds.extents.y + 0.1f);

//                // 1. »щем ближайший вражеский снар€д
//                Projectile closestProj = null;
//                float closestDist = Mathf.Infinity;

//                foreach (Projectile proj in allProjectiles)
//                {
//                    if (proj == null) continue;
//                    if (proj.Owner == ship) continue;

//                    float distance = Vector2.Distance(proj.transform.position, ship.transform.position);
//                    if (distance < 9f && distance < closestDist)
//                    {
//                        closestDist = distance;
//                        closestProj = proj;
//                    }
//                }

//                // 2. ≈сли нашли снар€д Ч уклон€емс€ от него
//                Vector2? evadeSource = null;

//                if (closestProj != null)
//                {
//                    evadeSource = closestProj.transform.position;
//                }
//                else
//                {
//                    // 3. ≈сли нет снар€дов Ч смотрим Raycast впереди
//                    RaycastHit2D hit = Physics2D.Raycast(startPos, ship.transform.up, aIEvadeRayLength);
//                    Debug.DrawRay(startPos, ship.transform.up * aIEvadeRayLength, Color.red);

//                    if (hit.collider != null)
//                    {
//                        Debug.Log("Raycast hit: " + hit.collider.name);
//                    }
//                    else
//                    {
//                        Debug.Log("Raycast missed!");
//                    }


//                    if (hit.collider != null && hit.collider.gameObject != ship.gameObject)
//                    {
//                        Projectile proj = hit.collider.GetComponent<Projectile>();
//                        if (proj == null || proj.Owner != ship) // игнорируем свой снар€д
//                        {
//                            evadeSource = hit.transform.position;
//                        }
//                    }
//                }

//                // 4. ¬ыполн€ем уклонение только если есть источник опасности
//                if (evadeSource.HasValue)
//                {
//                    Vector2 directionToThreat = (Vector2)(evadeSource.Value - (Vector2)ship.transform.position);
//                    Vector2 evadeDir = new Vector2(-directionToThreat.y, directionToThreat.x).normalized;

//                    float targetAngle = Mathf.Atan2(evadeDir.y, evadeDir.x) * Mathf.Rad2Deg - 90f;

//                    Rigidbody2D rb = ship.GetComponent<Rigidbody2D>();
//                    if (rb != null)
//                    {
//                        float newAngle = Mathf.MoveTowardsAngle(rb.rotation, targetAngle, 100f * Time.fixedDeltaTime);
//                        rb.MoveRotation(newAngle);
//                    }

//                    //ship.ThrustControl = 1f;
//                }
//            }
//        }







//        //public override void FindClosestTarget()
//        //{
//        //    if (!startOnSeekingEnemies) return;
           
//        //        foreach (SpaceShip ship in list)
//        //        {
//        //            if (ship == null) continue;
                   
//        //                float minDistance = Mathf.Infinity;
//        //                SpaceShip closestEnemy = null;

//        //                // ќпредел€ем список врагов дл€ этого корабл€
//        //                List<SpaceShip> enemies = ship.TeamId == 0 ? m_Team2 : m_Team1;

//        //                foreach (SpaceShip enemyCandidate in enemies)
//        //                {
//        //                    if (enemyCandidate == null) continue;

//        //                    float distSqr = (enemyCandidate.transform.position - ship.transform.position).sqrMagnitude;
//        //                    if (distSqr < minDistance)
//        //                    {
//        //                        minDistance = distSqr;
//        //                        closestEnemy = enemyCandidate;
//        //                    }
//        //                }

//        //                // ≈сли враг найден Ч поворачиваем корабль к нему
//        //                if (closestEnemy != null)
//        //                {
//        //                    Vector2 dir = (closestEnemy.transform.position - ship.transform.position).normalized;
//        //                    float newAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
//        //                // если корабль "смотрит вверх" (ось Y)  убрать -90
//        //                // если "смотрит вправо" (ось X)  оставить -90
//        //                Quaternion targetRot = Quaternion.Euler(0, 0, newAngle);

//        //                // плавный поворот
//        //                ship.transform.rotation = Quaternion.RotateTowards(
//        //                    ship.transform.rotation,
//        //                    targetRot,
//        //                    aINavigationAngular * Time.deltaTime * 100f
//        //                );
//        //            }
//        //            }
                
            
           
//        //}


//    }
//}
