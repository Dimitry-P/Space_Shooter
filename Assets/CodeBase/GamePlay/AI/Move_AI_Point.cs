using Common;
using SpaceShooter;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace SpaceShooter
{
    [RequireComponent(typeof(SpaceShip))]
    public class Move_AI_Point : Movable_Abstract
    {
        public SpaceShip m_SpaceShip;

        private AIPointPatrolPath aIPointPatrolPath;

        public SpaceShip SpaceShip => m_SpaceShip;

        private int m_CurrentPatrolIndex = 0;


        public Move_AI_Point(SpaceShip ship, AIPointPatrolPath m_PatrolPath, 
            float m_NavigationLinear, float m_NavigationAngular)
        {
            m_SpaceShip = ship;
            aIPointPatrolPath = m_PatrolPath;
            aINavigationLinear = m_NavigationLinear;
            aINavigationAngular = m_NavigationAngular;
        }


        private void ActionControlShip()
        {
            //Vector3 direction = m_MovePosition - transform.position;
            //float distance = direction.magnitude;

            float angle = ComputeAliginTorqueNormalized(m_MovePosition, m_SpaceShip.transform);

            //m_NavigationAngular - это поле, доступное в инспекторе, в котором настраивается "скорость" поворота корабля.
            //Если не умножать на это значение, корабль поворачиваться не будет.

            m_SpaceShip.ThrustControl = aINavigationLinear; // газ в пол

            m_SpaceShip.TorqueControl = angle * aINavigationAngular;

            
        }



        public override void ActionFindNewMovePosition()
        {
            if (aIPointPatrolPath == null || aIPointPatrolPath.Length == 0)
            {
                Debug.LogWarning("m_PatrolPath is NULL or empty!");
                return;
            }

            m_MovePosition = aIPointPatrolPath.GetPoint(m_CurrentPatrolIndex).position;
            Debug.DrawLine(m_SpaceShip.transform.position, m_MovePosition, Color.red);
            Debug.Log("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!Новая цель патруля: " + m_MovePosition);


            if (Vector3.Distance(m_SpaceShip.transform.position, m_MovePosition) < 1.0f)
            {
                m_CurrentPatrolIndex++;

                if (m_CurrentPatrolIndex >= aIPointPatrolPath.Length)
                {
                    m_CurrentPatrolIndex = 0;
                    Debug.Log("Начинаем патруль заново");
                }

                m_MovePosition = aIPointPatrolPath.GetPoint(m_CurrentPatrolIndex).position;

            }
            ActionControlShip();          // движемся к текущей цели
        }
        //мы проверяем на null целый класс, точнее — ссылку на экземпляр этого класса.
        //m_PatrolPath == null
        //— означает:
        //“А задан ли вообще этот объект? Или он пустой(не присвоен) ?”
        //Это ссылка на экземпляр класса AIPointPatrolPath, и она может быть null, если:
        //ты не установил её в инспекторе,
        //объект ещё не создан,
        //или был уничтожен(Destroy()),
        //или бот заспавнился без маршрута.

        //m_PatrolPath.Length == 0
        //— это уже вызов публичного свойства внутри объекта.
        //Оно обычно возвращает длину массива точек патруля.
    }

}
