using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

using Vulkan;
using Renderer.UI;

namespace Renderer;

internal static partial class Renderer
{
	private static readonly Dictionary<Type, (VertexInputBindingDescription2[] Bindings, VertexInputAttributeDescription2[] Attributes)> vertexInputDescriptions = new();
	private static readonly Dictionary<(ShaderProgram, RenderTarget.Frame?), Pipeline> graphicsPipelines = new();

	private static (VertexInputBindingDescription2[] Bindings, VertexInputAttributeDescription2[] Attributes) CreateVertexInputDescriptions(Type vertexType)
	{
		if (vertexType == null)
			throw new ArgumentNullException();

		VertexInputBindingDescription[] bindingDescriptions = [
			new(
				binding: 0,
				stride: (uint)Marshal.SizeOf(vertexType),
				inputRate: VertexInputRate.Vertex
			)
		];

		VertexInputAttributeDescription[] attributeDescriptions =
			vertexType
			.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
			.Index()
			.Select(x =>
				new VertexInputAttributeDescription(
					location: (uint)x.Index,
					binding: 0,
					format: x.Item.FieldType switch
					{
						Type t when t == typeof(float) => Format.R32SFloat,
						Type t when t == typeof(double) => Format.R64SFloat,
						Type t when t == typeof(Color) => Format.R32G32B32A32SFloat,
						Type t when t == typeof(Vector2) => Format.R32G32SFloat,
						Type t when t == typeof(Vector3) => Format.R32G32B32SFloat,
						Type t when t == typeof(Vector4) => Format.R32G32B32A32SFloat,
						Type t when t == typeof(Vector2Int) => Format.R32G32SInt,
						Type t when t == typeof(Vector3Int) => Format.R32G32B32SInt,
						Type t when t == typeof(Vector4Int) => Format.R32G32B32A32SInt,
						_ => throw new ArgumentOutOfRangeException(nameof(Type), $"Cannot map field type '{x.Item.FieldType.FullName!}' to a format.")
					},
					offset: (uint)Marshal.OffsetOf(x.Item.DeclaringType!, x.Item.Name)
				)
			)
			.ToArray()
		;

		VertexInputBindingDescription2[] bindingDescriptions2 = bindingDescriptions.Select(x =>
			new VertexInputBindingDescription2(
				description: x,
				divisor: 1
			)
		).ToArray();

		VertexInputAttributeDescription2[] attributeDescriptions2 = attributeDescriptions.Select(x =>
			new VertexInputAttributeDescription2(
				description: x
			)
		).ToArray();

		return (bindingDescriptions2, attributeDescriptions2);
	}

