using UnityEngine;

namespace Joustice.Prototype
{
    /// <summary>
    /// 한 틱(물리 업데이트 1번) 동안의 플레이어 입력을 한 덩어리로 담아요.
    /// PlayerInputReader.ConsumeInput()이 만들어서 돌려줘요.
    /// 나중에 네트워크(Photon)로 보낼 입력 데이터가 이 모양이 돼요.
    /// </summary>
    public struct PlayerInputData
    {
        public Vector2 Move;              // 이동 방향 (화면 기준, x = 좌우, y = 위아래)
        public bool IsAccelerateHeld;     // 가속키를 누르고 있는지
        public bool IsParryPressed;       // 지난번 입력을 가져간 뒤로 패링 키를 눌렀는지
        public bool IsKnightSkillPressed; // 지난번 입력을 가져간 뒤로 기사 스킬 키를 눌렀는지
        public bool IsHorseSkillPressed;  // 지난번 입력을 가져간 뒤로 말 스킬 키를 눌렀는지
    }
}
