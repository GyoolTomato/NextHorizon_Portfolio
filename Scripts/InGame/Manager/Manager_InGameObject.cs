using System;
using System.Collections.Generic;
using System.Text;
using Unity.Profiling;
using UnityEngine;

public class Manager_InGamePool : Singleton<Manager_InGamePool>
{
    static readonly ProfilerMarker _projectileSpawnMarker = new ProfilerMarker("Projectile.Spawn");
    static readonly ProfilerMarker _projectileCreateMarker = new ProfilerMarker("Projectile.Create");
    static readonly ProfilerMarker _projectileActivateMarker = new ProfilerMarker("Projectile.Activate");

    //
    readonly Dictionary<int, Stack<GameObject>> _dicCharacterPool = new Dictionary<int, Stack<GameObject>>();
    readonly Dictionary<int, Stack<GameObject>> _dicProjectilePool = new Dictionary<int, Stack<GameObject>>();
    readonly Dictionary<int, Stack<GameObject>> _dicEffectPool = new Dictionary<int, Stack<GameObject>>();


    /// <summary>
    /// 
    /// </summary>
    public void Init()
    {
        _dicCharacterPool.Clear();
        _dicProjectilePool.Clear();
        _dicEffectPool.Clear();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    GameObject CreateCharacter(int key, Vector3 pos)
    {
        //
        GameObject loadObject = Manager_Addressable.Instance.GetCharacter(key);
        if (loadObject == null)
        {
            Debug.LogError($"Character prefab not found. key : {key}");
            return null;
        }

        //
        var createObject = GameObject.Instantiate(loadObject, pos, Quaternion.identity);
        if (createObject == null)
        {
            Debug.LogError("CreateCharacters Create Fail! key : " + key);
            return null;
        }

        //
        return createObject;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    GameObject CreateProjectile(int key, Vector3 pos)
    {
        //
        GameObject loadObject = Manager_Addressable.Instance.GetProjectile(key);
        if (loadObject == null)
        {
            Debug.LogError($"Projectile prefab not found. key : {key}");
            return null;
        }

        //
        var createObject = GameObject.Instantiate(loadObject, pos, Quaternion.identity);
        if (createObject == null)
        {
            Debug.LogError("CreateProjectile Create Fail! key : " + key);
            return null;
        }

        //
        return createObject;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    GameObject CreateEffect(int key, Vector3 pos, Transform owner)
    {
        //
        GameObject loadObject = Manager_Addressable.Instance.GetEffect(key);
        if (loadObject == null)
        {
            Debug.LogError($"Effect prefab not found. key : {key}");
            return null;
        }

        //
        var createObject = GameObject.Instantiate(loadObject, pos, Quaternion.identity, owner);
        if (createObject == null)
        {
            Debug.LogError("CreateEffect Create Fail! key : " + key);
            return null;
        }

        //
        return createObject;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="pos"></param>
    /// <returns></returns>
    public GameObject SpawnCharacter(int key, Vector3 pos)
    {
        //
        GameObject temp = GetPooledObject(_dicCharacterPool, key);
        temp ??= CreateCharacter(key, pos);
        if (temp == null)
            return null;

        temp.transform.SetPositionAndRotation(pos, Quaternion.identity);
        temp.SetActive(true);

        //
        return temp;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="pos"></param>
    /// <returns></returns>
    public GameObject SpawnProjectile(int key, Vector3 pos)
    {
        using var spawnSample = _projectileSpawnMarker.Auto();

        GameObject temp = GetPooledObject(_dicProjectilePool, key);
        if (temp is null)
        {
            using (_projectileCreateMarker.Auto())
                temp = CreateProjectile(key, pos);
        }

        if (temp == null)
            return null;

        using (_projectileActivateMarker.Auto())
        {
            temp.transform.SetPositionAndRotation(pos, Quaternion.identity);
            temp.SetActive(true);
        }

        return temp;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="pos"></param>
    /// <returns></returns>
    public GameObject SpawnEffect(int key, Vector3 pos, Transform owner = null)
    {
        //
        GameObject temp = GetPooledObject(_dicEffectPool, key);
        temp ??= CreateEffect(key, pos, owner);
        if (temp == null)
            return null;

        temp.transform.SetPositionAndRotation(pos, Quaternion.identity);        
        temp.SetActive(true);        

        //
        return temp;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="gbj"></param>
    /// <returns></returns>
    public bool RemoveCharacter(int key, GameObject gbj)
    {
        return ReturnObject(_dicCharacterPool, key, gbj);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="gbj"></param>
    /// <returns></returns>
    public bool RemoveProjectile(int key, GameObject gbj)
    {
        return ReturnObject(_dicProjectilePool, key, gbj);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="gbj"></param>
    /// <returns></returns>
    public bool RemoveEffect(EEffect key, GameObject gbj)
    {
        return ReturnObject(_dicEffectPool, (int)key, gbj);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="pool"></param>
    /// <param name="key"></param>
    /// <returns></returns>
    GameObject GetPooledObject(Dictionary<int, Stack<GameObject>> pool, int key)
    {
        if (pool.TryGetValue(key, out Stack<GameObject> stack) == false)
            return null;

        while (stack.Count > 0)
        {
            GameObject pooledObject = stack.Pop();
            if (pooledObject != null)
                return pooledObject;
        }

        return null;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="pool"></param>
    /// <param name="key"></param>
    /// <param name="gbj"></param>
    /// <returns></returns>
    bool ReturnObject(Dictionary<int, Stack<GameObject>> pool, int key, GameObject gbj)
    {
        if (gbj == null || gbj.activeSelf == false)
            return false;

        gbj.SetActive(false);
        gbj.transform.SetPositionAndRotation(new Vector3(0f, -1000f, 0f), Quaternion.identity);

        if (pool.TryGetValue(key, out Stack<GameObject> stack) == false)
        {
            stack = new Stack<GameObject>();
            pool.Add(key, stack);
        }

        stack.Push(gbj);
        return true;
    }
}
