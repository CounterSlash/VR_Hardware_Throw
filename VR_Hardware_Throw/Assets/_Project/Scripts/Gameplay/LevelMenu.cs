using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VRThrow.Gameplay;

public class LevelMenu : MonoBehaviour
{
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private Button levelButtonPrefab;

    private void Start()
    {
        if (levelManager == null || buttonContainer == null || levelButtonPrefab == null)
        {
            Debug.LogError("LevelMenu is missing an Inspector reference.", this);
            return;
        }

        foreach (GameObject level in levelManager.AvailableLevels)
        {
            Button button = Instantiate(levelButtonPrefab, buttonContainer);
            TMP_Text label = button.GetComponentInChildren<TMP_Text>();

            if (label == null)
            {
                Debug.LogError("The level button prefab needs a TMP text child.", button);
                Destroy(button.gameObject);
                continue;
            }

            string levelName = level.name;
            label.text = levelName;
            button.onClick.AddListener(() => levelManager.ChangeLevel(levelName));
            button.gameObject.SetActive(true);
        }
    }
}