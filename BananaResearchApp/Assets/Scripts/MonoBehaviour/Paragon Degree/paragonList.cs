using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class paragonList : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown dropdownMenu;
    private List<string> monkeyList = new List<string>();
    
    void Start()
    {
        string[] monkeys = MonkeyManager.Instance.GetAllMonkeys();
        foreach (string monkeyName in monkeys)
        {
            MonkeyData item = MonkeyManager.Instance.GetMonkeyData(monkeyName);
            if (item.paragonCost != -1)
            {
                monkeyList.Add(monkeyName);
            }
        }

        dropdownMenu.AddOptions(monkeyList);

        dropdownMenu.value = 1;
        dropdownMenu.value = 0;
    }
}
