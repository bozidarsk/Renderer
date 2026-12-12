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
	Immediate = 0,
	Mailbox = 1,
	Fifo = 2,
	FifoRelaxed = 3,
	SharedDemandRefresh = 1000111000,
	SharedContinuousRefresh = 1000111001,
	FifoLatestReadyExt = 1000361000,
}
