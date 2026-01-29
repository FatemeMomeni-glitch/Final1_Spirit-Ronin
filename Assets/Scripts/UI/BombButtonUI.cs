using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class BombButtonUI : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text label;

    private void Awake()
    {
        if (button == null) button = GetComponent<Button>();
    }

    private void Start()
    {
        if (button != null)
            button.onClick.AddListener(OnClick);

        Refresh();
    }

    private void Update() => Refresh();

    private void OnClick()
    {
        Debug.Log("Bomb button clicked!");
        BombManager.I?.UseBomb();
        Refresh();
    }

    private void Refresh()
    {
        if (BombManager.I == null) return;

        if (button != null)
            button.interactable = BombManager.I.CanUseBomb();

        if (label != null)
            label.text = $"BOMB ({BombManager.I.Bombs})";
    }
}
