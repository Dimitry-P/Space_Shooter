using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace SpaceShooter
{

    //public class HomingRocket : MonoBehaviour
    //{
    //    public float speed = 5f;
    //    public float rotateSpeed = 200f;

    //private Transform target;

    //    void Start()
    //    {
    //        FindClosestTarget();
    //        Destroy(gameObject, 10f);
    //}
    //    void Update()
    //    {
    //        if (target == null)
    //        {
    //            transform.Translate(Vector3.up * speed * Time.deltaTime);
    //            return;
    //        }
    //    Vector2 direction = (target.position - transform.position).normalized;
    //        angle = Vector3.SignedAngle(transform.up, direction, Vector3.forward);
    //        transform.Rotate(0, 0, angle * rotateSpeed * Time.deltaTime);

    //        transform.Translate(Vector3.up * speed * Time.deltaTime);
    //    }

    //    void FindClosestTarget()
    //    {
    //        GameObject[] meteors = GameObject.FindGameObjectsWithTag("Meteor");
    //        float minDistance = Mathf.Infinity;

    //        foreach (var meteor in meteors)
    //        {
    //            float dist = Vector2.Distance(transform.position, meteor.transform.position);
    //            if (dist < minDistance)
    //            {
    //                minDistance = dist;
    //                target = meteor.transform;
    //            }
    //        }
    //    }

  
        public class HomingRocket : MonoBehaviour
        {
            [Header("Movement")]
            public float speed = 5f;          // единиц/сек
            public float rotateSpeed = 200f;  // градусов/сек

            private Transform target;

            void Start()
            {
                FindClosestTarget();
                Destroy(gameObject, 10f);
            }

            void Update()
            {
                // 1) если цели нет Ч летим пр€мо вперЄд
                if (target == null)
                {
                    transform.Translate(Vector3.up * speed * Time.deltaTime, Space.Self);
                    return;
                }

                // 2) считаем нормализованный вектор до цели
                Vector3 dir = (target.position - transform.position).normalized;

                // 3) строим "желаемую" ориентацию:
                //    - "вперЄд" сцены Ч из экрана наружу (Vector3.forward, ось Z)
                //    - "вверх" объекта (нос ракеты) должен смотреть на dir
                Quaternion targetRot = Quaternion.LookRotation(Vector3.forward, dir);

                // 4) поворачиваемс€ к targetRot не быстрее, чем rotateSpeed (град/сек)
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,         // текуща€ ориентаци€
                    targetRot,                  // целева€ ориентаци€
                    rotateSpeed * Time.deltaTime // максимум градусов на этот кадр
                );

                // 5) летим вперЄд относительно —¬ќ≈… ориентации (Space.Self)
                transform.Translate(Vector3.up * speed * Time.deltaTime, Space.Self);
            }

            void FindClosestTarget()
            {
                GameObject[] meteors = GameObject.FindGameObjectsWithTag("Meteor");
                float minDistance = Mathf.Infinity;

                foreach (var m in meteors)
                {
                    float dist = Vector2.Distance(transform.position, m.transform.position);
                    if (dist < minDistance)
                    {
                        minDistance = dist;
                        target = m.transform;
                    }
                }
            }
        }
    }










