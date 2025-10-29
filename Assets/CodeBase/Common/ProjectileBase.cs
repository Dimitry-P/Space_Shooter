using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Common;
using SpaceShooter;


namespace Common
{
    public abstract class ProjectileBase : Entity
    {
        public float m_Velocity;
        [SerializeField] private float m_Lifetime;
        public int m_Damage;
    
        protected Destructible m_Parent;

        protected virtual void OnHit(Destructible destructible) { }
        protected virtual void OnHit(Collider2D collider2D) { }
        protected virtual void OnProjectileLifeEnd(Collider2D col, Vector2 pos) { }

        private float m_Timer;
        //         if (CompareTag("Projectile_Small"))





        private void Update()
        {
            Debug.DrawRay(transform.position, transform.up * 2f, Color.green);

            float stepLength = Time.deltaTime * m_Velocity;
            Vector2 step = transform.up * stepLength;

            RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.up, stepLength);

            if (hit)
            {
                OnHit(hit.collider);
                Destructible dest = hit.collider.transform.root.GetComponent<Destructible>();

                if (dest != null)
                {
                    dest.ApplyDamage(m_Damage);

                    OnHit(dest);
                }
                OnProjectileLifeEnd(hit.collider, hit.point);

            }


            m_Timer += Time.deltaTime;

            if (m_Timer > m_Lifetime) OnProjectileLifeEnd(hit.collider, hit.point);

            // === ”ничтожение за границами камеры ===
            Vector3 viewPos = Camera.main.WorldToViewportPoint(transform.position);
            if (viewPos.x < -10 || viewPos.x > 10 || viewPos.y < -10 || viewPos.y > 10)
            {
                Destroy(gameObject);
            }

            transform.position += new Vector3(step.x, step.y, 0);
        }




        public void SetParentShooter(Destructible parent)
        {
            m_Parent = parent;  
        }
    }
}

