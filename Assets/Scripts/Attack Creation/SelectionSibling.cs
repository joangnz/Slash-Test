using UnityEngine;
using UnityEngine.UI;

public class SelectionSibling : MonoBehaviour
{
    private Attack attack;

    public void Init()
    {
        VerticalLayoutGroup verticalLayout = transform.GetComponentInParent<VerticalLayoutGroup>();
        attack = verticalLayout.transform.GetChild(transform.GetSiblingIndex()-1).GetComponent<Attack>();
    }

    public Attack GetAttack() => attack;
}
