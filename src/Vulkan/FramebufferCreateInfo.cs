using System;
using System.Linq;
using System.Runtime.CompilerServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created framebuffer.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkFramebufferCreateInfo.html">VkFramebufferCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct FramebufferCreateInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.FramebufferCreateInfo;
	public readonly nint Next;
	public readonly FramebufferCreateFlags Flags;
	private readonly RenderPassHandle renderPass;
	private readonly uint attachmentCount;
	private readonly Box<ImageViewHandle> attachments;
	public readonly uint Width;
	public readonly uint Height;
	public readonly uint Layers;

	public RenderPass RenderPass => throw new NotImplementedException(); // cannot get allocator and device params
	public ImageView[]? Attachments => throw new NotImplementedException(); // cannot get allocator and device params

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	/// <summary>
	/// Create a new framebuffer object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCreateFramebuffer.html">vkCreateFramebuffer</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public Framebuffer CreateFramebuffer(Device device, AllocationCallbacks? allocator)
	{
		Result result = vkCreateFramebuffer(device.Handle, in this, allocator?.Handle ?? default, out FramebufferHandle handle);
		if (result != Result.Success) throw new VulkanException(result);

		return new(handle, device, allocator);
	}

	public void Dispose()
	{
		attachments.Dispose();
	}

	public FramebufferCreateInfo(
		FramebufferCreateFlags flags,
		RenderPass renderPass,
		ImageView[]? attachments,
		uint width,
		uint height,
		uint layers
	)
	{
		this.Flags = flags;
		this.renderPass = renderPass.Handle;
		this.Width = width;
		this.Height = height;
		this.Layers = layers;

		this.attachmentCount = (uint)(attachments?.Length ?? 0);
		this.attachments = new(attachments?.Select(x => x.Handle).ToArray());
	}
}
