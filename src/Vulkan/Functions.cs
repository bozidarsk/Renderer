using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

using static Vulkan.Constants;

namespace Vulkan;

#pragma warning disable IDE0051, IDE1006

internal static unsafe class Functions
{
	private static readonly nint lib = NativeLibrary.Load(VK_LIB);

	private static nint GetLibraryFunction(string name)
	{
		if (name == null)
			throw new ArgumentNullException();

		return NativeLibrary.GetExport(lib, name);
	}

	private static nint GetInstanceFunction(nint handle, string name)
	{
		if (handle == 0 || name == null)
			throw new ArgumentNullException();

		return NativeLibrary.TryGetExport(lib, name, out nint address) ? address : vkGetInstanceProcAddr(handle, name);

		[DllImport(VK_LIB)] static extern nint vkGetInstanceProcAddr(nint handle, string name);
	}

	private static nint GetDeviceFunction(nint handle, string name)
	{
		if (handle == 0 || name == null)
			throw new ArgumentNullException();

		return NativeLibrary.TryGetExport(lib, name, out nint address) ? address : vkGetDeviceProcAddr(handle, name);

		[DllImport(VK_LIB)] static extern nint vkGetDeviceProcAddr(nint handle, string name);
	}

	private static nint GetFunction([CallerMemberName] string name = null!) => GetLibraryFunction(name ?? throw new ArgumentNullException());

	private static nint GetFunction(InstanceHandle handle, [CallerMemberName] string name = null!) => GetInstanceFunction((nint)handle, name ?? throw new ArgumentNullException());

