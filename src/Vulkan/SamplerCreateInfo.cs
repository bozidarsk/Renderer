using System.Runtime.CompilerServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created sampler.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSamplerCreateInfo.html">VkSamplerCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct SamplerCreateInfo : IChainable
{
	public readonly StructureType Type = StructureType.SamplerCreateInfo;
	public readonly nint Next;
	public readonly SamplerCreateFlags Flags;
	public readonly Filter MagFilter;
	public readonly Filter MinFilter;
	public readonly SamplerMipmapMode MipmapMode;
	public readonly SamplerAddressMode AddressModeU;
	public readonly SamplerAddressMode AddressModeV;
	public readonly SamplerAddressMode AddressModeW;
	public readonly float MipLodBias;
	public readonly bool32 AnisotropyEnable;
	public readonly float MaxAnisotropy;
	public readonly bool32 CompareEnable;
	public readonly CompareOp CompareOp;
	public readonly float MinLod;
	public readonly float MaxLod;
	public readonly BorderColor BorderColor;
	public readonly bool32 UnnormalizedCoordinates;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	/// <summary>
	/// Create a new sampler object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCreateSampler.html">vkCreateSampler</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public Sampler CreateSampler(Device device, AllocationCallbacks? allocator)
	{
		Result result = vkCreateSampler(device.Handle, in this, allocator?.Handle ?? default, out SamplerHandle handle);
		if (result != Result.Success) throw new VulkanException(result);

		return new(handle, device, allocator);
	}

	public SamplerCreateInfo(
		SamplerCreateFlags flags,
		Filter magFilter,
		Filter minFilter,
		SamplerMipmapMode mipmapMode,
		SamplerAddressMode addressModeU,
		SamplerAddressMode addressModeV,
		SamplerAddressMode addressModeW,
		float mipLodBias,
		bool anisotropyEnable,
		float maxAnisotropy,
		bool compareEnable,
		CompareOp compareOp,
		float minLod,
		float maxLod,
		BorderColor borderColor,
		bool unnormalizedCoordinates
	)
	{
		this.Flags = flags;
		this.MagFilter = magFilter;
		this.MinFilter = minFilter;
		this.MipmapMode = mipmapMode;
		this.AddressModeU = addressModeU;
		this.AddressModeV = addressModeV;
		this.AddressModeW = addressModeW;
		this.MipLodBias = mipLodBias;
		this.AnisotropyEnable = anisotropyEnable;
		this.MaxAnisotropy = maxAnisotropy;
		this.CompareEnable = compareEnable;
		this.CompareOp = compareOp;
		this.MinLod = minLod;
		this.MaxLod = maxLod;
		this.BorderColor = borderColor;
		this.UnnormalizedCoordinates = unnormalizedCoordinates;
	}
}
