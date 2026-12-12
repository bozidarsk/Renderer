namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkIndexType.html">VkIndexType</see>
///  - Type of index buffer indices.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public enum IndexType : uint
{
	UInt16 = 0,
	UInt32 = 1,
	UInt8 = 1000265000,
	NoneKhr = 1000165000,
	NoneNv = NoneKhr,
	UInt8Ext = UInt8,
	UInt8Khr = UInt8,
}
