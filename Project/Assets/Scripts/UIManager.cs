using UnityEngine;
using UnityEngine.UIElements;

public class UIManager : MonoBehaviour
{
    // メニュー枠の参照
    private VisualElement constructionMenu;

    private VisualElement inspectorPanel;
    private TextField nameTextField;
    private GameObject currentSelectedObject;

    void OnEnable()
    {
        var uiDocument = GetComponent<UIDocument>();
        if (uiDocument == null) return;
        var root = uiDocument.rootVisualElement;

        // 1. 各サブメニューのVisualElementを取得
        constructionMenu = root.Q<VisualElement>("ConstructionMenu");
        // animationMenu = root.Q<VisualElement>("AnimationMenu");

        inspectorPanel = root.Q<VisualElement>("InspectorPanel");
        nameTextField = root.Q<TextField>("NameTextField");

        // 2. メインメニューのボタンを取得
        var constructionButton = root.Q<Button>("Construction");
        var animationButton = root.Q<Button>("Animation");
        var saveLoadButton = root.Q<Button>("SaverChanger");
        var optionsButton = root.Q<Button>("Options");
        var viewsReplayButton = root.Q<Button>("ViewsReplay");

        // 3. 各ボタンのコールバックを設定
        if (constructionButton != null) constructionButton.clicked += OnConstructionButtonClicked;

        if (nameTextField != null)
        {
            nameTextField.RegisterValueChangedCallback(OnNameChanged);
        }

        HideAllMenus();
        HideInspector();
    }

    private void HideAllMenus()
    {
        if (constructionMenu != null) constructionMenu.style.display = DisplayStyle.None;
    }

    private void OnConstructionButtonClicked()
    {
        if (constructionMenu == null) return;
        bool isVisible = constructionMenu.style.display == DisplayStyle.Flex;
        HideAllMenus();
        if (!isVisible)
        {
            constructionMenu.style.display = DisplayStyle.Flex;
        }
    }

    public void ShowInspector(GameObject selectedObject)
    {
        currentSelectedObject = selectedObject;

        if (inspectorPanel != null && nameTextField != null)
        {
            // パネルを表示する
            inspectorPanel.style.display = DisplayStyle.Flex;

            // 選択されたオブジェクトの名前をTextFieldにセットする
            // （SetValueWithoutNotifyを使うと、セットした瞬間にOnNameChangedが呼ばれるのを防げます）
            nameTextField.SetValueWithoutNotify(selectedObject.name);
        }
    }

    public void HideInspector()
    {
        currentSelectedObject = null;
        if (inspectorPanel != null)
        {
            inspectorPanel.style.display = DisplayStyle.None;
        }
    }

    private void OnNameChanged(ChangeEvent<string> evt)
    {
        if (currentSelectedObject != null)
        {
            // 新しい入力値をオブジェクトの名前に代入する
            currentSelectedObject.name = evt.newValue;
            Debug.Log($"オブジェクト名が {evt.newValue} に変更されました");
        }
    }

    public bool IsTyping
    {
        get
        {
            // UIパネルが存在し、かつ現在のフォーカス（カーソル）がこのテキストフィールドにあるなら true
            if (nameTextField != null && nameTextField.panel != null)
            {
                return nameTextField.panel.focusController.focusedElement == nameTextField;
            }
            return false;
        }
    }
}
