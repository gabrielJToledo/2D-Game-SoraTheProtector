using UnityEngine;

namespace SoraTheProtector.Enemies
{



    public class EnemyProjectile : MonoBehaviour
    {
        [SerializeField] private float damage = 5f;
        [SerializeField] private float lifetime = 5f;
        
        private void Start()
        {

            Destroy(gameObject, lifetime);
        }
        
        private void OnTriggerEnter2D(Collider2D collision)
        {

            if (collision.CompareTag("Player"))
            {
                var playerController = collision.GetComponent<Controllers.PlayerController>();
                if (playerController != null)
                {
                    playerController.TakeDamage((int)damage, transform.position);
                }
                
                Destroy(gameObject);
            }
            

            if (collision.CompareTag("Wall"))
            {
                Destroy(gameObject);
            }
        }
    }
}
