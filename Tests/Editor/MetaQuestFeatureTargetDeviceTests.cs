using NUnit.Framework;
using UnityEngine;
using UnityEngine.XR.OpenXR.Features.MetaQuestSupport;

namespace UnityEditor.XR.OpenXR.Tests
{
    [Category("Level.Unit")]
    [NUnit.Framework.Property("Covers", "MetaQuest")]
    [NUnit.Framework.Property("Covers", "Features")]
    class MetaQuestFeatureTargetDeviceTests
    {
        // The manifest names are the literal values that Meta's com.oculus.supportedDevices manifest entry expects,
        // written out rather than read from MetaQuestFeature.DeviceManifestName so that an accidental change to a
        // constant fails these tests.
        const string k_Quest = "quest";
        const string k_Quest2 = "quest2";
        const string k_QuestPro = "cambria";
        const string k_Quest3 = "eureka";
        const string k_Quest3S = "quest3s";
        const string k_VRGlasses = "vrglasses";

        MetaQuestFeature m_Feature;

        [SetUp]
        public void SetUp()
        {
            // A fresh instance runs OnEnable, which registers the known target devices, without touching the
            // project's own feature asset.
            m_Feature = ScriptableObject.CreateInstance<MetaQuestFeature>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Feature);
        }

        [Description("A new MetaQuestFeature lists each known device with its display name, enabled and active.")]
        [TestCase(k_Quest, "Quest")]
        [TestCase(k_Quest2, "Quest 2")]
        [TestCase(k_QuestPro, "Quest Pro")]
        [TestCase(k_Quest3, "Quest 3")]
        [TestCase(k_Quest3S, "Quest 3S")]
        [TestCase(k_VRGlasses, "Meta VR Glasses")]
        public void KnownTargetDeviceIsRegisteredEnabledAndActive(string manifestName, string visibleName)
        {
            var matches = m_Feature.targetDevices.FindAll(device => device.manifestName == manifestName);

            Assert.AreEqual(1, matches.Count, $"Expected exactly one target device with manifest name '{manifestName}'.");
            var targetDevice = matches[0];
            Assert.AreEqual(visibleName, targetDevice.visibleName);
            Assert.IsTrue(targetDevice.enabled, "Known target devices are enabled by default.");
            Assert.IsTrue(targetDevice.active, "Known target devices are active in the current editor session.");
        }
    }
}
