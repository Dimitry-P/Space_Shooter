
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//namespace SpaceShooter
//{
//    public class ShipEvasion : MonoBehaviour
//    {
//        public float evadeSpeed = 5f;      // скорость уклонени€
//        public float evadeTurnSpeed = 180f; // скорость поворота (градусы/сек)
//        private bool isEvading = false;
//        private Vector2 evadeDirection;

//        private void OnTriggerEnter2D(Collider2D other)
//        {
//            if (other.CompareTag("Bullet") || other.CompareTag("Projectile_Small")) // убедись, что у снар€да стоит тег Bullet
//            {
//                // ¬ыбираем направление уклонени€ (перпендикул€р к направлению пули)
//                Vector2 bulletDir = other.attachedRigidbody.velocity.normalized;
//                evadeDirection = Vector2.Perpendicular(bulletDir) * (Random.value > 0.5f ? 1 : -1);

//                isEvading = true;
//            }
//        }

//        void OnTriggerExit2D(Collider2D other)
//        {
//            if (other.CompareTag("Bullet") || other.CompareTag("Projectile_Small"))
//            {
//                // снар€д вышел из зоны Ч перестаЄм уклон€тьс€
//                isEvading = false;
//            }
//        }

//        private void Update()
//        {
//            if (isEvading)
//            {
//                // ѕлавный поворот
//                float angle = Mathf.Atan2(evadeDirection.y, evadeDirection.x) * Mathf.Rad2Deg;
//                Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
//                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, evadeTurnSpeed * Time.deltaTime);

//                // ƒвижение в сторону уклонени€
//                transform.position += (Vector3)evadeDirection.normalized * evadeSpeed * Time.deltaTime;
//            }
//        }

//    }

//}
