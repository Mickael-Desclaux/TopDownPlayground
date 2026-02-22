using Library.FSM;
using UnityEngine;

namespace Game.Player
{
    public class IdleState : State<Player>
    {
        public IdleState(Player context) : base(context)
        {

        }

        public override void Enter()
        {
            Context.InputListener.Moved.AddListener(OnMoved);
        }

        public override void Execute()
        {

        }

        public override void Exit()
        {
            Context.InputListener.Moved.RemoveListener(OnMoved);
        }

        private void OnMoved(Vector2 direction)
        {
            if (direction != Vector2.zero)
            {
                State<Player> runState = new RunState(Context, direction);
                Context.StateMachine.SetState(runState);
            }
        }
    }
}
