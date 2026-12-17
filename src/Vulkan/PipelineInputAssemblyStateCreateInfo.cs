using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created pipeline input assembly state.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineInputAssemblyStateCreateInfo.html">VkPipelineInputAssemblyStateCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct PipelineInputAssemblyStateCreateInfo : IChainable
{
	public readonly StructureType Type = StructureType.PipelineInputAssemblyStateCreateInfo;
	public readonly nint Next;
	public readonly PipelineInputAssemblyStateCreateFlags Flags;
	public readonly PrimitiveTopology Topology;
	public readonly bool32 PrimitiveRestartEnable;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public PipelineInputAssemblyStateCreateInfo(PipelineInputAssemblyStateCreateFlags flags, PrimitiveTopology topology, bool primitiveRestartEnable)
	{
		this.Flags = flags;
		this.Topology = topology;
		this.PrimitiveRestartEnable = primitiveRestartEnable;
	}
}
