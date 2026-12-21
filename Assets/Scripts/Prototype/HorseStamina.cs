using UnityEngine;

namespace Joustice.Prototype
{
    /// <summary>
    /// 말의 스태미나(가속할 수 있는 힘)를 계산해요.
    /// HorseMovement가 Awake에서 Init()으로 설정을 넘겨주고, 매 틱 Tick()을 한 번 불러서 "이번 틱에 가속해도 되는지" 물어봐요.
    /// 규칙은 Docs/Prototype_Design.md 4장(스태미나)을 따라요.
    /// </summary>
    public sealed class HorseStamina : MonoBehaviour
    {
        // 수치 설정. HorseMovement에 연결된 설정 파일을 Init()으로 받아서 같이 써요.
        HorseMovementSettings settings;

        // 지금 스태미나
        float stamina;

        // 지난 틱에 가속 중이었는지. 가속을 '새로 시작'하는 건지 '계속 달리는' 건지 구분하려고 기억해요.
        bool wasAccelerating;

        // 지친 상태가 남은 시간 (초). 0보다 크면 지친 상태예요.
        float exhaustedTimeLeft;

        // 회복 쿨타임이 남은 시간 (초). 0보다 크면 아직 회복이 안 돼요. 가속하는 동안 계속 다시 채워져요.
        float regenDelayLeft;

        // 회복을 시작한 뒤 지난 시간 (초). 회복 속도가 점점 빨라지는 데 써요.
        float regenTime;

        /// <summary>지금 스태미나. 바깥에서는 읽기만 할 수 있어요.</summary>
        public float Stamina => stamina;

        /// <summary>지금 지친 상태인지. 바깥에서는 읽기만 할 수 있어요.</summary>
        public bool IsExhausted => exhaustedTimeLeft > 0f;

        /// <summary>설정을 받고 스태미나를 가득 채워요. HorseMovement의 Awake에서 한 번 불러요.</summary>
        public void Init(HorseMovementSettings movementSettings)
        {
            settings = movementSettings;
            stamina = settings.maxStamina;
            wasAccelerating = false;
            exhaustedTimeLeft = 0f;
            regenDelayLeft = 0f;
            regenTime = 0f;
        }

        /// <summary>
        /// 스태미나를 한 틱만큼 진행해요.
        /// 가속하고 싶은지(방향키 + 스페이스)를 받아서, 이번 틱에 실제로 가속해도 되는지 돌려줘요.
        /// 한 틱에 한 번만 불러야 해요.
        /// </summary>
        /// <returns>
        /// true = 이번 틱에 가속해요. 아래 셋을 모두 만족할 때예요. 이때 스태미나가 줄어요.
        ///   - 지친 상태가 아님
        ///   - 방향키와 스페이스를 같이 누름 (wantsToAccelerate)
        ///   - 스태미나가 충분함 (계속 달리는 중이면 0보다 많으면 되고, 새로 시작하면 staminaToStartAccelerating 이상)
        /// false = 이번 틱에 가속 안 해요. 아래 셋 중 하나예요.
        ///   - 지친 상태 (이때는 회복도 안 돼요)
        ///   - 가속을 원하지 않음 (스페이스나 방향키를 안 누름)
        ///   - 스태미나 부족 (새로 시작하려는데 staminaToStartAccelerating 미만)
        ///   지친 상태가 아니고 회복 쿨타임(regenDelay)이 지났으면, false일 때 스태미나가 회복돼요.
        /// </returns>
        public bool Tick(bool wantsToAccelerate, float dt)
        {
            // 1) 지친 상태: 시간이 다 갈 때까지 가속도 회복도 안 돼요.
            //    회복 쿨타임은 여기서 줄이지 않아요. 그래서 지친 시간이 끝난 뒤부터 쿨타임을 세요.
            if (exhaustedTimeLeft > 0f)
            {
                exhaustedTimeLeft -= dt;
                wasAccelerating = false;
                regenTime = 0f; // 지침이 끝나면 회복은 처음(느린 속도)부터 시작해요.
                return false;
            }

            // 2) 가속해도 되는지 정해요.
            //    계속 달리는 중이면 0보다 많기만 하면 되고, 새로 시작하려면 기준(staminaToStartAccelerating) 이상이어야 해요.
            //    회복 쿨타임 중이어도 스태미나만 충분하면 가속할 수 있어요. (쿨타임은 회복만 막아요)
            bool hasEnoughStamina = wasAccelerating
                ? stamina > 0f
                : stamina >= settings.staminaToStartAccelerating;
            bool canAccelerate = wantsToAccelerate && hasEnoughStamina;

            if (canAccelerate)
            {
                // 3) 가속 중: 스태미나가 줄어요. 0이 되면 지쳐요.
                stamina -= settings.staminaDrain * dt;
                regenDelayLeft = settings.regenDelay; // 가속을 멈추면 쿨타임을 처음부터 세요.
                regenTime = 0f; // 가속을 멈추면 회복은 처음(느린 속도)부터 다시 시작해요.

                if (stamina <= 0f)
                {
                    stamina = 0f;
                    exhaustedTimeLeft = settings.exhaustedDuration;
                }
            }
            else if (regenDelayLeft > 0f)
            {
                // 4) 가속을 멈춘 직후: 쿨타임이 다 갈 때까지 회복이 안 돼요.
                regenDelayLeft -= dt;
            }
            else
            {
                // 5) 쿨타임이 끝남: 회복해요. 회복을 시작한 뒤 시간이 지날수록 시작 값 → 최대 값으로 빨라져요.
                float rampRatio = Mathf.InverseLerp(0f, settings.regenRampTime, regenTime); // 회복이 얼마나 빨라졌는지 (0~1)
                float regenRate = Mathf.Lerp(settings.regenStartRate, settings.regenMaxRate, rampRatio); // 이번 틱의 회복 속도 (1초당)
                stamina = Mathf.Min(stamina + regenRate * dt, settings.maxStamina);
                regenTime += dt;
            }

            // 이번 틱에 가속했고 아직 안 지쳤으면, 다음 틱에는 '계속 달리는 중'으로 봐요.
            wasAccelerating = canAccelerate && !IsExhausted;
            return canAccelerate;
        }
    }
}
