using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class SkillEffect : MonoBehaviour
{
    //
    [SerializeField] Transform _pivot;
    [SerializeField] Animator _anim;
    [SerializeField] Collider _collider;

    //
    Vector3 _direction;


    /// <summary>
    /// 
    /// </summary>
    public virtual void Init(Character owner, Vector3 target)
    {
        // XY 평면에서 타겟 방향 계산
        _direction = new Vector3(
            target.x - transform.position.x,
            target.y - transform.position.y,
            0f
        ).normalized;

        // 탄환 이미지가 이동 방향을 바라보도록 Z축으로 회전
        if (_direction != Vector3.zero)
        {
            float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
            _anim.transform.rotation = Quaternion.Euler(0f, 0f, angle + 180f);
        }
    }
}
