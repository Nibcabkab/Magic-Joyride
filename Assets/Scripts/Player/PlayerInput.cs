using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    private InputAction tapAction;

    private bool _clear;

    public bool tapPressed { get; private set; }

    void Start()
    {
        tapAction = InputSystem.actions.FindAction("Attack");
    }

    void Update()
    {
        ClearInputs();
        if (GameManager.GetInstance().IsInputActive())
        {
            GetInputs();
        }
    }

    private void GetInputs()
    {
        tapPressed = tapAction.IsPressed();
    }

    private void ClearInputs()
    {
        if (!_clear) return;

        tapPressed = false;

        _clear = false;
    }
}
