using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Gameplay code resolves objects through tags, layers, and sorting layers at
// runtime; a missing entry fails silently in the editor and breaks on device.
public class ProjectInvariantTests
{
    static readonly string[] RequiredTags =
    {
        "Ground", "ReSpawn", "Water", "Coins", "Gems", "Stars", "Enemies",
        "Boss", "Chest", "Heart", "Sword", "Shield", "Patrols", "Instructor",
    };

    static readonly (int index, string name)[] RequiredLayers =
    {
        (8, "Background"), (9, "Ground"), (10, "Player"),
        (11, "Camera"), (12, "Enemies"), (13, "Patrols"),
    };

    [Test]
    public void RequiredTags_AreDefined()
    {
        var tags = UnityEditorInternal.InternalEditorUtility.tags;
        foreach (var tag in RequiredTags)
            Assert.Contains(tag, tags, $"missing tag {tag}");
    }

    [Test]
    public void RequiredLayers_AreDefined()
    {
        foreach (var (index, name) in RequiredLayers)
            Assert.AreEqual(name, LayerMask.LayerToName(index), $"layer {index}");
    }

    [Test]
    public void RequiredSortingLayers_AreDefined()
    {
        var names = SortingLayer.layers.Select(l => l.name).ToArray();
        Assert.Contains("ZonasOscuras", names);
        Assert.Contains("Tile", names);
    }
}
