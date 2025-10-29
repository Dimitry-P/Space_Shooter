using Common;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using static UnityEngine.RuleTile.TilingRuleOutput;
using Unity.VisualScripting;
using System.Threading;
using Timer = Common.Timer;

namespace SpaceShooter
{
    public abstract class Movable_Abstract 
    {
        public Vector2 m_MovePosition; // Точка, куда двигается наш корабль

        public SpaceShip currentShip;

        public Destructible m_SelectedTarget; // у корабля есть некая цель (Какой-то объект)
        // то есть в этих двух строчках мы разделяем точку, куда двигаться и ссылку на объект слежения
        //m_SelectedTarget  — это цель, которую бот выбрал для атаки.
        //В большинстве случаев — это будет игрок, потому что у игрока есть компонент
        //Destructible. А метод FindNearestDestructibleTarget() ищет
        //ближайшую подходящую цель среди всех объектов с Destructible.
        //Бот выбирает ближайший объект с Destructible.

        public Timer TestTimer;

        public AIPointPatrol aIPatrolPoint;
        public Timer m_RandomizeDirectionTimer;
        public Timer m_FindNewTargetTimer;
        public Timer m_ShootDelay;
        public Timer m_TurnToNewEnemyDelay;

        public float aIRandomSelectMovePointTime;
        public float aIFindNewTargetTime;
        public float aIEvadeRayLength;
        public float aINavigationLinear;
        public float aINavigationAngular;
        public float ai_ShootDelay;
        public float ai_TurnToNewEnemyDelay;


       

        public virtual void SendValues(float m_RandomSelectMovePointTime, float m_FindNewTargetTime, float m_ShootDelay, float m_TurnToNewEnemyTime)
        {
            aIRandomSelectMovePointTime = m_RandomSelectMovePointTime;
            aIFindNewTargetTime = m_FindNewTargetTime;
            ai_ShootDelay = m_ShootDelay;
            ai_TurnToNewEnemyDelay = m_TurnToNewEnemyTime;
        }

        public virtual void CheckAndEvadeProjectiles() { }
        public virtual void MakeShipsTurnToNewTarget() { }
        public virtual void FindClosestTarget() { }
        public virtual void CleanTheList() { }
        public virtual void ShipsKeepOnMoving() { }
        public virtual void ActionFindNewMovePosition() { }
        public virtual void MakeShipsTurnToTarget() { }
        public virtual void ActionFire2() { }
        public virtual void ActionEvadeCollision() { }
        public virtual void ActionFindNewAttackTarget() { }
        public virtual void ActionFire() { }
        public virtual void SpawnTeam(SpaceShip prefab, int count, int m_Team_Id, int value) { }
        public virtual void InitTimers()  // Инициализирую все наши таймеры
        {
            //Зачем вообще создавать эти таймеры?
            //Без этих таймеров бот, например:
            //Мгновенно выбирал бы новую цель на каждом кадре, что неэффективно и может быть нестабильно.
            //Стрелял бы без пауз — на каждом кадре, что выглядело бы как чит.
            //Постоянно менял бы направление — непредсказуемо и некрасиво.
            //А с таймерами мы делаем поведение более живым, логичным и управляемым.
            //Что делает InitTimers()?Создаёт три новых таймера:
            //m_RandomizeDirectionTimer — отвечает за рандомизацию направления движения бота.
            //m_FireTimer — управляет частотой выстрелов(не даёт стрелять слишком часто).
            //m_FindNewTargetTimer — регулирует, как часто бот выбирает новую цель.
            //зачем создаются три экземпляра класса?
            //Потому что каждая задача требует отдельного отсчёта времени.

            m_RandomizeDirectionTimer = new Timer(aIRandomSelectMovePointTime);
            //m_RandomizeDirectionTimer — это переменная типа Timer
            //Она хранит информацию о времени до следующего события.
            //new Timer(m_RandomSelectMovePointTime) — создаётся новый объект таймера
            //m_RandomSelectMovePointTime — это число от 0.0 до 1.0 (настраивается в инспекторе),
            //которое означает интервал времени в секундах между выбором новой точки движения.
            //Например, если там стоит 0.6, то бот будет менять направление каждые 0.6 секунды.
            // Без таймера m_RandomizeDirectionTimer у меня БЫ каждый кадр создавал новую
            // случайную точку, и кораблик не долетаю до этой точки летел бы уже к следующей точке.
            //Без таймера корабль БЫ постоянно менял цель. 

            m_FindNewTargetTimer = new Timer(aIFindNewTargetTime);
            m_ShootDelay = new Timer(ai_ShootDelay);
            m_TurnToNewEnemyDelay = new Timer(ai_TurnToNewEnemyDelay);
        }



        #region Timers



