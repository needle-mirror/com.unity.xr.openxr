> [!NOTE]
> Each control with the `Unextrapolated` suffix reads the same OpenXR path as the pose control listed in the row above it. Both controls use the same OpenXR action and differ only in when Unity locates the pose: the pose control is located at the predicted display time of the frame, while the unextrapolated pose control is located at the time input was sampled. To learn more, refer to [Unextrapolated poses](xref:openxr-input#unextrapolated-poses).
>
> Unity doesn't sample unextrapolated poses by default, so these controls report an untracked pose until you set the **Unextrapolated Pose Mode** in the OpenXR project settings. To learn more, refer to [Set the unextrapolated pose mode](xref:openxr-project-config#unextrapolated-pose-mode).
>
> Unextrapolated poses also require the OpenXR runtime to support a time conversion extension for the platform. To learn more, refer to [Runtime requirements](xref:openxr-input#unextrapolated-poses-requirements).
