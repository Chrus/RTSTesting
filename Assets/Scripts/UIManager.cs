using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class UIManager : MonoBehaviour
{
    private VisualElement castlePanel;

    private void Start()
    {
        UIDocument document = GetComponent<UIDocument>();

        castlePanel = document.rootVisualElement.Q<VisualElement>("Root");

        castlePanel.style.position = Position.Absolute;
        castlePanel.style.display = DisplayStyle.None;
    }

    private void OnMouseDown()
    {
        Debug.Log("UI Clicked");
    }

    public void ShowCastlePanel(Castle castle)
    {
        Vector2 mousePos = Input.mousePosition;
        Vector2 uiPosition = RuntimePanelUtils.ScreenToPanel(castlePanel.panel, mousePos);

        castlePanel.style.left = uiPosition.x;
        castlePanel.style.top = castlePanel.panel.visualTree.layout.height - uiPosition.y;

        castlePanel.style.display = DisplayStyle.Flex;
    }

    public void HideCastlePanel() 
    {
        castlePanel.style.display = DisplayStyle.None;
    }

    public bool IsCastleUIActive()
    {
        if (castlePanel.style.display == DisplayStyle.None)
            return false;
        return true;
    }
}
