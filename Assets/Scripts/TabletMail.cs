using UnityEngine;
using TMPro;

public class TabletMail : MonoBehaviour
{
    public TMP_Text mailSubjectText;
    public TMP_Text mailBodyText;

    public void ShowMail(int index)
    {
        switch (index)
        {
            case 0:
                mailSubjectText.text = "Welcome";
                mailBodyText.text =
                    "From: Pharmacy Management\n\n" +
                    "Welcome to your new pharmacy!\n\n" +
                    "Check your mailbox regularly for important rules and announcements.";
                break;

            case 1:
                mailSubjectText.text = "Daily Rules";
                mailBodyText.text =
                    "From: Pharmacy Management\n\n" +
                    "Always check customer identities and prescriptions before selling medicine.";
                break;

            case 2:
                mailSubjectText.text = "Announcements";
                mailBodyText.text =
                    "From: Pharmacy Management\n\n" +
                    "Important pharmacy announcements will appear here.";
                break;

            case 3:
                mailSubjectText.text = "Warnings";
                mailBodyText.text =
                    "From: Pharmacy Management\n\n" +
                    "Incorrect medicine sales may result in penalties. Always check the documents.";
                break;

            case 4:
                mailSubjectText.text = "Updates";
                mailBodyText.text =
                    "From: Pharmacy Management\n\n" +
                    "There are currently no new updates.";
                break;
        }
    }
}