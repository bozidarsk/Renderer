namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSpecializationMapEntry.html">VkSpecializationMapEntry</see>
///  - Structure specifying a specialization map entry.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct SpecializationMapEntry
{
	public readonly uint ConstantID;
	public readonly uint Offset;
	public readonly nuint Size;

	public SpecializationMapEntry(uint constantID, uint offset, nuint size) => (this.ConstantID, this.Offset, this.Size) = (constantID, offset, size);
}
