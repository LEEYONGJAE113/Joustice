using UnityEngine;

namespace Joustice.Prototype
{
    /// <summary>
    /// 입력 담당(PlayerInputReader)에게서 입력 데이터를 받아 말을 움직여요. (현재 단계: 걷기 + 부드러운 회전)
    /// 이 스크립트는 Input System을 직접 모르고, 입력 데이터만 봐요.
    /// 방향은 화면 기준이에요. 위 입력이면 화면 위쪽을 향해 원을 그리며 돌아요.
    /// Rigidbody 설정(Inspector): Constraints = Freeze Position Y + Freeze Rotation X/Y/Z, Interpolate = Interpolate
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class HorseMovement : MonoBehaviour
    {
        [Tooltip("이동 수치 설정 파일")]
        [SerializeField] HorseMovementSettings settings;

        [Tooltip("입력을 모아주는 입력 담당 컴포넌트")]
        [SerializeField] PlayerInputReader inputReader;

        [Tooltip("화면 기준 방향을 정할 카메라. 비워두면 Main Camera를 써요.")]
        [SerializeField] Transform viewCamera;

        Rigidbody body;

        // 화면 방향 기준으로 쓸 카메라. Awake에서 한 번 정해요.
        Transform cam;

        void Awake()
        {
            body = GetComponent<Rigidbody>();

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
        }

        void FixedUpdate()
        {
            // 이번 틱의 입력을 한 덩어리로 가져와요. (한 틱에 한 번만)
            PlayerInputData input = inputReader.ConsumeInput();

            // 입력이 가리키는 목표 방향 (화면 기준 → 바닥 위 월드 방향)
            Vector3 targetDirection = ScreenToWorld(input.Move);

            // 방향키를 떼면 그 자리에 멈춰요. (걷기 단계라 아직 관성 없음)
            if (targetDirection == Vector3.zero)
            {
                body.linearVelocity = Vector3.zero;
                return;
            }

            // 목표 방향 쪽으로, 이번 틱에 돌 수 있는 각도만큼만 돌아요.
            float maxTurnThisTick = settings.slowTurnSpeed * Time.fixedDeltaTime; // 이번 틱에 돌 수 있는 최대 각도(°)
            Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
            // body.rotation: 물리의 진짜 방향. (Interpolate 때문에 transform.rotation은 화면용 보정값이에요)
            Quaternion newRotation = Quaternion.RotateTowards(body.rotation, targetRotation, maxTurnThisTick);
            body.MoveRotation(newRotation);

            // 말이 바라보는 방향(앞)으로 걸어요. 돌면서 앞으로 가니까 원을 그리게 돼요.
            // MoveRotation은 다음 물리 계산 때 반영돼서, transform.forward 대신 새 방향으로 직접 계산해요.
            body.linearVelocity = (newRotation * Vector3.forward) * settings.walkSpeed;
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
