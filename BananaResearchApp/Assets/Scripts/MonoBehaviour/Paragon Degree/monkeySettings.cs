using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class monkeySettings : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown dropdownMenu;
    [SerializeField] private monkeyTemplate data;
    [SerializeField] private TMP_InputField upgradePaths;
    [SerializeField] private TMP_Text cost;

    private string monkeyName, upgrade;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        upgradePaths.onEndEdit.AddListener(SetUpgradePaths);
        dropdownMenu.onValueChanged.AddListener(SetMonkey);
        
        int selectedIndex = dropdownMenu.value;
        SetMonkey(selectedIndex);
    }

    public void SetMonkey(int selectedIndex)
    {
        string dropdownValue = dropdownMenu.options[selectedIndex].text; 
        monkeyName = dropdownValue;
        data.SetMonkey(monkeyName);

        string inputUpgrade = upgradePaths.text;
        SetUpgradePaths(inputUpgrade);
    }

    public void SetUpgradePaths(string inputUpgrade)
    {
        if (!data.UpgradeIsValid(inputUpgrade)) { return; }

        upgrade = inputUpgrade;

        data.SetUpgrade(upgrade);
        cost.text = data.CalculateMonkeyCost().ToString();
    }
}