	private static nint GetFunction(BufferHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(BufferViewHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(CommandBufferHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(CommandPoolHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(DescriptorPoolHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(DescriptorSetHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(DescriptorSetLayoutHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(DeviceHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(DeviceMemoryHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(FenceHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(FramebufferHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(ImageHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(ImageViewHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(PipelineHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(PipelineLayoutHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(PipelineCacheHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(QueueHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(RenderPassHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(SamplerHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(SemaphoreHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(ShaderModuleHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(SurfaceHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(SwapchainHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());
	private static nint GetFunction(QueryPoolHandle handle, [CallerMemberName] string name = null!) => GetDeviceFunction((nint)handle, name ?? throw new ArgumentNullException());

	public static Result vkSetDebugUtilsObjectNameEXT(
		DeviceHandle device,
		in DebugUtilsObjectNameInfo nameInfo
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in DebugUtilsObjectNameInfo, Result>)GetFunction(device))
			(device, nameInfo)
	;

	public static Result vkCreateDebugUtilsMessengerEXT(
		InstanceHandle instance,
		in DebugUtilsMessengerCreateInfo createInfo,
		AllocationCallbacksHandle allocator,
		out DebugUtilsMessengerHandle messenger
	) => (
		(delegate* unmanaged[Cdecl]<InstanceHandle, in DebugUtilsMessengerCreateInfo, AllocationCallbacksHandle, out DebugUtilsMessengerHandle, Result>)GetFunction(instance))
			(instance, in createInfo, allocator, out messenger)
	;

	public static void vkDestroyDebugUtilsMessengerEXT(
		InstanceHandle instance,
		DebugUtilsMessengerHandle messenger,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<InstanceHandle, DebugUtilsMessengerHandle, AllocationCallbacksHandle, void>)GetFunction(instance))
			(instance, messenger, allocator)
	;

	public static void vkCmdBeginDebugUtilsLabelEXT(
		CommandBufferHandle commandBuffer,
		in DebugUtilsLabel label
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, in DebugUtilsLabel, void>)GetFunction(commandBuffer))
			(commandBuffer, in label)
	;

	public static void vkCmdEndDebugUtilsLabelEXT(
		CommandBufferHandle commandBuffer
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, void>)GetFunction(commandBuffer))
			(commandBuffer)
	;

	public static void vkCmdSetVertexInputEXT(
		CommandBufferHandle commandBuffer,
		uint bindingDescriptionsCount,
		ref VertexInputBindingDescription2 bindingDescriptions,
		uint attributeDescriptionsCount,
		ref VertexInputAttributeDescription2 attributeDescriptions
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, uint, ref VertexInputBindingDescription2, uint, ref VertexInputAttributeDescription2, void>)GetFunction(commandBuffer))
			(commandBuffer, bindingDescriptionsCount, ref bindingDescriptions, attributeDescriptionsCount, ref attributeDescriptions)
	;

	public static void vkCmdSetColorBlendEnableEXT(
		CommandBufferHandle commandBuffer,
		uint firstAttachment,
		uint attachmentCount,
		ref bool32 colorBlendEnables
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, uint, uint, ref bool32, void>)GetFunction(commandBuffer))
			(commandBuffer, firstAttachment, attachmentCount, ref colorBlendEnables)
	;

	public static void vkCmdSetColorBlendEquationEXT(
		CommandBufferHandle commandBuffer,
		uint firstAttachment,
		uint attachmentCount,
		ref ColorBlendEquation colorBlendEquations
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, uint, uint, ref ColorBlendEquation, void>)GetFunction(commandBuffer))
			(commandBuffer, firstAttachment, attachmentCount, ref colorBlendEquations)
	;

	public static void vkCmdPushDescriptorSet(
		CommandBufferHandle commandBuffer,
		PipelineBindPoint bindPoint,
		PipelineLayoutHandle layout,
		uint set,
		uint descriptorWriteCount,
		ref WriteDescriptorSet pDescriptorWrites
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, PipelineBindPoint, PipelineLayoutHandle, uint, uint, ref WriteDescriptorSet, void>)GetFunction(commandBuffer))
			(commandBuffer, bindPoint, layout, set, descriptorWriteCount, ref pDescriptorWrites)
	;

	public static void vkCmdPushDescriptorSetKHR(
		CommandBufferHandle commandBuffer,
		PipelineBindPoint bindPoint,
		PipelineLayoutHandle layout,
		uint set,
		uint descriptorWriteCount,
		ref WriteDescriptorSet pDescriptorWrites
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, PipelineBindPoint, PipelineLayoutHandle, uint, uint, ref WriteDescriptorSet, void>)GetFunction(commandBuffer))
			(commandBuffer, bindPoint, layout, set, descriptorWriteCount, ref pDescriptorWrites)
	;

	public static void vkCmdSetCullMode(
		CommandBufferHandle commandBuffer,
		CullMode mode
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, CullMode, void>)GetFunction(commandBuffer))
			(commandBuffer, mode)
	;

	public static void vkCmdSetCullModeEXT(
		CommandBufferHandle commandBuffer,
		CullMode mode
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, CullMode, void>)GetFunction(commandBuffer))
			(commandBuffer, mode)
	;

	public static void vkCmdSetFrontFace(
		CommandBufferHandle commandBuffer,
		FrontFace frontFace
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, FrontFace, void>)GetFunction(commandBuffer))
			(commandBuffer, frontFace)
	;

	public static void vkCmdSetFrontFaceEXT(
		CommandBufferHandle commandBuffer,
		FrontFace frontFace
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, FrontFace, void>)GetFunction(commandBuffer))
			(commandBuffer, frontFace)
	;

	public static Result vkAcquireNextImageKHR(
		DeviceHandle device,
		SwapchainHandle swapchain,
		ulong timeout,
		SemaphoreHandle semaphore,
		FenceHandle fence,
		out uint imageIndex
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, SwapchainHandle, ulong, SemaphoreHandle, FenceHandle, out uint, Result>)GetFunction(device))
			(device, swapchain, timeout, semaphore, fence, out imageIndex)
	;

	public static Result vkAllocateCommandBuffers(
		DeviceHandle device,
		in CommandBufferAllocateInfo createInfo,
		ref CommandBufferHandle pCommandBuffers
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in CommandBufferAllocateInfo, ref CommandBufferHandle, Result>)GetFunction(device))
			(device, in createInfo, ref pCommandBuffers)
	;

	public static Result vkAllocateDescriptorSets(
		DeviceHandle device,
		in DescriptorSetAllocateInfo createInfo,
		ref DescriptorSetHandle pDescriptorSets
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in DescriptorSetAllocateInfo, ref DescriptorSetHandle, Result>)GetFunction(device))
			(device, in createInfo, ref pDescriptorSets)
	;

	public static Result vkAllocateMemory(
		DeviceHandle device,
		in MemoryAllocateInfo createInfo,
		AllocationCallbacksHandle allocator,
		out DeviceMemoryHandle deviceMemory
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in MemoryAllocateInfo, AllocationCallbacksHandle, out DeviceMemoryHandle, Result>)GetFunction(device))
			(device, in createInfo, allocator, out deviceMemory)
	;

	public static Result vkBeginCommandBuffer(
		CommandBufferHandle commandBuffer,
		in CommandBufferBeginInfo beginInfo
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, in CommandBufferBeginInfo, Result>)GetFunction(commandBuffer))
			(commandBuffer, in beginInfo)
	;

	public static Result vkBindBufferMemory(
		DeviceHandle device,
		BufferHandle buffer,
		DeviceMemoryHandle memory,
		DeviceSize offset
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, BufferHandle, DeviceMemoryHandle, DeviceSize, Result>)GetFunction(device))
			(device, buffer, memory, offset)
	;

	public static Result vkBindImageMemory(
		DeviceHandle device,
		ImageHandle image,
		DeviceMemoryHandle memory,
		DeviceSize offset
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, ImageHandle, DeviceMemoryHandle, DeviceSize, Result>)GetFunction(device))
			(device, image, memory, offset)
	;

	public static Result vkCmdBeginRenderPass(
		CommandBufferHandle commandBuffer,
		in RenderPassBeginInfo renderPassInfo,
		SubpassContents contents
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, in RenderPassBeginInfo, SubpassContents, Result>)GetFunction(commandBuffer))
			(commandBuffer, in renderPassInfo, contents)
	;

	public static Result vkCreateBuffer(
		DeviceHandle device,
		in BufferCreateInfo createInfo,
		AllocationCallbacksHandle allocator,
		out BufferHandle buffer
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in BufferCreateInfo, AllocationCallbacksHandle, out BufferHandle, Result>)GetFunction(device))
			(device, in createInfo, allocator, out buffer)
	;

