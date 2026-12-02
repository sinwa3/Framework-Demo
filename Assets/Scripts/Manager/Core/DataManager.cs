using System;
using System.IO;
using UnityEngine;

/// <summary> KDH : 게임의 로컬 세이브 데이터를 저장하고 관리한다. </summary>
public class DataManager
{
    private const string SaveFileName = "SaveData.json";

    private string SaveFilePath => Path.Combine(Application.persistentDataPath, SaveFileName);

    private SaveData _saveData;

    public bool IsSaved => File.Exists(SaveFilePath);

    #region ===== 이벤트 =====

    public event Action OnGoldChanged;

    #endregion ===== 이벤트 =====

    /// <summary> KDH : 현재 게임 데이터를 로컬 파일에 저장한다. </summary>
    public void SaveData()
    {
        string json = JsonUtility.ToJson(_saveData, true);

        CPrint.Log($"[DataManager] Save\n{json}");

        File.WriteAllText(SaveFilePath, json);
    }

    /// <summary> KDH : 로컬 파일에서 게임 데이터를 불러오거나 새로 만든다. </summary>
    public void LoadData()
    {
        // 새로하기
        if (!IsSaved)
        {
            _saveData = new SaveData();
            return;
        }

        string json = File.ReadAllText(SaveFilePath);

        CPrint.Log($"[DataManager] Load\n{json}");

        if (string.IsNullOrEmpty(json))
        {
            _saveData = new SaveData();
            return;
        }

        _saveData = JsonUtility.FromJson<SaveData>(json);

        if (_saveData == null)
        {
            _saveData = new SaveData();
        }
    }

    /// <summary> KDH : 세이버 데이터를 삭제한다. </summary>
    public void DeleteSaveData()
    {
        CPrint.Log("삭제");
        if (!IsSaved)
        {
            CPrint.Warning("[DataManager] 삭제할 데이터가 존재하지 않습니다.");
            return;
        }

        File.Delete(SaveFilePath);
    }

    #region ===== 골드 =====

    /// <summary> KDH : 골드를 추가한다. </summary>
    public void AddGold(int amount)
    {
        if (_saveData == null)
        {
            return;
        }

        if (amount <= 0)
        {
            return;
        }

        _saveData.Gold += amount;
        OnGoldChanged?.Invoke();
    }

    /// <summary> KDH : 골드를 차감할 수 있는지 확인하고 차감한다. </summary>
    public bool TrySpendGold(int amount)
    {
        if (_saveData == null)
        {
            return false;
        }

        if (amount < 0)
        {
            return false;
        }

        if (_saveData.Gold < amount)
        {
            return false;
        }

        _saveData.Gold -= amount;
        OnGoldChanged?.Invoke();

        return true;
    }

    /// <summary> KDH : 현재 소지금을 가져온다. </summary>
    public int GetCurrentGold()
    {
        return _saveData?.Gold ?? 0;
    }

    #endregion ===== 골드 =====
}
