using System;
using System.Runtime.CompilerServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Structure specifying the parameters of a newly created image object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkImageCreateInfo.html">VkImageCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct ImageCreateInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.ImageCreateInfo;
	public readonly nint Next;
	public readonly ImageCreateFlags Flags;
	public readonly ImageType ImageType;
	public readonly Format Format;
	public readonly Extent3D Extent;
	public readonly uint MipLevels;
	public readonly uint ArrayLayers;
	public readonly SampleCount Samples;
	public readonly ImageTiling Tiling;
	public readonly ImageUsage Usage;
	public readonly SharingMode SharingMode;
	private readonly uint queueFamilyIndexCount;
	private readonly Box<uint> queueFamilyIndices;
	public readonly ImageLayout InitialLayout;

	public uint[]? QueueFamilyIndices => queueFamilyIndices.ToArray(queueFamilyIndexCount);

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	/// <summary>
	/// Create a new image object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCreateImage.html">vkCreateImage</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public Image CreateImage(Device device, AllocationCallbacks? allocator)
	{
		Result result = vkCreateImage(device.Handle, in this, allocator?.Handle ?? default, out ImageHandle handle);
		if (result != Result.Success) throw new VulkanException(result);

		return new(handle, device, allocator);
	}

	public void Dispose()
	{
		queueFamilyIndices.Dispose();
	}

	public ImageCreateInfo(
		ImageCreateFlags flags,
		ImageType imageType,
		Format format,
		Extent3D extent,
		uint mipLevels,
		uint arrayLayers,
		SampleCount samples,
		ImageTiling tiling,
		ImageUsage usage,
		SharingMode sharingMode,
		uint[]? queueFamilyIndices,
		ImageLayout initialLayout
	)
	{
		this.Flags = flags;
		this.ImageType = imageType;
		this.Format = format;
		this.Extent = extent;
		this.MipLevels = mipLevels;
		this.ArrayLayers = arrayLayers;
		this.Samples = samples;
		this.Tiling = tiling;
		this.Usage = usage;
		this.SharingMode = sharingMode;
		this.InitialLayout = initialLayout;

		this.queueFamilyIndexCount = (uint)(queueFamilyIndices?.Length ?? 0);
		this.queueFamilyIndices = new(queueFamilyIndices);
	}
}
