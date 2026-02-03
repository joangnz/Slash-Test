using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ComboCreationManager : MonoBehaviour
{
    [SerializeField] HorizontalLayoutGroup AttackHorizontalLayout;
    [Header("Buttons")]
    [SerializeField] Button createButton;
    [SerializeField] Button addButton;

    VerticalLayoutGroup AttacksVerticalLayout;
    private List<Attack> newCombo;

    public int maxAttacks = 5;
    private int completeCount = 0;

    private void Awake()
    {
        AttacksVerticalLayout = GetComponentInChildren<VerticalLayoutGroup>();
    }

    private void OnEnable()
    {
        ClearAllChildren();
    }

    private void OnDisable()
    {
        ClearAllChildren();
    }

    public void ClearAllChildren()
    {
        for (int i = AttacksVerticalLayout.transform.childCount - 1; i >= 0; i--)
            Destroy(AttacksVerticalLayout.transform.GetChild(i).gameObject);
    }

    public void NewCombo()
    {
        newCombo =  new();
        AddAttack();
    }

    public void SaveCombo()
    {

    }

    public void CancelCombo()
    {
        newCombo = null;

    }

    public void AddAttack()
    {
        SelectionSibling[] selectionSiblings = AttacksVerticalLayout.GetComponentsInChildren<SelectionSibling>();

        if (selectionSiblings.Length > 0)
        {
            if (AttacksVerticalLayout.transform.GetChild(selectionSiblings[0].transform.GetSiblingIndex()-1).TryGetComponent<Attack>(out var selectedAttack))
            {
                selectedAttack.DestroySelectionSibling();
            }
        }

        newCombo.Add(Instantiate(AttackHorizontalLayout, AttacksVerticalLayout.transform).GetComponent<Attack>());

        OnListModified();
    }

    public void DeleteAttack(Attack attack)
    {
        newCombo.Remove(attack);
        Destroy(attack.gameObject);

        OnListModified();
    }

    public void OnAttackModified()
    {
        completeCount = 0;
        createButton.interactable = false;
        Attack[] attacks = newCombo.ToArray();
        foreach (Attack attack in attacks)
        {
            if (attack.Complete) completeCount++;
            attack.ToggleDelete(true);
        }

        if (attacks.Length > 2)
        {
            createButton.interactable = completeCount == attacks.Length;
        }
    }

    public void OnListModified()
    {
        completeCount = 0;
        createButton.interactable = false;
        Attack[] attacks = newCombo.ToArray();
        if (attacks.Length == 1)
        {
            attacks[0].ToggleDelete(false);
        }
        else if (attacks.Length > 1)
        {
            foreach (Attack attack in attacks)
            {
                if (attack.Complete) completeCount++;
                attack.ToggleDelete(true);
            }

            if (attacks.Length > 2)
            {
                createButton.interactable = completeCount == attacks.Length;
            }
        }

        addButton.interactable = attacks.Length < maxAttacks;
    }
}
