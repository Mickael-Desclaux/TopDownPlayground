using Library.FSM;
using UnityEngine;
namespace Game.Player
{
    [RequireComponent(typeof(InputListener))]
    public class Player : MonoBehaviour
    {
        public PlayerStateMachine StateMachine { get; private set; }
        public InputListener InputListener { get; private set; }

        public float Speed = 8f;
        public float SprintSpeed = 12f;

        private void Awake()
        {
            StateMachine = new PlayerStateMachine();
            StateMachine.Debug = true;
            InputListener = GetComponent<InputListener>();
        }

        void Start()
        {
            State<Player> newState = new IdleState(this);
            StateMachine.SetState(newState);
        }

        // Update is called once per frame
        void Update()
        {
            StateMachine.Execute();
        }
    }
}
