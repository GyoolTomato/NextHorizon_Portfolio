using System;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;

public class _114_Effect
{
    public class Values
    {
        public int key { private set; get; }
        public EEffect type { private set; get; }

        [JsonConstructor]
        public Values(int key,EEffect type)
        {
            this.key = key;
            this.type = type;
        }
    }

    public static _114_Effect.Values GetItem(int key)
    {
        if (Data.TableDataLoader.Instance._dic_114_Effect.ContainsKey(key))
            return Data.TableDataLoader.Instance._dic_114_Effect[key];
        else
            return null;
    }


    public static List<_114_Effect.Values> GetList()
    {
        return Data.TableDataLoader.Instance._list_114_Effect;
    }
}