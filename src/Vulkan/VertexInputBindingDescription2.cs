using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying the extended vertex input binding description.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkVertexInputBindingDescription2EXT.html">VkVertexInputBindingDescription2EXT</see></term>
/// <description>Provided by: VK_EXT_vertex_input_dynamic_state, VK_EXT_shader_object</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct VertexInputBindingDescription2 : IChainable
{
	public readonly StructureType Type = StructureType.VertexInputBindingDescription2EXT;
	public readonly nint Next;
	public readonly VertexInputBindingDescription Description;
	public readonly uint Divisor;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public VertexInputBindingDescription2(
		VertexInputBindingDescription description,
		uint divisor
	)
	{
		this.Description = description;
		this.Divisor = divisor;
	}
}
