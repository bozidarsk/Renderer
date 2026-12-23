using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Globalization;
using System.Runtime.InteropServices;

using Vulkan;

namespace Renderer;

#pragma warning disable CS8618

internal static partial class Renderer
{
	private static bool isInitialized = false;

	private static AllocationCallbacks? allocator;

	private static uint currentFrame = 0;
	private static uint maxFrames => 5;

	private static Instance instance;
	private static DebugUtilsMessenger? debugUtilsMessenger;
	private static PhysicalDevice physicalDevice;
	private static Device device;
	private static PipelineLayout pipelineLayout;
	private static DescriptorSetLayout descriptorSetLayout;
	private static Buffer[] globalUniformBuffers;

	private static uint[] queueFamilyIndices;
	private static QueueContext graphicsQueueContext, presentationQueueContext, computeQueueContext, transferQueueContext;

	private static readonly Lock toBeDisposedLock = new();
	private static HashSet<IDisposable>[] toBeDisposed;

	private static readonly Lock assetsLock = new();
	private static readonly HashSet<WeakReference> assets = [];

	public static AllocationCallbacks? Allocator => allocator;
	public static Instance Instance => instance ?? throw new NullReferenceException("Instance has not been initialized.");
	public static PhysicalDevice PhysicalDevice => physicalDevice ?? throw new NullReferenceException("PhysicalDevice has not been initialized.");
	public static Device Device => device ?? throw new NullReferenceException("Device has not been initialized.");

	public static uint[] QueueFamilyIndices => queueFamilyIndices ?? throw new NullReferenceException("QueueFamilyIndices have not been initialized.");
	public static QueueContext GraphicsQueueContext => graphicsQueueContext ?? throw new NullReferenceException("GraphicsQueueContext has not been initialized.");
	public static QueueContext PresentationQueueContext => presentationQueueContext ?? throw new NullReferenceException("PresentationQueueContext has not been initialized.");
	public static QueueContext ComputeQueueContext => computeQueueContext ?? throw new NullReferenceException("ComputeQueueContext has not been initialized.");
	public static QueueContext TransferQueueContext => transferQueueContext ?? throw new NullReferenceException("TransferQueueContext has not been initialized.");

	public static readonly int MAX_TEXTURES = int.TryParse(Environment.GetEnvironmentVariable("VK_MAX_TEXTURES"), out int value) ? value : 8;
	public static readonly int MAX_BUFFERS = int.TryParse(Environment.GetEnvironmentVariable("VK_MAX_BUFFERS"), out int value) ? value : 8;
	public static readonly int GLOBAL_UNIFORMS_BINDING = 0;
	public static readonly int OBJECT_UNIFORMS_BINDING = 1;
	public static readonly int TEXTURES_BINDING = 2;
	public static readonly int BUFFERS_BINDING = 2 + MAX_TEXTURES;

	public static uint MakeVersion(int major, int minor, int patch) => ((((uint)major) << 22) | (((uint)minor) << 12) | ((uint)patch));
	public static uint MakeApiVersion(int variant, int major, int minor, int patch) => ((((uint)variant) << 29) | (((uint)major) << 22) | (((uint)minor) << 12) | ((uint)patch));

	public static event EventHandler<DebugUtilsMessengerEventArgs>? DebugUtilsMessageReceived;
	private static readonly DebugUtilsMessengerCallbackEXT debugUtilsMessengerCallback = static (severity, type, in data, userData) =>
	{
		DebugUtilsMessageReceived?.Invoke(null, new(severity, type, data.Message, data.MessageIdName, data.MessageIdNumber, data.QueueLabels, data.CommandBufferLabels, data.Objects, userData));
		return false;
	};

	public static void ToBeDisposed(IDisposable disposable)
	{
		lock (toBeDisposedLock)
			toBeDisposed[currentFrame].Add(disposable);
	}

	public static void RegisterAsset(WeakReference assetReference)
	{
		lock (assetsLock)
			assets.Add(assetReference);
	}

