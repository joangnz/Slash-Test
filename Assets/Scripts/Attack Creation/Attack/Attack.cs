using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Attack: MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button StartDirBut;
    [SerializeField] private Button EndDirBut, AttackTypeBut, DeleteBut;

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

    public void OnDelete()
    {
        Destroy(this);
    }
}
