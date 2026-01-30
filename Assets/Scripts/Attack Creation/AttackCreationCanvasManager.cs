using UnityEngine;
using UnityEngine.UI;

public class AttackCreationCanvasManager : MonoBehaviour
{
    [SerializeField] private GameObject baseUI;
    [SerializeField] private AttackCreationManager AttackCreator;
    [SerializeField] private GameObject attackList;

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
        AttackCreator.gameObject.SetActive(false);
        attackList.SetActive(false);
    }

    public void OnCreateClicked()
    {
        HideAll();
        AttackCreator.gameObject.SetActive(true);
        AttackCreator.NewMove();
    }

    public void OnShowClicked()
    {
        HideAll();
        attackList.SetActive(true);
    }

    public void OnReturnClicked()
    {
        HideAll();
        AttackCreator.CancelMove();
        baseUI.SetActive(true);
    }

    public void OnCreateConfirm()
    {
        HideAll();
        AttackCreator.SaveMove();
        baseUI.SetActive(true);
    }
}