	public static void UnregisterAsset(WeakReference assetReference)
	{
		lock (assetsLock)
			assets.Remove(assetReference);
	}

	public static uint FindMemoryType(uint typeFilter, MemoryProperty properties)
	{
		if (physicalDevice == default)
			throw new NullReferenceException("Physical device has not been initialized.");

		var memProperties = physicalDevice.GetMemoryProperties();
		int i = 0;

		foreach (var x in memProperties.MemoryTypes)
		{
			if ((typeFilter & (1 << i)) != 0 && x.Properties.HasFlag(properties))
				return (uint)i;

			i++;
		}

		throw new VulkanException("Failed to find suitable memory type.");
	}

	public static Format FindSupportedFormat(Format[] candidates, ImageTiling tiling, FormatFeatures features)
	{
		if (candidates == null)
			throw new ArgumentNullException();

		if (physicalDevice == default)
			throw new NullReferenceException("Physical device has not been initialized.");

		foreach (var format in candidates)
		{
			var properties = physicalDevice.GetFormatProperties(format);

			if (tiling == ImageTiling.Linear && properties.LinearTilingFeatures.HasFlag(features))
				return format;

			if (tiling == ImageTiling.Optimal && properties.OptimalTilingFeatures.HasFlag(features))
				return format;
		}

		throw new NullReferenceException("Failed to find supported format.");
	}

	private static void InitializeInstance()
	{
		using var appInfo = new ApplicationInfo(
			applicationName: "Vulkan Test",
			applicationVersion: MakeVersion(1, 0, 0),
			engineName: "No Engine",
			engineVersion: MakeVersion(1, 0, 0),
			apiVersion: MakeApiVersion(0, 1, 3, 0)
		);

		var extensions = new List<string>(GLFW.Program.RequiredInstanceExtensions!);
		extensions.Add("VK_KHR_portability_enumeration");
		extensions.Add("VK_EXT_debug_utils");
		extensions.Add("VK_KHR_get_physical_device_properties2");

		using var instanceCreateInfo = new InstanceCreateInfo(
			flags: InstanceCreateFlags.EnumeratePortabilityKHR,
			applicationInfo: appInfo,
			enabledLayerNames: ["VK_LAYER_KHRONOS_validation"],
			enabledExtensionNames: extensions.ToArray()
		);

		instance = instanceCreateInfo.CreateInstance(allocator);
	}

	private static void InitializeDebugUtilsMessenger()
	{
		if (!int.TryParse(Environment.GetEnvironmentVariable("VK_ENABLE_VALIDATION_LAYERS"), out var enable) || enable == 0)
			return;

		var debugUtilsMessengerCreateInfo = new DebugUtilsMessengerCreateInfo(
			flags: default,
			messageSeverity: DebugUtilsMessageSeverity.InfoEXT | DebugUtilsMessageSeverity.VerboseEXT | DebugUtilsMessageSeverity.WarningEXT | DebugUtilsMessageSeverity.ErrorEXT,
			messageType: DebugUtilsMessageType.GeneralEXT | DebugUtilsMessageType.ValidationEXT | DebugUtilsMessageType.PerformanceEXT,
			userCallback: debugUtilsMessengerCallback,
			userData: default
		);

		debugUtilsMessenger = debugUtilsMessengerCreateInfo.CreateDebugUtilsMessanger(instance, allocator);
	}

