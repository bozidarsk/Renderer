using System.Runtime.InteropServices;

using static Vulkan.Constants;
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

	/// <summary>
	/// Submits a sequence of semaphores or command buffers to a queue.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkQueueSubmit.html">vkQueueSubmit</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void Submit(Fence? fence, params SubmitInfo[] infos)
	{
		Result result = vkQueueSubmit(queue, (uint)infos.Length, ref MemoryMarshal.GetArrayDataReference(infos), (fence != null) ? fence.Handle : default);
		if (result != Result.Success) throw new VulkanException(result);
	}

	/// <summary>
	/// Submits command buffers to a queue.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkQueueSubmit2.html">vkQueueSubmit2</see></term>
	/// <description>Provided by: VK_VERSION_1_3</description>
	/// </item>
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkQueueSubmit2KHR.html">vkQueueSubmit2KHR</see></term>
	/// <description>Provided by: VK_KHR_synchronization2</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void Submit2(Fence? fence, params SubmitInfo2[] infos)
	{
		Result result;

#if VK_VERSION_1_3_OR_GREATER
		result = vkQueueSubmit2(queue, (uint)infos.Length, ref MemoryMarshal.GetArrayDataReference(infos), (fence != null) ? fence.Handle : default);
#elif VK_KHR_synchronization2
		result = vkQueueSubmit2KHR(queue, (uint)infos.Length, ref MemoryMarshal.GetArrayDataReference(infos), (fence != null) ? fence.Handle : default);
#else
		if (device.ApiVersion >= VK_VERSION_1_3)
			result = vkQueueSubmit2(queue, (uint)infos.Length, ref MemoryMarshal.GetArrayDataReference(infos), (fence != null) ? fence.Handle : default);
		else
			result = vkQueueSubmit2KHR(queue, (uint)infos.Length, ref MemoryMarshal.GetArrayDataReference(infos), (fence != null) ? fence.Handle : default);
#endif
		if (result != Result.Success) throw new VulkanException(result);
	}

	/// <summary>
	/// Queue an image for presentation.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkQueuePresentKHRKHR.html">vkQueuePresentKHRKHR</see></term>
	/// <description>Provided by: VK_KHR_swapchain</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void Present(PresentInfo info)
	{
		Result result = vkQueuePresentKHR(queue, in info);
		if (result != Result.Success) throw new VulkanException(result);
	}

	/// <summary>
	/// Wait for a queue to become idle.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkQueueWaitIdle.html">vkQueueWaitIdle</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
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
