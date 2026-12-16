using UnityEngine;
using UnityEngine.InputSystem;

namespace Joustice.Prototype
{
    /// <summary>
    /// Move 액션 입력을 받아 말을 움직여요. (현재 단계: 걷기만)
    /// 방향은 화면 기준이에요. 위 입력이면 화면 위쪽으로 가요.
    /// 입력은 이벤트로 받고(누를 때/뗄 때), 실제 이동은 물리 틱(FixedUpdate)에서 해요.
    /// Rigidbody 설정(Inspector): Constraints = Freeze Position Y + Freeze Rotation X/Y/Z, Interpolate = Interpolate
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class HorseMovement : MonoBehaviour
    {
        [Tooltip("이동 수치 설정 파일")]
        [SerializeField] HorseMovementSettings settings;

        [Tooltip("입력 액션 파일 (JousticeControls)")]
        [SerializeField] InputActionAsset controls;

        [Tooltip("화면 기준 방향을 정할 카메라. 비워두면 Main Camera를 써요.")]
        [SerializeField] Transform viewCamera;

        // 입력 액션 파일 안에서 찾을 Move 액션의 경로 (액션 맵 이름/액션 이름)
        const string MoveActionPath = "Gameplay/Move";

        Rigidbody body;

        // controls 파일에서 찾아둔 Move 액션. Awake에서 한 번 찾아요.
        InputAction moveAction;

        // 화면 방향 기준으로 쓸 카메라. Awake에서 한 번 정해요.
        Transform cam;

        // 마지막으로 받은 이동 입력 (화면 기준, x = 좌우, y = 위아래). 입력이 없으면 0이에요.
        Vector2 moveInput;

        void Awake()
        {
            body = GetComponent<Rigidbody>();

            // Inspector에 지정한 카메라가 있으면 그걸, 없으면 Main Camera를 써요.
            if (viewCamera != null)
                cam = viewCamera;
            else if (Camera.main != null)
                cam = Camera.main.transform;

            // 파일 안에서 이름으로 Move 액션을 찾아요. 없으면 null이 돼요.
            if (controls != null)
                moveAction = controls.FindAction(MoveActionPath);

            if (settings == null)
            {
                Debug.LogError($"'{name}'의 HorseMovement에 설정 파일(HorseMovementSettings)이 연결되지 않았어요.", this);
                enabled = false;
            }
            else if (controls == null)
            {
                Debug.LogError($"'{name}'의 HorseMovement에 입력 액션 파일(Controls)이 연결되지 않았어요.", this);
                enabled = false;
            }
            else if (moveAction == null)
            {
                Debug.LogError($"'{name}'의 HorseMovement가 입력 액션 파일에서 '{MoveActionPath}' 액션을 찾지 못했어요. 액션 맵/액션 이름을 확인해 주세요.", this);
                enabled = false;
            }
            else if (cam == null)
            {
                Debug.LogError($"'{name}'의 HorseMovement가 카메라를 찾지 못했어요. View Camera를 지정하거나, 카메라 태그를 MainCamera로 설정해 주세요.", this);
                enabled = false;
            }
        }

        void OnEnable()
        {
            // Awake에서 꺼졌으면 OnEnable이 불리지 않으니, 여기서는 moveAction이 항상 있어요.
            moveAction.performed += OnMove;
            moveAction.canceled += OnMove;
            moveAction.Enable();
        }

        void OnDisable()
        {
            moveAction.performed -= OnMove;
            moveAction.canceled -= OnMove;
            moveInput = Vector2.zero;
        }

        /// <summary>방향 입력이 바뀔 때마다 불려요. 손을 떼면(canceled) 0이 들어와요.</summary>
        void OnMove(InputAction.CallbackContext context)
        {
            moveInput = context.ReadValue<Vector2>();
        }

        void FixedUpdate()
        {
            Vector3 moveDirection = ScreenToWorld(moveInput);
            body.linearVelocity = moveDirection * settings.walkSpeed;

            // 임시: 누른 방향으로 즉시 돌아요. 부드러운 원형 회전은 다음 단계에서 넣어요.
            if (moveDirection != Vector3.zero)
                body.MoveRotation(Quaternion.LookRotation(moveDirection));
        }

        /// <summary>화면 기준 입력을 바닥 위의 월드 방향으로 바꿔요.</summary>
        Vector3 ScreenToWorld(Vector2 input)
        {
            if (input.sqrMagnitude < 0.01f)
                return Vector3.zero;

            // 카메라가 바라보는 방향을 바닥에 눕혀서 '화면 위쪽'과 '화면 오른쪽'을 구해요.
            Vector3 screenUp = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
            Vector3 screenRight = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
            return (screenRight * input.x + screenUp * input.y).normalized;
        }
    }
}
