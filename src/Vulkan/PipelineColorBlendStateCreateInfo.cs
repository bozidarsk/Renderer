using System;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created pipeline color blend state.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineColorBlendStateCreateInfo.html">VkPipelineColorBlendStateCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public unsafe struct PipelineColorBlendStateCreateInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.PipelineColorBlendStateCreateInfo;
	public readonly nint Next;
	public readonly PipelineColorBlendStateCreateFlags Flags;
	public readonly bool32 LogicOpEnable;
	public readonly LogicOp LogicOp;
	private readonly uint attachmentCount;
	private readonly Box<PipelineColorBlendAttachmentState> attachments;
	private fixed float blendConstants[4];

	public PipelineColorBlendAttachmentState[]? Attachments => attachments.ToArray(attachmentCount);
	public (float r, float g, float b, float a) BlendConstants => (blendConstants[0], blendConstants[1], blendConstants[2], blendConstants[3]);

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public void Dispose()
	{
		attachments.Dispose();
	}

	public PipelineColorBlendStateCreateInfo(
		PipelineColorBlendStateCreateFlags flags,
		bool logicOpEnable,
		LogicOp logicOp,
		PipelineColorBlendAttachmentState[] attachments,
		(float r, float g, float b, float a) blendConstants
	)
	{
		this.Flags = flags;
		this.LogicOpEnable = logicOpEnable;
		this.LogicOp = logicOp;

		(this.blendConstants[0], this.blendConstants[1], this.blendConstants[2], this.blendConstants[3]) = blendConstants;

		this.attachmentCount = (uint)(attachments?.Length ?? 0);
		this.attachments = new(attachments);
	}
}
