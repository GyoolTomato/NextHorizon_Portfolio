using UnityEngine;
using DG.Tweening;

public class Projectile : MonoBehaviour
{
    //
    [SerializeField] Transform _sprite;

    //
    Character _owner;
    EAllyType _allyType;
    float _damage;
    int _atk;
    int _criRate;
    float _criDmg;
    int _focus;
    _113_Projectile.Values _tableInfo;
    Vector3 _direction;   
    float _remainingLifetime;


    /// <summary>
    /// 
    /// </summary>
    public void Init(Character owner, float damageRate, Vector3 target)
    {
        //
        _owner = owner;
        _allyType = _owner.pData.pAllyType;
        _atk = _owner.pComStats.pAtk;
        _criRate = _owner.pComStats.pCriRate;
        _criDmg = _owner.pComStats.pCriDmg;
        _focus = _owner.pComStats.pFocus;
        _damage = damageRate;
        _tableInfo = _113_Projectile.GetItem(_owner.pData.pData.pTableInfo.projectile);
        if (_tableInfo == null)
        {
            Debug.LogError("Projectile table data not found");
            return;
        }

        _remainingLifetime = _tableInfo.lifeTime;

        // 
        _direction = new Vector3(
            target.x - transform.position.x,
            target.y - transform.position.y,
            0f
        ).normalized;

        if (_direction != Vector3.zero)
        {
            float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
            _sprite.rotation = Quaternion.Euler(0f, 0f, angle + 180f);
        }

        //
        var endValue = Vector3.zero;
        switch (_tableInfo.loopAxis)
        {
            case EAxes.X: endValue = new Vector3(360f, 0f  ,   0f); break;
            case EAxes.Y: endValue = new Vector3(0f  , 360f,   0f); break;
            case EAxes.Z: endValue = new Vector3(0f  , 0f  , 360f); break;
        }

        if (endValue != Vector3.zero)
            _sprite.transform.DORotate(endValue, 0.05f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1);
    }

    /// <summary>
    /// 
    /// </summary>
    private void OnDisable()
    {
        _sprite.transform.DOKill();
        _allyType = EAllyType.None;        
        _atk = 0;
        _criRate = 0;
        _criDmg = 0f;
        _focus = 0;
        _damage = 0f;
        _tableInfo = null;
        _direction = Vector3.zero;
        _remainingLifetime = 0f;
    }

    /// <summary>
    /// 
    /// </summary>
    public void Update()
    {
        if (_tableInfo != null && _direction != Vector3.zero)
        {
            transform.position += _direction * _tableInfo.speed * Manager_Game.pGameDeltaTime;

            _remainingLifetime -= Manager_Game.pGameDeltaTime;
            if (_remainingLifetime <= 0f)
            {
                Manager_InGamePool.Instance.RemoveProjectile(_tableInfo.key, gameObject);
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter2D(Collider2D other)
    {
        //
        var targetNeut = other.GetComponentInParent<NeutralObject>();
        if (targetNeut != null)
        {
            Manager_InGamePool.Instance.RemoveProjectile(_tableInfo.key, gameObject);
            return;
        }

        //
        var target = other.GetComponentInParent<Character>();
        if (target == null)
            return;

        // 아군 / 발사자 / 사망한 대상 제외
        // 중복 명중 방지
        // target에 피해 전달
        // 탄환을 풀에 반환

        //
        if (target.pData.pAllyType == _allyType)
        {
            return;
        }

        //
        if (_tableInfo != null)
        {
            if (target.pData.pAllyType == EAllyType.Ally)
            {

                Debug.Log("aaaa");
            }

            if (_owner != null) Manager_Damage.Instance.AddDamage(ESkillType.None, EBuffType.None, _owner, target, _damage);
            else                Manager_Damage.Instance.AddDamage(ESkillType.None, EBuffType.None, _atk, _criRate, _criDmg, _focus, target, _damage);
            Manager_InGamePool.Instance.RemoveProjectile(_tableInfo.key, gameObject);
        }
    }
}
