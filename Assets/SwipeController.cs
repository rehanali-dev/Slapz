using UnityEngine;

public class SwipeController : MonoBehaviour
{
    private Vector2 startTouch;
    private bool isSwiping = false;

    [Header("Animation Player")]
    public PlayerAnimationPlayer animationPlayer;

    [Header("Prefabs to Spawn")]
    public GameObject handPrefab;       // Prefab for hand animation
    public GameObject hitEffectPrefab;  // Prefab for hit effect

    [Header("Spawn Points")]
    public Transform handSpawnPoint;    // Where hand appears
    public Transform hitSpawnPoint;     // Where hit effect appears

    [Header("Swipe Settings")]
    public float minSwipeDistance = 80f;  // Minimum pixels for swipe

    void Update()
    {
        // Touch / Mouse began
        if (Input.GetMouseButtonDown(0))
        {
            startTouch = Input.mousePosition;
            isSwiping = true;
        }

        // Touch / Mouse end
        if (Input.GetMouseButtonUp(0) && isSwiping)
        {
            Vector2 endTouch = Input.mousePosition;
            Vector2 swipeDelta = endTouch - startTouch;

            if (Mathf.Abs(swipeDelta.x) >= minSwipeDistance)
            {
                // SWIPE DETECTED
                OnSwipeDetected();
            }

            isSwiping = false;
        }
    }

    void OnSwipeDetected()
    {
        // Play selected character animation
        if (animationPlayer != null)
            animationPlayer.PlaySelectedAnimation();

        // Spawn hand animation prefab
        if (handPrefab != null && handSpawnPoint != null)
        {
            GameObject hand = Instantiate(handPrefab, handSpawnPoint.position, handSpawnPoint.rotation);
            Destroy(hand, 0.5f); // Destroy after 2 seconds to avoid clutter
        }

        // Spawn hit effect prefab
        if (hitEffectPrefab != null && hitSpawnPoint != null)
        {
            GameObject hit = Instantiate(hitEffectPrefab, hitSpawnPoint.position, hitSpawnPoint.rotation);
            Destroy(hit, 1f); // Destroy after 1 second (effect duration)
        }
    }
}
