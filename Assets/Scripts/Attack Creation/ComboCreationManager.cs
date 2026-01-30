using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ComboCreationManager : MonoBehaviour
{
    private List<Attack> newCombo;

    public void NewCombo()
    {
        newCombo =  new();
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
        newCombo.Add(new());
    }

    private void EditAttack(Attack attack, AttackDirection? startDir, AttackDirection? endDir)
    {
        if (startDir.HasValue) attack.AttackStartDirection = startDir.Value;
        if (endDir.HasValue) attack.AttackEndDirection = endDir.Value;
    }

    private void EditAttack(Attack attack, AttackType type)
    {
        attack.AttackType = type;
    }
}
