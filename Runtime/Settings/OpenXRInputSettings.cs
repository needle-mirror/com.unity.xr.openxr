using System;
using System.Runtime.InteropServices;

namespace UnityEngine.XR.OpenXR
{
    public partial class OpenXRSettings
    {
        /// <summary>
        /// Input updates during which the unextrapolated poses of pose actions are sampled.
        /// </summary>
        /// <remarks>
        /// The unextrapolated pose is only sampled for pose actions that specifically opted-in to sampling
        /// at a second time.
        /// </remarks>
        /// <seealso cref="OpenXRSettings.unextrapolatedPoseMode"/>
        public enum UnextrapolatedPoseMode
        {
            /// <summary>
            /// Never sample the unextrapolated pose.
            /// </summary>
            None = 0,

            /// <summary>
            /// Sample the unextrapolated pose during the input update that happens before the frame update.
            /// </summary>
            Update,

            /// <summary>
            /// Sample the unextrapolated pose during the input update that happens just before rendering.
            /// </summary>
            BeforeRender,

            /// <summary>
            /// Sample the unextrapolated pose during both the update and before render input updates.
            /// </summary>
            UpdateAndBeforeRender,
        }

        [SerializeField]
        [Tooltip("Choose the input updates during which the unextrapolated poses of pose actions are sampled.")]
        // ReSharper disable once InconsistentNaming -- Follows pattern of all other serialized fields in OpenXRSettings for consistency
        UnextrapolatedPoseMode m_unextrapolatedPoseMode = UnextrapolatedPoseMode.None;

        /// <summary>
        /// Input updates during which the unextrapolated poses of pose actions are sampled.
        /// </summary>
        /// <remarks>
        /// You can change this value at runtime. The new value applies from the next input update.
        /// A value set while OpenXR is running is not saved to the settings, and is replaced by the configured value
        /// when the OpenXR loader initializes again.
        /// </remarks>
        /// <seealso cref="UnextrapolatedPoseMode"/>
        public UnextrapolatedPoseMode unextrapolatedPoseMode
        {
            get
            {
                if (OpenXRLoaderBase.Instance != null)
                    return Internal_GetUnextrapolatedPoseMode();

                return m_unextrapolatedPoseMode;
            }
            set
            {
                if (OpenXRLoaderBase.Instance != null)
                    Internal_SetUnextrapolatedPoseMode(value);
                else
                    SetSerializedField(ref m_unextrapolatedPoseMode, value);
            }
        }

        void ApplyInputSettings()
        {
            Internal_SetUnextrapolatedPoseMode(m_unextrapolatedPoseMode);
        }

        void LogInputSettings(ulong diagnosticsSectionHandle)
        {
            DiagnosticReport.AddSectionEntry(diagnosticsSectionHandle, "Unextrapolated Pose Mode", $"{m_unextrapolatedPoseMode}");
        }

        [DllImport(LibraryName, EntryPoint = "NativeConfig_SetUnextrapolatedPoseMode")]
        static extern void Internal_SetUnextrapolatedPoseMode(UnextrapolatedPoseMode mode);

        [DllImport(LibraryName, EntryPoint = "NativeConfig_GetUnextrapolatedPoseMode")]
        static extern UnextrapolatedPoseMode Internal_GetUnextrapolatedPoseMode();
    }
}
