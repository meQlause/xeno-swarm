using UnityEngine;

// Preview helper for VFX_Test scene: replays every child effect periodically (they self-disable via stopAction).
public class VFXTestLoop : MonoBehaviour
{
    public float interval = 4f;
    float next;
    void Update()
    {
        if (Time.time < next) return;
        next = Time.time + interval;
        foreach (Transform c in transform)
        {
            c.gameObject.SetActive(false); c.gameObject.SetActive(true);
            foreach (var ps in c.GetComponentsInChildren<ParticleSystem>(true)) ps.Play(true);
        }
    }
}
