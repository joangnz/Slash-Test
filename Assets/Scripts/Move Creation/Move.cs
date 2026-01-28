public class Move
{
    public MoveDirection MoveStartDirection { get; set; }
    public MoveDirection MoveEndDirection { get; set; }
    public MoveType MoveType { get; set; }
    public MoveHeight MoveHeight { get; set; }

    public Move()
    {

    }

    public Move(MoveDirection startDir, MoveDirection endDir, MoveType moveType, MoveHeight moveHeight)
    {
        MoveStartDirection = startDir;
        MoveEndDirection = endDir; 
        MoveType = moveType;
        MoveHeight = moveHeight;
    }
}
