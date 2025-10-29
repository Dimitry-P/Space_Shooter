using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Common;

namespace SpaceShooter
{
    public class Projectile : ProjectileBase
    {
        public SpaceShip Owner; // кто выпустил снаряд

        [SerializeField] private ImpactEffect m_ImpactEffectPrefab;

        



        protected override void OnHit(Destructible destructible)
        {
            // Игнорируем "родителя" (корабль, выпустивший пулю)
            if (destructible == m_Parent)
                return;

            // Наносим урон всем (включая игрока)
            //destructible.ApplyDamage(m_Damage);

            // Если пуля выпущена игроком — начисляем очки
            if (m_Parent == Player.Instance.ActiveShip)
            {
                Player.Instance.AddScore(destructible.ScoreValue);

                if (destructible is SpaceShip && destructible.HitPoints <= 0)
                    Player.Instance.AddKill();
            }
        }


        protected override void OnProjectileLifeEnd(Collider2D col, Vector2 pos)
        {
            if(m_ImpactEffectPrefab != null) 
                Instantiate(m_ImpactEffectPrefab, pos, Quaternion.identity);

            Destroy(gameObject, 0);
        }
    }
}
        


