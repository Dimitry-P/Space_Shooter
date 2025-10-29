using Common;
using SpaceShooter;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.RuleTile.TilingRuleOutput;


namespace SpaceShooter
{
    [RequireComponent(typeof(SpaceShip))]
    public class Move_AI_Patrol : Movable_Abstract
    {
        private bool evadeCollisionOff = false;

        public SpaceShip m_SpaceShip;

        private Projectile projectile;

        private AIPointPatrol aIPatrolPoint;

        private float aIEvadeRayLength;

        private float aINavigationLinear;

        private float aINavigationAngular;

        public Turret turret;

        [SerializeField] private SpaceShip m_PlayerShipPrefab;


        public Move_AI_Patrol(SpaceShip ship, Projectile m_Projectile, AIPointPatrol m_PatrolPoint,
            float m_NavigationLinear, float m_NavigationAngular, float m_EvadeRayLength)
        {
            m_SpaceShip = ship;
            projectile = m_Projectile;
            aIPatrolPoint = m_PatrolPoint;
            aINavigationLinear = m_NavigationLinear;
            aINavigationAngular = m_NavigationAngular;
            aIEvadeRayLength = m_EvadeRayLength;
        }


        public void ActionControlShip()
        {
            float angle = ComputeAliginTorqueNormalized(m_MovePosition, m_SpaceShip.transform);

            float distance = Vector2.Distance(m_SpaceShip.transform.position, m_MovePosition);
            float angularSpeed = aINavigationAngular;

            if (distance < 2f) // если очень близко
                angularSpeed *= 0.3f; // замедляем поворот

            

            // плавное управление поворотом
            float targetTorque = Mathf.Clamp(angle * angularSpeed, -1f, 1f);
            //Эта строка вычисляет, с какой силой крутить объект (и в какую сторону),
            //чтобы он развернулся к цели, но ограничивает это вращение диапазоном [-1, 1],
            //чтобы не было слишком резкого или "бесконечного" значения.

            m_SpaceShip.ThrustControl = aINavigationLinear;
            //m_NavigationAngular - это поле, доступное в инспекторе, в котором настраивается "скорость" поворота корабля.
            //    //Если не умножать на это значение, корабль поворачиваться не будет.

            if (distance < 2f)
                targetTorque = 0f; // не крутиться, если цель почти прямо

            // сглаживаем переход, чтобы убрать дёргания
            m_SpaceShip.TorqueControl = Mathf.Lerp(m_SpaceShip.TorqueControl, targetTorque, Time.deltaTime * 5f);
        }

        //НЕРАБОЧИЙ ВАРИАНТ!!!!
        //Vector3 MakeLead(Vector3 targetPos, Vector3 targetVel, float projectileSpeed)
        //{
        //    Vector3 displacement = targetPos - m_SpaceShip.transform.position;
        //    float distance = displacement.magnitude;

        //    // Время, которое займёт движение к цели
        //    float t = distance / projectileSpeed;

        //    // Точка упреждения
        //    return targetPos + targetVel * t;
        //}

        public static Vector2 MakeLead(Vector2 shooterPos, float bulletSpeed, Vector2 targetPos, Vector2 targetVel)
        {
            Vector2 toTarget = targetPos - shooterPos;

            float a = Vector2.Dot(targetVel, targetVel) - bulletSpeed * bulletSpeed;
            float b = 2f * Vector2.Dot(toTarget, targetVel);
            float c = Vector2.Dot(toTarget, toTarget);

            float disc = b * b - 4f * a * c;
            if (disc < 0f)
                return targetPos; // нет решения — стреляем прямо в цель

            float sqrtD = Mathf.Sqrt(disc);
            float t1 = (-b - sqrtD) / (2f * a);
            float t2 = (-b + sqrtD) / (2f * a);

            float t = Mathf.Min(t1, t2);
            if (t <= 0f) t = Mathf.Max(t1, t2);
            if (t <= 0f) return targetPos; // оба отрицательные — цель не перехватить

            return targetPos + targetVel * t;
        }

