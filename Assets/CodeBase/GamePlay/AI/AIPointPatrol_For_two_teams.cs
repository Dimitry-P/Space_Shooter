using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShooter
{
    public class AIPointPatrol_For_Two_teams : MonoBehaviour
    {
        [SerializeField] private float m_Radius;
        public float RadiusTwoTeams
        {
            get => m_Radius;
            set => m_Radius = value;
        }

        private static readonly Color GizmoColor = new Color(0, 1, 1, 0.4f);

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = GizmoColor;
            Gizmos.DrawSphere(transform.position, m_Radius);
        }
    }
}
