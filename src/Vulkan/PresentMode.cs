namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPresentModeKHR.html">VkPresentModeKHR</see>
///  - Presentation mode supported for a surface.
/// </summary>
/// <remarks>Provided by: VK_KHR_surface</remarks>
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
