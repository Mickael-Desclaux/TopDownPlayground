using Library.FSM;
using UnityEngine;

namespace Game.Player
{
    public class RunState : State<Player>
    {
        private Vector2 _direction;

        public RunState(Player context, Vector2 direction) : base(context)
        {
            _direction = direction;
        }

        public override void Enter()
        {
            Context.InputListener.Moved.AddListener(OnMoved);
            Context.InputListener.SprintStarted.AddListener(OnSprintStarted);
        }

        public override void Execute()
        {
            if (_direction == Vector2.zero)
            {
                State<Player> idleState = new IdleState(Context);
                Context.StateMachine.SetState(idleState);
            }

            float speed = Time.deltaTime * Context.Speed;
            Context.transform.position += (Vector3)_direction * speed;
        }

        public override void Exit()
        {
            Context.InputListener.Moved.RemoveListener(OnMoved);
            Context.InputListener.SprintStarted.RemoveListener(OnSprintStarted);
        }

        private void OnMoved(Vector2 direction)
        {
            _direction = direction;
        }

        private void OnSprintStarted()
        {
            State<Player> sprintState = new SprintState(Context, _direction);
            Context.StateMachine.SetState(sprintState);
        }
    }
}
