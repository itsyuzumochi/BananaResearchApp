using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MonkeyData
{
    public string monkeyName;
    public string monkeyType;
    public int baseCost;
    public int paragonCost;
    public int upgradeCost100;
    public int upgradeCost200;
    public int upgradeCost300;
    public int upgradeCost400;
    public int upgradeCost500;
    public int upgradeCost010;
    public int upgradeCost020;
    public int upgradeCost030;
    public int upgradeCost040;
    public int upgradeCost050;
    public int upgradeCost001;
    public int upgradeCost002;
    public int upgradeCost003;
    public int upgradeCost004;
    public int upgradeCost005;
}

[System.Serializable]
public class MonkeyDataWrapper
{
    public List<MonkeyData> monkeys;
}