using Assets.Scripts;
using UnityEngine;

public class InputManagerScript : MonoBehaviour
{
    public UIManager manager;

    void Update()
    {
        //if (!Input.GetMouseButtonDown(0))
        //    return;

        //Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        //RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

        //if (hit.collider != null)
        //{
        //    IClickable clickable = hit.collider.attachedRigidbody.GetComponent<IClickable>();

        //    if (clickable != null)
        //    {
        //        clickable.OnClicked();
        //    }
        //}
        //else if (manager.IsCastleUIActive())
        //    manager.HideCastlePanel();
    }
}
