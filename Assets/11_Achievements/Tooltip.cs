using TMPro;
using UnityEngine;

public class Tooltip : MonoBehaviour
{
    [SerializeField] private GameObject tooltipBelowObject;
    [SerializeField] private GameObject tooltipAboveObject;
    [SerializeField] private TMP_Text tooltipText, tooltipText2;

    private void Awake()
    {
        Hide();
    }

    internal void Hide()
    {
        tooltipBelowObject.SetActive(false);
        tooltipAboveObject.SetActive(false);
    }

    internal void Show(Vector3 position, string description)
    {
        // check if the tooltip would go off the bottom of the screen

        Debug.Log($"Tooltip position: {position}, Screen height: {Screen.height}");

        if (position.y < -50)
        {
            tooltipAboveObject.SetActive(true);
            tooltipBelowObject.SetActive(false);
            transform.position = position;
            tooltipText.text = description;
            tooltipText2.text = description;
            return;
        }

        tooltipAboveObject.SetActive(false);
        tooltipBelowObject.SetActive(true);
        transform.position = position;
        tooltipText.text = description;
        tooltipText2.text = description;
    }
}