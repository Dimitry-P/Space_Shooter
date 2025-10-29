using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Common;


namespace SpaceShooter
{
    public class PowerUpWeapon : PowerUp
    {
        [SerializeField] private TurretProperties m_Properties;
        private Turret turret;

        protected override void OnPickedUp(SpaceShip ship)
        {
            ship.AssignedWeapon(m_Properties);
        }
    }
}

