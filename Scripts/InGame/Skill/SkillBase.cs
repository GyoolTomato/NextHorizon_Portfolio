using UnityEngine;

public abstract class SkillBase
{
    //
    public ESkillType pSkillType { private set; get; }
    protected _103_CharacterSkills.Values pTableInfo { private set; get; }

    


    /// <summary>
    /// 
    /// </summary>
    public void Init(ESkillType skillType, _103_CharacterSkills.Values tableInfo)
    {
        //
        pSkillType = skillType;
        pTableInfo = tableInfo;
    }
    
    /// <summary>
    /// 
    /// </summary>
    public virtual void Active()
    {

    }
    
    /// <summary>
    /// 
    /// </summary>
    public virtual void Update() 
    { 

    }
}
