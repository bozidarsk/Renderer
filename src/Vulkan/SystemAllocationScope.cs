namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSystemAllocationScope.html">VkSystemAllocationScope</see>
///  - Allocation scope.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public enum SystemAllocationScope : int
{
	Command = 0,
	Object = 1,
	Cache = 2,
	Device = 3,
	Instance = 4,
}
