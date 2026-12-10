#if XR_COMPOSITION_LAYERS_1_0_0_OR_NEWER
using NUnit.Framework;
using Unity.XR.CompositionLayers.Extensions;
using UnityEngine;
using UnityEngine.XR.OpenXR.CompositionLayers;
using TextureDimension = UnityEngine.Rendering.TextureDimension;
using GraphicsFormat = UnityEngine.Experimental.Rendering.GraphicsFormat;

namespace UnityEditor.XR.OpenXR.CompositionLayers.Tests
{
    // Tests for <see cref="OpenXRLayerUtility.ValidateStereoPropertiesForTexture"/>, which checks that the left and
    // right eye textures of a stereo composition layer share the properties a single stereo swapchain requires.
    [Category("Level.Unit")]
    [NUnit.Framework.Property("Covers", "CompositionLayers")]
    internal class StereoTextureValidationTests
    {
        const int k_Size = 64;
        const GraphicsFormat k_Format = GraphicsFormat.R8G8B8A8_UNorm;

        readonly CompositionLayerTestHelpers m_Helpers = new CompositionLayerTestHelpers();

        [TearDown]
        public void TearDown() => m_Helpers.Cleanup();

        TexturesExtension CreateTexturesExtension(Texture leftTexture, Texture rightTexture,
            TexturesExtension.TargetEyeEnum targetEye = TexturesExtension.TargetEyeEnum.Individual)
        {
            var gameObject = m_Helpers.CreateInactiveGameObject(nameof(StereoTextureValidationTests));

            var texturesExtension = gameObject.AddComponent<TexturesExtension>();
            texturesExtension.TargetEye = targetEye;
            texturesExtension.LeftTexture = leftTexture;
            texturesExtension.RightTexture = rightTexture;
            return texturesExtension;
        }

        [Test]
        [Description("Left and right Texture2D eyes with identical width, height, dimension and " +
                     "mip count pass stereo validation.")]
        public void MatchingTexture2D_IsValid()
        {
            var leftTexture = m_Helpers.CreateTexture2D(k_Size, k_Size, k_Format);
            var rightTexture = m_Helpers.CreateTexture2D(k_Size, k_Size, k_Format);

            var texturesExtension = CreateTexturesExtension(leftTexture, rightTexture);

            Assert.IsTrue(OpenXRLayerUtility.ValidateStereoPropertiesForTexture(texturesExtension));
        }

        [Test]
        [Description("Left and right multisampled RenderTexture eyes with matching properties " +
                     "pass stereo validation.")]
        public void MatchingRenderTexture_IsValid()
        {
            var leftTexture = m_Helpers.CreateRenderTexture(k_Size, k_Size, k_Format, msaaSamples: 4);
            var rightTexture = m_Helpers.CreateRenderTexture(k_Size, k_Size, k_Format, msaaSamples: 4);

            var texturesExtension = CreateTexturesExtension(leftTexture, rightTexture);

            Assert.IsTrue(OpenXRLayerUtility.ValidateStereoPropertiesForTexture(texturesExtension));
        }

        [Test]
        [Description("A Texture2D left eye paired with a RenderTexture right eye passes stereo " +
                     "validation when their size, dimension and mip count match, so the texture " +
                     "type and MSAA sample count are not compared.")]
        public void MatchingMixedTextureTypes_IsValid()
        {
            var leftTexture = m_Helpers.CreateTexture2D(k_Size, k_Size, k_Format);
            var rightTexture = m_Helpers.CreateRenderTexture(k_Size, k_Size, k_Format, msaaSamples: 4);

            var texturesExtension = CreateTexturesExtension(leftTexture, rightTexture);

            Assert.IsTrue(OpenXRLayerUtility.ValidateStereoPropertiesForTexture(texturesExtension));
        }

