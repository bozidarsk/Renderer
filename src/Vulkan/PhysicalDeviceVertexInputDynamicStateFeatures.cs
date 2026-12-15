namespace Vulkan;

/// <summary>
/// Structure describing whether the dynamic vertex input state can be used.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceVertexInputDynamicStateFeaturesEXT.html">VkPhysicalDeviceVertexInputDynamicStateFeaturesEXT</see></term>
/// <description>Provided by: VK_EXT_vertex_input_dynamic_state</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct PhysicalDeviceVertexInputDynamicStateFeatures
{
	public readonly StructureType Type = StructureType.PhysicalDeviceVertexInputDynamicStateFeaturesEXT;
	public readonly nint Next;
	public readonly bool32 VertexInputDynamicState;

	public PhysicalDeviceVertexInputDynamicStateFeatures(nint next, bool vertexInputDynamicState) =>
		(this.Next, this.VertexInputDynamicState) = (next, vertexInputDynamicState)
	;
}
