using UnityEngine;

public class GroundCheckStomp : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            AudioManager.Instance.PlayEnemyDefeat();
            Destroy(other.gameObject);
        }
    }
}