
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CharacterSelectionManager : MonoBehaviour
{
    [Header("Sprites")]
    public Sprite[] characterSprites;

    [Header("Panels")]
    public GameObject introPanel;
    public GameObject selectionPanel;
    public GameObject previewPanel;

    [Header("Preview UI")]
    public Image selectedCharacterImage;

    [Header("Names (must match animation names!)")]
    public string[] characterNames = { "c1", "c2", "c3", "c4" };

    public static string selectedCharacterName = "";   // accessed by PlayerAnimationPlayer

    void Start()
    {
        introPanel.SetActive(true);
        selectionPanel.SetActive(false);
        previewPanel.SetActive(false);

        StartCoroutine(ShowSelectionAfterDelay());
    }

    IEnumerator ShowSelectionAfterDelay()
    {
        yield return new WaitForSeconds(4f); // video 4 sec only

        introPanel.SetActive(false);
        selectionPanel.SetActive(true);
    }

    public void OnCharacterSelected(int index)
    {
        if (index < 0 || index >= characterSprites.Length)
            return;

        // Save selected name (c1, c2, c3, c4)
        selectedCharacterName = characterNames[index];
        Debug.Log("Selected Character: " + selectedCharacterName);

        // Show sprite
        selectedCharacterImage.sprite = characterSprites[index];

        // Move to preview
        selectionPanel.SetActive(false);
        previewPanel.SetActive(true);
    }
}


