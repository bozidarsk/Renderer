namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkMemoryType.html">VkMemoryType</see>
///  - Structure specifying memory type.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct MemoryType
{
	public readonly MemoryProperty Properties;
	public readonly uint HeapIndex;
}
