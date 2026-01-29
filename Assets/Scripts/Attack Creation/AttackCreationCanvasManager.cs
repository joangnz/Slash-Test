using UnityEngine;
using UnityEngine.UI;

public class AttackCreationCanvasManager : MonoBehaviour
{
    [SerializeField] private GameObject baseUI;
    [SerializeField] private AttackCreationManager MoveCreator;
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
        MoveCreator.gameObject.SetActive(false);
        attackList.SetActive(false);
    }

    public void OnCreateClicked()
    {
        HideAll();
        MoveCreator.gameObject.SetActive(true);
        MoveCreator.NewMove();
    }

    public void OnShowClicked()
    {
        HideAll();
        attackList.SetActive(true);
    }
}
