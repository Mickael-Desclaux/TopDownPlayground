using Game.Player;
using Library.FSM;
using UnityEngine;

public class SprintState : State<Player>
{
    private Vector2 _direction;

    public SprintState(Player context, Vector2 direction) : base(context)
    {
        _direction = direction;
    }

    public override void Enter()
    {
        Context.InputListener.SprintStopped.AddListener(OnSprintStopped);
        Context.InputListener.Moved.AddListener(OnMoved);
    }

    public override void Execute()
    {
        float speed = Time.deltaTime * Context.SprintSpeed;
        Context.transform.position += (Vector3)_direction * speed;
    }

    public override void Exit()
    {
        Context.InputListener.SprintStopped.RemoveListener(OnSprintStopped);
        Context.InputListener.Moved.RemoveListener(OnMoved);
    }

    private void OnSprintStopped()
    {
        State<Player> runState = new RunState(Context, _direction);
        Context.StateMachine.SetState(runState);
    }

    private void OnMoved(Vector2 direction)
    {
        _direction = direction;
    }
}
