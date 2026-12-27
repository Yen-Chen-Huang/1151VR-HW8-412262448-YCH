using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;   // 拖入玩家物件
    public float yOffset = 0f;   // 可選：微調相機與玩家的垂直偏移

    void LateUpdate()
    {
        if (target == null) return;

        // 只同步 y 座標，不需平滑運動，保留原本的 x 與 z
        Vector3 pos = transform.position;
        pos.y = target.position.y + yOffset;
        transform.position = pos;
    }
}