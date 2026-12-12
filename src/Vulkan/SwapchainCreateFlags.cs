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
	SplitInstanceBindRegions = 0x00000001,
	Protected = 0x00000002,
	MutableFormat = 0x00000004,
	DeferredMemoryAllocation = 0x00000008,
	PresentId2 = 0x00000040,
	PresentWait2 = 0x00000080,
}
