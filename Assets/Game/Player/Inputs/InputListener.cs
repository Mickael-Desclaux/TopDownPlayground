using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class InputListener : MonoBehaviour
{
    public UnityEvent<Vector2> Moved;
    public UnityEvent SprintStarted;
    public UnityEvent SprintStopped;

    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private InputActionReference _sprintAction;

    private void OnEnable()
    {
        _moveAction.action.performed += OnMovePerformed;
        _moveAction.action.canceled += OnMoveCanceled;
        _moveAction.action.Enable();

        _sprintAction.action.started += OnSprintStarted;
        _sprintAction.action.canceled += OnSprintCanceled;
        _sprintAction.action.Enable();
    }

    private void OnDisable()
    {
        _moveAction.action.performed -= OnMovePerformed;
        _moveAction.action.canceled -= OnMoveCanceled;

        _sprintAction.action.started -= OnSprintStarted;
        _sprintAction.action.canceled -= OnSprintCanceled;
    }

    private void OnMovePerformed(InputAction.CallbackContext ctx)
    {
        Moved?.Invoke(ctx.ReadValue<Vector2>());
    }

    private void OnMoveCanceled(InputAction.CallbackContext ctx)
    {
        Moved?.Invoke(Vector2.zero);
    }

    private void OnSprintStarted(InputAction.CallbackContext ctx)
    {
        SprintStarted?.Invoke();
    }

    private void OnSprintCanceled(InputAction.CallbackContext ctx)
    {
        SprintStopped?.Invoke();
    }
}
