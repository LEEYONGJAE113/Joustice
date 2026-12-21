using Unity.Cinemachine;
using UnityEngine;

namespace Joustice.Prototype
{
    /// <summary>
    /// 플레이어 시점 카메라(Cinemachine Camera)를 조절해요.
    /// 따라가는 대상이 빠를수록 카메라를 멀리 빼서(줌아웃) 더 넓게 보여줘요.
    /// 공격 가능 속도 이상이면 거기에 더해 한 단계 확 멀어지고, 그 아래로 떨어지면 다시 돌아와요.
    /// 따라가기, 앞서 보기(Lookahead), 부드러움(Damping)은 Cinemachine Position Composer 설정이 맡아요.
    /// 나중에 낙마하면 따라갈 대상을 기사로 바꾸는 일도 여기서 맡을 예정이에요. (지금은 말만)
    /// </summary>
    public sealed class PlayerCamera : MonoBehaviour
    {
        [Tooltip("속도를 읽어올 대상 (지금은 말)")]
        [SerializeField] HorseMovement target;

        [Tooltip("거리를 바꿀 Cinemachine Position Composer. 비워두면 같은 오브젝트에서 찾아요.")]
        [SerializeField] CinemachinePositionComposer composer;

        [Tooltip("걷기 속도 이하일 때 카메라 거리 (m). (Play 중에 바꾼 값은 Play를 끄면 되돌아가요)")]
        [Min(0f)] [SerializeField] float walkDistance = 15f;

        [Tooltip("최대 속도일 때 카메라 거리 (m). 그 사이는 속도에 비례해요. (Play 중에 바꾼 값은 Play를 끄면 되돌아가요)")]
        [Min(0f)] [SerializeField] float maxSpeedDistance = 20f;

        [Tooltip("공격 가능 속도 이상일 때 더 멀어지는 거리 (m). (Play 중에 바꾼 값은 Play를 끄면 되돌아가요)")]
        [Min(0f)] [SerializeField] float attackSpeedExtraDistance = 5f;

        [Tooltip("추가 거리가 다 멀어지거나 다 돌아오는 데 걸리는 시간 (초). (Play 중에 바꾼 값은 Play를 끄면 되돌아가요)")]
        [Min(0.01f)] [SerializeField] float attackSpeedZoomTime = 0.2f;

        // 지금 더해지고 있는 추가 거리 (m). 0 ~ attackSpeedExtraDistance 사이를 오가요.
        float currentExtraDistance;

        void Awake()
        {
            // Inspector에 지정한 게 없으면 같은 오브젝트에 붙은 Position Composer를 써요.
            if (composer == null)
                composer = GetComponent<CinemachinePositionComposer>();

            if (target == null)
            {
                Debug.LogError($"'{name}'의 PlayerCamera에 따라갈 대상(HorseMovement)이 연결되지 않았어요.", this);
                enabled = false;
            }
            else if (composer == null)
            {
                Debug.LogError($"'{name}'에 Cinemachine Position Composer가 없어요. Cinemachine Camera의 Position Control을 Position Composer로 바꿔 주세요.", this);
                enabled = false;
            }
        }

        // Cinemachine은 LateUpdate에서 카메라를 옮겨요. 그 전에(Update에서) 거리를 바꿔 둬요.
        void Update()
        {
            // 1) 서서히 멀어지는 거리: 걷기 속도 이하 walkDistance → 최대 속도 maxSpeedDistance. 그 사이는 속도에 비례해요.
            float baseDistance = Mathf.Lerp(walkDistance, maxSpeedDistance, target.SpeedRatio); // 속도에 따른 거리 (m)

            // 2) 추가 거리: 공격 가능 속도 이상이면 attackSpeedExtraDistance 쪽으로, 아니면 0 쪽으로 옮겨가요.
            //    attackSpeedZoomTime초 만에 끝까지 가도록, 1초에 움직일 양을 정해요.
            float targetExtraDistance = target.IsAtAttackSpeed ? attackSpeedExtraDistance : 0f; // 목표 추가 거리 (m)
            float extraChangePerSecond = attackSpeedExtraDistance / attackSpeedZoomTime; // 1초에 바뀌는 추가 거리 (m)
            currentExtraDistance = Mathf.MoveTowards(currentExtraDistance, targetExtraDistance, extraChangePerSecond * Time.deltaTime);

            composer.CameraDistance = baseDistance + currentExtraDistance;
        }
    }
}
