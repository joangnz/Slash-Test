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

    HorizontalLayoutGroup selectionSibling;

    private bool start;

    public AttackDirection AttackStartDirection { get; set; }
    public AttackDirection AttackEndDirection { get; set; }
    public AttackType AttackType { get; set; }

    public Attack()
    {

    }

    public Attack(AttackDirection startDir, AttackDirection endDir, AttackType moveType)
    {
        AttackStartDirection = startDir;
        if (startDir == AttackDirection.Thrust) AttackEndDirection = startDir;
        else AttackEndDirection = endDir;
        AttackType = moveType;

        StartDirBut.GetComponent<TextMeshPro>().text = startDir.ToString();
        EndDirBut.GetComponent<TextMeshPro>().text = endDir.ToString();
        AttackTypeBut.GetComponent<TextMeshPro>().text = moveType.ToString();
    }

    public void OnClickStarDir()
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
            if (start) SetStartDirection(parsedDirection);
            else SetEndDirection(parsedDirection);
        }
    }

    public void OnSelectType(TextMeshProUGUI tmp)
    {
        string type = tmp.text;
        if (Enum.TryParse(type, true, out AttackType parsedType))
        {
            SetAttackType(parsedType);
        }
    }

    private void SetStartDirection(AttackDirection direction)
    {
        Debug.Log(direction.ToString());
        StartDirBut.GetComponentInChildren<TextMeshProUGUI>().text = direction.ToString();
        AttackStartDirection = direction;
    }

    private void SetEndDirection(AttackDirection direction)
    {
        EndDirBut.GetComponentInChildren<TextMeshProUGUI>().text = direction.ToString();
        AttackEndDirection = direction;
    }

    private void SetAttackType(AttackType type)
    {
        AttackTypeBut.GetComponentInChildren<TextMeshProUGUI>().text = type.ToString();
        AttackType = type;
    }

    public void ToggleDelete(bool toggle)
    {
        DeleteBut.interactable = toggle;
    }
}
