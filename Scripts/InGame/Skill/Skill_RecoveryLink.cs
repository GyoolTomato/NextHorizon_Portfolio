using Observer;
using UnityEngine;

public class Skill_RecoveryLink : SkillBase, Observer.IObserver<Observer.Healed>
{
    //
    float _buffLifeTime;
    float _criDmgBuff;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Skill_RecoveryLink(Character owner, params float[] parameters)
        : base(owner, ESkillType.RecoveryLink, parameters)
    {
        _buffLifeTime = GetParams(0);
        _criDmgBuff = GetParams(1);

        OnActive();
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnActive()
    {
        ObserverTracker<Observer.Healed>.Instance.Subscribe(this);
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnRemove()
    {
        ObserverTracker<Observer.Healed>.Instance.Unsubscribe(this);
    }

    /// <summary>
    /// 
    /// </summary>
    public override void Update()
    {
        
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="msg"></param>
    public void OnEvent(Observer.Healed msg)
    {
        if (ReferenceEquals(msg.Owner, pOwner))
        {
            Manager_Buff.AddBuff(msg.Target, msg.Owner, EBuffType.CriDmgBuff, _criDmgBuff, _criDmgBuff, _buffLifeTime);
        }
    }
}
