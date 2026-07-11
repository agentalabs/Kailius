using System.Linq;
using NUnit.Framework;
using UnityEditor;

// Level progression advances by buildIndex + 1 (Portal, Menu), so the build
// list's exact order is gameplay-critical.
public class BuildConfigTests
{
    static readonly string[] ExpectedScenes =
    {
        "Assets/Scenes/Menu.unity",
        "Assets/Scenes/Scene_1.unity",
        "Assets/Scenes/Scene_2.unity",
        "Assets/Scenes/Scene_3.unity",
        "Assets/Scenes/Scene_Final_1.unity",
    };

    [Test]
    public void BuildSceneList_MatchesExpectedOrder()
    {
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        Assert.AreEqual(ExpectedScenes, scenes);
    }

    [Test]
    public void AllBuildScenesExist()
    {
        foreach (var scene in ExpectedScenes)
            Assert.IsTrue(System.IO.File.Exists(scene), $"missing scene {scene}");
    }
}
