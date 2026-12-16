using System.Runtime.InteropServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a queue object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkQueue.html">VkQueue</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class Queue : VulkanObject<Queue>
{
	private readonly QueueHandle queue;
	private readonly Device device;

	internal override QueueHandle Handle => queue;
	public override ObjectType Type => ObjectType.Queue;

	public override string? Name
	{
		set
		{
			device.SetObjectName(this, value);
			field = value;
		}
		get;
	}

	// DOCS vkQueueSubmit
	public void Submit(Fence? fence, params SubmitInfo[] infos)
	{
		Result result = vkQueueSubmit(queue, (uint)infos.Length, ref MemoryMarshal.GetArrayDataReference(infos), (fence != null) ? fence.Handle : default);
		if (result != Result.Success) throw new VulkanException(result);
	}

	// DOCS vkQueueSubmit2
	public void Submit2(Fence? fence, params SubmitInfo2[] infos)
	{
		Result result = vkQueueSubmit2(queue, (uint)infos.Length, ref MemoryMarshal.GetArrayDataReference(infos), (fence != null) ? fence.Handle : default);
		if (result != Result.Success) throw new VulkanException(result);
	}

	// DOCS vkQueuePresentKHR
	public void Present(PresentInfo info)
	{
		Result result = vkQueuePresentKHR(queue, in info);
		if (result != Result.Success) throw new VulkanException(result);
	}

	// DOCS vkQueueWaitIdle
	public void WaitIdle()
	{
		Result result = vkQueueWaitIdle(queue);
		if (result != Result.Success) throw new VulkanException(result);
	}

	internal Queue(QueueHandle queue, Device device)
	{
		this.queue = queue;
		this.device = device;

		device.Register(this);
	}
}
