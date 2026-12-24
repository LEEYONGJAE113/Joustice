using UnityEngine;

namespace Joustice.Prototype
{
    /// <summary>
    /// 입력 담당(PlayerInputReader)에게서 입력 데이터를 받아 말을 움직여요. (현재 단계: 걷기, 가속, 스태미나, 부드러운 회전)
    /// 이 스크립트는 Input System을 직접 모르고, 입력 데이터만 봐요.
    /// 방향은 화면 기준이에요. 위 입력이면 화면 위쪽을 향해 원을 그리며 돌아요.
    /// Rigidbody 설정(Inspector): Constraints = Freeze Position Y + Freeze Rotation X/Y/Z, Interpolate = Interpolate
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(HorseStamina))]
    public sealed class HorseMovement : MonoBehaviour
    {
        [Tooltip("이동 수치 설정 파일")]
        [SerializeField] HorseMovementSettings settings;

        [Tooltip("입력을 모아주는 입력 담당 컴포넌트")]
        [SerializeField] PlayerInputReader inputReader;

        [Tooltip("화면 기준 방향을 정할 카메라. 비워두면 Main Camera를 써요.")]
        [SerializeField] Transform viewCamera;

        Rigidbody body;

        // 같은 오브젝트에 붙은 스태미나. 가속해도 되는지 매 틱 물어봐요.
        HorseStamina stamina;

        // 화면 방향 기준으로 쓸 카메라. Awake에서 한 번 정해요.
        Transform cam;

        // 지금 속도 (m/s). 틱마다 가속·감속에 따라 조금씩 바뀌어요.
        float currentSpeed;

        /// <summary>지금 속도 (m/s). 바깥에서는 읽기만 할 수 있어요.</summary>
        public float CurrentSpeed => currentSpeed;

        /// <summary>지금 속도가 걷기~최대 속도 중 어디쯤인지 (0 = 걷기 속도 이하, 1 = 최대 속도). 바깥에서는 읽기만 할 수 있어요. (카메라 줌에 써요)</summary>
        public float SpeedRatio => Mathf.InverseLerp(settings.walkSpeed, settings.maxSpeed, currentSpeed);

        /// <summary>지금 공격 가능 속도 이상인지 (적에게 피해를 줄 수 있는 속도). 바깥에서는 읽기만 할 수 있어요. (카메라 줌에 써요)</summary>
        public bool IsAtAttackSpeed => currentSpeed >= settings.attackSpeed;

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            stamina = GetComponent<HorseStamina>();

            // Inspector에 지정한 카메라가 있으면 그걸, 없으면 Main Camera를 써요.
            if (viewCamera != null)
                cam = viewCamera;
            else if (Camera.main != null)
                cam = Camera.main.transform;

            if (settings == null)
            {
                Debug.LogError($"'{name}'의 HorseMovement에 설정 파일(HorseMovementSettings)이 연결되지 않았어요.", this);
                enabled = false;
            }
            else if (inputReader == null)
            {
                Debug.LogError($"'{name}'의 HorseMovement에 입력 담당(PlayerInputReader)이 연결되지 않았어요.", this);
                enabled = false;
            }
            else if (cam == null)
            {
                Debug.LogError($"'{name}'의 HorseMovement가 카메라를 찾지 못했어요. View Camera를 지정하거나, 카메라 태그를 MainCamera로 설정해 주세요.", this);
                enabled = false;
            }
            else if (stamina == null)
            {
                Debug.LogError($"'{name}'에 HorseStamina 컴포넌트가 없어요. Add Component로 붙여 주세요.", this);
                enabled = false;
            }
            else
            {
                // 모두 연결돼 있으면 스태미나에 같은 설정 파일을 넘겨주고 가득 채워요.
                stamina.Init(settings);
            }
        }

        void FixedUpdate()
        {
            // 이번 틱의 입력을 한 덩어리로 가져와요. (한 틱에 한 번만)
            PlayerInputData input = inputReader.ConsumeInput();

            // 입력이 가리키는 목표 방향 (화면 기준 → 바닥 위 월드 방향)
            Vector3 targetDirection = ScreenToWorld(input.Move);

            float dt = Time.fixedDeltaTime; // 한 틱의 시간(초)

            // 지금 속도가 걷기~최대 속도 중 어디쯤인지 (0 = 걷기 속도 이하, 1 = 최대 속도). 감속, 피로도, 회전에 같이 써요.
            float speedRatio = Mathf.InverseLerp(settings.walkSpeed, settings.maxSpeed, currentSpeed);
            // 감속: 걷기 속도 이하에서 가장 세고(slowDeceleration), 빠를수록 약해요(fastDeceleration). 그 사이는 속도에 비례해요.
            float deceleration = Mathf.Lerp(settings.slowDeceleration, settings.fastDeceleration, speedRatio);

            // 가속하고 싶은지: 방향키와 스페이스를 같이 눌러야 해요. (스페이스만 누르면 가속 안 함)
            bool wantsToAccelerate = input.IsAccelerateHeld && targetDirection != Vector3.zero;
            // 스태미나에게 이번 틱에 실제로 가속해도 되는지 물어봐요. (한 틱에 한 번만. 가속 안 하는 틱에는 회복돼요)
            // speedRatio도 같이 넘겨요. 빠를수록 피로도가 빨리 차고, 가득 차면 과열돼서 가속이 안 돼요.
            bool isAccelerating = stamina.Tick(wantsToAccelerate, speedRatio, dt);

            // body.rotation: 물리의 진짜 방향. (Interpolate 때문에 transform.rotation은 화면용 보정값이에요)
            // 방향키를 안 누르면 이 방향 그대로 가요.
            Quaternion newRotation = body.rotation;

            if (targetDirection == Vector3.zero)
            {
                // 방향키를 떼면: 방향은 그대로 앞으로 가면서 서서히 멈춰요.
                // 스페이스만 누른 경우도 여기에 와요. (가속은 방향키와 함께 눌러야 해요)
                currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, deceleration * dt);
            }
            else
            {
                // 회전 속도: 걷기 속도 이하에서는 slowTurnSpeed, 최대 속도에 가까울수록 fastTurnSpeed로 둔해져요.
                float turnSpeed = Mathf.Lerp(settings.slowTurnSpeed, settings.fastTurnSpeed, speedRatio); // 이번 틱의 회전 속도 (°/초)

                // 목표 방향 쪽으로, 이번 틱에 돌 수 있는 각도만큼만 돌아요.
                float maxTurnThisTick = turnSpeed * dt; // 이번 틱에 돌 수 있는 최대 각도(°)
                Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
                newRotation = Quaternion.RotateTowards(body.rotation, targetRotation, maxTurnThisTick);
                body.MoveRotation(newRotation);

                // 방향키를 누르고 있으면 최소한 걷기 속도는 나와요. (멈춰 있다가 누르면 바로 걷기 시작)
                currentSpeed = Mathf.Max(currentSpeed, settings.walkSpeed);

                if (isAccelerating)
                    // 방향키 + 스페이스 (스태미나 충분): 최대 속도까지 점점 빨라져요.
                    currentSpeed = Mathf.MoveTowards(currentSpeed, settings.maxSpeed, settings.acceleration * dt);
                else
                    // 방향키만 (또는 스태미나 부족·지침·과열): 걷기보다 빠르면 걷기 속도까지 서서히 느려져요.
                    currentSpeed = Mathf.MoveTowards(currentSpeed, settings.walkSpeed, deceleration * dt);
            }

            // 말이 바라보는 방향(앞)으로 지금 속도만큼 가요. 돌면서 앞으로 가니까 원을 그리게 돼요.
            // MoveRotation은 다음 물리 계산 때 반영돼서, transform.forward 대신 새 방향으로 직접 계산해요.
            body.linearVelocity = (newRotation * Vector3.forward) * currentSpeed;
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
