namespace Vulkan;

/// <summary>
/// Structure specifying a specialization map entry.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSpecializationMapEntry.html">VkSpecializationMapEntry</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct SpecializationMapEntry
{
	public readonly uint ConstantID;
	public readonly uint Offset;
	public readonly nuint Size;

	public SpecializationMapEntry(uint constantID, uint offset, nuint size) => (this.ConstantID, this.Offset, this.Size) = (constantID, offset, size);
}
