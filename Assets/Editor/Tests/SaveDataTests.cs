using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// EditMode tests share the developer's real PlayerPrefs store, so every key
// the suite touches is backed up per-test and restored afterwards.
public class SaveDataTests
{
    static readonly string[] Keys =
    {
        SaveData.ScoreKey, SaveData.ScoreCoinsKey, SaveData.ScoreGemsKey,
        SaveData.ScoreStarsKey, SaveData.AttackDamageKey, SaveData.DefenseKey,
        SaveData.AudioVolumeKey,
    };

    readonly Dictionary<string, object> backup = new Dictionary<string, object>();

    [SetUp]
    public void BackupPlayerPrefs()
    {
        backup.Clear();
        foreach (var key in Keys)
        {
            if (!PlayerPrefs.HasKey(key)) continue;
            if (key == SaveData.AudioVolumeKey)
                backup[key] = PlayerPrefs.GetFloat(key);
            else
                backup[key] = PlayerPrefs.GetInt(key);
        }
    }

    [TearDown]
    public void RestorePlayerPrefs()
    {
        foreach (var key in Keys)
        {
            if (backup.TryGetValue(key, out var value))
            {
                if (value is float f) PlayerPrefs.SetFloat(key, f);
                else PlayerPrefs.SetInt(key, (int)value);
            }
            else
            {
                PlayerPrefs.DeleteKey(key);
            }
        }
        PlayerPrefs.Save();
    }

    [Test]
    public void SetInt_RoundTrips()
    {
        SaveData.SetInt(SaveData.ScoreKey, 1234);
        Assert.AreEqual(1234, SaveData.GetInt(SaveData.ScoreKey));
    }

    [Test]
    public void GetInt_MissingKey_ReturnsFallback()
    {
        PlayerPrefs.DeleteKey(SaveData.DefenseKey);
        Assert.AreEqual(7, SaveData.GetInt(SaveData.DefenseKey, 7));
    }

    [Test]
    public void SetFloat_RoundTrips()
    {
        SaveData.SetFloat(SaveData.AudioVolumeKey, 0.25f);
        Assert.AreEqual(0.25f, SaveData.GetFloat(SaveData.AudioVolumeKey), 0.0001f);
    }

    [Test]
    public void ResetProgress_ClearsProgress_KeepsAudioVolume()
    {
        SaveData.SetInt(SaveData.ScoreKey, 50);
        SaveData.SetInt(SaveData.AttackDamageKey, 160);
        SaveData.SetFloat(SaveData.AudioVolumeKey, 0.5f);

        SaveData.ResetProgress();

        Assert.AreEqual(0, SaveData.GetInt(SaveData.ScoreKey));
        Assert.AreEqual(0, SaveData.GetInt(SaveData.AttackDamageKey));
        Assert.AreEqual(0.5f, SaveData.GetFloat(SaveData.AudioVolumeKey), 0.0001f);
    }
}