        [TestCase(k_Size / 2, k_Size, TestName = "WidthMismatch_IsInvalid")]
        [TestCase(k_Size, k_Size / 2, TestName = "HeightMismatch_IsInvalid")]
        [Description("Left and right eye textures that differ in width or height fail stereo " +
                     "validation.")]
        public void SizeMismatch_IsInvalid(int rightWidth, int rightHeight)
        {
            var leftTexture = m_Helpers.CreateTexture2D(k_Size, k_Size, k_Format);
            var rightTexture = m_Helpers.CreateTexture2D(rightWidth, rightHeight, k_Format);

            var texturesExtension = CreateTexturesExtension(leftTexture, rightTexture);

            Assert.IsFalse(OpenXRLayerUtility.ValidateStereoPropertiesForTexture(texturesExtension));
        }

        [Test]
        [Description("A single-mip left eye paired with a three-mip right eye of the same size fails " +
                     "stereo validation.")]
        public void MipCountMismatch_IsInvalid()
        {
            var leftTexture = m_Helpers.CreateTexture2D(k_Size, k_Size, k_Format, mipCount: 1);
            var rightTexture = m_Helpers.CreateTexture2D(k_Size, k_Size, k_Format, mipCount: 3);

            var texturesExtension = CreateTexturesExtension(leftTexture, rightTexture);

            Assert.IsFalse(OpenXRLayerUtility.ValidateStereoPropertiesForTexture(texturesExtension));
        }

        [Test]
        [Description("A Tex2D left eye paired with a Tex2DArray right eye of the same size fails " +
                     "stereo validation.")]
        public void DimensionMismatch_IsInvalid()
        {
            var leftTexture = m_Helpers.CreateTexture2D(k_Size, k_Size, k_Format);
            var rightTexture = m_Helpers.CreateRenderTexture(k_Size, k_Size, k_Format,
                dimension: TextureDimension.Tex2DArray, slices: 2);

            var texturesExtension = CreateTexturesExtension(leftTexture, rightTexture);

            Assert.IsFalse(OpenXRLayerUtility.ValidateStereoPropertiesForTexture(texturesExtension));
        }

        [Test]
        [Description("A textures extension whose target eye is not Individual does not request " +
                     "stereo, so validation fails even when both eye textures match.")]
        public void NonIndividualTargetEye_IsInvalid()
        {
            var leftTexture = m_Helpers.CreateTexture2D(k_Size, k_Size, k_Format);
            var rightTexture = m_Helpers.CreateTexture2D(k_Size, k_Size, k_Format);

            var texturesExtension = CreateTexturesExtension(leftTexture, rightTexture,
                TexturesExtension.TargetEyeEnum.Both);

            Assert.IsFalse(OpenXRLayerUtility.ValidateStereoPropertiesForTexture(texturesExtension));
        }

        [Test]
        [Description("Stereo validation fails without throwing when the right eye texture is null.")]
        public void MissingRightTexture_IsInvalid()
        {
            var leftTexture = m_Helpers.CreateTexture2D(k_Size, k_Size, k_Format);

            var texturesExtension = CreateTexturesExtension(leftTexture, null);

            Assert.IsFalse(OpenXRLayerUtility.ValidateStereoPropertiesForTexture(texturesExtension));
        }

        [Test]
        [Description("Stereo validation fails without throwing when the left eye texture is null.")]
        public void MissingLeftTexture_IsInvalid()
        {
            var rightTexture = m_Helpers.CreateTexture2D(k_Size, k_Size, k_Format);

            var texturesExtension = CreateTexturesExtension(null, rightTexture);

            Assert.IsFalse(OpenXRLayerUtility.ValidateStereoPropertiesForTexture(texturesExtension));
        }

        [Test]
        [Description("Stereo validation fails without throwing when the textures extension itself is null.")]
        public void NullTexturesExtension_IsInvalid()
        {
            Assert.IsFalse(OpenXRLayerUtility.ValidateStereoPropertiesForTexture(null));
        }
    }
}
#endif
