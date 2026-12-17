namespace Vulkan;

/// <summary>
/// Bitmask controlling swapchain creation.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSwapchainCreateFlagBitsKHR.html">VkSwapchainCreateFlagBitsKHR</see></term>
/// <description>Provided by: VK_KHR_swapchain</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum SwapchainCreateFlags : uint
{
	/// <remarks>Provided by: VK_VERSION_1_1 with VK_KHR_swapchain, VK_KHR_device_group with VK_KHR_swapchain</remarks>
	SplitInstanceBindRegionsKHR = 0x00000001,
	/// <remarks>Provided by: VK_VERSION_1_1 with VK_KHR_swapchain</remarks>
	ProtectedKHR = 0x00000002,
	/// <remarks>Provided by: VK_KHR_swapchain_mutable_format</remarks>
	MutableFormatKHR = 0x00000004,
	/// <remarks>Provided by: VK_EXT_present_timing</remarks>
	PresentTimingEXT = 0x00000200,
	/// <remarks>Provided by: VK_KHR_present_id2</remarks>
	PresentId2KHR = 0x00000040,
	/// <remarks>Provided by: VK_KHR_present_wait2</remarks>
	PresentWait2KHR = 0x00000080,
	/// <remarks>Provided by: VK_KHR_swapchain_maintenance1</remarks>
	DeferredMemoryAllocationKHR = 0x00000008,
	/// <remarks>Provided by: VK_EXT_multisampled_render_to_swapchain</remarks>
	MultisampledRenderToSingleSampledEXT = 0x00000100,
	/// <remarks>Provided by: VK_EXT_swapchain_maintenance1</remarks>
	DeferredMemoryAllocationEXT = DeferredMemoryAllocationKHR,
}
