using System.Collections.Generic;
using UnityEngine;

// Plays a random step clip when the walk clip's "Step" animation event fires (events are set on the FBX import).
// A cooldown shared by every instance using the same clips keeps a swarm from stacking hundreds of clicks.
[RequireComponent(typeof(AudioSource))]
public class Footsteps : MonoBehaviour
{
    public AudioClip[] steps;
    public AudioClip[] vocals;                 // occasional chitter/growl while moving
    [Range(0, 1)] public float vocalChance = 0.08f;
    public float sharedCooldown = 0.04f;       // min seconds between any two steps of this clip set
    [Range(0, 1)] public float volume = 0.8f;

    static readonly Dictionary<AudioClip, float> lastPlayed = new();
    AudioSource src;
    int lastIndex = -1;

    void Awake() => src = GetComponent<AudioSource>();

    // Animation Event
    public void Step()
    {
        if (steps == null || steps.Length == 0) return;
        lastPlayed.TryGetValue(steps[0], out var t);
        if (Time.time - t < sharedCooldown) return;
        lastPlayed[steps[0]] = Time.time;

        int i = Random.Range(0, steps.Length);
        if (i == lastIndex && steps.Length > 1) i = (i + 1) % steps.Length;  // never the same variation twice in a row
        lastIndex = i;
        src.pitch = Random.Range(0.9f, 1.1f);
        src.PlayOneShot(steps[i], volume * Random.Range(0.85f, 1f));

        if (vocals != null && vocals.Length > 0 && Random.value < vocalChance)
            src.PlayOneShot(vocals[Random.Range(0, vocals.Length)], volume);
    }
}
