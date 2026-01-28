using UnityEngine;
using UnityEngine.UI;

public class BaseUIManager : MonoBehaviour
{
    [SerializeField] private GameObject baseUI;
    [SerializeField] private Button createButton;
    [SerializeField] private Button showButton;
    [SerializeField] private MoveCreationManager MoveCreator;

    public void OpenUI()
    {
        gameObject.SetActive(true);
        baseUI.SetActive(true);
        MoveCreator.gameObject.SetActive(false);
        createButton.gameObject.SetActive(true);
        showButton.gameObject.SetActive(true);
    }

    public void CloseUI()
    {
        gameObject.SetActive(false);
        baseUI.SetActive(false);
        createButton.gameObject.SetActive(false);
        showButton.gameObject.SetActive(false);
    }

    public void OnCreateClicked()
    {
        baseUI.SetActive(false);
        MoveCreator.gameObject.SetActive(true);
        MoveCreator.NewMove();
    }

    public void OnShowClicked()
    {

    }
}
