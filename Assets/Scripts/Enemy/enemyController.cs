using UnityEngine;

public class enemyController : MonoBehaviour
{
    RaycastHit hit;
    [SerializeField] float lookRadius = 10f;
    [SerializeField] float lookDistance = 0f;
    [SerializeField] float LookRotationSpeed = 100f;
    [SerializeField] LayerMask playerLayer;
    Transform playerTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var lookRange = Physics.OverlapSphere(transform.position+ transform.forward * lookDistance, lookRadius,playerLayer );
        
       if(lookRange.Length > 0)
        {
            foreach (var item in lookRange)
            {
                if(item.tag.Equals("Player"))
                {
                    playerTransform = item.transform;
                    break;
                }
            }
            Debug.Log("herer");
           
            var facePlayer = playerTransform != null ? playerTransform.position - transform.position : transform.forward;
            facePlayer.y = 0;
            transform.rotation = Quaternion.RotateTowards(transform.rotation , Quaternion.LookRotation(facePlayer),  LookRotationSpeed * Time.deltaTime);
        }
    }

    void OnDrawGizmos()
    {
        var rangeOrigin = transform.position + transform.forward * lookDistance;
        Gizmos.color = Color.orange;
        Gizmos.DrawWireSphere(rangeOrigin, lookRadius);
    }
}
