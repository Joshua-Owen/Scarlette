using UnityEditor;
using UnityEngine;

public class AnimationEventsRelay : MonoBehaviour
{
    [SerializeField] PlayerAnim playerAnim;

    public void HitboxOpen() => playerAnim.HitboxOpen();
    public void HitboxClose() => playerAnim.HitboxClose();
}

