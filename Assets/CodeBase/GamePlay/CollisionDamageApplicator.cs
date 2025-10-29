using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using Common;
using SpaceShooter;
using UnityEngine.XR;

namespace SpaceShooter
{
    public class CollisionDamageApplicator : MonoBehaviour
    {



        public AI_Team_Id teamComponent;
        [SerializeField] private GameObject m_ExplosionPrefab;
        [SerializeField] private AudioClip explosionClip;

       



        public void OnCollisionEnter2D(Collision2D collision)
        {
            Debug.Log("Корабль столкнулся с: " + collision.gameObject.name);

            if (collision.gameObject.CompareTag("Meteor_Small"))
                return;
            var destructibleThis = GetComponent<Destructible>();
            var destructibleOther = collision.gameObject.GetComponent<Destructible>();
            Vector3 hitPoint = collision.contacts.Length > 0 ? collision.contacts[0].point : transform.position;


            if (collision.gameObject.CompareTag("Meteor"))
            {
                destructibleThis.ApplyDamage(int.MaxValue);
                SpawnExplosion(hitPoint);
            }
            else
            {
                // Точка первого контакта
               

                if (destructibleThis != null)
                {
                    destructibleThis.ApplyDamage(int.MaxValue);
                    SpawnExplosion(hitPoint);
                }

                if (destructibleOther != null)
                {
                    destructibleOther.ApplyDamage(int.MaxValue);
                    SpawnExplosion(hitPoint);
                }
            }
        }

        private void SpawnExplosion(Vector3 position)
        {
            if (m_ExplosionPrefab != null)
            {
                GameObject explosion = Instantiate(m_ExplosionPrefab, position, Quaternion.identity);
                ParticleSystem ps = explosion.GetComponent<ParticleSystem>();
                if (ps != null) ps.Play();
            }

            if (explosionClip != null)
                AudioSource.PlayClipAtPoint(explosionClip, position, 1f);
        }
    }
}

