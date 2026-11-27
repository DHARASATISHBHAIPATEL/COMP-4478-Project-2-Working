using UnityEngine;

public class TimeMachine : MonoBehaviour
{
    public AudioClip activateSound;
    public AudioClip sinkSound;
    public bool testKeys = true;

    private Animator animator;
    private AudioSource audioSource;

    void Start()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (!testKeys) return;

        if (Input.GetKeyDown(KeyCode.T))
        {
            Activate();
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            ThrowInLava();
        }
    }

    public void Activate()
    {
        animator.SetTrigger("Activate");
        PlaySound(activateSound);
    }

    public void ThrowInLava()
    {
        animator.SetTrigger("Sink");
        PlaySound(sinkSound);
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}