namespace Vulkan;

/// <summary>
/// Bitmask specifying properties for a memory type.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkMemoryPropertyFlagBits.html">VkMemoryPropertyFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum MemoryProperty : uint
{
	DeviceLocal = 0x00000001,
	HostVisible = 0x00000002,
	HostCoherent = 0x00000004,
	HostCached = 0x00000008,
	LazilyAllocated = 0x00000010,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	Protected = 0x00000020,
	/// <remarks>Provided by: VK_AMD_device_coherent_memory</remarks>
	DeviceCoherentAMD = 0x00000040,
	/// <remarks>Provided by: VK_AMD_device_coherent_memory</remarks>
	DeviceUncachedAMD = 0x00000080,
	/// <remarks>Provided by: VK_NV_external_memory_rdma</remarks>
	RdmaCapableNV = 0x00000100,
}
