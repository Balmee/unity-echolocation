using TMPro;
using UnityEngine;

public class ControlsUI : MonoBehaviour
{
    public TextMeshProUGUI controlsText;

    void Start()
    {
        ShowDefault();
    }

    public void ShowDefault()
    {
        controlsText.text =
            "[E] Pick Up    [G] Throw Glowstick    [Space] Echolocate";
    }

    public void ShowPickup()
    {
        controlsText.text =
            "[E] Pick Up Glowstick    [G] Throw    [Space] Echolocate";
    }

    public void ShowNothing()
    {
        controlsText.text =
            "[G] Throw Glowstick    [Space] Echolocate";
    }
}