	private static void InitializePhysicalDevice()
	{
		var devices = instance.GetPhysicalDevices();
		PhysicalDevice? selectedDevice = null;

		if (uint.TryParse(Environment.GetEnvironmentVariable("VK_PHYSICAL_DEVICE_DEVICE_ID"), NumberStyles.HexNumber, null, out var deviceId))
			selectedDevice ??= devices.FirstOrDefault(x => x.GetProperties().DeviceID == deviceId) ?? throw new VulkanException($"No physical device has DeviceID of '0x{deviceId:X}'.");

		if (uint.TryParse(Environment.GetEnvironmentVariable("VK_PHYSICAL_DEVICE_VENDOR_ID"), NumberStyles.HexNumber, null, out var vendorId))
			selectedDevice ??= devices.FirstOrDefault(x => x.GetProperties().VendorID == vendorId) ?? throw new VulkanException($"No physical device has VendorID of '0x{vendorId:X}'.");

		if (Enum.TryParse<PhysicalDeviceType>(Environment.GetEnvironmentVariable("VK_PHYSICAL_DEVICE_TYPE"), true, out var type))
			selectedDevice ??= devices.FirstOrDefault(x => x.GetProperties().DeviceType == type) ?? throw new VulkanException($"No physical device has DeviceType of '{type}'.");

		selectedDevice ??= devices.FirstOrDefault() ?? throw new VulkanException("Failed to select a physical device.");

		var properties2 = new PhysicalDeviceProperties2(
			properties: default
		);

		var pushDescriptorProperties = new PhysicalDevicePushDescriptorProperties(
			maxPushDescriptors: default
		);

		properties2
			.Chain(ref pushDescriptorProperties)
		;

		selectedDevice.GetProperties2(ref properties2);

		if (properties2.Properties.ApiVersion < instance.ApiVersion)
			throw new VulkanException($"Selected physical device '{properties2.Properties.DeviceName}' does not have the minimum api version of '0x{instance.ApiVersion:X}'.");

		if (pushDescriptorProperties.MaxPushDescriptors < 2 + MAX_TEXTURES + MAX_BUFFERS)
			throw new VulkanException($"Selected physical device '{properties2.Properties.DeviceName}' has {pushDescriptorProperties.MaxPushDescriptors} push descriptors, but minimum {2 + MAX_TEXTURES + MAX_BUFFERS} are required.");

		physicalDevice = selectedDevice;
		Console.WriteLine($"Using physical device '{properties2.Properties.DeviceName}'.");
	}

