namespace Vulkan;

/// <summary>
/// Bitmask specifying attribute flags for a heap.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkMemoryHeapFlagBits.html">VkMemoryHeapFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum MemoryHeapFlags : uint
{
	DeviceLocal = 0x00000001,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	MultiInstance = 0x00000002,
	/// <remarks>Provided by: VK_QCOM_tile_memory_heap</remarks>
	TileMemoryQCOM = 0x00000008,
	/// <remarks>Provided by: VK_KHR_device_group_creation</remarks>
	MultiInstanceKHR = MultiInstance,
}
