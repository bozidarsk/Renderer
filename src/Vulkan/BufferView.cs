using System;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a buffer view object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkBufferView.html">VkBufferView</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class BufferView : VulkanObject<BufferView>
{
	private readonly BufferViewHandle bufferView;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal override BufferViewHandle Handle => bufferView;
	public override ObjectType Type => ObjectType.BufferView;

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
	/// Destroy a buffer view object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkDestroyBufferView.html">vkDestroyBufferView</see></term>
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

		vkDestroyBufferView(device.Handle, bufferView, allocator?.Handle ?? default);
	}

	internal BufferView(BufferViewHandle bufferView, Device device, AllocationCallbacks? allocator)
	{
		this.bufferView = bufferView;
		this.device = device;
		this.allocator = allocator;

		device.Register(this);
	}
}
