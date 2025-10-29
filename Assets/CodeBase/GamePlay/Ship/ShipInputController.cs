using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.XR;
using Common;
using static UnityEngine.GraphicsBuffer;


namespace SpaceShooter
{
    public class ShipInputController : MonoBehaviour
    {
        public enum ControlMode
        {
            Keyboard,
            Mobile
        }


       
        [SerializeField] private ControlMode m_ControlMode;

        public void Construct(VirtualGamePad virtualGamePad)
        {
            m_VirtualGamePad = virtualGamePad;
        }

        public void SetTargetShipCollisionEdge(SpaceShip ship) => m_TargetShip = ship;

       


        private SpaceShip m_TargetShip;
        private VirtualGamePad m_VirtualGamePad;

        private void Start()
        {
            Debug.Log($"ASDF2 {m_TargetShip == null}");
            if (m_ControlMode == ControlMode.Keyboard)
            {
                m_VirtualGamePad.VirtualJoyStick.gameObject.SetActive(false);

                m_VirtualGamePad.MobileFirePrimary.gameObject.SetActive(false);
                m_VirtualGamePad.MobileFireSecondary.gameObject.SetActive(false);
                m_VirtualGamePad.LeftRocket.gameObject.SetActive(false);
                m_VirtualGamePad.RightRocket.gameObject.SetActive(false);
            }
            else
            {
                m_VirtualGamePad.VirtualJoyStick.gameObject.SetActive(true);

                m_VirtualGamePad.MobileFirePrimary.gameObject.SetActive(true);
                m_VirtualGamePad.MobileFireSecondary.gameObject.SetActive(true);
                m_VirtualGamePad.LeftRocket.gameObject.SetActive(true);
                m_VirtualGamePad.RightRocket.gameObject.SetActive(true);
            }
        }


        private void Update()
        {
            if (m_TargetShip == null)
            {
                return;
            }
               
            if (m_ControlMode == ControlMode.Keyboard) ControlKeyBoard();
            if (m_ControlMode == ControlMode.Mobile) ControlMobile();
        }

        public void SetTarget(SpaceShip m_Ship)
        {
            m_TargetShip = m_Ship;
        }

        private void ControlMobile()
        {
            var dir = m_VirtualGamePad.VirtualJoyStick.Value;
            m_TargetShip.ThrustControl = dir.y;
            m_TargetShip.TorqueControl = -dir.x;

            if (m_VirtualGamePad.MobileFirePrimary.IsHold == true)
            {
                m_TargetShip.Fire(TurretMode.Primary);
            }

            if (m_VirtualGamePad.MobileFireSecondary.IsHold == true)
            {
                m_TargetShip.Fire(TurretMode.Secondary);
            }
            //if (m_MobileFireLeftRocket.IsHold == true)
            //{
            //    m_TargetShip.Fire(TurretMode.LeftRocket);
            //}
            //if (m_MobileFireRightRocket.IsHold == true)
            //{
            //    m_TargetShip.Fire(TurretMode.RightRocket);
            //}
        }

        public void ControlKeyBoard()
        {
           
                float thrust = 0;
                float torque = 0;
                if (Input.GetKey(KeyCode.UpArrow))
                {
                    thrust = 0.5f;
                }

                if (Input.GetKey(KeyCode.DownArrow))
                {
                    thrust = 0;
                }

                if (Input.GetKey(KeyCode.LeftArrow))
                {
                    torque = 1.0f;
                }

                if (Input.GetKey(KeyCode.RightArrow))
                {
                    torque = -1.0f;
                }


                if (Input.GetKey(KeyCode.Space))
                {
                    m_TargetShip.Fire(TurretMode.Primary);
                }
                if (Input.GetKey(KeyCode.X))
                {
                    m_TargetShip.Fire(TurretMode.Secondary);
                }

                if (Input.GetKey(KeyCode.Q))
                {
                    m_TargetShip.Fire(TurretMode.Third);
                }

                if(m_TargetShip.GetComponent<AI_Controller>() == null)
                {
                m_TargetShip.ThrustControl = thrust;
                m_TargetShip.TorqueControl = torque;
                }
         } 
    }
}

//private void ControlMobile()
//{
//    Vector3 dir = m_MobileJoystick.Value;

//    var dot = Vector2.Dot(dir, m_TargetShip.transform.up);
//    var dot2 = Vector2.Dot(dir, m_TargetShip.transform.right);

//    m_TargetShip.ThrustControl = Mathf.Max(0, dot);
//    m_TargetShip.TorqueControl = -dot2;
//}