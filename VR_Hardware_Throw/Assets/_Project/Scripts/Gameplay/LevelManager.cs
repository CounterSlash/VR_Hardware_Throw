using System;
using System.Collections.Generic;
using UnityEngine;

namespace VRThrow.Gameplay
{
    public class LevelManager : MonoBehaviour
    {
        private const string LevelContentPath = "Throw Environment/Level Content";

        private readonly List<GameObject> levels = new List<GameObject>();
        private Transform levelContent;

        public IReadOnlyList<GameObject> AvailableLevels => levels;
        public GameObject CurrentLevel { get; private set; }

        private void Awake()
        {
            RefreshLevels();
        }

        public void RefreshLevels()
        {
            if (levelContent == null)
            {
                Transform environment = FindEnvironmentRoot();
                if (environment == null)
                {
                    Debug.LogError("LevelManager: Could not find an 'Environment' object in its parent hierarchy.", this);
                    return;
                }

                levelContent = environment.Find(LevelContentPath);
                if (levelContent == null)
                {
                    Debug.LogError($"LevelManager: Could not find '{LevelContentPath}' under 'Environment'.", this);
                    return;
                }
            }

            GameObject activeLevel = CurrentLevel != null && CurrentLevel.transform.parent == levelContent
                ? CurrentLevel
                : null;

            levels.Clear();
            for (int i = 0; i < levelContent.childCount; i++)
            {
                GameObject level = levelContent.GetChild(i).gameObject;
                levels.Add(level);

                if (activeLevel == null && level.activeSelf)
                {
                    activeLevel = level;
                }
            }

            SetActiveLevel(activeLevel);
        }

        public void ChangeLevel(string levelName)
        {
            GameObject selectedLevel = levels.Find(level =>
                string.Equals(level.name, levelName, StringComparison.Ordinal));

            if (selectedLevel == null)
            {
                Debug.LogWarning($"LevelManager: No level named '{levelName}' was found. Call RefreshLevels if levels have changed.", this);
                return;
            }

            SetActiveLevel(selectedLevel);
        }

        public void ChangeToRandomLevel()
        {
            if (levels.Count == 0)
            {
                Debug.LogWarning("LevelManager: No levels are available to select.", this);
                return;
            }

            GameObject selectedLevel = levels[UnityEngine.Random.Range(0, levels.Count)];
            SetActiveLevel(selectedLevel);
        }

        public void ClearLevel()
        {
            SetActiveLevel(null);
        }

        private void SetActiveLevel(GameObject selectedLevel)
        {
            foreach (GameObject level in levels)
            {
                bool isSelected = level == selectedLevel;
                level.SetActive(isSelected);

                if (!isSelected)
                {
                    continue;
                }

                for (int i = 0; i < level.transform.childCount; i++)
                {
                    level.transform.GetChild(i).gameObject.SetActive(true);
                }
            }

            CurrentLevel = selectedLevel;
        }

        private Transform FindEnvironmentRoot()
        {
            for (Transform current = transform; current != null; current = current.parent)
            {
                if (current.name == "Environment")
                {
                    return current;
                }
            }

            return null;
        }
    }
}
