using UnityEngine;

public class AttackCreationManager : MonoBehaviour
{
    private Attack newMove;

    public void NewMove()
    {
        newMove =  new();
    }

    public void SaveMove()
    {

    }

    public void CancelMove()
    {
        newMove = null;
    }

    private void EditMove(AttackDirection direction, bool start)
    {
        if (start) newMove.AttackStartDirection = direction;
        else newMove.AttackEndDirection = direction;
    }
    private void EditMove(AttackType type)
    {
        newMove.AttackType = type;
    }
}
