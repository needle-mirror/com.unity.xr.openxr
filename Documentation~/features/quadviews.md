---
uid: openxr-quad-views
---

# Quad views

Reduce GPU rendering time by rendering a full-resolution inset and a lower-resolution peripheral view for each eye.

Quad views is a foveation method that renders two views per eye at different resolutions. One view renders the whole scene at a lower resolution. The other view renders a smaller area near the middle of the display at full resolution. Because Unity renders the periphery of the user's field of view at a lower resolution, rendering the scene takes less GPU time. At the same time, the full-resolution inset where the user is most likely to focus their attention maintains perceived visual quality.

Use quad views to reduce GPU rendering time when the GPU is the main performance bottleneck of your application. Quad views uses a different rendering approach from the other foveation methods, and not every device supports it. To decide which method suits your project, refer to [Compare quad views with other foveation methods](#compare-quad-views-and-foveated-rendering). To enable quad views in your project, refer to [Enable quad views](#enable-xr-quad-views).

## Prerequisites

To use quad views, your project needs the following:

* Unity 6.5 or later.
* OpenXR Plug-in 1.17 or later.
* The Android build target.
* The Universal Render Pipeline (URP) or a custom Scriptable Render Pipeline. Quad views doesn't support the Built-In Render Pipeline.
* A device whose OpenXR runtime supports quad views.

Quad views doesn't support the Android XR build profile.

> [!NOTE]
> If you use a custom Scriptable Render Pipeline, it must handle two [`XRRenderPass`](https://docs.unity3d.com/ScriptReference/XR.XRDisplaySubsystem.XRRenderPass.html) calls and render correctly to each view.

## Enable quad views {#enable-xr-quad-views}

To enable quad views:

1. Go to **Edit** > **Project Settings** > **XR Plug-in Management** > **OpenXR**, and select the **Android** tab.
2. Set **Render Mode** to **Single Pass Instanced \ Multi-view**. Quad views doesn't support **Multi-pass**.

   ![The OpenXR page of the Project Settings window on the Android tab, with Render Mode set to Single Pass Instanced \ Multi-view.](../images/quad-views-project-settings.png)<br/>*Select the **Android** tab, and set **Render Mode**.*

3. Under **OpenXR Feature Groups**, select **All Features**, and enable **Foveated Rendering**.
4. Select the gear icon next to **Foveated Rendering**.
5. In the **Foveated Rendering** settings window, set **Foveated Rendering Method** to **Quad Views**.

   ![The All Features list with Foveated Rendering enabled, and the Foveated Rendering settings window with Foveated Rendering Method set to Quad Views.](../images/quad-views-foveated-rendering-settings.png)<br/>*Enable **Foveated Rendering**, then open its settings to select **Quad Views**.*

When the device's OpenXR runtime supports quad views, your application uses quad views at runtime. If the runtime doesn't support quad views, your application renders standard stereo views instead. On Meta Quest devices, these stereo views don't use foveated rendering. To check which view configuration your application uses, look for the configuration marked `(Selected)` in the [diagnostic log](xref:openxr-manual#troubleshooting).

When you build with the **Meta Quest Support** feature enabled, Unity adds `com.oculus.feature.QUAD_VIEWS` to your application's Android manifest as a required feature. You don't need to change the Android manifest yourself.

> [!NOTE]
> You can use quad views without eye tracking. To use quad views without gaze-based foveated rendering, disable **Use Eye Tracking** in the **Foveated Rendering** settings window. For more information, refer to [Configure gaze-based foveated rendering](xref:openxr-foveated-rendering-gaze-based).

> [!NOTE]
> The device's OpenXR runtime determines the size and position of each view, and recommends a resolution for each view. No settings or runtime APIs control the size or position of the views.

## Use post-processing with quad views

Quad views is compatible with [on-tile post-processing](https://docs.unity3d.com/Manual/on-tile-post-processing.html) effects, the recommended post-processing approach for untethered XR devices. Post-processing effects that aren't in the list of [supported post-processing techniques](https://docs.unity3d.com/Manual/on-tile-post-processing.html#supported-post-processing-techniques) can cause visual artifacts or decrease performance. For more information about post-processing for untethered devices in URP, refer to [Optimize for untethered XR devices in URP](xref:urp-xr-untethered-device-optimization#use-on-tile-post-processing).

## Compare quad views with other foveation methods {#compare-quad-views-and-foveated-rendering}

Quad views and the other [foveation methods](xref:openxr-foveated-rendering) all render a central part of the user's field of view at a higher resolution than the periphery. They use different rendering techniques, so one method might be more appropriate or perform better in your project than another.

Quad views uses more CPU time than the other methods. With **Single Pass Instanced \ Multi-view**, the renderer performs two render passes, each rendering two views, instead of one render pass.

In URP, the periphery pass draws a near-depth occluder over the central inset area before the main opaque geometry pass, skipping redundant rendering that the high-resolution inner pass would overwrite. This is supported in Deferred and Deferred+ (Unity 6.7 and later) and Forward and Forward+ (Unity 7.0 and later), and is skipped when SpaceWarp is enabled. Custom Scriptable Render Pipelines don't get this optimization unless they implement the same technique.

Consider quad views in the following cases:

* You use post-processing effects that the other foveation methods don't support.
* The GPU is the main performance bottleneck of your application (GPU-bound).

Consider another foveation method when the CPU is the main performance bottleneck of your application (CPU-bound).

Benchmark your application to confirm which method performs better for your content, configuration, and target devices.

## Additional resources

* [Foveated rendering in OpenXR](xref:openxr-foveated-rendering)
* [Configure gaze-based foveated rendering](xref:openxr-foveated-rendering-gaze-based)
* [On-tile post-processing in URP](https://docs.unity3d.com/Manual/on-tile-post-processing.html) (Unity Manual)
* [Optimize for untethered XR devices in URP](xref:urp-xr-untethered-device-optimization) (Unity Manual)
