using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class PartInfoUI : MonoBehaviour
{
    public Camera arCamera;
    public GameObject infoPanel;
    public TMP_Text titleText;   // <-- drag TitleText (TMP)
    public TMP_Text bodyText;
    public LayerMask clickableMask = ~0;

    [System.Serializable]
    public struct PartInfo { public string tag; [TextArea] public string text; }
    public PartInfo[] parts;

    string GetInfo(string tag) {
        foreach (var p in parts) if (p.tag == tag) return p.text;
        return "Component data unavailable.";
    }

    void Awake(){ if (infoPanel) infoPanel.SetActive(false); }

    void Update()
    {
        if (arCamera == null || !Application.isFocused) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        if (Input.GetMouseButtonDown(0))
        {
            var m = Input.mousePosition;
            if (!arCamera.pixelRect.Contains(m)) return;

            var ray = arCamera.ScreenPointToRay(m);
            if (Physics.Raycast(ray, out var hit, 100f, clickableMask))
            {
                string tag = hit.collider.tag;
                if (titleText) titleText.text = tag;         // show which part
                if (bodyText)  bodyText.text  = GetInfo(tag); // show info
                if (infoPanel) infoPanel.SetActive(true);
            }
        }
    }

    public void ClosePanel(){ if (infoPanel) infoPanel.SetActive(false); }
}
