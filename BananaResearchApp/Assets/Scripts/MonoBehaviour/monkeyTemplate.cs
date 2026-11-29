using UnityEngine;
using System.Linq;

public class monkeyTemplate : MonoBehaviour
{
    [SerializeField] private string monkeyName;
    [SerializeField] private string monkeyUpgrade;

    private MonkeyData monkeyDataItem;
    private string monkeyType;
    private int baseCost;
    private int paragonCost;
    private int[,] refUpgradeCost = new int[3, 5];
    private int[,] adjustUpgradeCost = new int[3, 5]
    {
        {0, 0, 0, 0, 0 }, {0, 0, 0, 0, 0 }, {0, 0, 0, 0, 0 }
    };
    private int[,] actualUpgradeCost = new int[3, 5]
    {
        {0, 0, 0, 0, 0 }, {0, 0, 0, 0, 0 }, {0, 0, 0, 0, 0 }
    };

    void Start()
    {
        SetMonkey("DartMonkey");
    }
    
    public void SetMonkey(string inputName)
    {
        monkeyName = inputName;
        
        monkeyDataItem = MonkeyManager.Instance.GetMonkeyData(monkeyName);

        if (monkeyDataItem != null)
        {
            monkeyType = monkeyDataItem.monkeyType;
            baseCost = monkeyDataItem.baseCost;
            paragonCost = monkeyDataItem.paragonCost;
            refUpgradeCost[0, 0] = monkeyDataItem.upgradeCost100;
            refUpgradeCost[0, 1] = monkeyDataItem.upgradeCost200;
            refUpgradeCost[0, 2] = monkeyDataItem.upgradeCost300;
            refUpgradeCost[0, 3] = monkeyDataItem.upgradeCost400;
            refUpgradeCost[0, 4] = monkeyDataItem.upgradeCost500;
            refUpgradeCost[1, 0] = monkeyDataItem.upgradeCost010;
            refUpgradeCost[1, 1] = monkeyDataItem.upgradeCost020;
            refUpgradeCost[1, 2] = monkeyDataItem.upgradeCost030;
            refUpgradeCost[1, 3] = monkeyDataItem.upgradeCost040;
            refUpgradeCost[1, 4] = monkeyDataItem.upgradeCost050;
            refUpgradeCost[2, 0] = monkeyDataItem.upgradeCost001;
            refUpgradeCost[2, 1] = monkeyDataItem.upgradeCost002;
            refUpgradeCost[2, 2] = monkeyDataItem.upgradeCost003;
            refUpgradeCost[2, 3] = monkeyDataItem.upgradeCost004;
            refUpgradeCost[2, 4] = monkeyDataItem.upgradeCost005;
        }
    }

    public int CalculateMonkeyCost()
    {
        return baseCost + actualUpgradeCost.Cast<int>().Sum();
    }

    public void SetUpgrade(string upgrade)
    {
        if (!UpgradeIsValid(upgrade)) { return; }
        
        monkeyUpgrade = upgrade;

        ResetActualUpgradeCost();
        for (int i = 0; i < 3; i++)
        {
            int tier = upgrade[i] - '0';
            for (int j = 0; j < tier; j++)
            {
                actualUpgradeCost[i, j] = refUpgradeCost[i, j];
            }
        }
    }

    public bool UpgradeIsValid(string upgrade)
    {
        if (upgrade.Length != 3) { return false; }

        if (!upgrade.All(char.IsDigit)) { return false; }

        if (!upgrade.Contains('0')) { return false; }

        int cnt = 0;
        for (int i = 0; i < 3; i++)
        {
            if (upgrade[i] - '0' > 2) { cnt++; }
        }
        if (cnt > 1) { return false; }

        return true;
    }

    public void ResetActualUpgradeCost()
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                actualUpgradeCost[i, j] = 0;
            }
        }
    }
}
