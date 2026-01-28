using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Button createButton;
    [SerializeField] private Button showButton;
    [SerializeField] private Image mouseScan;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenUI()
    {
        gameObject.SetActive(true);
        mouseScan.gameObject.SetActive(false);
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

    }

    public void OnShowClicked()
    {

    }
}