        public override void ActionFindNewMovePosition()
        {
            //Таймер здесь нужен для того, чтобы пока игрок не замечен (m_SelectedTarget == null),
            //враг постоянно патрулировал зону (без таймера он бы только один раз нашел точку внутри
            //патрульной зоны и приблизился к ней, после чего остановился).
            //if (m_AIBehaviour == AIBehaviour.Patrol)
            
                if (m_SelectedTarget != null)
                //А если m_SelectedTarget не равен null, то есть игрок замечен, то враг двигается к игроку.
                //Но в настоящем, живом проекте всегда лучше подстраховаться и сделать null-проверку, потому что это защищает от ошибок.
                //m_SelectedTarget — это цель, которую бот выбрал для атаки.
                {

                //МОИ СОБСТВЕННЫЕ ВЫЧИСЛЕНИЯ:
                ////рассчитываем точку упреждения чтобы бот летел не на цель, а на ее точку упреждения.
                //Vector3 pointOfPlayerShip = m_SelectedTarget.transform.position;
                //    float frameTime = Time.smoothDeltaTime;
                ////нужно понять в какой точке окажется игрок
                ////для того чтобы рассчитать местоположение корабля игрока в следующем кадре, нужно так:
                //Vector3 playerPositionAtNextFrame = pointOfPlayerShip + (frameTime * (playerThrustToCalculatePointLead + slowingDownThrust + new Vector3(0, playerTorqueToCalculatePointLead, 1) + new Vector3(0, slowingDownTorque, 1)));
                ////нужно узнать время за которое снаряд достигнет точки упреждения
                ////для этого нужно расстояние разделить на скорость снаряда:
                //float distanceBetweenAIandPointLead = Vector2.Distance(m_SpaceShip.transform.position, playerPositionAtNextFrame);
                ////нахожу скорость снаряда:
                //float projectileVelocity = projectile.m_Velocity;
                ////сколько кадров потребуется снаряду, чтобы пролететь заданное расстояние - от бота до предполагаемой позиции игрока в след. кадре
                ////сначала нахожу время полёта снаряда:
                //float timeOfProjectileFlight = distanceBetweenAIandPointLead / projectileVelocity;
                ////Затем количество кадров:
                //float framesAmount = timeOfProjectileFlight / frameTime;
                ////это кол-во кадров, которое должен пролететь снаряд, чтобы достичь точки на опережение.
                ////в данном случае точка на опережение для корабля игрока вычисляется в следующем от текущего кадре.
                ////затем умножаю framesAmount на расстояние, на которое переместится корабль игрока в следующем кадре:
                //Vector3 pointLead = framesAmount * playerPositionAtNextFrame;
                //m_MovePosition = pointLead;

                //2-ой ВАРИАНТ РАСЧЁТА ТОЧКИ ДЛЯ СТРЕЛЬБЫ НА УПРЕЖДЕНИЕ ЭТОТ ВАРИАНТ ТАКЖЕ НЕ РАБОТАЕТ!!!:
                //Vector3 targetVel = m_SelectedTarget.GetComponent<Rigidbody2D>().velocity;
                //////Берёшь скорость снаряда.
                //float projectileVelocity = projectile.m_Velocity;
                //////Вычисляешь, за сколько времени снаряд долетит до текущей позиции игрока.
                //float distance = Vector3.Distance(m_SelectedTarget.transform.position, m_SpaceShip.transform.position);
                //float projectileFlightTime = distance / projectileVelocity;
                //////Но игрок ведь движется, и пока снаряд летит, цель сдвинется. Поэтому этого одного раза недостаточно.
                //////Считаешь, где окажется игрок через это время.
                //Vector3 predictedPos = m_SelectedTarget.transform.position + targetVel * projectileFlightTime;

                //m_MovePosition = predictedPos;
                ////float diff = Vector3.Distance(m_MovePosition, m_SelectedTarget.transform.position);
                ////Debug.Log("&&&&&&&&&&&&&777777777777777777777777777777777777 Разница = " + diff);
                //Debug.DrawLine(m_SpaceShip.transform.position, m_MovePosition, Color.red);

                //ПРАВИЛЬНЫЙ ВАРИАНТ:
                Vector3 leadPosition = MakeLead(m_SpaceShip.transform.position, projectile.m_Velocity, 
                    m_SelectedTarget.transform.position, m_SelectedTarget.GetComponent<Rigidbody2D>().velocity);
                m_MovePosition = leadPosition;
                //Debug.DrawLine(m_SpaceShip.transform.position, m_MovePosition, Color.red);
                Debug.DrawLine(m_SpaceShip.transform.position, leadPosition, Color.red);
                Debug.DrawLine(leadPosition, m_SelectedTarget.transform.position, Color.green);
                Debug.Log("LeadPosition: " + m_MovePosition + " TargetPos: " + m_SelectedTarget.transform.position);

            }
            else
                //Когда m_SelectedTarget равен null, значит корабль сейчас не видит игрока
                //и в качестве точки маршрута получает случайную точку внутри зоны патруля. 
                //В случае, когда m_SelectedTarget равняется null, то мы сперва проверяем,
                //что m_PatrolPoint НЕ равен null. Вопрос: где у нас задаётся m_PatrolPoint? 
                //Ответ: значение данного поля задаётся в инспекторе в качестве компонента.
                {
                    if (aIPatrolPoint != null) //Что такое m_PatrolPoint? Это ссылка на объект, у которого есть компонент AIPointPatrol.
                                               //Этот объект в Unity — обычно не просто "точка", а целая "зона", которая имеет:
                                               //позицию(transform.position) — это и есть ЦЕНТР зоны патруля;
                                               //радиус(Radius) — размер этой зоны; возможно, визуализацию через OnDrawGizmos().
                                               //То есть одновременно верно:
                                               //"m_PatrolPoint — это объект-зона" Это GameObject с компонентом AIPointPatrol.
                                               // "m_PatrolPoint — это центр зоны" Тоже верно, когда ты обращаешься к m_PatrolPoint.transform.position.
                                               // Это точка в пространстве, где находится центр зоны патрулирования.
                                               //m_PatrolPoint — это объект зоны патруля.
                                               //m_PatrolPoint.transform.position — это центр этой зоны (вектор позиции в пространстве).
                                               //Как правильно это сказать?
                                               //"m_PatrolPoint — это объект зоны патрулирования, а его transform.position — это центр этой зоны."
                                               //значение m_PatrolPoint задаётся в инспекторе - мы в это поле перетаскиваем скрипт AIPointPatrol.
                                               //m_PatrolPoint — это и есть ссылка на объект-зону патрулирования (класс AIPointPatrol).
                                               //Проверка if (m_PatrolPoint != null) означает:
                                               // “Назначена ли зона патруля вообще ?”
                                               // Получается, что поле m_PatrolPoint - это есть наша выделенная зона.
                                               // И этой проверкой мы выясняем, существует ли наша зона:  if (m_PatrolPoint != null). 
                                               //Но я не понимаю как поле m_PatrolPoint вообще может равняться null?
                                               //Мы же ведь скрипт AIPointPatrol перетащили в это поле в инспекторе - стало
                                               //быть это поле НЕ равняется null постоянно на протяжении всего времени игры? 
                                               //Во время игры это поле действительно НЕ будет равно null.
                                               //Тогда зачем вообще писать if (m_PatrolPoint != null)?
                                               //Ответ: Чтобы защитить код от ошибки, если вдруг это поле
                                               //забыли заполнить в инспекторе, или если бот спаунится динамически
                                               //и его m_PatrolPoint устанавливается позже через код.
                    {
                        bool isInsidePatrolZone = (aIPatrolPoint.transform.position - m_SpaceShip.transform.position).sqrMagnitude < aIPatrolPoint.Radius * aIPatrolPoint.Radius;
                        //Эта строка отвечает на вопрос: "Находится ли бот внутри радиуса зоны патрулирования?"
                        //Операция (m_PatrolPoint.transform.position - transform.position).sqrMagnitude вычисляет КВАДРАТ ДЛИНЫ ВЕКТОРА, направленного от transform.position до m_PatrolPoint.transform.position.
                        // То есть, если вектор = new Vector3(x, y, z), то sqrMagnitude = x² + y² + z².
                        //Здесь нам НЕ надо вычислять и не надо нормализовать длину двух векторов. 
                        // Также нам не нужно здесь нормализовать квадрат длины полученного вектора.
                        // Нормализуют только сами векторы, когда важно направление, а не расстояние.
                        //В нашем случае нормализация не нужна вообще, потому что мы сравниваем расстояния, а не направления.  
                        //Стало быть, если m_PatrolPoint НЕ равен null, то значит это поле содержит всю зону для патрулирования.
                        // m_PatrolPoint.transform.position - transform.position -- Это вычитание двух векторов. Оно даёт вектор от бота к центру зоны патрулирования.
                        // Далее надо найти длину вектора. А длина вектора — это и есть расстояние между двумя точками. Вектор — это направление + расстояние.
                        //узнаём расстояние между двумя точками: m_PatrolPoint.transform.position — центр зоны патрулирования и transform.position — позиция нашего бота.
                        //m_PatrolPoint.transform.position - transform.position -- здесь мы получаем вектор, направленный от корабля к центру зоны патруля.
                        //точкаB - точкаA = вектор от A к B.  
                        //Это базовая геометрия вектора: разность двух точек — это вектор, который указывает из одной точки в другую.
                        //данная строка проверяет, находится ли AI внутри зоны патрулирования с радиусом m_PatrolPoint.Radius
                        // Вычитаем позицию текущего объекта (`transform.position`) из точки центра патрулирования (`m_PatrolPoint.transform.position`)
                        //.sqrMagnitude — это квадрат длины полученного вектора.
                        // Мы сравниваем квадрат расстояния с квадратом радиуса.
                        //.sqrMagnitude возвращает квадрат длины вектора (без извлечения квадратного корня).  
                        //-Это быстрее, чем.magnitude, потому что не требует вычисления квадратного корня.
                        //Получается, что:
                        //`(A - B).sqrMagnitude` — это быстрый способ проверить, находится ли объект в пределах радиуса, без вычисления квадратного корня.  
                        // Сравниваем с `Radius* Radius`, потому что работаем с квадратами.
                        // Если квадрат длины вектора меньше чем квадрат радиуса, то isInsidePatrolZone становится равной true
                        // и мы делаем следующую проверку



                        if (isInsidePatrolZone == true)
                        {
                            if (m_RandomizeDirectionTimer.IsFinished == true)
                            //используется для регулярного изменения направления движения,
                            //чтобы бот не менял направление каждую миллисекунду, а делал это раз в несколько секунд
                            //То есть:
                            //— Пока таймер не закончился - бот летит в старую точку
                            //— Таймер закончился - бот выбирает новую точку
                            //Без таймера бот мог бы слишком часто (например, каждый кадр) менять направление — что привело бы к: Дёрганому, нереалистичному движению;
                            //таймер m_RandomizeDirectionTimer управляет тем, как часто бот меняет направление или точку патрулирования.
                            // Если внутри патрульной зоны и прошёл таймер, то выбрать новую точку.
                            //Таймер m_RandomizeDirectionTimer управляет интервалами между действиями внутри зоны патруля,
                            //чтобы бот выглядел разумно и не дёргался. Это ключ к созданию живого ИИ, а не просто анимации по кругу.
                            {
                                Vector2 newPoint = Random.onUnitSphere * aIPatrolPoint.Radius + aIPatrolPoint.transform.position;
                                //Эта строка генерирует случайную точку на границе круга или внутри круга,
                                //центр которого — m_PatrolPoint.transform.position, а радиус — m_PatrolPoint.Radius.
                                //`Random.onUnitSphere` — это команда, которая создаёт случайное направление в 3D-пространстве.
                                // - Random.onUnitSphere возвращает вектор длиной 1, который указывает в случайном направлении в 3D.
                                //Но ты сохраняешь это в Vector2, так что ось Z будет отброшена,
                                //и в итоге получится случайный вектор на окружности в 2D-плоскости (XY).
                                //Затем делаю умножение: * m_PatrolPoint.Radius
                                //Это умножение нужно для того, чтобы изменить длину вектора, то есть:
                                //UnityEngine.Random.onUnitSphere даёт вектор длины 1 в случайном направлении,
                                // А вот эта часть: * m_PatrolPoint.Radius превращает его в вектор длины Radius, таким образом, сначала
                                //я беру направление, куда бот может пойти, а затем я говорю: "пройди по этому направлению ровно на Radius».
                                // В итоге я получаю  точку, удалённую от центра круга ровно на Radius, в случайном направлении.
                                // Если ты не умножишь на Radius, то точка будет на расстоянии 1, а не на расстоянии Radius — и она окажется внутри круга,
                                // но слишком близко к центру. Это сломает патрулирование, потому что бот не будет охватывать всю зону.

                                //что вот это такое, точка или вектор: Vector2 newPoint?
                                //Vector2 newPoint — это вектор, который в данном контексте представляет точку в 2D-пространстве.
                                //ВСЁ дело в том, что В Unity (и в математике) векторы могут означать как "смещение", так и "позицию в пространстве".
                                //В данном случае newPoint — это координаты случайной точки на круге патрулирования, то есть позиция, куда может пойти бот.
                                //Vector2 newPoint — это вектор, но семантически он используется как точка в 2D-пространстве.
                                //Важное понятие в программировании и математике:
                                // Что такое вектор?
                                //Вектор — это объект, который имеет:
                                //Направление(куда указывает), и
                                //Длину(модуль).
                                //Как используют векторы в Unity и математике?
                                //В одном контексте вектор — это именно "смещение" или "направление".
                                //Например, Vector3(1, 0, 0) — это вектор, который указывает на один метр вправо от точки отсчёта.
                                //В другом контексте тот же вектор можно воспринимать как координаты точки в пространстве,
                                //если считать начало координат (0,0,0) точкой отсчёта. Тогда (1, 0, 0) — это координаты точки,
                                //расположенной на один метр вправо.
                                //transform.position — это позиция объекта в пространстве, типа Vector3 (вектор, но он описывает точку).
                                //Vector3.right — это направление (вектор), указывающий вправо.
                                //Технически и то, и другое — объекты типа Vector3, но по смыслу одно — точка, другое — направление.
                                //Пример:
                                //Vector3 position = new Vector3(5, 0, 0);  точка в пространстве. Это координаты, где находится объект, например, твой корабль.
                                //Vector3 offset = new Vector3(1, 0, 0); смещение вправо на 1 (направление). Это вектор, который указывает, на сколько и в какую сторону надо сдвинуться от какой-то другой точки.
                                //Например, (1, 0, 0) — значит сдвинуться на 1 метр вправо.
                                //По структуре и типу обе переменные — просто набор трёх чисел Vector3. В математике и в Unity это одинаковый тип данных.
                                //Разница — в том, как ты их используешь и называешь.
                                //Ключевой момент: Сам смысл вектора задаёт его использование в твоём коде и логике, а не тип или формат.
                                //Различать эти векторы помогает контекст и то, что с ними делают в коде.
                                //Если переменная описывает место — это точка. Если — смещение или направление — это вектор-направление.
                                //Как различать: когда вектор - это точка, а когда - направление:
                                //Если вектор хранится в переменной с названием, связанным с позицией (position, targetPoint, startPoint) — воспринимай его как точку в пространстве.
                                //Если вектор используется для обозначения направления, скорости, смещения (direction, velocity, offset, movement) — это направление или расстояние между точками.
                                //Vector3 direction = targetPoint - position; // вектор-направление от position к targetPoint
                                //Vector3 velocity = new Vector3(1, 0, 0);   // направление и скорость
                                //Когда ты видишь операцию вычитания векторов (B - A), результат — вектор-направление (от A к B).
                                //Когда ты просто видишь вектор, присвоенный переменной с названием типа position — это точка.
                                //Вектор — это и точка, и линия (направление), и это нормально. Главное — понимать, что именно он обозначает в конкретном месте твоего кода.
                                //В математике и в программировании вектор — просто набор чисел (координат), и как их интерпретировать — зависит от задачи.
                                //В Unity, например, transform.position — это вектор, который мы понимаем как точку(где объект стоит).
                                //А вот Vector3.forward — это вектор-направление.

                                //Возвращаюсь к моему коду:
                                //Vector2 newPoint — это вектор, но семантически он используется как точка в 2D-пространстве.
                                // В мировых координатах наша полученная выше точка пока что отсчитывается от мирового центра, то есть от точки (0, 0, 0).
                                // "Центр нашей зоны не совпадает с мировым 0,0". Именно.Он, например, может быть в(50, 0, -10) или где угодно в сцене.
                                // "Поэтому прибавляем m_PatrolPoint.transform.position". Да! Это мировые координаты центра зоны, и прибавление этого
                                // значения переносит нашу точку из "локальной системы координат зоны" в мировую систему координат Unity.
                                // Другими словами  ТО ЖЕ САМОЕ:
                                //Значит, мы получили рандомную точку на окружности зоны (удалённость точки от центра зоны = Radius).
                                //В мировых координатах наша точка пока что отсчитывается от мирового центра, то есть 0,0.
                                //Но центр нашей зоны не совпадает с мировым 0,0, а он где-то в другом месте.
                                //И поэтому мы с помощью вот этого прибавления: + m_PatrolPoint.transform.position; смещаем нашу точку туда,
                                //где фактически находится в мире наша зона. То есть прибавляем к ней мировые координаты центра нашей зоны.
                                //И именно вот это и делает прибавление: + m_PatrolPoint.transform.position, то есть прибавляет к нашей точке
                                //мировые координаты центра нашей зоны. 
                                // 

                                m_MovePosition = newPoint;

                                m_RandomizeDirectionTimer.Start(aIRandomSelectMovePointTime);
                                //Мы перезапускаем таймер, чтобы он начал отсчитывать m_RandomSelectMovePointTime секунд,
                                //после чего, будет выбрана новая точка движения для персонажа.
                                //.Start(...) — метод этого таймера, который запускает отсчёт времени. Он принимает аргумент — продолжительность.
                                //Метод Start() запускает таймер с заданным временем (m_RandomSelectMovePointTime).
                                //Таймер отсчитывается в методе private void UpdateTimers().
                                //в этой строке мы перезапускаем таймер и когда у нас снова выполнится
                                //это условие: if (m_RandomizeDirectionTimer.IsFinished == true), то будет назначена новая рандомная точка, куда полетит наш бот.
                                //А что если этот счётчик закончится быстрее, чем бот успеет долететь до предыдущей точки, что тогда?
                                //Тогда всё просто и логично: бот “передумает” и полетит к новой точке, не достигнув старой.
                                //Это стандартное поведение для “блуждающего” ИИ.
                                //А если корабль долетит до точки раньше, чем закончится таймер?
                                //В этом случае корабль ничего не делает, просто висит в точке A, пока не сработает таймер.
                                //m_RandomSelectMovePointTime — значение, которое я задаю в Unity через инспектор. Здесь оно = 5 секунд.
                            }
                        }
                        else
                        {
                            m_MovePosition = aIPatrolPoint.transform.position;
                            //m_PatrolPoint.transform.position - это центр нашей окружности
                            //Почему именно это значение присваивают m_MovePosition, когда бот вышел за границу?
                            //Потому что: isInsidePatrolZone == false означает: корабль вышел за пределы зоны патрулирования.
                            //В этом случае бот должен вернуться обратно внутрь зоны.
                            //m_PatrolPoint.transform.position — это безопасная, заранее заданная центральная точка зоны, куда бот точно должен вернуться.
                            //т.о. строка означает: "Ты вышел за границы патруля? Срочно возвращайся в центр зоны!"
                        }
                    }
                }
            ActionEvadeCollision();
            ActionControlShip();          // движемся к текущей цели
            
        }


