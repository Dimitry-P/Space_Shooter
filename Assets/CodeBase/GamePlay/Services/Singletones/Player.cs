using System.Collections;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.SceneManagement;

namespace SpaceShooter
{
    public class Player : SingletonBase<Player>
    {
        public static SpaceShip SelectedSpaceShip;

        [SerializeField] private int m_NumLives;
       
        private FollowCamera m_FollowCamera;
        private ShipInputController m_ShipInputController;
        private Transform m_SpawnPoint;
        [SerializeField] private GameObject m_ExplosionPrefab;
        [SerializeField] private AudioClip explosionClip;

        [SerializeField] private SpaceShip m_PlayerShipPrefab;
        private SpaceShip m_Ship;
        [SerializeField] private Meteor m_Meteor;
        [SerializeField] private SpaceShip aI_Ship;

        public FollowCamera FollowCamera => m_FollowCamera;

        public void Construct(FollowCamera followCamera, ShipInputController shipInputController, Transform spawnPoint)
        {
            m_FollowCamera = followCamera;
            m_ShipInputController = shipInputController;
            m_SpawnPoint = spawnPoint;   

        }

        private int m_Score;
        private int m_NumKills;

        public int Score => m_Score;
        public int NumKills => m_NumKills;
        public int NumLives => m_NumLives;

        public SpaceShip ShipPrefab
        {
            get
            {
                if (SelectedSpaceShip == null)
                {
                    return m_PlayerShipPrefab;
                }
                else
                {
                    return SelectedSpaceShip;
                }
            }
        }

        public SpaceShip ActiveShip => m_Ship;

        private void Start()
        {
            Debug.Log("Player.Start вызван");
            Respawn();
        }

        public void OnShipDeath()
        {
            m_NumLives--;
            Explosion();
           
            if (m_NumLives > 0)
            {
                StartCoroutine(RespawnWithDelay(2f));
            }
            else
            {
                // Игрок умер окончательно — можно добавить логику Game Over
                Debug.Log("Game Over");
            }
        }

        private IEnumerator RespawnWithDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        private void Explosion()
        {
            if (m_ExplosionPrefab != null && m_Ship != null)
            {
                if (explosionClip != null)
                {
                    AudioSource.PlayClipAtPoint(explosionClip, m_Ship.transform.position, 1f);
                }
                GameObject explosion = Instantiate(m_ExplosionPrefab, m_Ship.transform.position, Quaternion.identity);
                ParticleSystem ps = explosion.GetComponent<ParticleSystem>();
                if (ps != null)
                    ps.Play();
                
            }
        }

       

        private void Respawn()
        {
            DestroyAllFragments();

            if (m_Ship != null)
            {
                m_Ship.EventOnDeath.RemoveListener(OnShipDeath);
                Destroy(m_Ship.gameObject);
                m_Ship = null;
            }
            Camera cam = Camera.main;
            if (cam == null)
            {
                Debug.LogError("Main Camera не найдена!");
                return;
            }
      

            SpaceShip newShipObj = Instantiate(ShipPrefab, m_SpawnPoint.position, m_SpawnPoint.rotation);
            m_Ship = newShipObj.GetComponent<SpaceShip>();

            m_Ship.tag = "Player"; // обязательно!

            Debug.Log("Новый корабль создан с тегом: " + m_Ship.tag);


            

            if (m_Ship == null)
            {
                Debug.LogError("Respawn: не удалось получить SpaceShip из newShipGO!");
            }

            m_Ship.EventOnDeath.AddListener(OnShipDeath);
            m_FollowCamera.SetTarget(m_Ship);
            m_ShipInputController.SetTarget(m_Ship);

        }

        public void DestroyAllFragments()
        {
            if (aI_Ship != null) aI_Ship.DestroyAI();
            if (m_Meteor != null)
                m_Meteor.DestroyMeteors();
            GameObject[] fragments = GameObject.FindGameObjectsWithTag("Meteor_Small");
            foreach (GameObject fragment in fragments)
            {
                Destroy(fragment);
            }
        }
        public void AddKill()
        {
            m_NumKills += 1;
        }

        public void AddScore(int num)
        {
            m_Score += num;
        }
    }
}










