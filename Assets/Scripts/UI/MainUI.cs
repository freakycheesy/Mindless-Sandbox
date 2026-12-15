using System.Collections.Generic;
using UnityEngine;

public class MainUI : MonoBehaviour
{
    [SerializeField]
    private UIWindow[] windows;

    public readonly Dictionary<string, UIWindow> Windows = new();
    private void Start()
    {
        foreach(var window in windows)
        {
            Windows.Add(window.id, window);
        }
        CloseWindow();
    }
    public void OpenWindow(string id)
    {
        CloseWindow();
        Windows[id].Open();
    }
    public void CloseWindow()
    {
        foreach(var window in windows)
        {
            window.Close();
        }
    }
}
