using UnityEngine;

public class RotateStatusBars : MonoBehaviour
{
    [SerializeField] Transform CameraTF;
    [SerializeField] float rotateSpeed = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var towardsCamera = CameraTF.position - transform.position;
        towardsCamera.y = 0;
        towardsCamera.Normalize();

        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(towardsCamera),rotateSpeed * Time.deltaTime);
    }
}
