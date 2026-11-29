using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class MonkeyManager : MonoBehaviour
{
    public static MonkeyManager Instance { get; private set; }

    [SerializeField] private TextAsset monkeyJSONFile;
    private Dictionary<string, MonkeyData> allMonkeyData;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        LoadMonkeyData();
    }

    private void LoadMonkeyData()
    {
        allMonkeyData = new Dictionary<string, MonkeyData>();

        if (monkeyJSONFile == null)
        {
            return;
        }

        MonkeyDataWrapper wrapper = JsonUtility.FromJson<MonkeyDataWrapper>(monkeyJSONFile.text);

        foreach (MonkeyData item in wrapper.monkeys)
        {
            allMonkeyData[item.monkeyName] = item;
        }
    }

    public MonkeyData GetMonkeyData(string monkeyName)
    {
        if (allMonkeyData.TryGetValue(monkeyName, out MonkeyData item))
        {
            return item;
        }

        return null;
    }

    public string[] GetAllMonkeys()
    {
        return allMonkeyData.Keys.ToArray();
    }
}
