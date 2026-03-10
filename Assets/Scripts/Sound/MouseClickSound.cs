using UnityEngine;

public class MouseClickSound : MonoBehaviour
{
    private AudioSource audioSource;
    public AudioClip clickClip;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            audioSource.PlayOneShot(clickClip);
        }
    }
}
