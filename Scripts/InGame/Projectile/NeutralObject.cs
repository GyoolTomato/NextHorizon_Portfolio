using UnityEngine;
using DG.Tweening;

public class NeutralObject : MonoBehaviour
{
    //
    [SerializeField] Transform _sprite;

    //
    EAllyType _allyType;


    //
    public void Awake()
    {
        _allyType = EAllyType.Neutrality;
    }

    /// <summary>
    /// 
    /// </summary>
    private void OnDisable()
    {
        
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter2D(Collider2D other)
    {
        
    }
}
