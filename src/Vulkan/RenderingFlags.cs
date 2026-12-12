namespace Vulkan;

/// <summary>
/// Bitmask specifying additional properties of a dynamic render pass instance.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkRenderingFlagBits.html">VkRenderingFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_3</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkRenderingFlagBitsKHR.html">VkRenderingFlagBitsKHR</see></term>
/// <description>Provided by: VK_KHR_dynamic_rendering</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum RenderingFlags : uint
{
	ContentsSecondaryCommandBuffers = 0x00000001,
	Suspending = 0x00000002,
	Resuming = 0x00000004,
	EnableLegacyDitheringExt = 0x00000008,
	ContentsInlineKhr = 0x00000010,
	PerLayerFragmentDensityValve = 0x00000020,
	FragmentRegionExt = 0x00000040,
	CustomResolveExt = 0x00000080,
	LocalReadConcurrentAccessControlKhr = 0x00000100,
	ContentsSecondaryCommandBuffersKhr = ContentsSecondaryCommandBuffers,
	SuspendingKhr = Suspending,
	ResumingKhr = Resuming,
	ContentsInlineExt = ContentsInlineKhr,
}
