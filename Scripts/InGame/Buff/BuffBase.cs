using UnityEngine;

public abstract class BuffBase
{
    //
    public Character pOwner { private set; get; }
    public Character pSource { private set; get; }
    public EBuffType pBuffType { private set; get; }
    protected _115_Buff.Values pTableInfo { private set; get; }
    private float[] _params;
    protected float _lifeTime;


    /// <summary>
    /// 
    /// </summary>
    /// <param name="type"></param>
    /// <param name="tableInfo"></param>
    /// <param name="parameters"></param>
    protected BuffBase(Character owner, Character source, EBuffType type, params float[] parameters)
    {
        pOwner = owner;
        _lifeTime = 0f;
        pSource = source;
        pBuffType = type;
        _params = parameters;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    protected float GetParams(int index)
    {
        return _params.Length > index ? _params[index] : 0;
    }

    /// <summary>
    /// 
    /// </summary>
    public virtual void OnActive()
    {

    }

    /// <summary>
    /// 
    /// </summary>
    public virtual void OnRemove()
    {

    }

    /// <summary>
    /// 
    /// </summary>
    public virtual void Update()
    {
        //
        if (_lifeTime <= 0f)
        {
            Remove();
        }
        else
        {
            _lifeTime -= Manager_Game.pGameDeltaTime;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    protected void Remove()
    {
        Manager_Buff.RemoveBuff(this);
    }
}
