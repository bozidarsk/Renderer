using System.Runtime.CompilerServices;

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
public readonly struct PhysicalDeviceVertexInputDynamicStateFeatures : IChainable
{
	public readonly StructureType Type = StructureType.PhysicalDeviceVertexInputDynamicStateFeaturesEXT;
	public readonly nint Next;
	public readonly bool32 VertexInputDynamicState;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public PhysicalDeviceVertexInputDynamicStateFeatures(bool vertexInputDynamicState)
	{
		this.VertexInputDynamicState = vertexInputDynamicState;
	}
}
