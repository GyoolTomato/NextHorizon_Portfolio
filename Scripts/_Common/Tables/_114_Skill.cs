using System;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;

public class _114_Skill
{
    public class Values
    {
        public int key { private set; get; }
        public float speed { private set; get; }
        public float lifeTime { private set; get; }

        [JsonConstructor]
        public Values(int key,float speed,float lifeTime)
        {
            this.key = key;
            this.speed = speed;
            this.lifeTime = lifeTime;
        }
    }

    public static _114_Skill.Values GetItem(int key)
    {
        if (Data.TableDataLoader.Instance._dic_114_Skill.ContainsKey(key))
            return Data.TableDataLoader.Instance._dic_114_Skill[key];
        else
            return null;
    }


    public static List<_114_Skill.Values> GetList()
    {
        return Data.TableDataLoader.Instance._list_114_Skill;
    }
}