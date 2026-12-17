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
    }
}
