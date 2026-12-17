using System;
using System.Runtime.CompilerServices;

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
public readonly struct BufferCreateInfo : IDisposable, IChainable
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

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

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
		BufferCreateFlags flags,
		DeviceSize size,
		BufferUsage usage,
		SharingMode sharingMode,
		uint[]? queueFamilyIndices
	)
	{
		this.Flags = flags;
		this.Size = size;
		this.Usage = usage;
		this.SharingMode = sharingMode;

		this.queueFamilyIndexCount = (uint)(queueFamilyIndices?.Length ?? 0);
		this.queueFamilyIndices = new(queueFamilyIndices);
	}
}
