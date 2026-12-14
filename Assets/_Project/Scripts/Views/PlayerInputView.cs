using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputView : MonoBehaviour
{
    private const string MoveActionName = "Move";
    private const string MoveCompositeType = "2DVector";
    private const string UpPart = "Up";
    private const string DownPart = "Down";
    private const string LeftPart = "Left";
    private const string RightPart = "Right";
    private const string UpKey = "<Keyboard>/w";
    private const string DownKey = "<Keyboard>/s";
    private const string LeftKey = "<Keyboard>/a";
    private const string RightKey = "<Keyboard>/d";

    private InputAction _moveAction;

    private void Awake()
    {
        _moveAction = new InputAction(MoveActionName, InputActionType.Value);
        _moveAction.AddCompositeBinding(MoveCompositeType)
            .With(UpPart, UpKey)
            .With(DownPart, DownKey)
            .With(LeftPart, LeftKey)
            .With(RightPart, RightKey);
    }

    private void OnEnable()
    {
        _moveAction.Enable();
    }

    private void OnDisable()
    {
        _moveAction.Disable();
    }

    private void OnDestroy()
    {
        _moveAction.Dispose();
    }

    public Vector2 ReadMoveInput()
    {
        return _moveAction.ReadValue<Vector2>();
    }
}