	private static void InitializeDevice()
	{
		uint graphicsQueueFamilyIndex, presentationQueueFamilyIndex, computeQueueFamilyIndex, transferQueueFamilyIndex;
		var properties = physicalDevice.GetQueueFamilyProperties();

		{
			graphicsQueueFamilyIndex = findQueueFamilyIndex(properties, (i, x) => (x.QueueFlags & QueueFlags.Graphics) != 0 && (x.QueueFlags & QueueFlags.Compute) == 0);

			if (graphicsQueueFamilyIndex == ~0u)
				graphicsQueueFamilyIndex = findQueueFamilyIndex(properties, (i, x) => (x.QueueFlags & QueueFlags.Graphics) != 0);
		}

		{
			// presentationQueueFamilyIndex = findQueueFamilyIndex(properties, (i, x) => physicalDevice.IsSupported(surface, (uint)i));
			presentationQueueFamilyIndex = graphicsQueueFamilyIndex;
		}

		{
			computeQueueFamilyIndex = findQueueFamilyIndex(properties, (i, x) => (x.QueueFlags & QueueFlags.Compute) != 0 && (x.QueueFlags & QueueFlags.Graphics) == 0);

			if (computeQueueFamilyIndex == ~0u)
				computeQueueFamilyIndex = findQueueFamilyIndex(properties, (i, x) => (x.QueueFlags & QueueFlags.Compute) != 0);
		}

		{
			transferQueueFamilyIndex = findQueueFamilyIndex(properties, (i, x) => (x.QueueFlags & QueueFlags.Transfer) != 0 && (x.QueueFlags & QueueFlags.Graphics) == 0 && (x.QueueFlags & QueueFlags.Compute) == 0);

			if (transferQueueFamilyIndex == ~0u)
				transferQueueFamilyIndex = findQueueFamilyIndex(properties, (i, x) => (x.QueueFlags & QueueFlags.Transfer) != 0 && (x.QueueFlags & QueueFlags.Compute) == 0);

			if (transferQueueFamilyIndex == ~0u)
				transferQueueFamilyIndex = findQueueFamilyIndex(properties, (i, x) => (x.QueueFlags & QueueFlags.Transfer) != 0);
		}

		using var graphicsDeviceQueueCreateInfo = new DeviceQueueCreateInfo(
			flags: default,
			queueFamilyIndex: graphicsQueueFamilyIndex,
			queuePriorities: [1f]
		);

		using var presentationDeviceQueueCreateInfo = new DeviceQueueCreateInfo(
			flags: default,
			queueFamilyIndex: presentationQueueFamilyIndex,
			queuePriorities: [1f]
		);

		using var computeDeviceQueueCreateInfo = new DeviceQueueCreateInfo(
			flags: default,
			queueFamilyIndex: computeQueueFamilyIndex,
			queuePriorities: [1f]
		);

		using var transferDeviceQueueCreateInfo = new DeviceQueueCreateInfo(
			flags: default,
			queueFamilyIndex: transferQueueFamilyIndex,
			queuePriorities: [1f]
		);

		var extendedDynamicStateFeatures = new PhysicalDeviceExtendedDynamicStateFeatures(
			extendedDynamicState: true
		);

		var indexTypeUInt8Features = new PhysicalDeviceIndexTypeUInt8Features(
			indexTypeUInt8: true
		);

		var vertexInputDynamicStateFeatures = new PhysicalDeviceVertexInputDynamicStateFeatures(
			vertexInputDynamicState: true
		);

		var extendedDynamicState3Features = new PhysicalDeviceExtendedDynamicState3Features(
			tessellationDomainOrigin: false,
			depthClampEnable: false,
			polygonMode: false,
			rasterizationSamples: false,
			sampleMask: false,
			alphaToCoverageEnable: false,
			alphaToOneEnable: false,
			logicOpEnable: false,
			colorBlendEnable: true,
			colorBlendEquation: true,
			colorWriteMask: false,
			rasterizationStream: false,
			conservativeRasterizationMode: false,
			extraPrimitiveOverestimationSize: false,
			depthClipEnable: false,
			sampleLocationsEnable: false,
			colorBlendAdvanced: false,
			provokingVertexMode: false,
			lineRasterizationMode: false,
			lineStippleEnable: false,
			depthClipNegativeOneToOne: false,
			viewportWScalingEnable: false,
			viewportSwizzle: false,
			coverageToColorEnable: false,
			coverageToColorLocation: false,
			coverageModulationMode: false,
			coverageModulationTableEnable: false,
			coverageModulationTable: false,
			coverageReductionMode: false,
			representativeFragmentTestEnable: false,
			shadingRateImageEnable: false
		);

		var dynamicRenderingFeatures = new PhysicalDeviceDynamicRenderingFeatures(
			dynamicRendering: true
		);

		var synchronization2Features = new PhysicalDeviceSynchronization2Features(
			synchronization2: true
		);

		var descriptorIndexingFeatures = new PhysicalDeviceDescriptorIndexingFeatures(
			shaderInputAttachmentArrayDynamicIndexing: false,
			shaderUniformTexelBufferArrayDynamicIndexing: false,
			shaderStorageTexelBufferArrayDynamicIndexing: false,
			shaderUniformBufferArrayNonUniformIndexing: false,
			shaderSampledImageArrayNonUniformIndexing: false,
			shaderStorageBufferArrayNonUniformIndexing: false,
			shaderStorageImageArrayNonUniformIndexing: false,
			shaderInputAttachmentArrayNonUniformIndexing: false,
			shaderUniformTexelBufferArrayNonUniformIndexing: false,
			shaderStorageTexelBufferArrayNonUniformIndexing: false,
			descriptorBindingUniformBufferUpdateAfterBind: false,
			descriptorBindingSampledImageUpdateAfterBind: false,
			descriptorBindingStorageImageUpdateAfterBind: false,
			descriptorBindingStorageBufferUpdateAfterBind: false,
			descriptorBindingUniformTexelBufferUpdateAfterBind: false,
			descriptorBindingStorageTexelBufferUpdateAfterBind: false,
			descriptorBindingUpdateUnusedWhilePending: false,
			descriptorBindingPartiallyBound: true,
			descriptorBindingVariableDescriptorCount: false,
			runtimeDescriptorArray: false
		);

		var timelineSemaphoreFeatures = new PhysicalDeviceTimelineSemaphoreFeatures(
			timelineSemaphore: true
		);

		using var deviceCreateInfo = new DeviceCreateInfo(
			flags: default,
			queueCreateInfos: new[] { graphicsDeviceQueueCreateInfo, presentationDeviceQueueCreateInfo, computeDeviceQueueCreateInfo, transferDeviceQueueCreateInfo }.DistinctBy(x => x.QueueFamilyIndex).ToArray(),
			enabledLayerNames: null,
			enabledExtensionNames:
			[
				"VK_KHR_swapchain",
				"VK_EXT_vertex_input_dynamic_state",
				"VK_EXT_index_type_uint8",
				"VK_EXT_extended_dynamic_state",
				"VK_EXT_extended_dynamic_state3",
				"VK_KHR_push_descriptor",
				"VK_KHR_dynamic_rendering",
				"VK_KHR_synchronization2",
			],
			enabledFeatures: physicalDevice.GetFeatures()
		);

		deviceCreateInfo
			.Chain(ref descriptorIndexingFeatures)
			.Chain(ref synchronization2Features)
			.Chain(ref dynamicRenderingFeatures)
			.Chain(ref extendedDynamicState3Features)
			.Chain(ref vertexInputDynamicStateFeatures)
			.Chain(ref indexTypeUInt8Features)
			.Chain(ref extendedDynamicStateFeatures)
			.Chain(ref timelineSemaphoreFeatures)
		;

		device = deviceCreateInfo.CreateDevice(physicalDevice, allocator);

		queueFamilyIndices = new[] { graphicsQueueFamilyIndex, presentationQueueFamilyIndex, computeQueueFamilyIndex, transferQueueFamilyIndex }.Distinct().ToArray();
		var map = new Dictionary<uint, QueueContext>();

		foreach (var x in queueFamilyIndices)
			if (!map.ContainsKey(x))
				map[x] = new QueueContext(x);

		graphicsQueueContext = map[graphicsQueueFamilyIndex];
		presentationQueueContext = map[presentationQueueFamilyIndex];
		computeQueueContext = map[computeQueueFamilyIndex];
		transferQueueContext = map[transferQueueFamilyIndex];

		static uint findQueueFamilyIndex(QueueFamilyProperties[] properties, Func<int, QueueFamilyProperties, bool> predicate) =>
			(uint)properties
			.Index()
			.Where(x =>
			{
				(int i, QueueFamilyProperties q) = x;
				return predicate(i, q);
			})
			.Select(x =>
			{
				(int i, QueueFamilyProperties q) = x;
				return i;
			})
			.Append(-1)
			.First()
		;
	}

