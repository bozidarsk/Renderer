using System;
using System.Runtime.CompilerServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created render pass.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkRenderPassCreateInfo.html">VkRenderPassCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct RenderPassCreateInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.RenderPassCreateInfo;
	public readonly nint Next;
	public readonly RenderPassCreateFlags Flags;
	public readonly uint attachmentCount;
	private readonly Box<AttachmentDescription> attachments;
	public readonly uint subpassCount;
	private readonly Box<SubpassDescription> subpasses;
	public readonly uint dependencyCount;
	private readonly Box<SubpassDependency> dependencies;

	public AttachmentDescription[]? Attachments => attachments.ToArray(attachmentCount);
	public SubpassDescription[]? Subpasses => subpasses.ToArray(subpassCount);
	public SubpassDependency[]? Dependencies => dependencies.ToArray(dependencyCount);

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	/// <summary>
	/// Create a new render pass object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCreateRenderPass.html">vkCreateRenderPass</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public RenderPass CreateRenderPass(Device device, AllocationCallbacks? allocator)
	{
		Result result = vkCreateRenderPass(device.Handle, in this, allocator?.Handle ?? default, out RenderPassHandle handle);
		if (result != Result.Success) throw new VulkanException(result);

		return new(handle, device, allocator);
	}

	public void Dispose()
	{
		attachments.Dispose();
		subpasses.Dispose();
		dependencies.Dispose();
	}

	public RenderPassCreateInfo(
		RenderPassCreateFlags flags,
		AttachmentDescription[]? attachments,
		SubpassDescription[]? subpasses,
		SubpassDependency[]? dependencies
	)
	{
		this.Flags = flags;

		this.attachmentCount = (uint)(attachments?.Length ?? 0);
		this.attachments = new(attachments);

		this.subpassCount = (uint)(subpasses?.Length ?? 0);
		this.subpasses = new(subpasses);

		this.dependencyCount = (uint)(dependencies?.Length ?? 0);
		this.dependencies = new(dependencies);
	}
}
