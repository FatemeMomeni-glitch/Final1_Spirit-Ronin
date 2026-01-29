using UnityEngine;
using TMPro;

public class UICombo : MonoBehaviour
{
    [SerializeField] private TMP_Text comboText;

    private void Start()
    {
        if (comboText != null)
            comboText.text = "";

        if (ComboManager.I == null)
        {
            Debug.LogError("UICombo: ComboManager not found in scene!");
            return;
        }

        ComboManager.I.OnComboText += SetText;
    }

    private void OnDestroy()
    {
        if (ComboManager.I != null)
            ComboManager.I.OnComboText -= SetText;
    }

    private void SetText(string msg)
    {
        if (comboText == null) return;
        comboText.text = msg;
    }
}
