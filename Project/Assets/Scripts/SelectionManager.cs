using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class SelectionManager : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask selectableLayer;
    [SerializeField] private float dragHeight; // ドラッグ中の浮かせる高さ

    // UIManagerへの参照 ---
    [SerializeField] private UIManager uiManager;

    private Selectable selectedObject;
    private float dragDepth;
    private Vector3 offset;

    private bool isDragging = false; // ドラッグ中かどうかを判定するフラグ

    private void Awake()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    private void Update() {
        var mouse = Mouse.current;
        var keyboard = Keyboard.current;
        
        // --- クリックで選択 ---
        if (mouse.leftButton.wasPressedThisFrame)
        {
            // 【追加】マウスカーソルがUIの上にあるかどうかを判定
            // EventSystem.current が存在し、かつ UI上にポインターがある場合は、処理を中断する
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                Debug.Log("UIをクリックしたので3D判定をスキップします");
                return;
            }

            Debug.Log("start raycast");
            Ray ray = mainCamera.ScreenPointToRay(mouse.position.value);

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, selectableLayer))
            {
                var selectable = hit.collider.GetComponent<Selectable>();
                Debug.Log("Ray hit object: " + hit.collider.name);
                if (selectable != null)
                {
                    Select(selectable);
                    // ドラッグ用の奥行きとオフセットを記録
                    dragDepth = mainCamera.WorldToScreenPoint(selectable.transform.position).z;
                    Vector3 worldMouse = GetMouseWorldPosition();
                    offset = selectable.transform.position - worldMouse;

                    isDragging = true;
                }
            }
            else
            {
                Debug.Log("Ray missed");
                Deselect();
            }
        }

        // --- ドラッグで移動 ---
        if (mouse.leftButton.isPressed && selectedObject != null && isDragging)
        {
            Vector3 targetPos = GetMouseWorldPosition() + offset;
            targetPos.y += dragHeight;
            selectedObject.transform.position = Vector3.Lerp(
                selectedObject.transform.position, targetPos, 20f * Time.deltaTime
            );
        }

        // --- ドロップ ---
        if (mouse.leftButton.wasReleasedThisFrame)
        {
            if (selectedObject != null && isDragging)
            {
                selectedObject.OnDropped();            
            }
            isDragging = false;
        }

        if (keyboard != null && (keyboard.deleteKey.wasPressedThisFrame || keyboard.backspaceKey.wasPressedThisFrame))
        {
            if (uiManager != null && uiManager.IsTyping)
            {
                return;
            }
            
            if (selectedObject != null)
            {
                Destroy(selectedObject.gameObject);
                selectedObject = null;
                Debug.Log("選択中のオブジェクトを削除しました");
            }

            if (uiManager != null)
            {
                uiManager.HideInspector();
            }
        }
    }

    private Vector3 GetMouseWorldPosition()
    {
        var mouse = Mouse.current;
        Vector3 screenPos = mouse.position.value;
        screenPos.z = dragDepth;
        return mainCamera.ScreenToWorldPoint(screenPos);
    }

    private void Select(Selectable obj)
    {
        if (selectedObject != null)
            selectedObject.OnDeselected();

        selectedObject = obj;
        selectedObject.OnSelected();

        if (uiManager != null)
        {
            uiManager.ShowInspector(selectedObject.gameObject);
        }
    }

    private void Deselect()
    {
        if (selectedObject != null)
        {
            selectedObject.OnDeselected();
            selectedObject = null;
        }

        if (uiManager != null)
        {
            uiManager.HideInspector();
        }
    }
}