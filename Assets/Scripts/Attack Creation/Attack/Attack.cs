using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Attack : MonoBehaviour
{
    private ComboCreationManager ccm;

    [Header("Selection Panels")]
    [SerializeField] private HorizontalLayoutGroup DirectionSelectionPanel;
    [SerializeField] private HorizontalLayoutGroup TypeSelectionPanel;

    [Header("Buttons")]
    [SerializeField] private Button StartDirBut;
    [SerializeField] private Button EndDirBut, AttackTypeBut, DeleteBut;

    [Header("TextMeshPro")]
    [SerializeField] private TextMeshProUGUI StartDirTMP;
    [SerializeField] private TextMeshProUGUI EndDirTMP, AttackTypeTMP;

    private SelectionSibling selectionSibling;

    private bool selStart, selEnd, selType = false;
    private bool startSelected, endSelected, typeSelected = false;

    public bool Complete { get; set; } = false;

    public AttackDirection AttackStartDirection { get; set; }
    public AttackDirection AttackEndDirection { get; set; }
    public AttackType AttackType { get; set; }

    private void Awake()
    {
        ccm = transform.parent.GetComponentInParent<ComboCreationManager>();
    }

    public void OnClickStartDir()
    {
        if (selStart)
        {
            DestroySelectionSibling();
            return;
        }
        DestroySelectionSibling();
        selectionSibling = Instantiate(DirectionSelectionPanel, transform.parent).GetComponent<SelectionSibling>();
        selectionSibling.transform.SetSiblingIndex(transform.GetSiblingIndex()+1);
        selectionSibling.Init();

        selStart = true;
        selEnd = selType = false;
    }

    public void OnClickEndDir()
    {
        if (selEnd)
        {
            DestroySelectionSibling();
            return;
        }
        DestroySelectionSibling();
        selectionSibling = Instantiate(DirectionSelectionPanel, transform.parent).GetComponent<SelectionSibling>();
        selectionSibling.transform.SetSiblingIndex(transform.GetSiblingIndex()+1);
        selectionSibling.Init();

        selEnd = true;
        selStart = selType = false;
    }

    public void OnClickType()
    {
        if (selType)
        {
            DestroySelectionSibling();
            return;
        }
        DestroySelectionSibling();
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
            DestroySelectionSibling();
            ccm.DeleteAttack(this);
        }
    }

    public void DestroySelectionSibling()
    {
        if (selectionSibling != null) Destroy(selectionSibling.gameObject);
        selType = selEnd = selStart = false;
    }

    public void OnSelectDir(AttackDirection dir)
    {
        if (selStart)
        {
            AttackStartDirection = dir;
            StartDirTMP.text = dir.ToString();
            
            // reset end start direction if changing start (which is handled before-hand, so only check end direction)
            if (AttackEndDirection == AttackDirection.Thrust)
            {
                AttackEndDirection = AttackDirection.North;
                EndDirBut.interactable = true;
                EndDirTMP.text = AttackEndDirection.ToString();
                endSelected = false;
            }
            startSelected = true;
        }
        else if (selEnd)
        {
            AttackEndDirection = dir;
            EndDirTMP.text = dir.ToString();
            endSelected = true;
        }

        Complete = CheckValid();
        ccm.OnAttackModified();
    }

    public void OnSelectThrust()
    {
        AttackStartDirection = AttackEndDirection = AttackDirection.Thrust;
        StartDirTMP.text = EndDirTMP.text = AttackDirection.Thrust.ToString();
        EndDirBut.interactable = false;
        startSelected = endSelected = true;

        Complete = CheckValid();
        ccm.OnAttackModified();
    }

    public void OnSelectType(AttackType type)
    {
        AttackType = type;
        AttackTypeTMP.text = type.ToString();
        typeSelected = true;

        Complete = CheckValid();
        ccm.OnAttackModified();
    }

    private void DisableNearDirections(AttackDirection dir)
    {
        if (dir == AttackDirection.Thrust) return;

        var values = Enum.GetValues(typeof(AttackDirection));
        int i = Array.IndexOf(values, dir);

        int previous, next;
        previous = i == 0 ? 7 : i-1;
        next = i == 7 ? 0 : i+1;
    }

    private bool CheckValid()
    {
        return startSelected && endSelected && typeSelected;
    }

    public void ToggleDelete(bool toggle)
    {
        DeleteBut.interactable = toggle;
    }
}