	private static Pipeline CreateGraphicsPipeline(ShaderProgram shaderProgram, RenderTarget.Frame frame)
	{
		var inputAssembly = new PipelineInputAssemblyStateCreateInfo(
			flags: default,
			topology: PrimitiveTopology.TriangleList,
			primitiveRestartEnable: false
		);

		using var viewport = new PipelineViewportStateCreateInfo(
			flags: default,
			viewports: [default],
			scissors: [default]
		);

		var rasterization = new PipelineRasterizationStateCreateInfo(
			flags: default,
			depthClampEnable: false,
			rasterizerDiscardEnable: false,
			polygonMode: PolygonMode.Fill,
			cullMode: shaderProgram.CullMode ?? CullMode.Back,
			frontFace: shaderProgram.FrontFace ?? FrontFace.CounterClockwise,
			depthBiasEnable: false,
			depthBiasConstantFactor: 0f,
			depthBiasClamp: 0f,
			depthBiasSlopeFactor: 0f,
			lineWidth: 1f
		);

		using var multisample = new PipelineMultisampleStateCreateInfo(
			flags: default,
			rasterizationSamples: 1,
			sampleShadingEnable: false,
			minSampleShading: 1f,
			sampleMask: null,
			alphaToCoverageEnable: false,
			alphaToOneEnable: false
		);

		var depthStencil = new PipelineDepthStencilStateCreateInfo(
			flags: default,
			depthTestEnable: true,
			depthWriteEnable: true,
			depthCompareOp: CompareOp.Greater,
			depthBoundsTestEnable: false,
			stencilTestEnable: false,
			front: default,
			back: default,
			minDepthBounds: 0f,
			maxDepthBounds: 1f
		);

		var defaultBlending = new PipelineColorBlendAttachmentState(
			blendEnable: !(shaderProgram.DisableBlending ?? false),
			srcColorBlendFactor: shaderProgram.SourceBlendFactor ?? BlendFactor.One,
			dstColorBlendFactor: shaderProgram.DestinationBlendFactor ?? BlendFactor.Zero,
			colorBlendOp: shaderProgram.BlendOp ?? BlendOp.Add,
			srcAlphaBlendFactor: shaderProgram.SourceBlendFactor ?? BlendFactor.One,
			dstAlphaBlendFactor: shaderProgram.DestinationBlendFactor ?? BlendFactor.Zero,
			alphaBlendOp: shaderProgram.BlendOp ?? BlendOp.Add,
			colorWriteMask: ColorComponent.R | ColorComponent.G | ColorComponent.B | ColorComponent.A
		);

		using var colorBlend = new PipelineColorBlendStateCreateInfo(
			flags: default,
			logicOpEnable: false,
			logicOp: LogicOp.Copy,
			attachments: frame.ColorAttachments.Select(x => x.Blending ?? defaultBlending).ToArray(),
			blendConstants: default
		);

		using var dynamicState = new PipelineDynamicStateCreateInfo(
			flags: default,
			dynamicStates:
			[
				DynamicState.VertexInputEXT,
				DynamicState.Scissor,
				DynamicState.Viewport,
			]
		);

		var renderingInfo = new PipelineRenderingCreateInfo(
			viewMask: 0,
			colorAttachmentFormats: frame.ColorAttachments.Select(x => x.Format).ToArray(),
			depthAttachmentFormat: frame.DepthAttachment?.Format ?? Format.Undefined,
			stencilAttachmentFormat: frame.StencilAttachment?.Format ?? Format.Undefined
		);

		using var graphicsPipelineCreateInfo = new GraphicsPipelineCreateInfo(
			flags: default,
			stages: shaderProgram.Stages,
			vertexInputState: default,
			inputAssemblyState: inputAssembly,
			tessellationState: null,
			viewportState: viewport,
			rasterizationState: rasterization,
			multisampleState: multisample,
			depthStencilState: depthStencil,
			colorBlendState: colorBlend,
			dynamicState: dynamicState,
			layout: pipelineLayout,
			renderPass: null,
			subpass: 0,
			basePipeline: null,
			basePipelineIndex: -1
		);

		graphicsPipelineCreateInfo.Chain(ref renderingInfo);

		var pipeline = graphicsPipelineCreateInfo.CreateGraphicsPipeline(device, allocator);

		renderingInfo.Dispose();

		return pipeline;
	}