        //private Destructible FindNearestDestructibleTarget()
        //{
        //    float closestDist = float.MaxValue;
        //    Destructible potentialTarget = null;

        //    foreach (var v in Destructible.AllDestructbles)
        //    {
        //        if (v.GetComponent<SpaceShip>() == m_SpaceShip) continue;
        //        if (v.TeamId == Destructible.TeamIdNeutral) continue;
        //        if (v.TeamId == m_SpaceShip.TeamId) continue;

        //        // Получаем коллайдер цели
        //        Collider2D targetCollider = v.GetComponent<Collider2D>();
        //        if (targetCollider == null) continue;

        //        // Находим ближайшую точку коллайдера к центру зоны патруля
        //        Vector2 closestPoint = targetCollider.ClosestPoint(aIPatrolPoint.transform.position);

        //        // Расстояние от центра зоны до ближайшей точки цели
        //        float distToZone = Vector2.Distance(aIPatrolPoint.transform.position, closestPoint);

        //        if (distToZone <= aIPatrolPoint.Radius)
        //        {
        //            // Цель хоть чем-то касается зоны → проверяем расстояние до бота
        //            float distToBot = Vector2.Distance(m_SpaceShip.transform.position, closestPoint);

        //            if (distToBot < closestDist)
        //            {
        //                closestDist = distToBot;
        //                potentialTarget = v;
        //            }
        //        }
        //    }

