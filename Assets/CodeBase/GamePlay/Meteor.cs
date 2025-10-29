using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;




namespace SpaceShooter
{
    public class Meteor : MonoBehaviour
    {
        [SerializeField] private GameObject m_MeteorPrefab;
        //[SerializeField] private int meteorCount = 4;
        [SerializeField] private float spawnInterval = 4f;
        private SpaceShip player;


        private float spawnTimer = 0f;
        private float spawnX = 6f;
        private float spawnY = 10f;


        void Update()
        {
            if (player == null && Player.Instance != null)
                player = Player.Instance.ActiveShip;

            if (player != null)
            {
                spawnTimer += Time.deltaTime;
                if (spawnTimer >= spawnInterval)
                {
                    spawnTimer = 0f;
                    Debug.Log(" Спавним метеор");
                    SpawnMeteors();
                }
            }
        }


        private void SpawnMeteors()
        {
            if (player == null)
                return; // Если игрок уничтожен, не спавним метеоры
            float widthX = UnityEngine.Random.Range(-spawnX, spawnX);
            var meteor = Instantiate(m_MeteorPrefab, new Vector3(widthX, UnityEngine.Random.Range(player.transform.position.y + spawnY, player.transform.position.y * 2 + spawnY), 0f), Quaternion.identity);
            Destroy(meteor, 50f);

        }

        public void DestroyMeteors()
        {
            Debug.Log("Meteor.RespawnMeteors вызван");
            GameObject[] oldMeteors = GameObject.FindGameObjectsWithTag("Meteor");
            foreach (GameObject meteor in oldMeteors)
            {
                Destroy(meteor);
            }

        }

    }
}



