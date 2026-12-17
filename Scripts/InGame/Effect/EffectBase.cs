using UnityEngine;
using System.Collections.Generic;


public class EffectBase : MonoBehaviour
{
    //
    [SerializeField] Transform _pivot;
    [SerializeField] Animator _anim;
    [SerializeField] Collider2D _collider;

    //
    protected EEffect _key;


    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    public EffectBase(EEffect key)
    {
        _key = key;
    }

    /// <summary>
    /// 
    /// </summary>
    public void Init(Vector3 position)
    {
        PlayAnim();
    }

    /// <summary>
    /// 
    /// </summary>
    public void PlayAnim()
    {
        //
        if (_anim != null)
            _anim.Play(0, 0, 0f);
    }

    /// <summary>
    /// 
    /// </summary>
    public HashSet<Character> GetHits()
    {
        var result = new HashSet<Character>();
        if (_collider == null)
        {
            Debug.LogError("Effect collider is not assigned.", this);
            return result;
        }

        Physics2D.SyncTransforms();
        var hits = new List<Collider2D>();
        _collider.Overlap(hits);

        foreach (var item in hits)
        {
            var character = item.GetComponentInParent<Character>();
            if (character != null)
                result.Add(character);
        }

        return result;
    }

    /// <summary>
    /// 
    /// </summary>
    public virtual void OnFinish()
    {

    }
}
