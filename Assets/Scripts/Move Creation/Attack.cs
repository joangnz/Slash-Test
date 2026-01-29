public class Attack
{
    public AttackDirection AttackStartDirection { get; set; }
    public AttackDirection AttackEndDirection { get; set; }
    public AttackType AttackType { get; set; }

    public Attack()
    {

    }

    public Attack(AttackDirection startDir, AttackDirection endDir, AttackType moveType)
    {
        AttackStartDirection = startDir;
        AttackEndDirection = endDir; 
        AttackType = moveType;
    }
}
