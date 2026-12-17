using UnityEngine;

public class Skill_HuntersRhythm : SkillBase
{
    //
    float _waitTime;    
    int _criRateBuff;
    float _criDmgBuff;
    float _timer;
    Vector3 _standPosition;
    bool _isSiegeMode;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Skill_HuntersRhythm(Character owner, params float[] parameters)
        : base(owner, ESkillType.HuntersRhythm, parameters)
    {
        _waitTime = GetParams(0);
        _criRateBuff = Mathf.FloorToInt(GetParams(1));
        _criDmgBuff = GetParams(2);
        _timer = _waitTime;
        _standPosition = Vector3.zero;
        _isSiegeMode = false;

        OnActive();
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnActive()
    {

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
        if (pOwner.transform.position != _standPosition)
        {
            _standPosition = pOwner.transform.position;
            _timer = _waitTime;
            if (_isSiegeMode)
            {
                SetSiegeMode(false);
            }
        }
        else
        {
            if (_timer > 0f)
            {
                _timer -= Manager_Game.pGameDeltaTime;
            }
            else
            {
                if (_isSiegeMode == false)
                {
                    SetSiegeMode(true);
                }
            }
        }        
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="isSiegeMode"></param>
    void SetSiegeMode(bool isSiegeMode)
    {
        _isSiegeMode = isSiegeMode;

        if (_isSiegeMode)
        {
            pOwner.pComStats.pCriRate_Increase += _criRateBuff;
            pOwner.pComStats.pCriDmg_Increase += _criDmgBuff;
        }
        else
        {
            pOwner.pComStats.pCriRate_Increase -= _criRateBuff;
            pOwner.pComStats.pCriDmg_Increase -= _criDmgBuff;
        }
    }
}
