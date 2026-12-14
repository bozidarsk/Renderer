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
public sealed class BufferView : IDisposable
{
	private readonly BufferViewHandle bufferView;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal BufferViewHandle Handle => bufferView;

	public void Dispose()
	{
		vkDestroyBufferView(device.Handle, bufferView, allocator?.Handle ?? default);
	}

	public override string ToString() => bufferView.ToString();

	internal BufferView(BufferViewHandle bufferView, Device device, AllocationCallbacks? allocator) =>
		(this.bufferView, this.device, this.allocator) = (bufferView, device, allocator)
	;
}