	private static void InitializeDescriptorSetLayout()
	{
		using var bindingFlagsCreateInfo = new DescriptorSetLayoutBindingFlagsCreateInfo(
			bindingFlags: new DescriptorBindingFlags[] { default, DescriptorBindingFlags.PartiallyBound }.Concat(Enumerable.Repeat(DescriptorBindingFlags.PartiallyBound, MAX_TEXTURES + MAX_BUFFERS)).ToArray()
		);

		var globalUniformsBinding = new DescriptorSetLayoutBinding(
			binding: (uint)GLOBAL_UNIFORMS_BINDING,
			descriptorType: DescriptorType.UniformBuffer,
			descriptorCount: 1,
			stage: ShaderStage.AllGraphics,
			immutableSamplers: null
		);

		var objectUniformsBinding = new DescriptorSetLayoutBinding(
			binding: (uint)OBJECT_UNIFORMS_BINDING,
			descriptorType: DescriptorType.UniformBuffer,
			descriptorCount: 1,
			stage: ShaderStage.AllGraphics,
			immutableSamplers: null
		);

		var texturesBindings = Enumerable.Range(TEXTURES_BINDING, MAX_TEXTURES).Select(x => new DescriptorSetLayoutBinding(
				binding: (uint)x,
				descriptorType: DescriptorType.CombinedImageSampler,
				descriptorCount: 1,
				stage: ShaderStage.AllGraphics,
				immutableSamplers: null
			)
		);

		var buffersBindings = Enumerable.Range(BUFFERS_BINDING, MAX_BUFFERS).Select(x => new DescriptorSetLayoutBinding(
				binding: (uint)x,
				descriptorType: DescriptorType.StorageBuffer,
				descriptorCount: 1,
				stage: ShaderStage.AllGraphics,
				immutableSamplers: null
			)
		);

		using var descriptorSetLayoutCreateInfo = new DescriptorSetLayoutCreateInfo(
			flags: DescriptorSetLayoutCreateFlags.PushDescriptor,
			bindings: new[] { [globalUniformsBinding, objectUniformsBinding], texturesBindings, buffersBindings }.SelectMany(x => x).ToArray()
		);

		descriptorSetLayout = descriptorSetLayoutCreateInfo.CreateDescriptorSetLayout(device, allocator);
	}

