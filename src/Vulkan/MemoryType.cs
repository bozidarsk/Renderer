namespace Vulkan;

/// <summary>
/// Structure specifying memory type.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkMemoryType.html">VkMemoryType</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct MemoryType
{
	public readonly MemoryProperty Properties;
	public readonly uint HeapIndex;
}