        //    return potentialTarget;
        //}




        private Destructible FindNearestDestructibleTarget()
        {
            float maxDist = float.MaxValue;

            Destructible potentialTarget = null;

            foreach (var v in Destructible.AllDestructbles)
            {
                if (v.GetComponent<SpaceShip>() == m_SpaceShip) continue;


                if (v.TeamId == Destructible.TeamIdNeutral) continue;

                if (v.TeamId == m_SpaceShip.TeamId) continue;
                // расстояние от центра зоны до цели
                float distToCenter = Vector2.Distance(aIPatrolPoint.transform.position, v.transform.position);
               
                
                if (distToCenter <= aIPatrolPoint.Radius) // цель внутри зоны
                {
                    Debug.Log("Игрок в зоне! Будем стрелять");
                    float distToBot = Vector2.Distance(m_SpaceShip.transform.position, v.transform.position);

                    if (distToBot < maxDist)
                    {
                        maxDist = distToBot;
                        potentialTarget = v;
                    }


                    //Этот код не выбирает навсегда минимальное расстояние, он каждый кадр или
                    //каждый вызов перебирает всех врагов, сравнивая их дистанции с maxDist.
                    //Что это значит?
                    //maxDist изначально устанавливается в очень большое число(например, float.MaxValue) перед началом перебора целей.
                    //Затем идёт цикл по всем возможным целям(врагам, кораблям и т.д.).
                    //Для каждой цели считается расстояние, и если оно меньше, чем maxDist, то:
                    // -- maxDist обновляется.
                    // -- текущая цель запоминается как наиболее близкая(m_SelectedTarget = v).
                    //Поэтому:
                    //Это условие срабатывает только в пределах одного поиска.
                    //А значит, бот всегда выбирает ближайшую цель на данный момент, а не только ту, которая когда - то была ближе всех.
                    //Бот каждый раз (каждый кадр) ищет ближайшую цель заново, с maxDist сброшенным до очень большого значения.
                    //Бот всегда стреляет в ближайшую из доступных целей на текущий момент.
                    //}
                }
            }
            return potentialTarget;
        }
        public override void  ActionEvadeCollision()
        {
            if(evadeCollisionOff == false)
            {
                Collider2D myCollider = m_SpaceShip.GetComponent<Collider2D>();
                // Смещаем точку старта на длину радиуса коллайдера
                Vector3 startPos = m_SpaceShip.transform.position + m_SpaceShip.transform.up * (myCollider.bounds.extents.y + 0.1f);

                RaycastHit2D hit = Physics2D.Raycast(startPos, m_SpaceShip.transform.up, aIEvadeRayLength);
                if (hit.collider != null)
                {
                    m_MovePosition = m_SpaceShip.transform.position + m_SpaceShip.transform.right * 100.0f; // если впереди препятствие, то поворачиваю резко вправо
                }
            }
        }

