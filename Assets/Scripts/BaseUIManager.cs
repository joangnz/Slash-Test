using UnityEngine;
using UnityEngine.UI;

public class BaseUIManager : MonoBehaviour
{
    [SerializeField] private Button createButton;
    [SerializeField] private Button showButton;
    [SerializeField] private MoveCreationManager MoveCreator;

    public void OpenUI()
    {
        gameObject.SetActive(true);
        MoveCreator.gameObject.SetActive(false);
        createButton.gameObject.SetActive(true);
        showButton.gameObject.SetActive(true);
    }

    public void CloseUI()
    {
        gameObject.SetActive(false);
        createButton.gameObject.SetActive(false);
        showButton.gameObject.SetActive(false);
    }

    public void OnCreateClicked()
    {
        MoveCreator.gameObject.SetActive(true);
        MoveCreator.NewMove();
    }

    public void OnShowClicked()
    {

    }
}
