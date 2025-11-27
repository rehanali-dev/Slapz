using UnityEngine;

public class BackButtonScript : MonoBehaviour
{
    [Header("Panels")]
    public GameObject scene1Panel;   // Assign Scene1 panel here
    public GameObject scene2Panel;   // Assign Scene2 panel here

    public void OnBackButtonClicked()
    {
        scene2Panel.SetActive(false);
        scene1Panel.SetActive(true);
    }
}
