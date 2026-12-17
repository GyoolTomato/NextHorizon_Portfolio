using UnityEngine;

public abstract class SkillBase
{
    //
    public Character pOwner { private set; get; }
    public ESkillType pSkillType { private set; get; }
    private float[] _params;


    protected SkillBase(Character owner, ESkillType type, params float[] parameters)
    {
        //
        pOwner = owner;
        pSkillType = type;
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

    }

    /// <summary>
    /// 
    /// </summary>
    protected void Remove()
    {
        Manager_Skill.RemoveSkill(this);
    }
}
