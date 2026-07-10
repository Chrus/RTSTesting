using Assets.Scripts;
using UnityEngine;
using UnityEngine.EventSystems;

public class Castle : MonoBehaviour, IClickable
{
    public int troopCount = 10;
    public UIManager manager;
    private Castle castle;

    private void Awake()
    {
        castle = GetComponent<Castle>();
    }

    private void OnMouseDown()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;
        OnClicked();
    }

    public void OnClicked()
    {
        //if (!manager.IsCastleUIActive())
            manager.ShowCastlePanel(castle);
    }
}
