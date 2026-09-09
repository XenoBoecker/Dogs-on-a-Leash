using UnityEngine;
using UnityEngine.UI;

public class UIAchievementUnlockScreen : MonoBehaviour
{
    [SerializeField] private RectTransform achievementShowParent;
    [SerializeField] private AchievementShow achievementShowPrefab;

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < AchievementManager.Instance.HatCount - AchievementManager.Instance.AchievementCount; i++)
        {
            AchievementShow achievementShow = Instantiate(achievementShowPrefab, achievementShowParent);

            // Debug.Log($"Just showing hat {i}");
            achievementShow.JustShowHat(i);
        }

        for (int i = 0; i < AchievementManager.Instance.AchievementCount; i++)
        {
            AchievementShow achievementShow = Instantiate(achievementShowPrefab, achievementShowParent);

            achievementShow.SetAchievement(Achievements.AllAchievements[i]);
        }

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(achievementShowParent);
    }
}
