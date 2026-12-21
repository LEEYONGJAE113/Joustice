using UnityEngine;

namespace Joustice.Prototype
{
    /// <summary>
    /// 말 한 마리의 이동 수치를 모아두는 설정 데이터예요.
    /// 값은 Docs/Prototype_Design.md 11장(조절 수치 목록)을 따라요.
    /// 단위: 거리 m, 시간 초, 각도 도(°).
    /// </summary>
    [CreateAssetMenu(menuName = "Joustice/Prototype/Horse Movement Settings", fileName = "HorseMovementSettings")]
    public sealed class HorseMovementSettings : ScriptableObject
    {
        [Tooltip("가속키 없이 방향키만 누를 때의 걷기 속도 (m/s)")]
        [Min(0f)] public float walkSpeed = 3f;

        [Tooltip("가속으로 낼 수 있는 최대 속도 (m/s)")]
        [Min(0f)] public float maxSpeed = 16f;

        [Tooltip("방향키 + 가속키를 누르고 있을 때 1초에 빨라지는 양 (m/s)")]
        [Min(0f)] public float acceleration = 4f;

        [Tooltip("가속키나 방향키를 뗐을 때, 걷기 속도 이하일 때 1초에 느려지는 양 (m/s). 클수록 금방 멈춰요.")]
        [Min(0f)] public float slowDeceleration = 12.3f;

        [Tooltip("가속키나 방향키를 뗐을 때, 최대 속도일 때 1초에 느려지는 양 (m/s). 작을수록 관성으로 오래 미끄러져요.")]
        [Min(0f)] public float fastDeceleration = 0.8f;

        [Tooltip("걷기 속도 이하일 때 1초에 최대 몇 도까지 돌 수 있는지 (°/초). 클수록 빨리 돌아요.")]
        [Min(0f)] public float slowTurnSpeed = 540f;

        [Tooltip("최대 속도일 때 1초에 최대 몇 도까지 돌 수 있는지 (°/초). 작을수록 크게 돌아요.")]
        [Min(0f)] public float fastTurnSpeed = 60f;

        [Tooltip("공격 가능 속도 (m/s). 이 속도 이상일 때만 적에게 피해를 줄 수 있어요. 카메라도 이 속도부터 한 단계 더 멀어져요.")]
        [Min(0f)] public float attackSpeed = 9f;

        [Header("스태미나")]
        [Tooltip("스태미나 최대치")]
        [Min(1f)] public float maxStamina = 100f;

        [Tooltip("가속하는 동안 1초에 줄어드는 스태미나. 최대 속도에서 계속 달려도 줄어요.")]
        [Min(0f)] public float staminaDrain = 20f;

        [Tooltip("가속을 새로 시작하려면 필요한 최소 스태미나. 이미 달리는 중이면 0까지 계속 달릴 수 있어요.")]
        [Min(0f)] public float staminaToStartAccelerating = 20f;

        [Tooltip("스태미나가 0이 되면 지쳐서, 가속도 회복도 못 하는 시간 (초)")]
        [Min(0f)] public float exhaustedDuration = 1f;

        [Tooltip("회복을 막 시작했을 때 1초에 회복되는 스태미나")]
        [Min(0f)] public float regenStartRate = 20f;

        [Tooltip("회복이 가장 빨라졌을 때 1초에 회복되는 스태미나")]
        [Min(0f)] public float regenMaxRate = 80f;

        [Tooltip("회복 속도가 시작 값에서 최대 값까지 빨라지는 데 걸리는 시간 (초)")]
        [Min(0.01f)] public float regenRampTime = 1f;

        [Tooltip("가속을 멈춘 뒤 회복이 시작되기까지 기다리는 시간 (초). 이보다 짧게 떼면 전혀 안 차요. 지쳤을 때는 지친 시간이 끝난 뒤부터 세요.")]
        [Min(0f)] public float regenDelay = 1f;
    }
}
