namespace Vulkan;

/// <summary>
/// Type of index buffer indices.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkIndexType.html">VkIndexType</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum IndexType : uint
{
	UInt16 = 0,
	UInt32 = 1,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	UInt8 = 1000265000,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	NoneKHR = 1000165000,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	NoneNV = NoneKHR,
	/// <remarks>Provided by: VK_EXT_index_type_uint8</remarks>
	UInt8EXT = UInt8,
	/// <remarks>Provided by: VK_KHR_index_type_uint8</remarks>
	UInt8KHR = UInt8,
}
