using UnityEngine;

namespace Joustice.Prototype
{
    /// <summary>
    /// 말의 현재 속도를 모델의 Animator에 넘겨서, 서 있기·걷기·달리기 애니메이션이 속도에 맞게 섞이게 해요.
    /// 빠를수록 재생 속도도 올려서 다리를 더 빨리 놀리게 해요.
    /// 보여주기만 해요. 움직임 계산(HorseMovement)에는 영향을 주지 않아요.
    /// Animator Controller에는 숫자(float) 파라미터 "Speed"가 있어야 해요. (예: Assets/Animations/Horse/Zebra.controller)
    /// </summary>
    [RequireComponent(typeof(HorseMovement))]
    public sealed class HorseAnimation : MonoBehaviour
    {
        [Tooltip("말 모델(자식 오브젝트)에 붙은 Animator")]
        [SerializeField] Animator animator;

        [Tooltip("최대 속도일 때 애니메이션 재생 배속. 걷기 속도 이하에서는 1배이고, 그 사이는 속도에 비례해요. (Play 중에 바꾼 값은 Play를 끄면 되돌아가요)")]
        [Min(0.1f)] [SerializeField] float maxSpeedPlaybackRate = 2f;

        // "Speed" 파라미터 이름을 숫자 ID로 한 번만 바꿔 둬요. (매 프레임 문자열로 찾지 않게)
        static readonly int SpeedId = Animator.StringToHash("Speed");

        // 같은 오브젝트의 HorseMovement. 여기서 현재 속도를 읽어요.
        HorseMovement movement;

        void Awake()
        {
            movement = GetComponent<HorseMovement>();

            if (animator == null)
            {
                Debug.LogError($"'{name}'의 HorseAnimation에 말 모델의 Animator가 연결되지 않았어요.", this);
                enabled = false;
            }
        }

        void Update()
        {
            // 현재 속도(m/s)를 그대로 넘겨요. 컨트롤러가 이 값에 맞춰 애니메이션을 섞어요.
            animator.SetFloat(SpeedId, movement.CurrentSpeed);

            // 빠를수록 다리를 더 빨리 놀려요. 걷기 이하 1배 → 최대 속도 maxSpeedPlaybackRate배.
            animator.speed = Mathf.Lerp(1f, maxSpeedPlaybackRate, movement.SpeedRatio);
        }
    }
}