	private static void InitializeGlobalUniforms()
	{
		DeviceSize size = (ulong)Marshal.SizeOf<GlobalUniforms>();

		globalUniformBuffers = new Buffer[maxFrames];

		for (int i = 0; i < maxFrames; i++)
			globalUniformBuffers[i] = Buffer.Create(size, BufferUsage.UniformBuffer, MemoryProperty.HostVisible | MemoryProperty.HostCoherent);
	}

	private static void InitializePipelineLayout()
	{
		using var pipelineLayoutCreateInfo = new PipelineLayoutCreateInfo(
			flags: default,
			setLayouts: [descriptorSetLayout],
			pushConstantRanges: [new(stage: ShaderStage.All, offset: 0, size: physicalDevice.GetProperties().Limits.MaxPushConstantsSize)]
		);

		pipelineLayout = pipelineLayoutCreateInfo.CreatePipelineLayout(device, allocator);
	}

	public static void DeviceWaitIdle() => device.WaitIdle();

	public static void Initialize(AllocationCallbacks? allocator = null)
	{
		if (Interlocked.Exchange(ref isInitialized, true))
			throw new InvalidOperationException("Renderer instance is already initialized.");

		Renderer.allocator = allocator;

		InitializeInstance();
		InitializeDebugUtilsMessenger();
		InitializePhysicalDevice();
		InitializeDevice();
		InitializeDescriptorSetLayout();
		InitializeGlobalUniforms();
		InitializePipelineLayout();

		toBeDisposed = new HashSet<IDisposable>[maxFrames];
		for (int i = 0; i < maxFrames; i++)
			toBeDisposed[i] = [];

		Console.WriteLine("Vulkan Initialized!");
	}

	public static void Dispose()
	{
		if (!Interlocked.Exchange(ref isInitialized, false))
			throw new InvalidOperationException("Renderer instance is not initialized.");

		device.WaitIdle();

		foreach (var x in new[] { graphicsQueueContext, presentationQueueContext, computeQueueContext, transferQueueContext }.DistinctBy(x => x.FamilyIndex))
			x.Dispose();

		lock (assetsLock)
		{
			foreach (var x in assets)
				(x.Target as Asset)?.Free();

			assets.Clear();
		}

		GC.Collect();
		GC.WaitForPendingFinalizers();

		lock (toBeDisposedLock)
		{
			foreach (var set in toBeDisposed)
			{
				foreach (var x in set)
					x.Dispose();

				set.Clear();
			}
		}

		foreach (var x in graphicsPipelines.Values)
			x.Dispose();

		pipelineLayout.Dispose();
		descriptorSetLayout.Dispose();
		device.Dispose();
		debugUtilsMessenger?.Dispose();
		instance.Dispose();
	}
}
