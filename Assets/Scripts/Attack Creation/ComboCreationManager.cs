using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ComboCreationManager : MonoBehaviour
{
    [SerializeField] HorizontalLayoutGroup AttackHorizontalLayout;
    VerticalLayoutGroup AttacksVerticalLayout;
    private List<Attack> newCombo;

    private void Awake()
    {
        AttacksVerticalLayout = GetComponentInChildren<VerticalLayoutGroup>();
    }

    public void NewCombo()
    {
        foreach(Transform t in AttacksVerticalLayout.transform) Destroy(t.gameObject);
        newCombo =  new();
        AddAttack();
        newCombo[0].ToggleDelete(false);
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
        newCombo.Add(Instantiate(AttackHorizontalLayout, AttacksVerticalLayout.transform).GetComponent<Attack>());
    }

    private void EditAttack(Attack attack, AttackDirection? startDir, AttackDirection? endDir)
    {
        if (startDir.HasValue) attack.AttackStartDirection = startDir.Value;
        if (endDir.HasValue) attack.AttackEndDirection = endDir.Value;
    }

    private void EditAttack(Attack attack, AttackType type)
    {
        attack.attackType = type;
    }

    private void OnAttackDeleted()
    {
        Attack[] attacks = GetComponentsInChildren<Attack>();
        if (attacks.Length == 1)
        {
            attacks[0].ToggleDelete(false);
        }
        else
        {
            foreach (Attack attack in attacks)
            {
                attack.ToggleDelete(true);
            }
        }
    }
}
