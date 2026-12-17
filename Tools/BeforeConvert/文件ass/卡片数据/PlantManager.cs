using UnityEngine;
using System.Collections.Generic;
using System;

[Serializable]
public class PlantInfo
{
    public string id;
    public string name;
    public string description;
}

[Serializable]
public class PlantDataList
{
    public List<PlantInfo> plants;
}
