using System;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Structure specifying the parameters of a newly created buffer object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkBufferCreateInfo.html">VkBufferCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct BufferCreateInfo : IDisposable
{
	public readonly StructureType Type = StructureType.BufferCreateInfo;
	public readonly nint Next;
	public readonly BufferCreateFlags Flags;
	public readonly DeviceSize Size;
	public readonly BufferUsage Usage;
	public readonly SharingMode SharingMode;
	private readonly uint queueFamilyIndexCount;
	private readonly Box<uint> queueFamilyIndices;

	public uint[]? QueueFamilyIndices => queueFamilyIndices.ToArray(queueFamilyIndexCount);

	/// <summary>
	/// Create a new buffer object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCreateBuffer.html">vkCreateBuffer</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public Buffer CreateBuffer(Device device, AllocationCallbacks? allocator)
	{
		Result result = vkCreateBuffer(device.Handle, in this, allocator?.Handle ?? default, out BufferHandle handle);
		if (result != Result.Success) throw new VulkanException(result);

		return new(handle, device, allocator);
	}

	public void Dispose()
	{
		queueFamilyIndices.Dispose();
	}

	public BufferCreateInfo(
		nint next,
		BufferCreateFlags flags,
		DeviceSize size,
		BufferUsage usage,
		SharingMode sharingMode,
		uint[]? queueFamilyIndices
	)
	{
		this.Next = next;
		this.Flags = flags;
		this.Size = size;
		this.Usage = usage;
		this.SharingMode = sharingMode;

		this.queueFamilyIndexCount = (uint)(queueFamilyIndices?.Length ?? 0);
		this.queueFamilyIndices = new(queueFamilyIndices);
	}
}
