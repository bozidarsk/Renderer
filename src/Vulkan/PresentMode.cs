namespace Vulkan;

/// <summary>
/// Presentation mode supported for a surface.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPresentModeKHR.html">VkPresentModeKHR</see></term>
/// <description>Provided by: VK_KHR_surface</description>
/// </item>
/// </list>
/// </remarks>
public enum PresentMode : uint
{
	ImmediateKHR = 0,
	MailboxKHR = 1,
	FifoKHR = 2,
	FifoRelaxedKHR = 3,
	/// <remarks>Provided by: VK_KHR_shared_presentable_image</remarks>
	SharedDemandRefreshKHR = 1000111000,
	/// <remarks>Provided by: VK_KHR_shared_presentable_image</remarks>
	SharedContinuousRefreshKHR = 1000111001,
	/// <remarks>Provided by: VK_KHR_present_mode_fifo_latest_ready</remarks>
	FifoLatestReadyKHR = 1000361000,
	/// <remarks>Provided by: VK_EXT_present_mode_fifo_latest_ready</remarks>
	FifoLatestReadyEXT = FifoLatestReadyKHR,
}