        //Где и как таймер обновляется?
        public void UpdateTimers()
        {
            //Метод UpdateTimers() вызывается каждый кадр — это значит, что он участвует в игровом цикле (в Update() или его аналоге).
            //Внутри UpdateTimers() для каждого из трёх объектов класса Timer вызывается метод RemoveTime(Time.deltaTime).
            //Метод RemoveTime уменьшает значение поля m_CurrentTime, тем самым "тикает" таймер.
            //Как только m_CurrentTime достигает 0 или меньше, таймер считается завершённым — это проверяется через свойство IsFinished == true.
            //Именно на основе этого флага(в других методах, например ActionFire, FindNewTarget, RandomizeDirection) происходит
            //принятие решений: можно ли стрелять, можно ли поменять направление, можно ли искать цель и т.д.
            //Поле m_CurrentTime не является общим для всех таймеров — у каждого из трёх объектов (m_FireTimer,
            //m_FindNewTargetTimer, m_RandomizeDirectionTimer) своё собственное значение m_CurrentTime.
            //Уточнение: "которое доступно для всех трёх объектов-таймеров" — не совсем точно.У каждого объекта Timer своя копия этого поля.
            //Сам UpdateTimers() не запускает действия, он просто "тикает" таймеры.А действия срабатывают в других методах,
            //которые смотрят: а не пора ли стрелять, менять направление или искать новую цель.

            //В методе UpdateTimers() мы каждый кадр уменьшаем значение времени у трёх объектов класса Timer,
            //используя метод RemoveTime(Time.deltaTime). Этот метод уменьшает значение внутреннего поля m_CurrentTime
            //у каждого таймера. Когда оно становится меньше или равно нулю, соответствующее свойство IsFinished становится true.
            //То есть:  if (m_FireTimer.IsFinished == true),
            //          if (m_FindNewTargetTimer.IsFinished == true),
            //          if (m_RandomizeDirectionTimer.IsFinished == true). 
            //Тогда методы (ActionFire, FindNewTarget, RandomizeDirection) получают сигнал: "Таймер истёк — пора
            //выполнить действие!" Таким образом, метод UpdateTimers() отвечает за "ход времени" в логике поведения бота,
            //и без него ни одно из этих действий не запустится вовремя.

            m_RandomizeDirectionTimer.RemoveTime(Time.deltaTime);
            //Каждый вызов RemoveTime(deltaTime) уменьшает текущее время таймера.
            //То есть — таймер "тикает". Секунда за секундой, кадр за кадром.
            //Это очень важная строка. Каждый кадр она уменьшает значение таймера на прошедшее время (обычно 1/60 секунды),
            //чтобы таймер "шёл" во времени. Без этого он бы никогда не закончился.
            //Time.deltaTime — это время, прошедшее с предыдущего кадра (обычно ~0.016 секунды при 60 FPS).
            //Каждый вызов RemoveTime(deltaTime) уменьшает текущее время таймера.
            //То есть — таймер "тикает".Секунда за секундой, кадр за кадром.
            
            m_FindNewTargetTimer.RemoveTime(Time.deltaTime);
            m_ShootDelay.RemoveTime(Time.deltaTime);
            m_TurnToNewEnemyDelay.RemoveTime(Time.deltaTime);
        }

        public void UpdateBehaviourPatrol()
        {
            ActionFindNewMovePosition();
            ActionFindNewAttackTarget();
            ActionFire();
        }

        private const float MAX_ANGLE = 45.0f; // максимальный угол для нормализации поворота
        // Здесь задаю тот угол, после которого мы считаем, что кораблю нужно крутить на полную. 


