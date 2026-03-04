using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Animator))]
public class Door : MonoBehaviour
{
    private Animator animator;
    private bool isOpen = false;

    [Header("Door Sounds")]
    public AudioClip doorOpenClip;
    public AudioClip doorLockedClip;

    [Header("Animation Settings")]
    public float openAnimationTime = 0.35f; // match animation length

    void Awake()
    {
        animator = GetComponent<Animator>(); // Cache animator reference
    }

    public void TryOpen()
    {
        if (isOpen) return;

        if (LevelManager.Instance.hasKey)
        {
            isOpen = true;

            Debug.Log("Door opening...");

            // ▶ Play animation
            animator.SetTrigger("OpenDoor");

            // 🔊 Play sound
            AudioManager.Instance?.PlaySFX(doorOpenClip);

            // ⏱️ Wait for animation to finish
            StartCoroutine(OpenDoorSequence());
        }
        else
        {
            Debug.Log("Door is locked!");
            AudioManager.Instance?.PlaySFX(doorLockedClip);
        }
    }

    private IEnumerator OpenDoorSequence()
    {
        yield return new WaitForSeconds(openAnimationTime);

        Debug.Log("Door animation finished → Level Complete");

        LevelManager.Instance.LevelComplete();
    }
}
