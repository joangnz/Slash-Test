using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Attack : MonoBehaviour
{
    [Header("Selection Panels")]
    [SerializeField] private HorizontalLayoutGroup DirectionSelectionPanel;
    [SerializeField] private HorizontalLayoutGroup TypeSelectionPanel;

    [Header("Buttons")]
    [SerializeField] private Button StartDirBut;
    [SerializeField] private Button EndDirBut, AttackTypeBut, DeleteBut;

    [Header("TextMeshPro")]
    [SerializeField] private TextMeshProUGUI StartDirTMP;
    [SerializeField] private TextMeshProUGUI EndDirTMP, AttackTypeTMP;

    SelectionSibling selectionSibling;

    private bool selStart, selEnd, selType = false;

    public AttackDirection AttackStartDirection { get; set; }
    public AttackDirection AttackEndDirection { get; set; }
    public AttackType attackType { get; set; }

    public void OnClickStartDir()
    {
        DestroySelectionSibling();
        if (selStart)
        {
            selStart = false;
            return;
        }
        selectionSibling = Instantiate(DirectionSelectionPanel, transform.parent).GetComponent<SelectionSibling>();
        selectionSibling.transform.SetSiblingIndex(transform.GetSiblingIndex()+1);
        selectionSibling.Init();

        selStart = true;
        selEnd = selType = false;
    }

    public void OnClickEndDir()
    {
        DestroySelectionSibling();
        if (selEnd)
        {
            selEnd = false;
            return;
        }
        selectionSibling = Instantiate(DirectionSelectionPanel, transform.parent).GetComponent<SelectionSibling>();
        selectionSibling.transform.SetSiblingIndex(transform.GetSiblingIndex()+1);
        selectionSibling.Init();

        selEnd = true;
        selStart = selType = false;
    }

    public void OnClickType()
    {
        DestroySelectionSibling();
        if (selType)
        {
            selType = false;
            return;
        }
        selectionSibling = Instantiate(TypeSelectionPanel, transform.parent).GetComponent<SelectionSibling>();
        selectionSibling.transform.SetSiblingIndex(transform.GetSiblingIndex()+1);
        selectionSibling.Init();

        selType = true;
        selStart = selEnd = false;
    }

    public void OnDelete()
    {
        if (transform.parent.GetComponentsInChildren<Attack>().Length > 1)
        {
            if (selectionSibling != null) Destroy(selectionSibling.gameObject);
            Destroy(gameObject);
        }
    }

    private void DestroySelectionSibling()
    {
        if (selectionSibling != null) Destroy(selectionSibling.gameObject);
    }

    public void OnSelectDir(AttackDirection dir)
    {
        if (selStart)
        {
            AttackStartDirection = dir;
            StartDirTMP.text = dir.ToString();
        }
        else if (selEnd)
        {
            AttackEndDirection = dir;
            EndDirTMP.text = dir.ToString();
        }
    }

    public void OnSelectType(AttackType type)
    {
        attackType = type;
        AttackTypeTMP.text = type.ToString();
    }

    public void ToggleDelete(bool toggle)
    {
        DeleteBut.interactable = toggle;
    }
}
