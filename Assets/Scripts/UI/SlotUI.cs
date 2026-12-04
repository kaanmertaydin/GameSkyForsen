using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SlotUI : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler,IDropHandler
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text amountText;
    [SerializeField] private GameObject selection;

    private bool isHiddenForDrag = false;
    
    public Inventory OwnerInventory { get; set; }
    public int SlotIndex { get; set; }

    
    public event Action<SlotUI, PointerEventData> OnClicked;
    public event Action<SlotUI, PointerEventData> OnBeginDragged;
    public event Action<SlotUI, PointerEventData> OnDragged;
    public event Action<SlotUI, PointerEventData> OnEndDragged;
    public event Action<SlotUI, PointerEventData> OnDropped;


    public void Refresh(ItemStack stack)
    {
        if (stack == null || stack.IsEmpty)
        {
            icon.enabled = false;
            amountText.text = "";
            return;
        }

        if (isHiddenForDrag)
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

    public void SetHiddenForDrag(bool dragBool)
    {
        isHiddenForDrag = dragBool;
        Refresh(OwnerInventory.GetSlot(SlotIndex));
    }

 
    public void OnPointerClick(PointerEventData eventData)
    {
        OnClicked?.Invoke(this,eventData);
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        OnBeginDragged?.Invoke(this,eventData);
    }
    public void OnDrag(PointerEventData eventData)
    {
        OnDragged?.Invoke(this,eventData);
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        OnEndDragged?.Invoke(this,eventData);
    }
    public void OnDrop(PointerEventData eventData)
    {
        OnDropped?.Invoke(this,eventData);
    }


}