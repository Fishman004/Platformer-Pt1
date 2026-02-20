using UnityEngine;
using UnityEngine.InputSystem;
public class ClickRaycast : MonoBehaviour
{
    [Header("UI / Score")]
    public HUD hud;

    [Header("Raycast")]
    public Camera cam;
    public float maxDistance = 500f;

    void Awake()
    {
        if (cam == null) cam = Camera.main;
    }

    void Update()
    {
        

        if (!Mouse.current.leftButton.wasPressedThisFrame) return;
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(mousePos);
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
        {
            GameObject target = hit.collider.gameObject;

            if (target.CompareTag("Brick"))
            {
                Destroy(target);
            }
            else if (target.CompareTag("Question"))
            {
                if (hud != null) hud.AddCoin();
            }
        }
    }
}