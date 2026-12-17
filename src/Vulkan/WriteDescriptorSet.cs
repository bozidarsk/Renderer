using System;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying the parameters of a descriptor set write operation.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkWriteDescriptorSet.html">VkWriteDescriptorSet</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct WriteDescriptorSet : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.WriteDescriptorSet;
	public readonly nint Next;
	private readonly DescriptorSetHandle destinationSet;
	public readonly uint DestinationBinding;
	public readonly uint DestinationArrayElement;
	private readonly uint descriptorCount;
	public readonly DescriptorType DescriptorType;
	private readonly Box<DescriptorImageInfo> imageInfos;
	private readonly Box<DescriptorBufferInfo> bufferInfos;
	private readonly Box<BufferViewHandle> texelBufferViews;

	public DescriptorSet DestinationSet => throw new NotImplementedException(); // cannot get allocator and device params
	public DescriptorImageInfo[]? ImageInfo => imageInfos.ToArray(descriptorCount);
	public DescriptorBufferInfo[]? BufferInfo => bufferInfos.ToArray(descriptorCount);
	public BufferView[]? TexelBufferView => throw new NotImplementedException(); // cannot get allocator and device params

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public void Dispose()
	{
		imageInfos.Dispose();
		bufferInfos.Dispose();
		texelBufferViews.Dispose();
	}

	public WriteDescriptorSet(
		DescriptorSet? destinationSet,
		uint destinationBinding,
		uint destinationArrayElement,
		DescriptorType descriptorType,
		DescriptorImageInfo[]? imageInfos,
		DescriptorBufferInfo[]? bufferInfos,
		BufferView[]? texelBufferViews
	)

	{
		this.destinationSet = (destinationSet != null) ? destinationSet.Handle : default;
		this.DestinationBinding = destinationBinding;
		this.DestinationArrayElement = destinationArrayElement;
		this.DescriptorType = descriptorType;

		if (imageInfos != null)
		{
			this.descriptorCount = (uint)(imageInfos?.Length ?? 0);
			this.imageInfos = new(imageInfos);
		}

		if (bufferInfos != null)
		{
			this.descriptorCount = (uint)(bufferInfos?.Length ?? 0);
			this.bufferInfos = new(bufferInfos);
		}

		if (texelBufferViews != null)
		{
			this.descriptorCount = (uint)(texelBufferViews?.Length ?? 0);
			this.texelBufferViews = new(texelBufferViews?.Select(x => x.Handle).ToArray());
		}
	}
}
