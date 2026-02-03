using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TypeSelection : MonoBehaviour
{
    private SelectionSibling ss;

    [Header("Buttons")]
    [SerializeField] Button normalButton;
    [SerializeField] Button heavyButton, feintButton;

    private void Awake()
    {
        ss = GetComponent<SelectionSibling>();

        normalButton.onClick.AddListener(() => OnClick(normalButton));
        heavyButton.onClick.AddListener(() => OnClick(heavyButton));
        feintButton.onClick.AddListener(() => OnClick(feintButton));
    }

    private void OnClick(Button but)
    {
        string type = but.GetComponentInChildren<TextMeshProUGUI>().text;

        if (Enum.TryParse(type, true, out AttackType parsedType))
        {
            ss.GetAttack().OnSelectType(parsedType);
            ss.GetAttack().DestroySelectionSibling();
        }
    }
}