	private static bool CreateUniformBuffer(CommandBuffer cmd, uint frameIndex, IEnumerable<object?> data, out Vulkan.Buffer? buffer, out DeviceMemory? bufferMemory, out DeviceSize size)
	{
		var bytes = new List<byte>();

		foreach (var x in data)
		{
			(var currentSize, var alignment) = getTypeLayout(x?.GetType());

			if (currentSize == 0)
				continue;

			var padding = (bytes.Count % alignment != 0) ? alignment - (bytes.Count % alignment) : 0;

			bytes.AddRange(Enumerable.Repeat((byte)0, padding + currentSize));

			unsafe
			{
				fixed (byte* pointer = CollectionsMarshal.AsSpan(bytes))
					Marshal.StructureToPtr(x!, (nint)pointer + bytes.Count - padding - currentSize, false);
			}
		}

		size = (ulong)bytes.Count;

		if (size == 0)
		{
			buffer = null;
			bufferMemory = null;

			return false;
		}

		using var stagingBufferCreateInfo = new BufferCreateInfo(
			flags: default,
			size: size,
			usage: BufferUsage.TransferSrc,
			sharingMode: SharingMode.Concurrent,
			queueFamilyIndices: QueueFamilyIndices
		);

		var stagingBuffer = stagingBufferCreateInfo.CreateBuffer(device, allocator);

		var stagingBufferMemoryRequirements = stagingBuffer.GetMemoryRequirements();

		var stagingBufferAllocateInfo = new MemoryAllocateInfo(
			allocationSize: stagingBufferMemoryRequirements.Size,
			memoryTypeIndex: FindMemoryType(stagingBufferMemoryRequirements.MemoryType, MemoryProperty.HostVisible | MemoryProperty.HostCoherent)
		);

		var stagingBufferMemory = stagingBufferAllocateInfo.CreateDeviceMemory(device, allocator);
		stagingBufferMemory.Bind(stagingBuffer);

		unsafe
		{
			bytes.CopyTo(new Span<byte>((void*)stagingBufferMemory.Map(size: size, offset: default, flags: default), checked((int)(ulong)size)));
			stagingBufferMemory.Unmap();
		}

		using var bufferCreateInfo = new BufferCreateInfo(
			flags: default,
			size: size,
			usage: BufferUsage.TransferDst | BufferUsage.UniformBuffer,
			sharingMode: SharingMode.Concurrent,
			queueFamilyIndices: QueueFamilyIndices
		);

		buffer = bufferCreateInfo.CreateBuffer(device, allocator);

		var bufferMemoryRequirements = buffer.GetMemoryRequirements();

		var bufferAllocateInfo = new MemoryAllocateInfo(
			allocationSize: bufferMemoryRequirements.Size,
			memoryTypeIndex: FindMemoryType(bufferMemoryRequirements.MemoryType, MemoryProperty.DeviceLocal)
		);

		bufferMemory = bufferAllocateInfo.CreateDeviceMemory(device, allocator);
		bufferMemory.Bind(buffer);

		var copyRegion = new BufferCopy(
			sourceOffset: 0,
			destinationOffset: 0,
			size: size
		);

		using var dependencyInfo = new DependencyInfo(
			dependencyFlags: default,
			memoryBarriers: null,
			bufferMemoryBarriers:
			[
				new(
					srcStage: PipelineStage2.Transfer,
					srcAccess: Access2.TransferWrite,
					dstStage: PipelineStage2.VertexShader | PipelineStage2.FragmentShader,
					dstAccess: Access2.UniformRead,
					srcQueueFamilyIndex: ~0u,
					dstQueueFamilyIndex: ~0u,
					buffer: buffer,
					offset: 0,
					size: size
				)
			],
			imageMemoryBarriers: null
		);

		cmd.CopyBuffer(stagingBuffer, buffer, [copyRegion]);
		cmd.PipelineBarrier2(dependencyInfo);

		lock (toBeDisposedLock)
		{
			toBeDisposed[frameIndex].Add(stagingBufferMemory);
			toBeDisposed[frameIndex].Add(stagingBuffer);
		}

		return true;

		static (int Size, int Alignment) getTypeLayout(Type? x) => x switch
		{
			Type t when t == typeof(bool) => (4, 4),
			Type t when t == typeof(int) => (4, 4),
			Type t when t == typeof(uint) => (4, 4),
			Type t when t == typeof(float) => (4, 4),
			Type t when t == typeof(double) => (8, 8),
			Type t when t == typeof(Vector2) => (8, 8),
			Type t when t == typeof(Vector2Int) => (8, 8),
			Type t when t == typeof(Vector3) => (12, 16),
			Type t when t == typeof(Vector3Int) => (12, 16),
			Type t when t == typeof(Vector4) => (16, 16),
			Type t when t == typeof(Vector4Int) => (16, 16),
			Type t when t == typeof(Matrix4x4) => (64, 16),
			Type t when t == typeof(Quaternion) => (16, 16),
			Type t when t == typeof(Color) => (16, 16),
			_ => (0, 0)
		};
	}

