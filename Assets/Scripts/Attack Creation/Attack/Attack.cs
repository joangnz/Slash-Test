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

    public AttackDirection AttackStartDirection { get; set; }
    public AttackDirection AttackEndDirection { get; set; }
    public AttackType AttackType { get; set; }

    private void Awake()
    {
        ccm = transform.parent.GetComponentInParent<ComboCreationManager>();
    }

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
        }
        else if (selEnd)
        {
            AttackEndDirection = dir;
            EndDirTMP.text = dir.ToString();
        }

        if (AttackEndDirection == AttackDirection.Thrust)
        {
            AttackEndDirection = AttackDirection.North;
            EndDirBut.interactable = true;
            EndDirTMP.text = AttackEndDirection.ToString();
        }
    }

    public void OnSelectThrust()
    {
        AttackStartDirection = AttackEndDirection = AttackDirection.Thrust;
        StartDirTMP.text = EndDirTMP.text = AttackDirection.Thrust.ToString();
        EndDirBut.interactable = false;
    }

    public void OnSelectType(AttackType type)
    {
        AttackType = type;
        AttackTypeTMP.text = type.ToString();
    }

    public void ToggleDelete(bool toggle)
    {
        DeleteBut.interactable = toggle;
    }
}
