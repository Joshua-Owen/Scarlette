using UnityEngine;

public class enemyController : MonoBehaviour
{
    RaycastHit hit;
    public Health enemyHealth;
    public EnemyHitResponse enemyHit;
    [SerializeField] float lookRadius = 10f;
    [SerializeField] float lookDistance = 0f;
    [SerializeField] float LookRotationSpeed = 100f;
    [SerializeField] LayerMask playerLayer;
    public Transform playerTransform;
    float tempStaggerLimit = 10f;
    void Update()
    {
        LookAtPlayer();
        
    }

    private void LookAtPlayer()
    {
        var lookRange = Physics.OverlapSphere(transform.position + transform.forward * lookDistance, lookRadius, playerLayer);

        if (lookRange.Length > 0)
        {
            foreach (var item in lookRange)
            {
                if (item.tag.Equals("Player"))
                {
                    playerTransform = item.transform;
                    break;
                }
            }
            var facePlayer = playerTransform != null ? playerTransform.position - transform.position : transform.forward;
            facePlayer.y = 0;

            transform.rotation = enemyHealth.CurrentHealth <= 0 || enemyHit.isHit ? transform.rotation 
            : Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(facePlayer), LookRotationSpeed * Time.deltaTime);
        }
    }

    void OnDrawGizmos()
    {
        var rangeOrigin = transform.position + transform.forward * lookDistance;
        Gizmos.color = Color.orange;
        Gizmos.DrawWireSphere(rangeOrigin, lookRadius);
    }
}