	private static void StartRendering(CommandBuffer cmd, RenderTarget.Frame frame, uint frameIndex, IEnumerable<SceneObject> objects)
	{
		using var globalDescriptorWrite = new WriteDescriptorSet(
			destinationSet: default,
			destinationBinding: (uint)GLOBAL_UNIFORMS_BINDING,
			destinationArrayElement: 0,
			descriptorType: DescriptorType.UniformBuffer,
			imageInfos: null,
			bufferInfos: [new(buffer: globalUniformBuffers[frameIndex].VkBuffer, offset: default, range: globalUniformBuffers[frameIndex].Size)],
			texelBufferViews: null
		);

		var objectsList = objects.ToList();
		var objectUniformBuffers = new Dictionary<SceneObject, (Vulkan.Buffer Buffer, DeviceMemory BufferMemory, DeviceSize Size)>();

		foreach (var obj in objectsList)
		{
			var material = obj.GetComponent<MeshRenderer>().Material;

			if (CreateUniformBuffer(cmd, frameIndex, material.Uniforms, out var uniformBuffer, out var uniformBufferMemory, out var uniformBufferSize))
			{
				lock (toBeDisposedLock)
				{
					toBeDisposed[frameIndex].Add(uniformBufferMemory!);
					toBeDisposed[frameIndex].Add(uniformBuffer!);
				}

				objectUniformBuffers[obj] = (uniformBuffer!, uniformBufferMemory!, uniformBufferSize!);
			}
		}

		cmd.PipelineBarrier2(frame.BeginDependencyInfo);
		cmd.BeginRendering(frame.RenderingInfo);

		foreach (var obj in objectsList)
		{
			var material = obj.GetComponent<MeshRenderer>().Material;
			var mesh = obj.GetComponent<MeshFilter>().Mesh;

			if (!graphicsPipelines.TryGetValue((material.ShaderProgram, frame), out var graphicsPipeline))
			{
				graphicsPipeline = CreateGraphicsPipeline(material.ShaderProgram, frame);
				graphicsPipelines[(material.ShaderProgram, frame)] = graphicsPipeline;
			}

			if (!vertexInputDescriptions.TryGetValue(mesh.VertexType, out var vertexInputDescription))
			{
				vertexInputDescription = CreateVertexInputDescriptions(mesh.VertexType);
				vertexInputDescriptions[mesh.VertexType] = vertexInputDescription;
			}

			cmd.BindPipeline(graphicsPipeline, PipelineBindPoint.Graphics);
			cmd.SetScissors(new Rect2D(offset: new(0, 0), extent: frame.Extent));
			cmd.SetViewports(new Viewport(x: 0, y: 0, width: frame.Width, height: frame.Height, minDepth: 0f, maxDepth: 1f));
			cmd.SetVertexInput(vertexInputDescription.Bindings, vertexInputDescription.Attributes);
			cmd.BindVertexBuffers(mesh.VertexBuffer.VkBuffer);
			cmd.BindIndexBuffer(mesh.IndexBuffer.VkBuffer, mesh.IndexType);
			cmd.PushDescriptorSet(PipelineBindPoint.Graphics, pipelineLayout, globalDescriptorWrite);

			var pushConstants = new PushConstants(obj.Model, (obj is UIObject uiObject) ? uiObject.Id : 0);
			cmd.PushConstants(pipelineLayout, ShaderStage.All, offset: 0, size: (uint)Marshal.SizeOf<PushConstants>(), ref Unsafe.As<PushConstants, byte>(ref pushConstants));

			if (objectUniformBuffers.TryGetValue(obj, out var objectUniforms))
			{
				using var objectDescriptorWrite = new WriteDescriptorSet(
					destinationSet: default,
					destinationBinding: (uint)OBJECT_UNIFORMS_BINDING,
					destinationArrayElement: 0,
					descriptorType: DescriptorType.UniformBuffer,
					imageInfos: null,
					bufferInfos: [new(buffer: objectUniforms.Buffer!, offset: default, range: objectUniforms.Size)],
					texelBufferViews: null
				);

				cmd.PushDescriptorSet(PipelineBindPoint.Graphics, pipelineLayout, objectDescriptorWrite);
			}

			var textures = material.Uniforms
				.OfType<Texture>()
				.Index()
				.Select(x => new WriteDescriptorSet(
						destinationSet: default,
						destinationBinding: (uint)(TEXTURES_BINDING + x.Index),
						destinationArrayElement: 0,
						descriptorType: DescriptorType.CombinedImageSampler,
						imageInfos: [new DescriptorImageInfo(sampler: x.Item.Sampler, imageView: x.Item.ImageView, imageLayout: ImageLayout.ShaderReadOnlyOptimal)],
						bufferInfos: null,
						texelBufferViews: null
					)
				)
				.ToArray()
			;

			if (textures.Length > 0)
			{
				cmd.PushDescriptorSet(PipelineBindPoint.Graphics, pipelineLayout, textures);

				lock (toBeDisposedLock)
					foreach (var x in textures)
						toBeDisposed[frameIndex].Add(x);
			}

			cmd.DrawIndexed(mesh.IndexCount);
		}

		cmd.EndRendering();
		cmd.PipelineBarrier2(frame.EndDependencyInfo);
	}

	public static async Task DrawFrame(RenderTarget target, Matrix4x4 projection, Matrix4x4 view, IEnumerable<SceneObject> objects)
	{
		if (objects == null)
			throw new ArgumentNullException();

		uint frameIndex = currentFrame;

		lock (toBeDisposedLock)
		{
			foreach (var x in toBeDisposed[frameIndex])
				x.Dispose();

			toBeDisposed[frameIndex].Clear();
		}

		var globalUniforms = globalUniformBuffers[frameIndex].Map<GlobalUniforms>();
		globalUniforms[0] = new GlobalUniforms(view.Inversed, projection, view.t);
		globalUniformBuffers[frameIndex].Unmap();

		var frame = await target.GetNextFrameAsync();
		await graphicsQueueContext.SubmitAsync(cmd => StartRendering(cmd, frame, frameIndex, objects));
		target.Present();

		if (++currentFrame >= maxFrames)
			currentFrame = 0;
	}
}
