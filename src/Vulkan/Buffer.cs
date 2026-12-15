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
public sealed class Buffer : VulkanObject<Buffer>, IDisposable
{
	private readonly BufferHandle buffer;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal override BufferHandle Handle => buffer;
	public override ObjectType Type => ObjectType.Buffer;

	public override string? Name
	{
		set
		{
			device.SetObjectName(this, value);
			field = value;
		}
		get;
	}

	public MemoryRequirements MemoryRequirements
	{
		get
		{
			vkGetBufferMemoryRequirements(device.Handle, buffer, out MemoryRequirements requirements);
			return requirements;
		}
	}

	public void Dispose()
	{
		vkDestroyBuffer(device.Handle, buffer, allocator?.Handle ?? default);
	}

	internal Buffer(BufferHandle buffer, Device device, AllocationCallbacks? allocator) =>
		(this.buffer, this.device, this.allocator) = (buffer, device, allocator)
	;
}
