using System.Collections;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    public void Freeze(Animator a, Animator b, float duration = 0.06f)
    {
        StartCoroutine(FreezeRoutine(a,b,duration));
    }

    IEnumerator FreezeRoutine(Animator a,Animator b, float duration)
    {
        float aSpeed = a ? a.speed : 1f;
        float bSpeed = b ? b.speed : 1f;

        if (a) a.speed = 0f;
        if (b) b.speed = 0f;

        yield return new WaitForSecondsRealtime(duration);

        if (a) a.speed = aSpeed;
        if (b) b.speed = bSpeed;
    }
}