#if XR_COMPOSITION_LAYERS_1_0_0_OR_NEWER
using System;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.XR.OpenXR.CompositionLayers;

namespace UnityEditor.XR.OpenXR.CompositionLayers.Tests
{
    // Off Android the native plugin never has a surface object, so GetLayerAndroidSurfaceObject always takes its
    // failure branch in the Editor.
    [Category("Level.Unit")]
    [NUnit.Framework.Property("Covers", "CompositionLayers")]
    internal class AndroidSurfaceFailureLogTests
    {
        const int k_LayerId = 4242;

        static readonly Regex k_FailureMessage = new Regex($"Failed to get Android Surface Object for layer with id {k_LayerId}\\.");

        static readonly TestCaseData[] k_ResetCases =
        {
            new TestCaseData((Action)OpenXRLayerUtility.ClearRenderTextureCache).SetName("ClearRenderTextureCache_LogsAgain"),
            new TestCaseData((Action)(() => OpenXRLayerUtility.ForgetAndroidSurfaceFailure(k_LayerId))).SetName("ForgetAndroidSurfaceFailure_LogsAgain"),
        };

        [SetUp]
        public void SetUp() => OpenXRLayerUtility.ClearRenderTextureCache();

        [TearDown]
        public void TearDown() => OpenXRLayerUtility.ClearRenderTextureCache();

        [Test]
        [Description("Repeated failures for the same layer id log a single error instead of one per call.")]
        public void RepeatedFailure_LogsOnce()
        {
            LogAssert.Expect(LogType.Error, k_FailureMessage);

            Assert.AreEqual(IntPtr.Zero, OpenXRLayerUtility.GetLayerAndroidSurfaceObject(k_LayerId));
            Assert.AreEqual(IntPtr.Zero, OpenXRLayerUtility.GetLayerAndroidSurfaceObject(k_LayerId));

            LogAssert.NoUnexpectedReceived();
        }

        [TestCaseSource(nameof(k_ResetCases))]
        [Description("After the provider stops or the layer is removed, a failure for a reused layer id logs again.")]
        public void FailureAfterReset_LogsAgain(Action reset)
        {
            LogAssert.Expect(LogType.Error, k_FailureMessage);
            Assert.AreEqual(IntPtr.Zero, OpenXRLayerUtility.GetLayerAndroidSurfaceObject(k_LayerId));

            reset();

            LogAssert.Expect(LogType.Error, k_FailureMessage);
            Assert.AreEqual(IntPtr.Zero, OpenXRLayerUtility.GetLayerAndroidSurfaceObject(k_LayerId));

            LogAssert.NoUnexpectedReceived();
        }
    }
}
#endif
