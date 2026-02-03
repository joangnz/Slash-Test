using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DirectionSelection : MonoBehaviour
{
    private SelectionSibling ss;

    [Header("Buttons")]
    [SerializeField] Button nButton;
    [SerializeField] Button neButton, eButton, seButton, sButton, swButton, wButton, nwButton, tButton;

    private Button[] buttons;

    private void Awake()
    {
        ss = GetComponent<SelectionSibling>();

        buttons = new Button[] { nButton, neButton, eButton, seButton, sButton, swButton, wButton, nwButton, tButton };
        foreach (Button button in buttons)
        {
            button.onClick.AddListener(() => OnClick(button));
        }
    }

    private void OnClick(Button but)
    {
        string dir = but.GetComponentInChildren<TextMeshProUGUI>().text;

        if (Enum.TryParse(dir, true, out AttackDirection parsedDir))
        {
            if (parsedDir == AttackDirection.Thrust)
            {
                ss.GetAttack().OnSelectThrust();
            }
            else
            {
                ss.GetAttack().OnSelectDir(parsedDir);
            }

            ss.GetAttack().DestroySelectionSibling();
        }
    }
}
