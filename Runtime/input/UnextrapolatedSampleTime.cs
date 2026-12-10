namespace UnityEngine.XR.OpenXR.Input
{
    /// <summary>
    /// The time at which the OpenXR runtime was last asked to locate the unextrapolated pose controls.
    /// </summary>
    /// <remarks>
    /// Obtain a value with <see cref="OpenXRInput.TryGetUnextrapolatedSampleTime"/>.
    /// </remarks>
    public readonly struct UnextrapolatedSampleTime
    {
        /// <summary>
        /// The sample time as an OpenXR <c>XrTime</c>, in nanoseconds, in the time domain of the OpenXR runtime.
        /// </summary>
        /// <remarks>
        /// See also https://registry.khronos.org/OpenXR/specs/1.1/html/xrspec.html#fundamentals-time in the OpenXR Specification.
        /// </remarks>
        public long xrTime { get; }

        internal UnextrapolatedSampleTime(long xrTime)
        {
            this.xrTime = xrTime;
        }
    }
}
