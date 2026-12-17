using System.Runtime.CompilerServices;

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
public readonly struct VertexInputAttributeDescription2 : IChainable
{
	public readonly StructureType Type = StructureType.VertexInputAttributeDescription2EXT;
	public readonly nint Next;
	public readonly VertexInputAttributeDescription Description;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public VertexInputAttributeDescription2(
		VertexInputAttributeDescription description
	)
	{
		this.Description = description;
	}
}
