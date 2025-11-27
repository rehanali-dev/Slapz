using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;

public class NextButtonController : MonoBehaviour
{
    [Header("Panels / UI Elements")]
    public GameObject scene1Panel;   // Panel with character selection
    public RawImage videoRawImage;   // RawImage showing video
    public VideoPlayer videoPlayer;  // VideoPlayer component

    // Call this method from the button OnClick
    public void OnNextButtonClick()
    {
        // Show Scene1 panel
        scene1Panel.SetActive(true);

        // Hide the video RawImage
        if (videoRawImage != null)
            videoRawImage.gameObject.SetActive(false);

        // Stop the video if it's playing
        if (videoPlayer != null && videoPlayer.isPlaying)
            videoPlayer.Stop();
    }
}
