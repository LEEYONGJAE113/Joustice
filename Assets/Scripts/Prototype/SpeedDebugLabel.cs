using TMPro;
using UnityEngine;

namespace Joustice.Prototype
{
    /// <summary>
    /// [임시 디버그용] 말의 현재 속도, 스태미나, 피로도를 화면 글자(TextMeshPro)에 보여줘요.
    /// 테스트할 때 편하게 보려고 만든 임시 스크립트라, 나중에 지울 거예요.
    /// 글자는 영어로 써요. (TextMeshPro 기본 폰트에 한글이 없어서 네모로 깨져요)
    /// </summary>
    public sealed class SpeedDebugLabel : MonoBehaviour
    {
        [Tooltip("속도를 읽어올 말")]
        [SerializeField] HorseMovement horse;

        [Tooltip("속도를 쓸 글자 (Text - TextMeshPro)")]
        [SerializeField] TMP_Text label;

        // 말에 붙은 스태미나. Awake에서 말 오브젝트에서 찾아와요.
        HorseStamina stamina;

        // 마지막으로 화면에 쓴 값들. 이 값들이 바뀔 때만 글자를 다시 써요.
        // 처음에는 나올 수 없는 값(-1)으로 둬서, 첫 프레임에 꼭 한 번 쓰게 해요.
        float shownSpeed = -1f;   // 소수점 첫째 자리까지
        float shownStamina = -1f; // 정수로 반올림
        float shownTired = -1f; // 퍼센트, 정수로 반올림
        bool shownExhausted;
        bool shownOverheated;

        void Awake()
        {
            if (horse == null)
            {
                Debug.LogError($"'{name}'의 SpeedDebugLabel에 말(HorseMovement)이 연결되지 않았어요.", this);
                enabled = false;
                return;
            }

            stamina = horse.GetComponent<HorseStamina>();

            if (label == null)
            {
                Debug.LogError($"'{name}'의 SpeedDebugLabel에 글자(TextMeshPro)가 연결되지 않았어요.", this);
                enabled = false;
            }
            else if (stamina == null)
            {
                Debug.LogError($"'{horse.name}'에 HorseStamina 컴포넌트가 없어요.", this);
                enabled = false;
            }
        }

        void Update()
        {
            // 속도는 소수점 첫째 자리까지, 스태미나와 피로도(%)는 정수로 보여줘요. (예: 12.34 → 12.3, 74.6 → 75, 0.56 → 56%)
            float speed = Mathf.Round(horse.CurrentSpeed * 10f) / 10f;
            float staminaValue = Mathf.Round(stamina.Stamina);
            float tiredPercent = Mathf.Round(stamina.Tired * 100f);
            bool isExhausted = stamina.IsExhausted;
            bool isOverheated = stamina.IsOverheated;

            if (speed == shownSpeed && staminaValue == shownStamina && tiredPercent == shownTired
                && isExhausted == shownExhausted && isOverheated == shownOverheated)
                return;

            shownSpeed = speed;
            shownStamina = staminaValue;
            shownTired = tiredPercent;
            shownExhausted = isExhausted;
            shownOverheated = isOverheated;

            // SetText에 숫자를 따로 넘기면 매번 새 문자열을 만들지 않아요. ({0:1} = 소수점 1자리, {1:0} = 정수)
            // 과열 중에는 지침이 꺼져 있어서, 둘이 같이 뜨는 일은 없어요.
            if (isOverheated)
                label.SetText("Speed {0:1} m/s\nStamina {1:0}\nTired {2:0}%  OVERHEATED", speed, staminaValue, tiredPercent);
            else if (isExhausted)
                label.SetText("Speed {0:1} m/s\nStamina {1:0}  EXHAUSTED\nTired {2:0}%", speed, staminaValue, tiredPercent);
            else
                label.SetText("Speed {0:1} m/s\nStamina {1:0}\nTired {2:0}%", speed, staminaValue, tiredPercent);
        }
    }
}
