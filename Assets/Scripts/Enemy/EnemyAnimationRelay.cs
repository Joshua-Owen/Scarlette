using UnityEngine;
public class EnemyAnimationRelay : MonoBehaviour
{
   [SerializeField] EnemyHitResponse hitResponse;
   
   public void RemoveGameObject() =>  hitResponse.RemoveGameObject();
}
