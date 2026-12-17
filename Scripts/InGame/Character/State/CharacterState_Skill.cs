using System;
using System.Collections.Generic;
using System.Text;

public class CharacterState_Skill : CharacterState
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="state"></param>
    public CharacterState_Skill(ECharacterState state, Character character) : base(state, character)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    public override void Enter()
    {
        //
        base.Enter();

        //
        if (_character.pDicSkills.ContainsKey(_character.pActiveSkillType))
        {
            _character.pDicSkills[_character.pActiveSkillType].OnActive();
        }

        //
        _character.ChangeState(ECharacterState.Idle);
    }

    /// <summary>
    /// 
    /// </summary>
    public override void Exit()
    {
        //
        base.Exit();
    }

    /// <summary>
    /// 
    /// </summary>
    public override void Update()
    {
        //
        base.Update();
    }
}
