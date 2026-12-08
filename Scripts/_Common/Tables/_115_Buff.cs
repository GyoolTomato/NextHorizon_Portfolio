using System;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;

public class _115_Buff
{
    public class Values
    {
        public int key { private set; get; }
        public int name { private set; get; }
        public int desc { private set; get; }
        public string icon { private set; get; }
        public EBuffType type { private set; get; }
        public EBuffType[] subType { private set; get; }

        [JsonConstructor]
        public Values(int key,int name,int desc,string icon,EBuffType type,EBuffType[] subType)
        {
            this.key = key;
            this.name = name;
            this.desc = desc;
            this.icon = icon;
            this.type = type;
            this.subType = subType;
        }
    }

    public static _115_Buff.Values GetItem(int key)
    {
        if (Data.TableDataLoader.Instance._dic_115_Buff.ContainsKey(key))
            return Data.TableDataLoader.Instance._dic_115_Buff[key];
        else
            return null;
    }


    public static List<_115_Buff.Values> GetList()
    {
        return Data.TableDataLoader.Instance._list_115_Buff;
    }
}