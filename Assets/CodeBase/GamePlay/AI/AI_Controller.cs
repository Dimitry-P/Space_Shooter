using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UIElements;
using Common;
using UnityEngine.XR;
using System.Collections.Generic;
using System;

namespace SpaceShooter
{
    public enum AIBehaviour
    {
        Null,
        Patrol,
        Point,
        TwoTeams
    }

 
    public class AI_Controller : MonoBehaviour
    {
        [SerializeField] private AIBehaviour m_AIBehaviour;

         private Movable_Abstract m_movable;

        [Range(0.0f, 1.0f)]
        [SerializeField] private float m_NavigationLinear;

        [Range(0.0f, 1.0f)]
        [SerializeField] private float m_NavigationAngular;

        [Range(0.0f, 5.0f)]
        [SerializeField] private float m_RandomSelectMovePointTime;
        //[Range(0.0f, 5.0f)] — добавляет ползунок в инспекторе, позволяя выбрать значение от 0 до 5.

        [Range(0.0f, 15.0f)]
        [SerializeField] private float m_ShootDelay;

        [Range(0.0f, 15.0f)]
        [SerializeField] private float m_TurnToNewEnemyTime;

        [SerializeField] private float m_FindNewTargetTime;

        [SerializeField] private float m_EvadeRayLength;

        [SerializeField] private AIPointPatrol m_PatrolPoint;
        [SerializeField] private AIPointPatrol_For_Two_teams m_PatrolPointTwoTeams;

        [SerializeField] private SpaceShooter.AIPointPatrolPath m_PatrolPath;

        [SerializeField] private Projectile m_Projectile;

        [SerializeField] private SpaceShip team1_Prefab;

        [SerializeField] private SpaceShip team2_Prefab;

       

        [SerializeField] private int m_Value; //Значение. Сколько мы прибавляем

        private List<SpaceShip> m_FirstTeam;
        private List<SpaceShip> m_SecondTeam;

        private int amountOfAIShips = 3;

        private void Awake()
        {
            switch (m_AIBehaviour)
            {
                case AIBehaviour.Null:
                    break;
                case AIBehaviour.Patrol:
                    m_movable = new Move_AI_Patrol(GetComponent<SpaceShip>(), m_Projectile, m_PatrolPoint, m_NavigationLinear, m_NavigationAngular, m_EvadeRayLength);
                    break;
                case AIBehaviour.Point:
                    m_movable = new Move_AI_Point(GetComponent<SpaceShip>(), m_PatrolPath, m_NavigationLinear, m_NavigationAngular);
                    break;
                case AIBehaviour.TwoTeams:
                    m_FirstTeam = new List<SpaceShip>();
                    m_SecondTeam = new List<SpaceShip>();
                    m_movable = new AI_Spawner(m_FirstTeam, m_SecondTeam, m_Projectile, m_PatrolPointTwoTeams, m_NavigationLinear, m_NavigationAngular, m_EvadeRayLength);
                    m_movable.CleanTheList();
                    m_movable.SpawnTeam(team1_Prefab, amountOfAIShips, 0, m_Value);
                    m_movable.SpawnTeam(team2_Prefab, amountOfAIShips, 1, m_Value);
                    //m_movable.MakeShipsTurnToTarget();
                    break;
            }
        }


        private void Start()
        {
            m_movable.SendValues(m_RandomSelectMovePointTime, m_FindNewTargetTime, m_ShootDelay, m_TurnToNewEnemyTime);
            m_movable.InitTimers();
           
        }


        private void FixedUpdate()
        {
            if (m_AIBehaviour == AIBehaviour.Patrol || m_AIBehaviour == AIBehaviour.Point)
            {
                m_movable.UpdateTimers();
                m_movable.UpdateBehaviourPatrol();
            }
            else if (m_AIBehaviour == AIBehaviour.TwoTeams)
            {
                m_movable.ActionFindNewMovePosition();
                m_movable.UpdateTimers();
                m_movable.MakeShipsTurnToNewTarget();
                m_movable.CheckAndEvadeProjectiles();
               
               

                //m_movable.FindClosestTarget();
            }
        }
    }
}

