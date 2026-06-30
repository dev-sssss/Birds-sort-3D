using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Button undoButton;
    public Button hintButton;
    public Button restartButton;
    public Text movesLabel;

    void Start()
    {
        if (undoButton != null) undoButton.onClick.AddListener(OnUndo);
        if (hintButton != null) hintButton.onClick.AddListener(OnHint);
        if (restartButton != null) restartButton.onClick.AddListener(OnRestart);
    }

    void OnUndo()
    {
        GameManager.Instance?.Undo();
    }

    void OnHint()
    {
        var hint = GameManager.Instance?.RequestHint();
        if (hint.HasValue)
        {
            Debug.Log($"Hint: move from {hint.Value.from} to {hint.Value.to}");
            // TODO: highlight branches
        }
        else Debug.Log("No hint available");
    }

    void OnRestart()
    {
        GameManager.Instance?.RestartLevel();
    }
}
