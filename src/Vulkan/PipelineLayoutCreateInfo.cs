using System;
using System.Linq;
using System.Runtime.CompilerServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Structure specifying the parameters of a newly created pipeline layout object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineLayoutCreateInfo.html">VkPipelineLayoutCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct PipelineLayoutCreateInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.PipelineLayoutCreateInfo;
	public readonly nint Next;
	public readonly PipelineLayoutCreateFlags Flags;
	private readonly uint setLayoutCount;
	private readonly Box<DescriptorSetLayoutHandle> setLayouts;
	private readonly uint pushConstantRangeCount;
	private readonly Box<PushConstantRange> pushConstantRanges;

	public DescriptorSetLayout[]? SetLayouts => throw new NotImplementedException(); // cannot get allocator and device params
	public PushConstantRange[]? PushConstantRanges => pushConstantRanges.ToArray(pushConstantRangeCount);

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	/// <summary>
	/// Creates a new pipeline layout object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCreatePipelineLayout.html">vkCreatePipelineLayout</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public PipelineLayout CreatePipelineLayout(Device device, AllocationCallbacks? allocator)
	{
		Result result = vkCreatePipelineLayout(device.Handle, in this, allocator?.Handle ?? default, out PipelineLayoutHandle handle);
		if (result != Result.Success) throw new VulkanException(result);

		return new(handle, device, allocator);
	}

	public void Dispose()
	{
		setLayouts.Dispose();
		pushConstantRanges.Dispose();
	}

	public PipelineLayoutCreateInfo(
		PipelineLayoutCreateFlags flags,
		DescriptorSetLayout[]? setLayouts,
		PushConstantRange[]? pushConstantRanges
	)
	{
		this.Flags = flags;

		this.setLayoutCount = (uint)(setLayouts?.Length ?? 0);
		this.setLayouts = new(setLayouts?.Select(x => x.Handle).ToArray());

		this.pushConstantRangeCount = (uint)(pushConstantRanges?.Length ?? 0);
		this.pushConstantRanges = new(pushConstantRanges);
	}
}
