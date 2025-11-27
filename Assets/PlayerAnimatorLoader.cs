using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerAnimationPlayer : MonoBehaviour
{
    [Header("Put ALL character Animators here in order: c1, c2, c3, c4")]
    public Animator[] characterAnimators;   // Array of character animators

    [Header("Optional UI Image to Hide During Animation")]
    public Image selectedCharacterImage;

    private Animator activeAnimator;

    [Header("Animation Settings")]
    public float defaultAnimationDuration = 1f; // fallback if clip length not found

    void OnEnable() { }

    /// <summary>
    /// Call this externally to play the selected animation
    /// </summary>
    public void PlaySelectedAnimation()
    {
        string animName = CharacterSelectionManager.selectedCharacterName;

        if (string.IsNullOrEmpty(animName))
        {
            Debug.LogError("Animation name missing!");
            return;
        }

        int index = GetAnimatorIndex(animName);

        if (index < 0 || index >= characterAnimators.Length)
        {
            Debug.LogError("Invalid animation index for character: " + animName);
            return;
        }

        // Hide all other animators first
        foreach (Animator anim in characterAnimators)
            anim.gameObject.SetActive(false);

        // Enable the selected animator
        activeAnimator = characterAnimators[index];
        activeAnimator.gameObject.SetActive(true);

        Debug.Log("Playing Animation for " + animName);

        // Hide UI image if assigned
        if (selectedCharacterImage != null)
            selectedCharacterImage.gameObject.SetActive(false);

        // Play animation and handle post-animation cleanup
        float animDuration = GetAnimationClipLength(activeAnimator, animName);
        activeAnimator.Play(animName);
        StartCoroutine(HandlePostAnimation(animDuration));
    }

    private IEnumerator HandlePostAnimation(float delay)
    {
        yield return new WaitForSeconds(delay);

        // Hide the 3D character animation after playing
        if (activeAnimator != null)
            activeAnimator.gameObject.SetActive(false);

        // Restore UI image
        if (selectedCharacterImage != null)
            selectedCharacterImage.gameObject.SetActive(true);
    }

    // Helper to get animation clip length
    private float GetAnimationClipLength(Animator animator, string clipName)
    {
        if (animator == null || animator.runtimeAnimatorController == null)
            return defaultAnimationDuration;

        foreach (var clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == clipName)
                return clip.length;
        }

        return defaultAnimationDuration; // fallback
    }

    // Map character names to animator array indices
    private int GetAnimatorIndex(string characterName)
    {
        switch (characterName.ToLower())
        {
            case "c1": return 0;
            case "c2": return 1;
            case "c3": return 2;
            case "c4": return 3;
            default: return -1; // invalid
        }
    }
}
