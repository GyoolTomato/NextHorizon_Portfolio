using UnityEngine;
using UnityEngine.TextCore.Text;

public class Buff_Shield : BuffBase
{
    //
    int _value;
    GameObject _effect;


    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Buff_Shield(Character owner, Character source, params float[] parameters)
        : base(owner, source, EBuffType.Shield, parameters)
    {
        _value = Mathf.FloorToInt(GetParams(0));
        _lifeTime = GetParams(1);

        OnActive();
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnActive()
    {
        if (Manager_Buff.GetBuff(pOwner, EBuffType.Shield) == null)
        {
            _effect = Manager_InGamePool.Instance.SpawnEffect(1140014, pOwner.transform.position, pOwner.transform);
        }

        pOwner.pComStats.AddShield(EBuffType.Shield, pSource, _value);
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnRemove()
    {
        if (_effect != null)
        {
            Manager_InGamePool.Instance.RemoveEffect(EEffect.Shield, _effect);
            _effect = null;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public override void Update()
    {
        if (pOwner.pComStats.pShield <= 0)
        {
            Remove();
        }
    }
}
