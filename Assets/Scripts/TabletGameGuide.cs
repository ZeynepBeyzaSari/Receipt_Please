using UnityEngine;
using TMPro;

public class TabletGameGuide : MonoBehaviour
{
    public TMP_Text guideTitleText;
    public TMP_Text guideDescriptionText;

    private string[] titles =
    {
        "Getting Started",
        "Identity Check",
        "Prescription Rules",
        "Medicine Sales",
        "Daily Progress"
    };

    private string[] descriptions =
    {
        "Welcome to the pharmacy!\n\n" +
        "Check customer documents, follow the rules and complete your daily tasks.",

        "Check the customer's identity card.\n\n" +
        "Make sure the photo and personal information match the customer.",

        "Check the prescription before selling medicine.\n\n" +
        "Some medicines require a valid red prescription.",

        "Select the correct medicine requested by the customer.\n\n" +
        "Do not sell medicine if the required documents are invalid.",

        "Complete your daily tasks before the day ends.\n\n" +
        "Check the calendar and keep track of the remaining time."
    };

    private void OnEnable()
    {
        ShowGuide(0);
    }

    public void ShowGuide(int index)
    {
        if (index < 0 || index >= titles.Length)
            return;

        if (guideTitleText != null)
            guideTitleText.text = titles[index];

        if (guideDescriptionText != null)
            guideDescriptionText.text = descriptions[index];
    }
}