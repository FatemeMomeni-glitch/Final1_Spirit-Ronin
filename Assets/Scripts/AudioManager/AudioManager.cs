using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager I { get; private set; }

    [Header("Clips")]
    public AudioClip tap;
    public AudioClip swipe;
    public AudioClip hit;
    public AudioClip block;
    public AudioClip combo;

    private AudioSource sfx;

    private void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;

        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
    }

    public void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        sfx.PlayOneShot(clip, volume);
    }
}