        public static float ComputeAliginTorqueNormalized(Vector3 targetPosition, UnityEngine.Transform transform)
        // Статичный метод, который возвращает float, то есть некий УГОЛ
        // этот метод - это расчёт поворотного момента для выравнивания по подлёту к цели
        // в этом методе я вычисляю точно НОРМАЛИЗОВАННЫЙ поворот корабля к цели, чтобы он не улетел в другой какой-то угол
        {
            Vector2 localTargetPosition = transform.InverseTransformPoint(targetPosition);
            // переводит позицию в локальные координаты

            float angle = Vector3.SignedAngle(localTargetPosition, Vector3.up, Vector3.forward);
            // получаем угол между двумя векторами. Здесь вычисляю угол между направлениями: на цель и осью вперёд
            // SignedAngle - это угол со знаком
            // Почему в параметре метода SignedAngle мы пишем up то есть Vector3.up  и .forward?
            //При наведении на метод SignedAngle третьим параметром будет Vector3 axis - то ось.
            // В данном методе три параметра: 1. Откуда будет идти вектор 2. Куда будет идти вектор 3. Ось - по которой вектор
            //будет двигаться с этими параметрами. 
            //В данной строчке мы задаём направление движения. Здесь выисляется второй вектор, то есть его
            //точка откуда он пойдёт, точка куда он дойдёт и ось, по которой он двигается. 
            // То есть мы находим один вектор, а именно тот вектор, в сторону которого будет смотреть
            //бот после своего поворота. Изначально у бота имеется первый вектор, так как бот смотрит
            //в какую-то сторону и у него априори в эту сторону смотрит вектор. То есть этот вектор
            //у нас есть изначально априори, нам го не нужно вычислять и соответственно НЕ нужно для
            //его вычисления вызывать какой-либо метод.
            // И вот получается, что мне надо вычислить угол (angle) между двумя векторами:
            //первый вектор у нас есть априори (мы его не видим в коде), а второй вектор мы вычисляем 
            //с помощью данного метода SignedAngle. В этот метод мы передаём: 1. позицию, откуда будет бот поворачивать,
            // 2. конечную точку, куда будет протянут вектор (То есть создаётся направление вектора) 3. Ось, по которой
            // бот будет двигаться. И вот с помощью этих трех параметров и с помощью изначально имеющегося
            // первого вектора (того, куда изначально смотрит бот) метод SignedAngle вычисляет угол поворота бота.
            //ТАКЖЕ я могу с помощью f12 перейти в метод SignedAngle и посмотреть, что он делает. Вот что он делает:
            //Смотрю над этим методом в бибилиотеке - там есть Summary: там описываются, что за параметры передаются.
            //Там есть надпись: Returns the signed angle between from and to in degrees - означает, что: возвращает
            // угол в градусах между вектором откуда поворачивается объект(from) и вектором куда будет смотреть
            //объект после поворота(to). from and to - имеется в виду два вектора.

            if (Mathf.Abs(angle) < 5.0f) // Если модуль угла меньше 2°, то мы не поворачиваем, а летим прямо
                return 0;
            angle = Mathf.Clamp(angle, -MAX_ANGLE, MAX_ANGLE) / MAX_ANGLE; //  делим на 45 градусов чтобы нормализовать угол от минус 1 до плюс 1.
                                                                           //данный метод возвращает значение, если оно попадает в этот range (от -45.f до +45.0f),
                                                                           //далее это значение делим на 45 градусов(MAX_ANGLE), чтобы вывести нормализованное значение.
                                                                           // Нормализовать угол - это значит привести его из градусов к диапазону от -1 до +1.
                                                                           // Эта строчка ограничивает наш угол
                                                                           //Если наш угол становится больше 45 градусов, то ОН ПРОСТО 45 градусов.
                                                                           // Т.е. у нас всегда будет ограничение от 0 до 45 градусов.
                                                                           //Посчитанный угол нужно перевести в нормализованные координаты, т.е. разделить на 45.
                                                                           //В итоге, если наша целевая точка находится больше чем на 45 градусов от нас в повороте,
                                                                           //то мы максимальном жмём педаль в пол для поворота, чтобы наш корабль повернул. 
                                                                           //Если меньше, то тогда получаем какое-то меньшее значение. 
                                                                           //При маленьких значениях корабль будет плавно совсем чуть-чуть доворачивать до цели.
                                                                           // Чем больше я поворачиваю корабль, тем больше нужно применить силы к вращательному моменту.
                                                                           // Как только угол становится больше чем 45 градусов, я всегда применяю полную силу для вращения
            return -angle;
            // нужно вернуть отрицательное значение, чтобы поворот был 
            // в правильном направлении. 
            // Здесь возврат отрицательного значения по двум причинам:
            // 1. Соглашение о знаке в Юнити, то есть функция Vector3.SignedAngle даёт угол,
            // на который нужно повернуть вектор. При этом положительный угол - это вращение против часовой стрелки,
            // а отрицательный угол - это вращение по часовой стрелке. 
            // в нашем API управление задаётся свойством TorqueControl. Оно ожидает положительное значение, когда нужно крутить
            // корабль по часовой стрелке, и отрицательное, когда влево (против часовой стрелки).  
            // Мы здесь делаем инверсию для правильного направления. Потому что если вернуть в TorqueControl просто angle, то
            // в таком случае корабль ПО ЛОГИКЕ ЮНИТИ стал бы крутиться против часовой стрелки, то есть влево, то есть в противопложную
            // сторону от заданной целевой точки. И именно поэтому мы возвращаем -angle, то есть мы делаем инверсию для правильного направления.
            // Нам надо взять обратный знак от того, что вернул SignedAngle. 
            // И поэтому, мы после нормализации делаем минус angle.
            //если цель справа, angle будет отрицательным. -angle превращается в положительный угол и крабль повернёт вправо. 

        }

       


       




        //public void SetPatrolBehavoiur(AIPointPatrol point) // если у меня изменилось поведение или спавнер заспавнил моего бота,
        //                                                    // то мы должны задать эту точку и задать стартовые параметры
        //{
        //    m_AIBehaviour = AIBehaviour.Patrol;
        //    m_PatrolPoint = point;
        //}

        #endregion  //Здесь инициализируем и обновляем таймеры
    }
}

