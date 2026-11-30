using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlotUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text amountText;
    [SerializeField] private GameObject selection;

    public Button button;
    public Inventory OwnerInventory { get; set; }
    public int SlotIndex { get; set; }
    public event Action<SlotUI> OnClicked;

    void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnButtonClick);
    }

    public void Refresh(ItemStack stack)
    {
        if (stack == null || stack.IsEmpty)
        {
            icon.enabled = false;
            amountText.text = "";
            return;
        }

        icon.enabled = true;
        icon.sprite = stack.Item.Icon;

        amountText.text = stack.Amount > 1 ? stack.Amount.ToString() : "";
    }

    public void SetSelected(bool selected)
    {
        selection.SetActive(selected);
    }

    void OnButtonClick()
    {
        OnClicked?.Invoke(this);
    }


}