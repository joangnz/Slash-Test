using UnityEngine;

public class MoveCreationManager : MonoBehaviour
{
    private Attack newMove;

    public void NewMove()
    {
        newMove =  new();
    }

    private void SaveMove()
    {

    }

    private void EditMove(AttackDirection direction, bool start)
    {
        if (start) newMove.MoveStartDirection = direction;
        else newMove.MoveEndDirection = direction;
    }
    private void EditMove(AttackType type)
    {
        newMove.MoveType = type;
    }
}
