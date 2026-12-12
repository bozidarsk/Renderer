namespace Vulkan;

/// <summary>
/// Structure specifying the extended vertex input attribute description.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkVertexInputAttributeDescription2EXT.html">VkVertexInputAttributeDescription2EXT</see></term>
/// <description>Provided by: VK_EXT_vertex_input_dynamic_state, VK_EXT_shader_object</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct VertexInputAttributeDescription2
{
	public readonly StructureType Type = StructureType.VertexInputAttributeDescription2Ext;
	public readonly nint Next;
	public readonly VertexInputAttributeDescription Description;

	public VertexInputAttributeDescription2(
		nint next,
		VertexInputAttributeDescription description
	) => (this.Next, this.Description) = (next, description);
}