	public static Result vkCreateCommandPool(
		DeviceHandle device,
		in CommandPoolCreateInfo createInfo,
		AllocationCallbacksHandle allocator,
		out CommandPoolHandle commandPool
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in CommandPoolCreateInfo, AllocationCallbacksHandle, out CommandPoolHandle, Result>)GetFunction(device))
			(device, in createInfo, allocator, out commandPool)
	;

	public static Result vkCreateDescriptorPool(
		DeviceHandle device,
		in DescriptorPoolCreateInfo createInfo,
		AllocationCallbacksHandle allocator,
		out DescriptorPoolHandle descriptorPool
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in DescriptorPoolCreateInfo, AllocationCallbacksHandle, out DescriptorPoolHandle, Result>)GetFunction(device))
			(device, in createInfo, allocator, out descriptorPool)
	;

	public static Result vkCreateDescriptorSetLayout(
		DeviceHandle device,
		in DescriptorSetLayoutCreateInfo createInfo,
		AllocationCallbacksHandle allocator,
		out DescriptorSetLayoutHandle descriptorSetLayout
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in DescriptorSetLayoutCreateInfo, AllocationCallbacksHandle, out DescriptorSetLayoutHandle, Result>)GetFunction(device))
			(device, in createInfo, allocator, out descriptorSetLayout)
	;

	public static Result vkCreateDevice(
		PhysicalDeviceHandle physicalDevice,
		in DeviceCreateInfo createInfo,
		AllocationCallbacksHandle allocator,
		out DeviceHandle device
	) => (
		(delegate* unmanaged[Cdecl]<PhysicalDeviceHandle, in DeviceCreateInfo, AllocationCallbacksHandle, out DeviceHandle, Result>)GetFunction())
			(physicalDevice, in createInfo, allocator, out device)
	;

	public static Result vkCreateFence(
		DeviceHandle device,
		in FenceCreateInfo createInfo,
		AllocationCallbacksHandle allocator,
		out FenceHandle fence
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in FenceCreateInfo, AllocationCallbacksHandle, out FenceHandle, Result>)GetFunction(device))
			(device, in createInfo, allocator, out fence)
	;

	public static Result vkCreateFramebuffer(
		DeviceHandle device,
		in FramebufferCreateInfo createInfo,
		AllocationCallbacksHandle allocator,
		out FramebufferHandle framebuffer
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in FramebufferCreateInfo, AllocationCallbacksHandle, out FramebufferHandle, Result>)GetFunction(device))
			(device, in createInfo, allocator, out framebuffer)
	;

	public static Result vkCreateGraphicsPipelines(
		DeviceHandle device,
		PipelineCacheHandle cache,
		uint count,
		ref GraphicsPipelineCreateInfo createInfos,
		AllocationCallbacksHandle allocator,
		out PipelineHandle graphicsPipeline
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, PipelineCacheHandle, uint, ref GraphicsPipelineCreateInfo, AllocationCallbacksHandle, out PipelineHandle, Result>)GetFunction(device))
			(device, cache, count, ref createInfos, allocator, out graphicsPipeline)
	;

	public static Result vkCreateImage(
		DeviceHandle device,
		in ImageCreateInfo createInfo,
		AllocationCallbacksHandle allocator,
		out ImageHandle image
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in ImageCreateInfo, AllocationCallbacksHandle, out ImageHandle, Result>)GetFunction(device))
			(device, in createInfo, allocator, out image)
	;

	public static Result vkCreateImageView(
		DeviceHandle device,
		in ImageViewCreateInfo createInfo,
		AllocationCallbacksHandle allocator,
		out ImageViewHandle imageView
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in ImageViewCreateInfo, AllocationCallbacksHandle, out ImageViewHandle, Result>)GetFunction(device))
			(device, in createInfo, allocator, out imageView)
	;

	public static Result vkCreateInstance(
		in InstanceCreateInfo info,
		AllocationCallbacksHandle allocator,
		out InstanceHandle instance
	) => (
		(delegate* unmanaged[Cdecl]<in InstanceCreateInfo, AllocationCallbacksHandle, out InstanceHandle, Result>)GetFunction())
			(in info, allocator, out instance)
	;

	public static Result vkCreatePipelineLayout(
		DeviceHandle device,
		in PipelineLayoutCreateInfo createInfo,
		AllocationCallbacksHandle allocator,
		out PipelineLayoutHandle pipelineLayout
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in PipelineLayoutCreateInfo, AllocationCallbacksHandle, out PipelineLayoutHandle, Result>)GetFunction(device))
			(device, in createInfo, allocator, out pipelineLayout)
	;

	public static Result vkCreateQueryPool(
		DeviceHandle device,
		in QueryPoolCreateInfo createInfo,
		AllocationCallbacksHandle allocator,
		out QueryPoolHandle framebuffer
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in QueryPoolCreateInfo, AllocationCallbacksHandle, out QueryPoolHandle, Result>)GetFunction(device))
			(device, in createInfo, allocator, out framebuffer)
	;

	public static Result vkCreateRenderPass(
		DeviceHandle device,
		in RenderPassCreateInfo createInfo,
		AllocationCallbacksHandle allocator,
		out RenderPassHandle renderPass
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in RenderPassCreateInfo, AllocationCallbacksHandle, out RenderPassHandle, Result>)GetFunction(device))
			(device, in createInfo, allocator, out renderPass)
	;

	public static Result vkCreateSampler(
		DeviceHandle device,
		in SamplerCreateInfo createInfo,
		AllocationCallbacksHandle allocator,
		out SamplerHandle sampler
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in SamplerCreateInfo, AllocationCallbacksHandle, out SamplerHandle, Result>)GetFunction(device))
			(device, in createInfo, allocator, out sampler)
	;

	public static Result vkCreateSemaphore(
		DeviceHandle device,
		in SemaphoreCreateInfo createInfo,
		AllocationCallbacksHandle allocator,
		out SemaphoreHandle semaphore
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in SemaphoreCreateInfo, AllocationCallbacksHandle, out SemaphoreHandle, Result>)GetFunction(device))
			(device, in createInfo, allocator, out semaphore)
	;

	public static Result vkCreateShaderModule(
		DeviceHandle device,
		in ShaderModuleCreateInfo createInfo,
		AllocationCallbacksHandle allocator,
		out ShaderModuleHandle shaderModule
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in ShaderModuleCreateInfo, AllocationCallbacksHandle, out ShaderModuleHandle, Result>)GetFunction(device))
			(device, in createInfo, allocator, out shaderModule)
	;

	public static Result vkCreateSwapchainKHR(
		DeviceHandle device,
		in SwapchainCreateInfo createInfo,
		AllocationCallbacksHandle allocator,
		out SwapchainHandle swapchain
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in SwapchainCreateInfo, AllocationCallbacksHandle, out SwapchainHandle, Result>)GetFunction(device))
			(device, in createInfo, allocator, out swapchain)
	;

	public static Result vkEndCommandBuffer(
		CommandBufferHandle commandBuffer
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, Result>)GetFunction(commandBuffer))
			(commandBuffer)
	;

	public static Result vkEnumerateDeviceExtensionProperties(
		PhysicalDeviceHandle physicalDevice,
		string? layerName,
		out uint count,
		ref ExtensionProperties pProperties
	) => (
		(delegate* unmanaged[Cdecl]<PhysicalDeviceHandle, string?, out uint, ref ExtensionProperties, Result>)GetFunction())
			(physicalDevice, layerName, out count, ref pProperties)
	;

	public static Result vkEnumerateInstanceExtensionProperties(
		string? layerName,
		out uint count,
		ref ExtensionProperties pExtensions
	) => (
		(delegate* unmanaged[Cdecl]<string?, out uint, ref ExtensionProperties, Result>)GetFunction())
			(layerName, out count, ref pExtensions)
	;

	public static Result vkEnumerateInstanceLayerProperties(
		out uint count,
		ref LayerProperties pProperties
	) => (
		(delegate* unmanaged[Cdecl]<out uint, ref LayerProperties, Result>)GetFunction())
			(out count, ref pProperties)
	;

	public static Result vkEnumeratePhysicalDevices(
		InstanceHandle instance,
		out uint count,
		ref PhysicalDeviceHandle pDevices
	) => (
		(delegate* unmanaged[Cdecl]<InstanceHandle, out uint, ref PhysicalDeviceHandle, Result>)GetFunction(instance))
			(instance, out count, ref pDevices)
	;

	public static Result vkGetPhysicalDeviceSurfaceCapabilitiesKHR(
		PhysicalDeviceHandle physicalDevice,
		SurfaceHandle surface,
		out SurfaceCapabilities capabilities
	) => (
		(delegate* unmanaged[Cdecl]<PhysicalDeviceHandle, SurfaceHandle, out SurfaceCapabilities, Result>)GetFunction())
			(physicalDevice, surface, out capabilities)
	;

	public static Result vkGetPhysicalDeviceSurfaceFormatsKHR(
		PhysicalDeviceHandle physicalDevice,
		SurfaceHandle surface,
		out uint count,
		ref SurfaceFormat pFormats
	) => (
		(delegate* unmanaged[Cdecl]<PhysicalDeviceHandle, SurfaceHandle, out uint, ref SurfaceFormat, Result>)GetFunction())
			(physicalDevice, surface, out count, ref pFormats)
	;

	public static Result vkGetPhysicalDeviceSurfacePresentModesKHR(
		PhysicalDeviceHandle physicalDevice,
		SurfaceHandle surface,
		out uint count,
		ref PresentMode pModes
	) => (
		(delegate* unmanaged[Cdecl]<PhysicalDeviceHandle, SurfaceHandle, out uint, ref PresentMode, Result>)GetFunction())
			(physicalDevice, surface, out count, ref pModes)
	;

	public static Result vkGetPhysicalDeviceSurfaceSupportKHR(
		PhysicalDeviceHandle physicalDevice,
		uint queueFamilyIndex,
		SurfaceHandle surface,
		out bool32 supported
	) => (
		(delegate* unmanaged[Cdecl]<PhysicalDeviceHandle, uint, SurfaceHandle, out bool32, Result>)GetFunction())
			(physicalDevice, queueFamilyIndex, surface, out supported)
	;

	public static Result vkGetQueryPoolResults(
		DeviceHandle device,
		QueryPoolHandle queryPool,
		uint firstQuery,
		uint queryCount,
		nuint dataSize,
		ref byte data,
		DeviceSize stride,
		QueryResultFlags flags
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, QueryPoolHandle, uint, uint, nuint, ref byte, DeviceSize, QueryResultFlags, Result>)GetFunction(device))
			(device, queryPool, firstQuery, queryCount, dataSize, ref data, stride, flags)
	;

	public static Result vkGetSemaphoreCounterValue(
		DeviceHandle device,
		SemaphoreHandle semaphore,
		out ulong value
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, SemaphoreHandle, out ulong, Result>)GetFunction(device))
			(device, semaphore, out value)
	;

	public static Result vkGetSemaphoreCounterValueKHR(
		DeviceHandle device,
		SemaphoreHandle semaphore,
		out ulong value
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, SemaphoreHandle, out ulong, Result>)GetFunction(device))
			(device, semaphore, out value)
	;

	public static Result vkGetSwapchainImagesKHR(
		DeviceHandle device,
		SwapchainHandle swapchain,
		out uint count,
		ref ImageHandle pImages
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, SwapchainHandle, out uint, ref ImageHandle, Result>)GetFunction(device))
			(device, swapchain, out count, ref pImages)
	;

	public static Result vkMapMemory(
		DeviceHandle device,
		DeviceMemoryHandle deviceMemory,
		DeviceSize offset,
		DeviceSize size,
		MemoryMapFlags flags,
		out nint pDest
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, DeviceMemoryHandle, DeviceSize, DeviceSize, MemoryMapFlags, out nint, Result>)GetFunction(device))
			(device, deviceMemory, offset, size, flags, out pDest)
	;

	public static Result vkQueuePresentKHR(
		QueueHandle queue,
		in PresentInfo info
	) => (
		(delegate* unmanaged[Cdecl]<QueueHandle, in PresentInfo, Result>)GetFunction(queue))
			(queue, in info)
	;

	public static Result vkQueueSubmit(
		QueueHandle queue,
		uint count,
		ref SubmitInfo pInfos,
		FenceHandle fence
	) => (
		(delegate* unmanaged[Cdecl]<QueueHandle, uint, ref SubmitInfo, FenceHandle, Result>)GetFunction(queue))
			(queue, count, ref pInfos, fence)
	;

	public static Result vkQueueSubmit2(
		QueueHandle queue,
		uint count,
		ref SubmitInfo2 pInfos,
		FenceHandle fence
	) => (
		(delegate* unmanaged[Cdecl]<QueueHandle, uint, ref SubmitInfo2, FenceHandle, Result>)GetFunction(queue))
			(queue, count, ref pInfos, fence)
	;

	public static Result vkQueueSubmit2KHR(
		QueueHandle queue,
		uint count,
		ref SubmitInfo2 pInfos,
		FenceHandle fence
	) => (
		(delegate* unmanaged[Cdecl]<QueueHandle, uint, ref SubmitInfo2, FenceHandle, Result>)GetFunction(queue))
			(queue, count, ref pInfos, fence)
	;

	public static Result vkQueueWaitIdle(
		QueueHandle queue
	) => (
		(delegate* unmanaged[Cdecl]<QueueHandle, Result>)GetFunction(queue))
			(queue)
	;

	public static Result vkResetCommandBuffer(
		CommandBufferHandle commandBuffer,
		CommandBufferResetFlags flags
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, CommandBufferResetFlags, Result>)GetFunction(commandBuffer))
			(commandBuffer, flags)
	;

	public static Result vkUnmapMemory(
		DeviceHandle device,
		DeviceMemoryHandle deviceMemory
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, DeviceMemoryHandle, Result>)GetFunction(device))
			(device, deviceMemory)
	;

	public static Result vkWaitSemaphores(
		DeviceHandle device,
		in SemaphoreWaitInfo waitInfo,
		ulong timeout
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in SemaphoreWaitInfo, ulong, Result>)GetFunction(device))
			(device, in waitInfo, timeout)
	;

	public static Result vkWaitSemaphoresKHR(
		DeviceHandle device,
		in SemaphoreWaitInfo waitInfo,
		ulong timeout
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, in SemaphoreWaitInfo, ulong, Result>)GetFunction(device))
			(device, in waitInfo, timeout)
	;

	public static nint vkGetDeviceProcAddr(
		DeviceHandle device,
		string name
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, string, nint>)GetFunction(device))
			(device, name)
	;

	public static nint vkGetInstanceProcAddr(
		InstanceHandle instance,
		string name
	) => (
		(delegate* unmanaged[Cdecl]<InstanceHandle, string, nint>)GetFunction(instance))
			(instance, name)
	;

	public static void vkCmdBeginRendering(
		CommandBufferHandle commandBuffer,
		in RenderingInfo renderingInfo
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, in RenderingInfo, void>)GetFunction(commandBuffer))
			(commandBuffer, in renderingInfo)
	;

	public static void vkCmdBeginRenderingKHR(
		CommandBufferHandle commandBuffer,
		in RenderingInfo renderingInfo
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, in RenderingInfo, void>)GetFunction(commandBuffer))
			(commandBuffer, in renderingInfo)
	;

	public static void vkCmdBindDescriptorSets(
		CommandBufferHandle commandBuffer,
		PipelineBindPoint pipelineBindPoint,
		PipelineLayoutHandle layout,
		uint firstSet,
		uint descriptorSetCount,
		ref DescriptorSetHandle pDescriptorSets,
		uint dynamicOffsetCount,
		ref uint pDynamicOffsets
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, PipelineBindPoint, PipelineLayoutHandle, uint, uint, ref DescriptorSetHandle, uint, ref uint, void>)GetFunction(commandBuffer))
			(commandBuffer, pipelineBindPoint, layout, firstSet, descriptorSetCount, ref pDescriptorSets, dynamicOffsetCount, ref pDynamicOffsets)
	;

	public static void vkCmdBindIndexBuffer(
		CommandBufferHandle commandBuffer,
		BufferHandle buffer,
		DeviceSize offset,
		IndexType type
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, BufferHandle, DeviceSize, IndexType, void>)GetFunction(commandBuffer))
			(commandBuffer, buffer, offset, type)
	;

	public static void vkCmdBindPipeline(
		CommandBufferHandle commandBuffer,
		PipelineBindPoint bindPoint,
		PipelineHandle pipeline
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, PipelineBindPoint, PipelineHandle, void>)GetFunction(commandBuffer))
			(commandBuffer, bindPoint, pipeline)
	;

	public static void vkCmdBindVertexBuffers(
		CommandBufferHandle commandBuffer,
		uint firstBinding,
		uint bindingCount,
		ref BufferHandle pBuffers,
		ref DeviceSize pOffsets
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, uint, uint, ref BufferHandle, ref DeviceSize, void>)GetFunction(commandBuffer))
			(commandBuffer, firstBinding, bindingCount, ref pBuffers, ref pOffsets)
	;

	public static void vkCmdCopyBuffer(
		CommandBufferHandle commandBuffer,
		BufferHandle source,
		BufferHandle destination,
		uint regionCount,
		ref BufferCopy pRegions
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, BufferHandle, BufferHandle, uint, ref BufferCopy, void>)GetFunction(commandBuffer))
			(commandBuffer, source, destination, regionCount, ref pRegions)
	;

	public static void vkCmdCopyBufferToImage(
		CommandBufferHandle commandBuffer,
		BufferHandle buffer,
		ImageHandle image,
		ImageLayout layout,
		uint regionCount,
		ref BufferImageCopy pRegions
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, BufferHandle, ImageHandle, ImageLayout, uint, ref BufferImageCopy, void>)GetFunction(commandBuffer))
			(commandBuffer, buffer, image, layout, regionCount, ref pRegions)
	;

	public static void vkCmdCopyImageToBuffer(
		CommandBufferHandle commandBuffer,
		ImageHandle image,
		ImageLayout layout,
		BufferHandle buffer,
		uint regionCount,
		ref BufferImageCopy pRegions
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, ImageHandle, ImageLayout, BufferHandle, uint, ref BufferImageCopy, void>)GetFunction(commandBuffer))
			(commandBuffer, image, layout, buffer, regionCount, ref pRegions)
	;

	public static void vkCmdDraw(
		CommandBufferHandle commandBuffer,
		uint vertextCount,
		uint instanceCount,
		uint firstVertex,
		uint firstInstance
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, uint, uint, uint, uint, void>)GetFunction(commandBuffer))
			(commandBuffer, vertextCount, instanceCount, firstVertex, firstInstance)
	;

	public static void vkCmdDrawIndexed(
		CommandBufferHandle commandBuffer,
		uint indexCount,
		uint instanceCount,
		uint firstIndex,
		int vertexOffset,
		uint firstInstance
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, uint, uint, uint, int, uint, void>)GetFunction(commandBuffer))
			(commandBuffer, indexCount, instanceCount, firstIndex, vertexOffset, firstInstance)
	;

	public static void vkCmdEndRenderPass(
		CommandBufferHandle commandBuffer
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, void>)GetFunction(commandBuffer))
			(commandBuffer)
	;

	public static void vkCmdEndRendering(
		CommandBufferHandle commandBuffer
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, void>)GetFunction(commandBuffer))
			(commandBuffer)
	;

	public static void vkCmdEndRenderingKHR(
		CommandBufferHandle commandBuffer
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, void>)GetFunction(commandBuffer))
			(commandBuffer)
	;

	public static void vkCmdPipelineBarrier(
		CommandBufferHandle commandBuffer,
		PipelineStage srcStage,
		PipelineStage dstStage,
		DependencyFlags dependencyFlags,
		uint memoryBarrierCount,
		ref MemoryBarrier pMemoryBarriers,
		uint bufferMemoryBarrierCount,
		ref BufferMemoryBarrier pBufferMemoryBarriers,
		uint imageMemoryBarrierCount,
		ref ImageMemoryBarrier pImageMemoryBarriers
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, PipelineStage, PipelineStage, DependencyFlags, uint, ref MemoryBarrier, uint, ref BufferMemoryBarrier, uint, ref ImageMemoryBarrier, void>)GetFunction(commandBuffer))
			(commandBuffer, srcStage, dstStage, dependencyFlags, memoryBarrierCount, ref pMemoryBarriers, bufferMemoryBarrierCount, ref pBufferMemoryBarriers, imageMemoryBarrierCount, ref pImageMemoryBarriers)
	;

	public static void vkCmdPipelineBarrier2(
		CommandBufferHandle commandBuffer,
		in DependencyInfo dependencyInfo
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, in DependencyInfo, void>)GetFunction(commandBuffer))
			(commandBuffer, in dependencyInfo)
	;

	public static void vkCmdPipelineBarrier2KHR(
		CommandBufferHandle commandBuffer,
		in DependencyInfo dependencyInfo
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, in DependencyInfo, void>)GetFunction(commandBuffer))
			(commandBuffer, in dependencyInfo)
	;

	public static void vkCmdPushConstants(
		CommandBufferHandle commandBuffer,
		PipelineLayoutHandle layout,
		ShaderStage stage,
		uint offset,
		uint size,
		ref byte data
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, PipelineLayoutHandle, ShaderStage, uint, uint, ref byte, void>)GetFunction(commandBuffer))
			(commandBuffer, layout, stage, offset, size, ref data)
	;

	public static void vkCmdSetScissor(
		CommandBufferHandle commandBuffer,
		uint first,
		uint count,
		ref Rect2D pScissors
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, uint, uint, ref Rect2D, void>)GetFunction(commandBuffer))
			(commandBuffer, first, count, ref pScissors)
	;

	public static void vkCmdSetViewport(
		CommandBufferHandle commandBuffer,
		uint first,
		uint count,
		ref Viewport pViewports
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, uint, uint, ref Viewport, void>)GetFunction(commandBuffer))
			(commandBuffer, first, count, ref pViewports)
	;

	public static void vkCmdWriteTimestamp(
		CommandBufferHandle commandBuffer,
		PipelineStage pipelineStage,
		QueryPoolHandle queryPool,
		uint query
	) => (
		(delegate* unmanaged[Cdecl]<CommandBufferHandle, PipelineStage, QueryPoolHandle, uint, void>)GetFunction(commandBuffer))
			(commandBuffer, pipelineStage, queryPool, query)
	;

	public static void vkDestroyBuffer(
		DeviceHandle device,
		BufferHandle buffer,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, BufferHandle, AllocationCallbacksHandle, void>)GetFunction(device))
			(device, buffer, allocator)
	;

	public static void vkDestroyBufferView(
		DeviceHandle device,
		BufferViewHandle bufferView,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, BufferViewHandle, AllocationCallbacksHandle, void>)GetFunction(device))
			(device, bufferView, allocator)
	;

	public static void vkDestroyCommandPool(
		DeviceHandle device,
		CommandPoolHandle commandPool,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, CommandPoolHandle, AllocationCallbacksHandle, void>)GetFunction(device))
			(device, commandPool, allocator)
	;

	public static void vkDestroyDescriptorPool(
		DeviceHandle device,
		DescriptorPoolHandle descriptorPool,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, DescriptorPoolHandle, AllocationCallbacksHandle, void>)GetFunction(device))
			(device, descriptorPool, allocator)
	;

	public static void vkDestroyDescriptorSetLayout(
		DeviceHandle device,
		DescriptorSetLayoutHandle descriptorSetLayout,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, DescriptorSetLayoutHandle, AllocationCallbacksHandle, void>)GetFunction(device))
			(device, descriptorSetLayout, allocator)
	;

	public static void vkDestroyDevice(
		DeviceHandle device,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, AllocationCallbacksHandle, void>)GetFunction(device))
			(device, allocator)
	;

	public static void vkDestroyFence(
		DeviceHandle device,
		FenceHandle fence,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, FenceHandle, AllocationCallbacksHandle, void>)GetFunction(device))
			(device, fence, allocator)
	;

	public static void vkDestroyFramebuffer(
		DeviceHandle device,
		FramebufferHandle framebuffer,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, FramebufferHandle, AllocationCallbacksHandle, void>)GetFunction(device))
			(device, framebuffer, allocator)
	;

	public static void vkDestroyImage(
		DeviceHandle device,
		ImageHandle image,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, ImageHandle, AllocationCallbacksHandle, void>)GetFunction(device))
			(device, image, allocator)
	;

	public static void vkDestroyImageView(
		DeviceHandle device,
		ImageViewHandle imageView,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, ImageViewHandle, AllocationCallbacksHandle, void>)GetFunction(device))
			(device, imageView, allocator)
	;

	public static void vkDestroyInstance(
		InstanceHandle instance,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<InstanceHandle, AllocationCallbacksHandle, void>)GetFunction(instance))
			(instance, allocator)
	;

	public static void vkDestroyPipeline(
		DeviceHandle device,
		PipelineHandle pipeline,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, PipelineHandle, AllocationCallbacksHandle, void>)GetFunction(device))
			(device, pipeline, allocator)
	;

	public static void vkDestroyPipelineCache(
		DeviceHandle device,
		PipelineCacheHandle pipelineCache,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, PipelineCacheHandle, AllocationCallbacksHandle, void>)GetFunction(device))
			(device, pipelineCache, allocator)
	;

	public static void vkDestroyPipelineLayout(
		DeviceHandle device,
		PipelineLayoutHandle pipelineLayout,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, PipelineLayoutHandle, AllocationCallbacksHandle, void>)GetFunction(device))
			(device, pipelineLayout, allocator)
	;

	public static void vkDestroyQueryPool(
		DeviceHandle device,
		QueryPoolHandle framebuffer,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, QueryPoolHandle, AllocationCallbacksHandle, void>)GetFunction(device))
			(device, framebuffer, allocator)
	;

	public static void vkDestroyRenderPass(
		DeviceHandle device,
		RenderPassHandle renderPass,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, RenderPassHandle, AllocationCallbacksHandle, void>)GetFunction(device))
			(device, renderPass, allocator)
	;

	public static void vkDestroySampler(
		DeviceHandle device,
		SamplerHandle sampler,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, SamplerHandle, AllocationCallbacksHandle, void>)GetFunction(device))
			(device, sampler, allocator)
	;

	public static void vkDestroySemaphore(
		DeviceHandle device,
		SemaphoreHandle semaphore,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, SemaphoreHandle, AllocationCallbacksHandle, void>)GetFunction(device))
			(device, semaphore, allocator)
	;

	public static void vkDestroyShaderModule(
		DeviceHandle device,
		ShaderModuleHandle shaderModule,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, ShaderModuleHandle, AllocationCallbacksHandle, void>)GetFunction(device))
			(device, shaderModule, allocator)
	;

	public static void vkDestroySurfaceKHR(
		InstanceHandle instance,
		SurfaceHandle surface,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<InstanceHandle, SurfaceHandle, AllocationCallbacksHandle, void>)GetFunction(instance))
			(instance, surface, allocator)
	;

	public static void vkDestroySwapchainKHR(
		DeviceHandle device,
		SwapchainHandle swapchain,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, SwapchainHandle, AllocationCallbacksHandle, void>)GetFunction(device))
			(device, swapchain, allocator)
	;

	public static void vkDeviceWaitIdle(
		DeviceHandle device
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, void>)GetFunction(device))
			(device)
	;

	public static void vkFreeCommandBuffers(
		DeviceHandle device,
		CommandPoolHandle commandPool,
		uint bufferCount,
		ref CommandBufferHandle pBuffers
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, CommandPoolHandle, uint, ref CommandBufferHandle, void>)GetFunction(device))
			(device, commandPool, bufferCount, ref pBuffers)
	;

	public static void vkFreeDescriptorSets(
		DeviceHandle device,
		DescriptorPoolHandle descriptorPool,
		uint count,
		ref DescriptorSetHandle pDescriptorSets
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, DescriptorPoolHandle, uint, in DescriptorSetHandle, void>)GetFunction(device))
			(device, descriptorPool, count, in pDescriptorSets)
	;

	public static void vkFreeMemory(
		DeviceHandle device,
		DeviceMemoryHandle deviceMemory,
		AllocationCallbacksHandle allocator
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, DeviceMemoryHandle, AllocationCallbacksHandle, void>)GetFunction(device))
			(device, deviceMemory, allocator)
	;

	public static void vkGetBufferMemoryRequirements(
		DeviceHandle device,
		BufferHandle buffer,
		out MemoryRequirements requirements
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, BufferHandle, out MemoryRequirements, void>)GetFunction(device))
			(device, buffer, out requirements)
	;

	public static void vkGetDeviceQueue(
		DeviceHandle device,
		uint queueFamilyIndex,
		uint queueIndex,
		out QueueHandle queue
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, uint, uint, out QueueHandle, void>)GetFunction(device))
			(device, queueFamilyIndex, queueIndex, out queue)
	;

	public static void vkGetImageMemoryRequirements(
		DeviceHandle device,
		ImageHandle image,
		out MemoryRequirements requirements
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, ImageHandle, out MemoryRequirements, void>)GetFunction(device))
			(device, image, out requirements)
	;

	public static void vkGetPhysicalDeviceFeatures(
		PhysicalDeviceHandle physicalDevice,
		out PhysicalDeviceFeaturesStruct features
	) => (
		(delegate* unmanaged[Cdecl]<PhysicalDeviceHandle, out PhysicalDeviceFeaturesStruct, void>)GetFunction())
			(physicalDevice, out features)
	;

	public static void vkGetPhysicalDeviceFormatProperties(
		PhysicalDeviceHandle physicalDevice,
		Format format,
		out FormatProperties properties
	) => (
		(delegate* unmanaged[Cdecl]<PhysicalDeviceHandle, Format, out FormatProperties, void>)GetFunction())
			(physicalDevice, format, out properties)
	;

	public static void vkGetPhysicalDeviceMemoryProperties(
		PhysicalDeviceHandle physicalDevice,
		out PhysicalDeviceMemoryProperties properties
	) => (
		(delegate* unmanaged[Cdecl]<PhysicalDeviceHandle, out PhysicalDeviceMemoryProperties, void>)GetFunction())
			(physicalDevice, out properties)
	;

	public static void vkGetPhysicalDeviceProperties(
		PhysicalDeviceHandle physicalDevice,
		out PhysicalDeviceProperties properties
	) => (
		(delegate* unmanaged[Cdecl]<PhysicalDeviceHandle, out PhysicalDeviceProperties, void>)GetFunction())
			(physicalDevice, out properties)
	;

	public static void vkGetPhysicalDeviceProperties2(
		PhysicalDeviceHandle physicalDevice,
		ref PhysicalDeviceProperties2 properties
	) => (
		(delegate* unmanaged[Cdecl]<PhysicalDeviceHandle, ref PhysicalDeviceProperties2, void>)GetFunction())
			(physicalDevice, ref properties)
	;

	public static void vkGetPhysicalDeviceProperties2KHR(
		PhysicalDeviceHandle physicalDevice,
		ref PhysicalDeviceProperties2 properties
	) => (
		(delegate* unmanaged[Cdecl]<PhysicalDeviceHandle, ref PhysicalDeviceProperties2, void>)GetFunction())
			(physicalDevice, ref properties)
	;

	public static void vkGetPhysicalDeviceQueueFamilyProperties(
		PhysicalDeviceHandle physicalDevice,
		out uint count,
		ref QueueFamilyProperties pQueueFamilyProperties
	) => (
		(delegate* unmanaged[Cdecl]<PhysicalDeviceHandle, out uint, ref QueueFamilyProperties, void>)GetFunction())
			(physicalDevice, out count, ref pQueueFamilyProperties)
	;

	public static void vkResetFences(
		DeviceHandle device,
		uint fenceCount,
		ref FenceHandle pFences
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, uint, ref FenceHandle, void>)GetFunction(device))
			(device, fenceCount, ref pFences)
	;

	public static void vkUpdateDescriptorSets(
		DeviceHandle device,
		uint descriptorWriteCount,
		ref WriteDescriptorSet pDescriptorWrites,
		uint descriptorCopyCount,
		ref WriteDescriptorSet pDescriptorCopies
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, uint, ref WriteDescriptorSet, uint, ref WriteDescriptorSet, void>)GetFunction(device))
			(device, descriptorWriteCount, ref pDescriptorWrites, descriptorCopyCount, ref pDescriptorCopies)
	;

	public static void vkWaitForFences(
		DeviceHandle device,
		uint fenceCount,
		ref FenceHandle pFences,
		bool32 waitAll,
		ulong timeout
	) => (
		(delegate* unmanaged[Cdecl]<DeviceHandle, uint, ref FenceHandle, bool32, ulong, void>)GetFunction(device))
			(device, fenceCount, ref pFences, waitAll, timeout)
	;
}