        public override void ActionFindNewAttackTarget()
        {
            if (m_FindNewTargetTimer.IsFinished == true)
            //m_FindNewTargetTimer — это не просто поле, а объект специального класса, который отвечает за тайминг (время ожидания).
            // private Timer m_FindNewTargetTimer -- Это поле, скорее всего, объект кастомного класса
            //Где Timer — это не встроенный класс Unity, а твой (или чей-то) пользовательский класс, для которого у меня есть отдельный скрипт
            //Зачем вообще нужен этот таймер? Чтобы не искать новую цель слишком часто — это экономит производительность и делает поведение реалистичнее.
            //если бы мы не поставили таймер, то FindNearestDestructibleTarget() вызывался бы каждый кадр,
            //то есть 60+ раз в секунду, что бессмысленно и затратно.
            {
                //  только раз в N секунд:
                m_SelectedTarget = FindNearestDestructibleTarget();
                if (m_SelectedTarget != null)
                {
                    evadeCollisionOff = true;
                }
               
                //m_FindNewTargetTimer.Start(aIShootDelay);
                //Метод Start(m_ShootDelay) запускает отсчёт таймера с задержкой m_ShootDelay.
                //то есть здесь всё по такому же принципу, как и с предыдущим таймером: делаем проверку
                //if (m_FindNewTargetTimer.IsFinished == true) если таймер закончился, а мы уменьшаем его каждый
                //кадр в методе UpdateTimers вот этой строкой:  m_FindNewTargetTimer.RemoveTime(Time.deltaTime);
                //Так вот, если таймер закончился, то выполняем это: m_SelectedTarget = FindNearestDestructibleTarget();
                //и перезапускаем отсчёт таймера: m_FindNewTargetTimer.Start(m_ShootDelay); и так по кругу. 
                //Ты построил повторяющийся цикл на таймере: Ждать → Выполнить → Снова ждать → Снова выполнить → и т.д.
                //Это очень типичная и правильная игровая логика для ИИ: не делать одно и то же каждый кадр,
                //а через разумные промежутки времени.
            }
        }

        public override void ActionFire()
        {
            if(m_SelectedTarget != null)
            {
                Turret childTurret = m_SpaceShip.GetComponentInChildren<Turret>();
                if (childTurret != null && childTurret.CanFire)
                {
                    //Где и как присваивается m_FireTimer ?
                    //В методе InitTimers создаю объект m_FireTimer: m_FireTimer = new Timer(m_ShootDelay);
                    //m_FireTimer создаётся один раз при запуске скрипта,
                    //Внутри конструктора вызывается Start(m_ShootDelay).
                    //каждый кадр мы уменьшаем значение внутреннего счётчика таймера (m_CurrentTime) на Time.deltaTime.
                    //А когда он истекает(становится <= 0), IsFinished становится true, и можно стрелять.
                    m_SpaceShip.Fire(TurretMode.Primary);
                    Debug.Log("Fire вызван");
                    //m_FireTimer.Start(aIShootDelay);
                    //    //После выстрела таймер перезапускается.
                    //    //Таким образом: Таймер "тикает" в UpdateTimers() — у него уменьшается время каждый кадр.
                    //    //В ActionFire() таймер проверяется и при завершении снова запускается на m_ShootDelay.
                }
            }
        }
    }
}

