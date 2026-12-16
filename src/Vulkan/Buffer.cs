using System;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a buffer object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkBuffer.html">VkBuffer</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class Buffer : VulkanObject<Buffer>
{
	private readonly BufferHandle buffer;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal override BufferHandle Handle => buffer;
	public override ObjectType Type => ObjectType.Buffer;

	private MemoryRequirements? memoryRequirements = null;

	public override string? Name
	{
		set
		{
			device.SetObjectName(this, value);
			field = value;
		}
		get;
	}

	/// <summary>
	/// Returns the memory requirements for specified Vulkan object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkGetBufferMemoryRequirements.html">vkGetBufferMemoryRequirements</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public MemoryRequirements MemoryRequirements
	{
		get
		{
			if (this.memoryRequirements != null)
				return this.memoryRequirements.Value;

			vkGetBufferMemoryRequirements(device.Handle, buffer, out MemoryRequirements memoryRequirements);
			this.memoryRequirements = memoryRequirements;

			return memoryRequirements;
		}
	}

	/// <summary>
	/// Destroy a buffer object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkDestroyBuffer.html">vkDestroyBuffer</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public override void Dispose()
	{
		if (IsDisposed)
			return;

		base.Dispose();
		device.Unregister(this);

		vkDestroyBuffer(device.Handle, buffer, allocator?.Handle ?? default);
	}

	internal Buffer(BufferHandle buffer, Device device, AllocationCallbacks? allocator)
	{
		this.buffer = buffer;
		this.device = device;
		this.allocator = allocator;

		device.Register(this);
	}
}
