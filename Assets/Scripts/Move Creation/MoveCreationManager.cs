using UnityEngine;

public class MoveCreationManager : MonoBehaviour
{
    private Move newMove;

    public void NewMove()
    {
        newMove =  new();
    }

    private void SaveMove()
    {

    }

    private void EditMove(MoveDirection direction, bool start)
    {
        if (start) newMove.MoveStartDirection = direction;
        else newMove.MoveEndDirection = direction;
    }
    private void EditMove(MoveType type)
    {
        newMove.MoveType = type;
    }
    private void EditMove(MoveHeight height)
    {
        newMove.MoveHeight = height;
    }
}
