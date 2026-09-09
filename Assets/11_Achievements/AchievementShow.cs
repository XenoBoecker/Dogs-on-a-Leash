using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class AchievementShow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    [SerializeField] private GameObject showLocked, showUnlocked;
    [SerializeField] private Image bgSelectedImage, hatImage;

    private Tooltip tooltip;
    private DogVisuals dogVisuals;

    Achievements.Achievement achievement;

    private bool isUnlocked;

    private void Awake()
    {
        showLocked.SetActive(false);
        showUnlocked.SetActive(false);
        bgSelectedImage.color = new Color(1, 1, 1, 0);
    }

    private void Start()
    {
        dogVisuals = FindObjectOfType<DogVisuals>();
        tooltip = FindObjectOfType<Tooltip>();
    }

    internal void JustShowHat(int hatIndex)
    {
        Achievements.Achievement fakeAchievement;

        if (hatIndex == 0)
        {
            fakeAchievement = new Achievements.Achievement
            {
                Name = "No hat",
                Description = "This is not a hat.",
                IsUnlocked = true,
                hatIndex = hatIndex
            };
        }
        else
        {
            fakeAchievement = new Achievements.Achievement
            {
                Name = AchievementManager.Instance.HatSprites[hatIndex].name,
                Description = "This is a hat.",
                IsUnlocked = true,
                hatIndex = hatIndex
            };
        }

        SetAchievement(fakeAchievement);
    }

    internal void SetAchievement(Achievements.Achievement achievement)
    {
        SetUnlocked(achievement.IsUnlocked || AchievementManager.Instance.AllHatsUnlocked);

        this.achievement = achievement;

        if (AchievementManager.Instance.HatSprites.Length > achievement.hatIndex)
        {
            hatImage.sprite = AchievementManager.Instance.HatSprites[achievement.hatIndex];
            if (hatImage.sprite == null) hatImage.color = new Color(1, 1, 1, 0);
        }
    }

    public void SetUnlocked(bool isUnlocked)
    {
        // Debug.Log("Setting unlocked state for achievement: " + achievement.Name + " to " + isUnlocked + ": " + showLocked.name, this);
        showLocked.SetActive(!isUnlocked);
        showUnlocked.SetActive(isUnlocked);

        this.isUnlocked = isUnlocked;
    }

    public void ShowHoverInfo(bool show)
    {
        if (show)
        {
            bgSelectedImage.color = new Color(1,1,1,1);
            tooltip.Show(transform.position, achievement.Name + "\n" + achievement.Description);
            if(isUnlocked) dogVisuals.SetAccessorieIndex(achievement.hatIndex);
        }
        else
        {
            bgSelectedImage.color = new Color(1, 1, 1, 0);
            tooltip.Hide();
        }
    }



    // Called when mouse enters the UI element
    public void OnPointerEnter(PointerEventData eventData)
    {
        ShowHoverInfo(true);
    }

    // Called when mouse exits the UI element
    public void OnPointerExit(PointerEventData eventData)
    {
        ShowHoverInfo(false);
    }

    // Called when the UI element is selected (e.g., via controller or keyboard)
    public void OnSelect(BaseEventData eventData)
    {
        ShowHoverInfo(true);
    }

    // Called when the UI element is deselected
    public void OnDeselect(BaseEventData eventData)
    {
        ShowHoverInfo(false);
    }
}
