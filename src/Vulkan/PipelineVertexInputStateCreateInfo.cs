using System;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created pipeline vertex input state.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineVertexInputStateCreateInfo.html">VkPipelineVertexInputStateCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct PipelineVertexInputStateCreateInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.PipelineVertexInputStateCreateInfo;
	public readonly nint Next;
	public readonly PipelineVertexInputStateCreateFlags Flags;
	public readonly uint vertexBindingDescriptionCount;
	private readonly Box<VertexInputBindingDescription> vertexBindingDescriptions;
	public readonly uint vertexAttributeDescriptionCount;
	private readonly Box<VertexInputAttributeDescription> vertexAttributeDescriptions;

	public VertexInputBindingDescription[]? VertexBindingDescriptions => vertexBindingDescriptions.ToArray(vertexBindingDescriptionCount);
	public VertexInputAttributeDescription[]? VertexAttributeDescriptions => vertexAttributeDescriptions.ToArray(vertexAttributeDescriptionCount);

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public void Dispose()
	{
		vertexBindingDescriptions.Dispose();
		vertexAttributeDescriptions.Dispose();
	}

	public PipelineVertexInputStateCreateInfo(PipelineVertexInputStateCreateFlags flags, VertexInputBindingDescription[]? vertexBindingDescriptions, VertexInputAttributeDescription[]? vertexAttributeDescriptions)
	{
		this.Flags = flags;

		this.vertexBindingDescriptionCount = (uint)(vertexBindingDescriptions?.Length ?? 0);
		this.vertexBindingDescriptions = new(vertexBindingDescriptions);

		this.vertexAttributeDescriptionCount = (uint)(vertexAttributeDescriptions?.Length ?? 0);
		this.vertexAttributeDescriptions = new(vertexAttributeDescriptions);
	}
}
