using UnityEngine;
using UnityEngine.InputSystem;

namespace Joustice.Prototype
{
    /// <summary>
    /// Input System과 직접 연결되는 유일한 스크립트예요.
    /// 키 입력을 이벤트로 받아 모아두고, 이동·전투 스크립트는 ConsumeInput()으로 입력 데이터만 가져가요.
    /// ConsumeInput()은 한 틱에 한 곳에서만 불러야 해요. (부를 때 '눌렀음' 표시가 지워지기 때문이에요)
    /// 액션은 자동 생성된 JousticeControls 클래스로 이름 그대로 써요. (문자열 없음)
    /// </summary>
    public sealed class PlayerInputReader : MonoBehaviour
    {
        // 액션 파일(JousticeControls.inputactions)에서 자동 생성된 클래스. Awake에서 만들어요.
        JousticeControls controls;

        // 지금까지 받은 입력 상태
        Vector2 move;
        bool isAccelerateHeld;

        // '눌렀음' 표시. 틱 사이에 짧게 눌렀다 떼도 놓치지 않도록, 가져갈 때까지 true로 남아 있어요.
        bool isParryPressed;
        bool isKnightSkillPressed;
        bool isHorseSkillPressed;

        void Awake()
        {
            controls = new JousticeControls();
        }

        void OnEnable()
        {
            var gameplay = controls.Gameplay; // 형식: JousticeControls.GameplayActions (Gameplay 액션 맵을 감싼 구조체)

            // 이동: 방향이 바뀔 때(performed)와 손을 뗄 때(canceled) 모두 값을 받아요.
            gameplay.Move.performed += OnMove;
            gameplay.Move.canceled += OnMove;

            // 가속: 누를 때(performed)와 뗄 때(canceled)를 받아 '누르고 있는지'를 기억해요.
            gameplay.Accelerate.performed += OnAccelerate;
            gameplay.Accelerate.canceled += OnAccelerate;

            // 패링·스킬: 누르는 순간(performed)만 받아요.
            gameplay.Parry.performed += OnParry;
            gameplay.KnightSkill.performed += OnKnightSkill;
            gameplay.HorseSkill.performed += OnHorseSkill;

            // Gameplay 액션 맵 전체를 켜요. (맵 안의 액션 5개가 한 번에 켜져요)
            gameplay.Enable();
        }

        void OnDisable()
        {
            var gameplay = controls.Gameplay; // 형식: JousticeControls.GameplayActions (Gameplay 액션 맵을 감싼 구조체)

            gameplay.Disable();

            gameplay.Move.performed -= OnMove;
            gameplay.Move.canceled -= OnMove;
            gameplay.Accelerate.performed -= OnAccelerate;
            gameplay.Accelerate.canceled -= OnAccelerate;
            gameplay.Parry.performed -= OnParry;
            gameplay.KnightSkill.performed -= OnKnightSkill;
            gameplay.HorseSkill.performed -= OnHorseSkill;

            // 꺼질 때 남아 있던 입력을 모두 지워요. (다시 켜졌을 때 예전 입력이 남지 않게)
            move = Vector2.zero;
            isAccelerateHeld = false;
            isParryPressed = false;
            isKnightSkillPressed = false;
            isHorseSkillPressed = false;
        }

        void OnDestroy()
        {
            // new로 만든 JousticeControls는 내부에 액션 데이터를 따로 만들어요. 오브젝트가 사라질 때 정리해요.
            controls.Dispose();
        }

        /// <summary>
        /// 지금까지 모인 입력을 한 덩어리로 돌려주고, '눌렀음' 표시는 지워요.
        /// 한 틱에 한 번, 한 곳에서만 불러야 해요.
        /// </summary>
        public PlayerInputData ConsumeInput()
        {
            var data = new PlayerInputData
            {
                Move = move,
                IsAccelerateHeld = isAccelerateHeld,
                IsParryPressed = isParryPressed,
                IsKnightSkillPressed = isKnightSkillPressed,
                IsHorseSkillPressed = isHorseSkillPressed,
            };

            isParryPressed = false;
            isKnightSkillPressed = false;
            isHorseSkillPressed = false;

            return data;
        }

        void OnMove(InputAction.CallbackContext context)
        {
            move = context.ReadValue<Vector2>();
        }

        void OnAccelerate(InputAction.CallbackContext context)
        {
            // 누르면 performed라서 true, 떼면 canceled라서 false가 돼요.
            isAccelerateHeld = context.performed;
        }

        void OnParry(InputAction.CallbackContext context)
        {
            isParryPressed = true;
        }

        void OnKnightSkill(InputAction.CallbackContext context)
        {
            isKnightSkillPressed = true;
        }

        void OnHorseSkill(InputAction.CallbackContext context)
        {
            isHorseSkillPressed = true;
        }
    }
}
