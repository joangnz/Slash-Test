using UnityEngine;

public class ComboCreationCanvasManager : MonoBehaviour
{
    [SerializeField] private GameObject baseUI;
    [SerializeField] private ComboCreationManager ComboCreator;
    [SerializeField] private GameObject comboList;

    public void OpenUI()
    {
        gameObject.SetActive(true);
        HideAll();
        baseUI.SetActive(true);
    }

    public void CloseUI()
    {
        HideAll();
        gameObject.SetActive(false);
    }

    private void HideAll()
    {
        baseUI.SetActive(false);
        ComboCreator.gameObject.SetActive(false);
        comboList.SetActive(false);
    }

    public void OnCreateClicked()
    {
        HideAll();
        ComboCreator.gameObject.SetActive(true);
        ComboCreator.NewCombo();
    }

    public void OnShowClicked()
    {
        HideAll();
        comboList.SetActive(true);
    }

    public void OnReturnClicked()
    {
        HideAll();
        ComboCreator.CancelCombo();
        baseUI.SetActive(true);
    }

    public void OnCreateConfirm()
    {
        HideAll();
        ComboCreator.SaveCombo();
        baseUI.SetActive(true);
    }
}
