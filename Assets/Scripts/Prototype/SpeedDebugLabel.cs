using TMPro;
using UnityEngine;

namespace Joustice.Prototype
{
    /// <summary>
    /// [임시 디버그용] 말의 현재 속도를 화면 글자(TextMeshPro)에 보여줘요.
    /// 테스트할 때 속도를 편하게 보려고 만든 임시 스크립트라, 나중에 지울 거예요.
    /// 글자는 영어로 써요. (TextMeshPro 기본 폰트에 한글이 없어서 네모로 깨져요)
    /// </summary>
    public sealed class SpeedDebugLabel : MonoBehaviour
    {
        [Tooltip("속도를 읽어올 말")]
        [SerializeField] HorseMovement horse;

        [Tooltip("속도를 쓸 글자 (Text - TextMeshPro)")]
        [SerializeField] TMP_Text label;

        // 마지막으로 화면에 쓴 속도 (소수점 첫째 자리까지). 이 값이 바뀔 때만 글자를 다시 써요.
        // 처음에는 나올 수 없는 값(-1)으로 둬서, 첫 프레임에 꼭 한 번 쓰게 해요.
        float shownSpeed = -1f;

        void Awake()
        {
            if (horse == null)
            {
                Debug.LogError($"'{name}'의 SpeedDebugLabel에 말(HorseMovement)이 연결되지 않았어요.", this);
                enabled = false;
            }
            else if (label == null)
            {
                Debug.LogError($"'{name}'의 SpeedDebugLabel에 글자(TextMeshPro)가 연결되지 않았어요.", this);
                enabled = false;
            }
        }

        void Update()
        {
            // 소수점 첫째 자리까지만 보여줘요. (예: 12.34 → 12.3)
            float speed = Mathf.Round(horse.CurrentSpeed * 10f) / 10f;
            if (speed == shownSpeed)
                return;

            shownSpeed = speed;
            // SetText에 숫자를 따로 넘기면 매번 새 문자열을 만들지 않아요. ({0:1} = 소수점 1자리)
            label.SetText("Speed {0:1} m/s", speed);
        }
    }
}
