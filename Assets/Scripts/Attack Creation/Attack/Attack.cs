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

    HorizontalLayoutGroup selectionSibling;

    private bool start;

    public AttackDirection AttackStartDirection { get; set; }
    public AttackDirection AttackEndDirection { get; set; }
    public AttackType AttackType { get; set; }

    private void Awake()
    {
        StartDirBut.onClick.AddListener(OnClickStartDir);
        EndDirBut.onClick.AddListener(OnClickEndDir);
        AttackTypeBut.onClick.AddListener(OnClickType);
        DeleteBut.onClick.AddListener(OnDelete);
    }

    public void OnClickStartDir()
    {
        if (selectionSibling != null) Destroy(selectionSibling.gameObject);
        selectionSibling = Instantiate(DirectionSelectionPanel, transform.parent);
        selectionSibling.transform.SetSiblingIndex(transform.GetSiblingIndex()+1);
        start = true;
    }

    public void OnClickEndDir()
    {
        if (selectionSibling != null) Destroy(selectionSibling.gameObject);
        selectionSibling = Instantiate(DirectionSelectionPanel, transform.parent);
        selectionSibling.transform.SetSiblingIndex(transform.GetSiblingIndex()+1);
        start = false;
    }

    public void OnClickType()
    {
        if (selectionSibling != null) Destroy(selectionSibling.gameObject);
        selectionSibling = Instantiate(TypeSelectionPanel, transform.parent);
        selectionSibling.transform.SetSiblingIndex(transform.GetSiblingIndex()+1);
    }

    public void OnDelete()
    {
        if (transform.parent.GetComponentsInChildren<Attack>().Length > 1)
        {
            if (selectionSibling != null) Destroy(selectionSibling.gameObject);
            Destroy(gameObject);
        }
    }

    public void OnSelectDir(TextMeshProUGUI tmp)
    {
        string direction = tmp.text;
        if (Enum.TryParse(direction, true, out AttackDirection parsedDirection))
        {
            SetDirection(start, parsedDirection);
        }
    }

    public void OnSelectType(TextMeshProUGUI tmp)
    {
        string type = tmp.text;
        if (Enum.TryParse(type, true, out AttackType parsedType)) SetAttackType(parsedType);
    }

    private void SetDirection(bool start, AttackDirection direction)
    {
        if (start)
        {
            StartDirTMP.text = direction.ToString();
            AttackStartDirection = direction;
        } else
        {
            EndDirTMP.text = direction.ToString();
            AttackEndDirection = direction;
        }
    }

    private void SetAttackType(AttackType type)
    {
        AttackTypeTMP.text = type.ToString();
        AttackType = type;
    }

    public void ToggleDelete(bool toggle)
    {
        DeleteBut.interactable = toggle;
    }
}
