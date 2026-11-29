using UnityEngine;
using UnityEngine.Splines;

public class Final_LookAtTarget : MonoBehaviour
{
    public SplineAnimate anim;
    public Transform[] targets;
    [Range(0f, 1f)] public float[] switchTimes;
    public float smooth = 2f;

    void LateUpdate()
    {
        if (anim == null || targets == null || targets.Length == 0) return;

        float t = Mathf.Clamp01(anim.NormalizedTime);
        int index = 0;
        for (int i = 0; i < targets.Length && i < switchTimes.Length; i++)
        {
            if (t >= switchTimes[i]) index = i;
        }

        Transform target = targets[index];
        if (target == null) return;

        Quaternion look = Quaternion.LookRotation(target.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, smooth * Time.deltaTime);
    }
}