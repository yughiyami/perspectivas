using UnityEngine;
using UnityEngine.InputSystem;

namespace ithappy.Animals_FREE
{
    [RequireComponent(typeof(CreatureMover))]
    public class MovePlayerInput : MonoBehaviour
    {
        [Header("Camera")]
        [SerializeField]
        private PlayerCamera m_Camera;

        private CreatureMover m_Mover;

        private Vector2 m_Axis;
        private bool m_IsRun;
        private bool m_IsJump;

        private Vector3 m_Target;
        private Vector2 m_MouseDelta;
        private float m_Scroll;

        private void Awake()
        {
            m_Mover = GetComponent<CreatureMover>();
        }

        private void Update()
        {
            GatherInput();
            SetInput();
        }

        public void GatherInput()
        {
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;

            float h = 0f, v = 0f;
            m_IsRun = false;
            m_IsJump = false;

            if (keyboard != null)
            {
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)  h -= 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) h += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)  v -= 1f;
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)    v += 1f;

                m_IsRun  = keyboard.leftShiftKey.isPressed;
                m_IsJump = keyboard.spaceKey.isPressed;
            }

            m_Axis   = new Vector2(h, v);
            m_Target = (m_Camera == null) ? Vector3.zero : m_Camera.Target;

            if (mouse != null)
            {
                m_MouseDelta = mouse.delta.ReadValue();
                m_Scroll     = mouse.scroll.ReadValue().y;
            }
            else
            {
                m_MouseDelta = Vector2.zero;
                m_Scroll     = 0f;
            }
        }

        public void BindMover(CreatureMover mover)
        {
            m_Mover = mover;
        }

        public void SetInput()
        {
            if (m_Mover != null)
                m_Mover.SetInput(in m_Axis, in m_Target, in m_IsRun, m_IsJump);

            if (m_Camera != null)
                m_Camera.SetInput(in m_MouseDelta, m_Scroll);
        }
    }
}
