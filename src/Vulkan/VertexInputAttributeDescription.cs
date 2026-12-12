namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkVertexInputAttributeDescription.html">VkVertexInputAttributeDescription</see>
///  - Structure specifying vertex input attribute description.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct VertexInputAttributeDescription
{
	public readonly uint Location;
	public readonly uint Binding;
	public readonly Format Format;
	public readonly uint Offset;

	public VertexInputAttributeDescription(uint location, uint binding, Format format, uint offset) =>
		(this.Location, this.Binding, this.Format, this.Offset) = (location, binding, format, offset)
	;
}
