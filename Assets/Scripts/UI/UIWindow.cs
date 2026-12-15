using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class UIWindow : MonoBehaviour
{
    public string id;
    public GameObject defaultItem;
    public UnityEvent OnOpen;
    public UnityEvent OnClose;
    public void SelectDefaultItem()
    {
        EventSystem.current.SetSelectedGameObject(defaultItem);
    }

    private void OnEnable()
    {
        OnOpen?.Invoke();
    }

    private void OnDisable()
    {
        OnClose?.Invoke();
    }

    public void Open()
    {
        gameObject.SetActive(true);
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}
