public class Attack
{
    public AttackDirection MoveStartDirection { get; set; }
    public AttackDirection MoveEndDirection { get; set; }
    public AttackType MoveType { get; set; }

    public Attack()
    {

    }

    public Attack(AttackDirection startDir, AttackDirection endDir, AttackType moveType)
    {
        MoveStartDirection = startDir;
        MoveEndDirection = endDir; 
        MoveType = moveType;
    }
}
