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
	/// <remarks>Provided by: VK_EXT_legacy_dithering with (VK_KHR_dynamic_rendering or VK_VERSION_1_3) and (VK_VERSION_1_4 or VK_KHR_extended_flags or VK_KHR_maintenance5)</remarks>
	EnableLegacyDitheringEXT = 0x00000008,
	/// <remarks>Provided by: VK_KHR_maintenance7</remarks>
	ContentsInlineKHR = 0x00000010,
	/// <remarks>Provided by: VK_VALVE_fragment_density_map_layered</remarks>
	PerLayerFragmentDensityVALVE = 0x00000020,
	/// <remarks>Provided by: VK_EXT_custom_resolve with VK_KHR_dynamic_rendering or VK_VERSION_1_3</remarks>
	FragmentRegionEXT = 0x00000040,
	/// <remarks>Provided by: VK_EXT_custom_resolve with VK_KHR_dynamic_rendering or VK_VERSION_1_3</remarks>
	CustomResolveEXT = 0x00000080,
	/// <remarks>Provided by: VK_KHR_maintenance10 with (VK_VERSION_1_4 or VK_KHR_dynamic_rendering_local_read) and (VK_VERSION_1_3 or VK_KHR_dynamic_rendering)</remarks>
	LocalReadConcurrentAccessControlKHR = 0x00000100,
	/// <remarks>Provided by: VK_KHR_dynamic_rendering</remarks>
	ContentsSecondaryCommandBuffersKHR = ContentsSecondaryCommandBuffers,
	/// <remarks>Provided by: VK_KHR_dynamic_rendering</remarks>
	SuspendingKHR = Suspending,
	/// <remarks>Provided by: VK_KHR_dynamic_rendering</remarks>
	ResumingKHR = Resuming,
	/// <remarks>Provided by: VK_EXT_nested_command_buffer</remarks>
	ContentsInlineEXT = ContentsInlineKHR,
}
