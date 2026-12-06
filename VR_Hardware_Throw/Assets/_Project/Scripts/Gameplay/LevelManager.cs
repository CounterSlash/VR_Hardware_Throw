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

            foreach (GameObject level in levels)
            {
                level.SetActive(level == activeLevel);
            }

            CurrentLevel = activeLevel;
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

            foreach (GameObject level in levels)
            {
                level.SetActive(level == selectedLevel);
            }

            CurrentLevel = selectedLevel;
        }

        public void ChangeToRandomLevel()
        {
            if (levels.Count == 0)
            {
                Debug.LogWarning("LevelManager: No levels are available to select.", this);
                return;
            }

            GameObject selectedLevel = levels[UnityEngine.Random.Range(0, levels.Count)];
            foreach (GameObject level in levels)
            {
                level.SetActive(level == selectedLevel);
            }

            CurrentLevel = selectedLevel;
        }

        public void ClearLevel()
        {
            foreach (GameObject level in levels)
            {
                level.SetActive(false);
            }

            CurrentLevel = null;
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
