namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceType.html">VkPhysicalDeviceType</see>
///  - Supported physical device types.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public enum PhysicalDeviceType : int
{
	Other = 0,
	IntegratedGpu = 1,
	DiscreteGpu = 2,
	VirtualGpu = 3,
	Cpu = 4,
}
