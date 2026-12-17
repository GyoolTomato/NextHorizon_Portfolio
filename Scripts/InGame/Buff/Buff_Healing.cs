using UnityEngine;
using UnityEngine.TextCore.Text;

public class Buff_Healing : BuffBase
{
    //
    int _value;


    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Buff_Healing(Character owner, Character source, params float[] parameters)
        : base(owner, source, EBuffType.Healing, parameters)
    {
        _value = Mathf.FloorToInt(GetParams(0));

        OnActive();
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnActive()
    {
        Manager_InGamePool.Instance.SpawnEffect(1140013, pOwner.transform.position, pOwner.transform);

        pOwner.pComStats.Healing(EBuffType.Healing, pSource, _value);

        Remove();
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnRemove()
    {

    }

    /// <summary>
    /// 
    /// </summary>
    public override void Update()
    {

    }
}
