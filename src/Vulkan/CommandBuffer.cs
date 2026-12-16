using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a command buffer object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCommandBuffer.html">VkCommandBuffer</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class CommandBuffer : VulkanObject<CommandBuffer>
{
	private readonly CommandBufferHandle commandBuffer;
	private readonly Device device;
	private readonly CommandPool commandPool;

	internal override CommandBufferHandle Handle => commandBuffer;
	public override ObjectType Type => ObjectType.CommandBuffer;

	public override string? Name
	{
		set
		{
			device.SetObjectName(this, value);
			field = value;
		}
		get;
	}

	// DOCS vkCmdPushDescriptorSetKHR
	public void PushDescriptorSet(PipelineBindPoint bindPoint, PipelineLayout layout, params WriteDescriptorSet[] writes)
	{
		if (writes == null)
			throw new ArgumentNullException();

		vkCmdPushDescriptorSetKHR(commandBuffer, bindPoint, layout.Handle, 0, (uint)writes.Length, ref MemoryMarshal.GetArrayDataReference(writes));
	}

	// DOCS vkCmdPushConstants
	public void PushConstants(PipelineLayout layout, ShaderStage stage, uint offset, uint size, ref byte data)
	{
		vkCmdPushConstants(commandBuffer, layout.Handle, stage, offset, size, ref data);
	}

	// DOCS vkCmdBindDescriptorSets
	public unsafe void BindDescriptorSets(PipelineBindPoint bindPoint, PipelineLayout layout, DescriptorSet[] sets, uint[]? dynamicOffsets = null)
	{
		if (sets == null)
			throw new ArgumentNullException();

		vkCmdBindDescriptorSets(
			commandBuffer,
			bindPoint,
			layout.Handle,
			0,
			(uint)sets.Length,
			ref MemoryMarshal.GetArrayDataReference(sets.Select(x => x.Handle).ToArray()),
			(uint)(dynamicOffsets?.Length ?? 0),
			ref (dynamicOffsets != null) ? ref MemoryMarshal.GetArrayDataReference(dynamicOffsets) : ref Unsafe.AsRef<uint>(default)
		);
	}

	// DOCS vkCmdBindVertexBuffers
	public void BindVertexBuffers(params Buffer[] buffers)
	{
		if (buffers == null)
			throw new ArgumentNullException();

		vkCmdBindVertexBuffers(
			commandBuffer,
			0,
			(uint)buffers.Length,
			ref MemoryMarshal.GetArrayDataReference(buffers.Select(x => x.Handle).ToArray()),
			ref MemoryMarshal.GetArrayDataReference(buffers.Skip(1).Select(x => x.MemoryRequirements.Size).Prepend(default).ToArray())
		);
	}

	// DOCS vkCmdBindIndexBuffer
	public void BindIndexBuffer(Buffer buffer, IndexType type)
	{
		vkCmdBindIndexBuffer(
			commandBuffer,
			buffer.Handle,
			0,
			type
		);
	}

	// DOCS vkCmdCopyBuffer
	public void CopyBuffer(Buffer source, Buffer destination, DeviceSize size)
	{
		if (source == null || destination == null)
			throw new ArgumentNullException();

		var region = new BufferCopy(sourceOffset: default, destinationOffset: default, size: size);

		vkCmdCopyBuffer(commandBuffer, source.Handle, destination.Handle, 1, ref region);
	}

	// DOCS vkCmdCopyBuffer
	public void CopyBuffer(Buffer source, Buffer destination, params BufferCopy[] regions)
	{
		if (source == null || destination == null || regions == null)
			throw new ArgumentNullException();

		vkCmdCopyBuffer(commandBuffer, source.Handle, destination.Handle, (uint)regions.Length, ref MemoryMarshal.GetArrayDataReference(regions));
	}

	// DOCS vkResetCommandBuffer
	public void Reset(CommandBufferResetFlags flags)
	{
		Result result = vkResetCommandBuffer(commandBuffer, flags);
		if (result != Result.Success) throw new VulkanException(result);
	}

	// DOCS vkBeginCommandBuffer
	public void Begin(CommandBufferBeginInfo beginInfo)
	{
		Result result = vkBeginCommandBuffer(commandBuffer, in beginInfo);
		if (result != Result.Success) throw new VulkanException(result);
	}

	// DOCS vkEndCommandBuffer
	public void End()
	{
		Result result = vkEndCommandBuffer(commandBuffer);
		if (result != Result.Success) throw new VulkanException(result);
	}

	// DOCS vkCmdBeginRenderPass
	public void BeginRenderPass(RenderPassBeginInfo renderPassInfo, SubpassContents contents)
	{
		Result result = vkCmdBeginRenderPass(commandBuffer, in renderPassInfo, contents);
		if (result != Result.Success) throw new VulkanException(result);
	}

	// DOCS vkCmdEndRenderPass
	public void EndRenderPass()
	{
		vkCmdEndRenderPass(commandBuffer);
	}

	// DOCS vkCmdBeginRendering
	public void BeginRendering(RenderingInfo renderingInfo)
	{
		vkCmdBeginRendering(commandBuffer, in renderingInfo);
	}

	// DOCS vkCmdEndRendering
	public void EndRendering()
	{
		vkCmdEndRendering(commandBuffer);
	}

	// DOCS vkCmdBindPipeline
	public void BindPipeline(Pipeline pipeline, PipelineBindPoint bindPoint)
	{
		vkCmdBindPipeline(commandBuffer, bindPoint, pipeline.Handle);
	}

	// DOCS vkCmdSetViewport
	public void SetViewports(params Viewport[] viewports)
	{
		if (viewports == null)
			throw new ArgumentNullException();

		vkCmdSetViewport(commandBuffer, 0, (uint)viewports.Length, ref MemoryMarshal.GetArrayDataReference(viewports));
	}

	// DOCS vkCmdSetScissor
	public void SetScissors(params Rect2D[] scissors)
	{
		if (scissors == null)
			throw new ArgumentNullException();

		vkCmdSetScissor(commandBuffer, 0, (uint)scissors.Length, ref MemoryMarshal.GetArrayDataReference(scissors));
	}

	// DOCS vkCmdSetVertexInputEXT
	public void SetVertexInput(VertexInputBindingDescription2[] bindingDescriptions, VertexInputAttributeDescription2[] attributeDescriptions)
	{
		if (bindingDescriptions == null || attributeDescriptions == null)
			throw new ArgumentNullException();

		vkCmdSetVertexInputEXT(
			commandBuffer,
			(uint)bindingDescriptions.Length,
			ref MemoryMarshal.GetArrayDataReference(bindingDescriptions),
			(uint)attributeDescriptions.Length,
			ref MemoryMarshal.GetArrayDataReference(attributeDescriptions)
		);
	}

	// DOCS vkCmdSetCullModeEXT
	public void SetCullMode(CullMode mode)
	{
		vkCmdSetCullModeEXT(commandBuffer, mode);
	}

	// DOCS vkCmdSetFrontFaceEXT
	public void SetFrontFace(FrontFace frontFace)
	{
		vkCmdSetFrontFaceEXT(commandBuffer, frontFace);
	}

	// DOCS vkCmdSetColorBlendEnableEXT
	public void SetBlendEnable(int attachment, bool enable)
	{
		bool32[] blendEnables = [enable];

		vkCmdSetColorBlendEnableEXT(commandBuffer, (uint)attachment, 1, ref MemoryMarshal.GetArrayDataReference(blendEnables));
	}

	// DOCS vkCmdSetColorBlendEquationEXT
	public void SetBlendEquation(int attachment, ColorBlendEquation equation)
	{
		ColorBlendEquation[] equations = [equation];

		vkCmdSetColorBlendEquationEXT(commandBuffer, (uint)attachment, 1, ref MemoryMarshal.GetArrayDataReference(equations));
	}

	// DOCS vkCmdDraw
	public void Draw(int vertextCount, int instanceCount = 1, int firstVertex = 0, int firstInstance = 0)
	{
		vkCmdDraw(commandBuffer, (uint)vertextCount, (uint)instanceCount, (uint)firstVertex, (uint)firstInstance);
	}

	// DOCS vkCmdDrawIndexed
	public void DrawIndexed(int indexCount, int instanceCount = 1, int firstIndex = 0, int vertexOffset = 0, int firstInstance = 0)
	{
		vkCmdDrawIndexed(commandBuffer, (uint)indexCount, (uint)instanceCount, (uint)firstIndex, vertexOffset, (uint)firstInstance);
	}

	// DOCS vkCmdCopyBufferToImage
	public void CopyBufferToImage(Buffer buffer, Image image, ImageLayout layout, params BufferImageCopy[] regions)
	{
		if (buffer == null || image == null || regions == null)
			throw new ArgumentNullException();

		vkCmdCopyBufferToImage(commandBuffer, buffer.Handle, image.Handle, layout, (uint)regions.Length, ref MemoryMarshal.GetArrayDataReference(regions));
	}

	// DOCS vkCmdCopyImageToBuffer
	public void CopyImageToBuffer(Image image, Buffer buffer, ImageLayout layout, params BufferImageCopy[] regions)
	{
		if (buffer == null || image == null || regions == null)
			throw new ArgumentNullException();

		vkCmdCopyImageToBuffer(commandBuffer, image.Handle, layout, buffer.Handle, (uint)regions.Length, ref MemoryMarshal.GetArrayDataReference(regions));
	}

	// DOCS vkCmdPipelineBarrier
	public unsafe void PipelineBarrier(
		PipelineStage srcStage,
		PipelineStage dstStage,
		DependencyFlags dependencyFlags,
		MemoryBarrier[]? memoryBarriers,
		BufferMemoryBarrier[]? bufferMemoryBarriers,
		ImageMemoryBarrier[]? imageMemoryBarriers
	)
	{
		vkCmdPipelineBarrier(
			commandBuffer,
			srcStage,
			dstStage,
			dependencyFlags,
			(uint)(memoryBarriers?.Length ?? 0),
			ref (memoryBarriers != null) ? ref MemoryMarshal.GetArrayDataReference(memoryBarriers) : ref Unsafe.AsRef<MemoryBarrier>(default),
			(uint)(bufferMemoryBarriers?.Length ?? 0),
			ref (bufferMemoryBarriers != null) ? ref MemoryMarshal.GetArrayDataReference(bufferMemoryBarriers) : ref Unsafe.AsRef<BufferMemoryBarrier>(default),
			(uint)(imageMemoryBarriers?.Length ?? 0),
			ref (imageMemoryBarriers != null) ? ref MemoryMarshal.GetArrayDataReference(imageMemoryBarriers) : ref Unsafe.AsRef<ImageMemoryBarrier>(default)
		);
	}

	// DOCS vkCmdPipelineBarrier2
	public void PipelineBarrier2(DependencyInfo dependencyInfo)
	{
		vkCmdPipelineBarrier2(commandBuffer, in dependencyInfo);
	}

	// DOCS vkCmdWriteTimestamp
	public void WriteTimestamp(PipelineStage pipelineStage, QueryPool queryPool, uint query)
	{
		vkCmdWriteTimestamp(commandBuffer, pipelineStage, queryPool.Handle, query);
	}

	// DOCS vkCmdBeginDebugUtilsLabelEXT
	public void BeginDebugUtilsLabel(DebugUtilsLabel label)
	{
		vkCmdBeginDebugUtilsLabelEXT(commandBuffer, in label);
	}

	// DOCS vkCmdEndDebugUtilsLabelEXT
	public void EndDebugUtilsLabel()
	{
		vkCmdEndDebugUtilsLabelEXT(commandBuffer);
	}

	public override void Dispose()
	{
		if (IsDisposed)
			return;

		base.Dispose();
		commandPool.Unregister(this);

		commandPool.FreeCommandBuffers(this);
	}

	internal CommandBuffer(CommandBufferHandle commandBuffer, Device device, CommandPool commandPool)
	{
		this.commandBuffer = commandBuffer;
		this.device = device;
		this.commandPool = commandPool;

		commandPool.Register(this);
	}
}
