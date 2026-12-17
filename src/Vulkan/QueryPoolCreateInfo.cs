using System.Runtime.CompilerServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created query pool.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkQueryPoolCreateInfo.html">VkQueryPoolCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct QueryPoolCreateInfo : IChainable
{
	public readonly StructureType Type = StructureType.QueryPoolCreateInfo;
	public readonly nint Next;
	public readonly QueryPoolCreateFlags Flags;
	public readonly QueryType QueryType;
	public readonly uint QueryCount;
	public readonly QueryPipelineStatisticFlags PipelineStatistics;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	/// <summary>
	/// Create a new query pool object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCreateQueryPool.html">vkCreateQueryPool</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public QueryPool CreateQueryPool(Device device, AllocationCallbacks? allocator)
	{
		Result result = vkCreateQueryPool(device.Handle, in this, allocator?.Handle ?? default, out QueryPoolHandle handle);
		if (result != Result.Success) throw new VulkanException(result);

		return new(handle, device, allocator);
	}

	public QueryPoolCreateInfo(
		QueryPoolCreateFlags flags,
		QueryType queryType,
		uint queryCount,
		QueryPipelineStatisticFlags pipelineStatistics
	)
	{
		this.Flags = flags;
		this.QueryType = queryType;
		this.QueryCount = queryCount;
		this.PipelineStatistics = pipelineStatistics;
	}
}
