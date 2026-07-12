using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Kailius.Tests
{
    /// <summary>
    /// URP culls Light2D objects with the camera culling mask (LWRP did not).
    /// A light on a culled GameObject layer renders nothing and every lit
    /// sprite goes black, so this invariant guards all build scenes.
    /// </summary>
    [TestFixture]
    public class SceneLightingTests
    {
        private static Type Light2DType()
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                var t = asm.GetType("UnityEngine.Rendering.Universal.Light2D");
                if (t != null)
                    return t;
            }

            Assert.Fail("Light2D type not found — URP package missing?");
            return null;
        }

        [Test]
        public void BuildScenes_ActiveLight2Ds_AreOnCameraVisibleLayers()
        {
            var light2D = Light2DType();
            var failures = new List<string>();

            foreach (var sceneEntry in EditorBuildSettings.scenes)
            {
                if (!sceneEntry.enabled)
                    continue;

                var scene = EditorSceneManager.OpenScene(sceneEntry.path, OpenSceneMode.Single);
                var camera = Camera.main;
                if (camera == null)
                    continue;

                foreach (var obj in UnityEngine.Object.FindObjectsByType(light2D, FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                {
                    var behaviour = (Behaviour)obj;
                    if (!behaviour.enabled)
                        continue;

                    var layer = behaviour.gameObject.layer;
                    if ((camera.cullingMask & (1 << layer)) == 0)
                        failures.Add($"{scene.name}: '{behaviour.name}' on layer {layer} ({LayerMask.LayerToName(layer)}) is culled by camera mask 0x{camera.cullingMask:X}");
                }
            }

            Assert.That(failures, Is.Empty,
                "Light2Ds culled by their scene camera (they light nothing):\n" + string.Join("\n", failures));
        }
    }
}
