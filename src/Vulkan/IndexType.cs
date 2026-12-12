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
	UInt8 = 1000265000,
	NoneKhr = 1000165000,
	NoneNv = NoneKhr,
	UInt8Ext = UInt8,
	UInt8Khr = UInt8,
}
