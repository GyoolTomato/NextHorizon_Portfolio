using Observer;
using UnityEngine;

public class Skill_BlastArrow : SkillBase, Observer.IObserver<DamageTaken>
{
    int _count;
    float _damage;
    int _shotCounter;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Skill_BlastArrow(Character owner, params float[] parameters)
        : base(owner, ESkillType.BlastArrow, parameters)
    {
        _count = Mathf.FloorToInt(GetParams(0));
        _damage = GetParams(1);
        _shotCounter = _count;

        OnActive();
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnActive()
    {
        ObserverTracker<Observer.DamageTaken>.Instance.Subscribe(this);
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnRemove()
    {
        ObserverTracker<Observer.DamageTaken>.Instance.Subscribe(this);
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
    public void OnEvent(DamageTaken msg)
    {
        if (ReferenceEquals(pOwner, msg.Owner))
        {
            if (_shotCounter <= 0)
            {

            }
            else
            {
                _shotCounter -= 1;
            }
        }
    }
}
