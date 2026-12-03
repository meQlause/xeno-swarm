using System.Collections;
using UnityEngine;

// Art/audio preview harness only — not gameplay code. Cycles every clip of one character
// and fires the matching VFX, projectile and SFX so assets can be judged together.
public class AssetShowcase : MonoBehaviour
{
    [System.Serializable]
    public class Action
    {
        public string clip;
        public int repeat = 1;            // e.g. Shoot x8 to judge fire rate
        public float interval = 0.125f;   // seconds between repeats
        public AudioClip[] sfx;           // random variation, never the same twice in a row
        public GameObject vfx;
        public string socket;             // child transform name for vfx/projectile; empty = root
        public float delay;               // seconds after clip start (e.g. stomp contact frame)
        public GameObject projectile;
        public float projectileSpeed = 30f;
    }

    public Animator animator;
    public string loopClip = "Idle";
    public Action[] actions;
    public float pause = 0.8f;

    AudioSource src;
    AudioClip last;

    IEnumerator Start()
    {
        src = gameObject.AddComponent<AudioSource>();
        src.spatialBlend = 0.6f;
        while (true)
            foreach (var a in actions)
            {
                for (int i = 0; i < a.repeat; i++)
                {
                    animator.Play(a.clip, 0, 0f);
                    StartCoroutine(Fx(a));
                    yield return new WaitForSeconds(a.interval);
                }
                yield return new WaitForSeconds(ClipLength(a.clip));
                animator.Play(loopClip);
                yield return new WaitForSeconds(pause);
            }
    }

    IEnumerator Fx(Action a)
    {
        if (a.delay > 0) yield return new WaitForSeconds(a.delay);
        var at = string.IsNullOrEmpty(a.socket) ? transform : Find(transform, a.socket) ?? transform;
        if (a.sfx != null && a.sfx.Length > 0)
        {
            var clip = a.sfx[Random.Range(0, a.sfx.Length)];
            if (clip == last && a.sfx.Length > 1) clip = a.sfx[(System.Array.IndexOf(a.sfx, clip) + 1) % a.sfx.Length];
            last = clip;
            src.pitch = Random.Range(0.9f, 1.1f);
            src.PlayOneShot(clip, Random.Range(0.85f, 1f));
        }
        if (a.vfx) Destroy(Instantiate(a.vfx, at.position, Quaternion.LookRotation(transform.forward)), 4f);
        if (a.projectile)
        {
            var p = Instantiate(a.projectile, at.position, Quaternion.LookRotation(transform.forward));
            var rb = p.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.linearVelocity = transform.forward * a.projectileSpeed;
            Destroy(p, 1.5f);
        }
    }

    float ClipLength(string name)
    {
        foreach (var c in animator.runtimeAnimatorController.animationClips)
            if (c.name == name) return c.length;
        return 0.5f;
    }

    static Transform Find(Transform t, string name)
    {
        if (t.name == name) return t;
        foreach (Transform c in t) { var r = Find(c, name); if (r) return r; }
        return null;
    }
}
