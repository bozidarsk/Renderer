using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

using static Vulkan.Constants;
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

	/// <summary>
	/// Pushes descriptor updates into a command buffer.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdPushDescriptorSet.html">vkCmdPushDescriptorSet</see></term>
	/// <description>Provided by: VK_VERSION_1_4</description>
	/// </item>
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdPushDescriptorSetKHR.html">vkCmdPushDescriptorSetKHR</see></term>
	/// <description>Provided by: VK_KHR_push_descriptor</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void PushDescriptorSet(PipelineBindPoint bindPoint, PipelineLayout layout, params WriteDescriptorSet[] writes)
	{
		if (writes == null)
			throw new ArgumentNullException();

#if VK_VERSION_1_4
		vkCmdPushDescriptorSet(commandBuffer, bindPoint, layout.Handle, 0, (uint)writes.Length, ref MemoryMarshal.GetArrayDataReference(writes));
#elif VK_KHR_push_descriptor
		vkCmdPushDescriptorSetKHR(commandBuffer, bindPoint, layout.Handle, 0, (uint)writes.Length, ref MemoryMarshal.GetArrayDataReference(writes));
#else
		if (device.ApiVersion >= VK_VERSION_1_4)
			vkCmdPushDescriptorSet(commandBuffer, bindPoint, layout.Handle, 0, (uint)writes.Length, ref MemoryMarshal.GetArrayDataReference(writes));
		else
			vkCmdPushDescriptorSetKHR(commandBuffer, bindPoint, layout.Handle, 0, (uint)writes.Length, ref MemoryMarshal.GetArrayDataReference(writes));
#endif
	}

	/// <summary>
	/// Update the values of push constants.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdPushConstants.html">vkCmdPushConstants</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void PushConstants(PipelineLayout layout, ShaderStage stage, uint offset, uint size, ref byte data)
	{
		vkCmdPushConstants(commandBuffer, layout.Handle, stage, offset, size, ref data);
	}

	/// <summary>
	/// Binds descriptor sets to a command buffer.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdBindDescriptorSets.html">vkCmdBindDescriptorSets</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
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

	/// <summary>
	/// Bind vertex buffers to a command buffer.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdBindVertexBuffers.html">vkCmdBindVertexBuffers</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void BindVertexBuffers(params Buffer[] buffers)
	{
		if (buffers == null)
			throw new ArgumentNullException();

		vkCmdBindVertexBuffers(
			commandBuffer,
			0,
			(uint)buffers.Length,
			ref MemoryMarshal.GetArrayDataReference(buffers.Select(x => x.Handle).ToArray()),
			ref MemoryMarshal.GetArrayDataReference(buffers.Skip(1).Select(x => x.GetMemoryRequirements().Size).Prepend(default).ToArray())
		);
	}

	/// <summary>
	/// Bind an index buffer to a command buffer.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdBindIndexBuffer.html">vkCmdBindIndexBuffer</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void BindIndexBuffer(Buffer buffer, IndexType type)
	{
		vkCmdBindIndexBuffer(
			commandBuffer,
			buffer.Handle,
			0,
			type
		);
	}

	/// <summary>
	/// Copy data between buffer regions.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdCopyBuffer.html">vkCmdCopyBuffer</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void CopyBuffer(Buffer source, Buffer destination, DeviceSize size)
	{
		if (source == null || destination == null)
			throw new ArgumentNullException();

		var region = new BufferCopy(sourceOffset: default, destinationOffset: default, size: size);

		vkCmdCopyBuffer(commandBuffer, source.Handle, destination.Handle, 1, ref region);
	}

	/// <summary>
	/// Copy data between buffer regions.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdCopyBuffer.html">vkCmdCopyBuffer</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void CopyBuffer(Buffer source, Buffer destination, params BufferCopy[] regions)
	{
		if (source == null || destination == null || regions == null)
			throw new ArgumentNullException();

		vkCmdCopyBuffer(commandBuffer, source.Handle, destination.Handle, (uint)regions.Length, ref MemoryMarshal.GetArrayDataReference(regions));
	}

	/// <summary>
	/// Reset a command buffer to the initial state.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkResetCommandBuffer.html">vkResetCommandBuffer</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void Reset(CommandBufferResetFlags flags)
	{
		Result result = vkResetCommandBuffer(commandBuffer, flags);
		if (result != Result.Success) throw new VulkanException(result);
	}

	/// <summary>
	/// Start recording a command buffer.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkBeginCommandBuffer.html">vkBeginCommandBuffer</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void Begin(CommandBufferBeginInfo beginInfo)
	{
		Result result = vkBeginCommandBuffer(commandBuffer, in beginInfo);
		if (result != Result.Success) throw new VulkanException(result);
	}

	/// <summary>
	/// Finish recording a command buffer.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkEndCommandBuffer.html">vkEndCommandBuffer</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void End()
	{
		Result result = vkEndCommandBuffer(commandBuffer);
		if (result != Result.Success) throw new VulkanException(result);
	}

	/// <summary>
	/// Begin a new render pass.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdBeginRenderPass.html">vkCmdBeginRenderPass</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void BeginRenderPass(RenderPassBeginInfo renderPassInfo, SubpassContents contents)
	{
		Result result = vkCmdBeginRenderPass(commandBuffer, in renderPassInfo, contents);
		if (result != Result.Success) throw new VulkanException(result);
	}

	/// <summary>
	/// End the current render pass.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdEndRenderPass.html">vkCmdEndRenderPass</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void EndRenderPass()
	{
		vkCmdEndRenderPass(commandBuffer);
	}

	/// <summary>
	/// Begin a dynamic render pass instance.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdBeginRendering.html">vkCmdBeginRendering</see></term>
	/// <description>Provided by: VK_VERSION_1_3</description>
	/// </item>
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdBeginRenderingKHR.html">vkCmdBeginRenderingKHR</see></term>
	/// <description>Provided by: VK_KHR_dynamic_rendering</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void BeginRendering(RenderingInfo renderingInfo)
	{
#if VK_VERSION_1_3
		vkCmdBeginRendering(commandBuffer, in renderingInfo);
#elif VK_KHR_dynamic_rendering
		vkCmdBeginRenderingKHR(commandBuffer, in renderingInfo);
#else
		if (device.ApiVersion >= VK_VERSION_1_3)
			vkCmdBeginRendering(commandBuffer, in renderingInfo);
		else
			vkCmdBeginRenderingKHR(commandBuffer, in renderingInfo);
#endif
	}

	/// <summary>
	/// End a dynamic render pass instance.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdEndRendering.html">vkCmdEndRendering</see></term>
	/// <description>Provided by: VK_VERSION_1_3</description>
	/// </item>
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdEndRenderingKHR.html">vkCmdEndRenderingKHR</see></term>
	/// <description>Provided by: VK_KHR_dynamic_rendering</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void EndRendering()
	{
#if VK_VERSION_1_3
		vkCmdEndRendering(commandBuffer);
#elif VK_KHR_dynamic_rendering
		vkCmdEndRenderingKHR(commandBuffer);
#else
		if (device.ApiVersion >= VK_VERSION_1_3)
			vkCmdEndRendering(commandBuffer);
		else
			vkCmdEndRenderingKHR(commandBuffer);
#endif
	}

	/// <summary>
	/// Bind a pipeline object to a command buffer.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdBindPipeline.html">vkCmdBindPipeline</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void BindPipeline(Pipeline pipeline, PipelineBindPoint bindPoint)
	{
		vkCmdBindPipeline(commandBuffer, bindPoint, pipeline.Handle);
	}

	/// <summary>
	/// Set the viewport dynamically for a command buffer.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdSetViewport.html">vkCmdSetViewport</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void SetViewports(params Viewport[] viewports)
	{
		if (viewports == null)
			throw new ArgumentNullException();

		vkCmdSetViewport(commandBuffer, 0, (uint)viewports.Length, ref MemoryMarshal.GetArrayDataReference(viewports));
	}

	/// <summary>
	/// Set scissor rectangles dynamically for a command buffer.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdSetScissor.html">vkCmdSetScissor</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void SetScissors(params Rect2D[] scissors)
	{
		if (scissors == null)
			throw new ArgumentNullException();

		vkCmdSetScissor(commandBuffer, 0, (uint)scissors.Length, ref MemoryMarshal.GetArrayDataReference(scissors));
	}

	/// <summary>
	/// Set the vertex input state dynamically for a command buffer.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdSetVertexInputEXT.html">vkCmdSetVertexInputEXT</see></term>
	/// <description>Provided by: VK_EXT_shader_object, VK_EXT_vertex_input_dynamic_state</description>
	/// </item>
	/// </list>
	/// </remarks>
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

	/// <summary>
	/// Set cull mode dynamically for a command buffer.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdSetCullMode.html">vkCmdSetCullMode</see></term>
	/// <description>Provided by: VK_VERSION_1_3</description>
	/// </item>
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdSetCullModeEXT.html">vkCmdSetCullModeEXT</see></term>
	/// <description>Provided by: VK_EXT_extended_dynamic_state, VK_EXT_shader_object</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void SetCullMode(CullMode mode)
	{
#if VK_VERSION_1_3
		vkCmdSetCullMode(commandBuffer, mode);
#elif VK_EXT_extended_dynamic_state || VK_EXT_shader_object
		vkCmdSetCullModeEXT(commandBuffer, mode);
#else
		if (device.ApiVersion >= VK_VERSION_1_3)
			vkCmdSetCullMode(commandBuffer, mode);
		else
			vkCmdSetCullModeEXT(commandBuffer, mode);
#endif
	}

	/// <summary>
	/// Set front face orientation dynamically for a command buffer.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdSetFrontFace.html">vkCmdSetFrontFace</see></term>
	/// <description>Provided by: VK_VERSION_1_3</description>
	/// </item>
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdSetFrontFaceEXT.html">vkCmdSetFrontFaceEXT</see></term>
	/// <description>Provided by: VK_EXT_extended_dynamic_state, VK_EXT_shader_object</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void SetFrontFace(FrontFace frontFace)
	{
#if VK_VERSION_1_3
		vkCmdSetFrontFace(commandBuffer, frontFace);
#elif VK_EXT_extended_dynamic_state || VK_EXT_shader_object
		vkCmdSetFrontFaceEXT(commandBuffer, frontFace);
#else
		if (device.ApiVersion >= VK_VERSION_1_3)
			vkCmdSetFrontFace(commandBuffer, frontFace);
		else
			vkCmdSetFrontFaceEXT(commandBuffer, frontFace);
#endif
	}

	/// <summary>
	/// Specify the blendEnable for each attachment dynamically for a command buffer.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdSetColorBlendEnableEXT.html">vkCmdSetColorBlendEnableEXT</see></term>
	/// <description>Provided by: VK_EXT_extended_dynamic_state3, VK_EXT_shader_object</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void SetBlendEnable(int attachment, bool enable)
	{
		bool32[] blendEnables = [enable];

		vkCmdSetColorBlendEnableEXT(commandBuffer, (uint)attachment, 1, ref MemoryMarshal.GetArrayDataReference(blendEnables));
	}

	/// <summary>
	/// Specify the blend factors and operations dynamically for a command buffer.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdSetColorBlendEquationEXT.html">vkCmdSetColorBlendEquationEXT</see></term>
	/// <description>Provided by: VK_EXT_extended_dynamic_state3, VK_EXT_shader_object</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void SetBlendEquation(int attachment, ColorBlendEquation equation)
	{
		ColorBlendEquation[] equations = [equation];

		vkCmdSetColorBlendEquationEXT(commandBuffer, (uint)attachment, 1, ref MemoryMarshal.GetArrayDataReference(equations));
	}

	/// <summary>
	/// Draw primitives.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdDraw.html">vkCmdDraw</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void Draw(int vertextCount, int instanceCount = 1, int firstVertex = 0, int firstInstance = 0)
	{
		vkCmdDraw(commandBuffer, (uint)vertextCount, (uint)instanceCount, (uint)firstVertex, (uint)firstInstance);
	}

	/// <summary>
	/// Draw primitives with indexed vertices.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdDrawIndexed.html">vkCmdDrawIndexed</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void DrawIndexed(int indexCount, int instanceCount = 1, int firstIndex = 0, int vertexOffset = 0, int firstInstance = 0)
	{
		vkCmdDrawIndexed(commandBuffer, (uint)indexCount, (uint)instanceCount, (uint)firstIndex, vertexOffset, (uint)firstInstance);
	}

	/// <summary>
	/// Copy data from a buffer into an image.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdCopyBufferToImage.html">vkCmdCopyBufferToImage</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void CopyBufferToImage(Buffer buffer, Image image, ImageLayout layout, params BufferImageCopy[] regions)
	{
		if (buffer == null || image == null || regions == null)
			throw new ArgumentNullException();

		vkCmdCopyBufferToImage(commandBuffer, buffer.Handle, image.Handle, layout, (uint)regions.Length, ref MemoryMarshal.GetArrayDataReference(regions));
	}

	/// <summary>
	/// Copy image data into a buffer.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdCopyImageToBuffer.html">vkCmdCopyImageToBuffer</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void CopyImageToBuffer(Image image, Buffer buffer, ImageLayout layout, params BufferImageCopy[] regions)
	{
		if (buffer == null || image == null || regions == null)
			throw new ArgumentNullException();

		vkCmdCopyImageToBuffer(commandBuffer, image.Handle, layout, buffer.Handle, (uint)regions.Length, ref MemoryMarshal.GetArrayDataReference(regions));
	}

	/// <summary>
	/// Insert a memory dependency.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdPipelineBarrier.html">vkCmdPipelineBarrier</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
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

	/// <summary>
	/// Insert a memory dependency.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdPipelineBarrier2.html">vkCmdPipelineBarrier2</see></term>
	/// <description>Provided by: VK_VERSION_1_3</description>
	/// </item>
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdPipelineBarrier2KHR.html">vkCmdPipelineBarrier2KHR</see></term>
	/// <description>Provided by: VK_KHR_synchronization2</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void PipelineBarrier2(DependencyInfo dependencyInfo)
	{
#if VK_VERSION_1_3_OR_GREATER
		vkCmdPipelineBarrier2(commandBuffer, in dependencyInfo);
#elif VK_KHR_synchronization2
		vkCmdPipelineBarrier2KHR(commandBuffer, in dependencyInfo);
#else
		if (device.ApiVersion >= VK_VERSION_1_3)
			vkCmdPipelineBarrier2(commandBuffer, in dependencyInfo);
		else
			vkCmdPipelineBarrier2KHR(commandBuffer, in dependencyInfo);
#endif
	}

	/// <summary>
	/// Write a device timestamp into a query object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdWriteTimestamp.html">vkCmdWriteTimestamp</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void WriteTimestamp(PipelineStage pipelineStage, QueryPool queryPool, uint query)
	{
		vkCmdWriteTimestamp(commandBuffer, pipelineStage, queryPool.Handle, query);
	}

	/// <summary>
	/// Open a command buffer debug label region.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdBeginDebugUtilsLabelEXT.html">vkCmdBeginDebugUtilsLabelEXT</see></term>
	/// <description>Provided by: VK_EXT_debug_utils</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void BeginDebugUtilsLabel(DebugUtilsLabel label)
	{
		vkCmdBeginDebugUtilsLabelEXT(commandBuffer, in label);
	}

	/// <summary>
	/// Close a command buffer label region.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCmdEndDebugUtilsLabelEXT.html">vkCmdEndDebugUtilsLabelEXT</see></term>
	/// <description>Provided by: VK_EXT_debug_utils</description>
	/// </item>
	/// </list>
	/// </remarks>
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
