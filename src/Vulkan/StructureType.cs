namespace Vulkan;

/// <summary>
/// Vulkan structure types (sType).
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkStructureType.html">VkStructureType</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum StructureType : uint
{
	ApplicationInfo = 0,
	InstanceCreateInfo = 1,
	DeviceQueueCreateInfo = 2,
	DeviceCreateInfo = 3,
	SubmitInfo = 4,
	MemoryAllocateInfo = 5,
	MappedMemoryRange = 6,
	BindSparseInfo = 7,
	FenceCreateInfo = 8,
	SemaphoreCreateInfo = 9,
	EventCreateInfo = 10,
	QueryPoolCreateInfo = 11,
	BufferCreateInfo = 12,
	BufferViewCreateInfo = 13,
	ImageCreateInfo = 14,
	ImageViewCreateInfo = 15,
	ShaderModuleCreateInfo = 16,
	PipelineCacheCreateInfo = 17,
	PipelineShaderStageCreateInfo = 18,
	PipelineVertexInputStateCreateInfo = 19,
	PipelineInputAssemblyStateCreateInfo = 20,
	PipelineTessellationStateCreateInfo = 21,
	PipelineViewportStateCreateInfo = 22,
	PipelineRasterizationStateCreateInfo = 23,
	PipelineMultisampleStateCreateInfo = 24,
	PipelineDepthStencilStateCreateInfo = 25,
	PipelineColorBlendStateCreateInfo = 26,
	PipelineDynamicStateCreateInfo = 27,
	GraphicsPipelineCreateInfo = 28,
	ComputePipelineCreateInfo = 29,
	PipelineLayoutCreateInfo = 30,
	SamplerCreateInfo = 31,
	DescriptorSetLayoutCreateInfo = 32,
	DescriptorPoolCreateInfo = 33,
	DescriptorSetAllocateInfo = 34,
	WriteDescriptorSet = 35,
	CopyDescriptorSet = 36,
	FramebufferCreateInfo = 37,
	RenderPassCreateInfo = 38,
	CommandPoolCreateInfo = 39,
	CommandBufferAllocateInfo = 40,
	CommandBufferInheritanceInfo = 41,
	CommandBufferBeginInfo = 42,
	RenderPassBeginInfo = 43,
	BufferMemoryBarrier = 44,
	ImageMemoryBarrier = 45,
	MemoryBarrier = 46,
	LoaderInstanceCreateInfo = 47,
	LoaderDeviceCreateInfo = 48,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	BindBufferMemoryInfo = 1000157000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	BindImageMemoryInfo = 1000157001,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	MemoryDedicatedRequirements = 1000127000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	MemoryDedicatedAllocateInfo = 1000127001,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	MemoryAllocateFlagsInfo = 1000060000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	DeviceGroupCommandBufferBeginInfo = 1000060004,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	DeviceGroupSubmitInfo = 1000060005,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	DeviceGroupBindSparseInfo = 1000060006,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	BindBufferMemoryDeviceGroupInfo = 1000060013,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	BindImageMemoryDeviceGroupInfo = 1000060014,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceGroupProperties = 1000070000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	DeviceGroupDeviceCreateInfo = 1000070001,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	BufferMemoryRequirementsInfo2 = 1000146000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	ImageMemoryRequirementsInfo2 = 1000146001,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	ImageSparseMemoryRequirementsInfo2 = 1000146002,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	MemoryRequirements2 = 1000146003,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	SparseImageMemoryRequirements2 = 1000146004,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceFeatures2 = 1000059000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceProperties2 = 1000059001,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	FormatProperties2 = 1000059002,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	ImageFormatProperties2 = 1000059003,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceImageFormatInfo2 = 1000059004,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	QueueFamilyProperties2 = 1000059005,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceMemoryProperties2 = 1000059006,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	SparseImageFormatProperties2 = 1000059007,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceSparseImageFormatInfo2 = 1000059008,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	ImageViewUsageCreateInfo = 1000117002,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	ProtectedSubmitInfo = 1000145000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceProtectedMemoryFeatures = 1000145001,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceProtectedMemoryProperties = 1000145002,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	DeviceQueueInfo2 = 1000145003,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceExternalImageFormatInfo = 1000071000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	ExternalImageFormatProperties = 1000071001,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceExternalBufferInfo = 1000071002,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	ExternalBufferProperties = 1000071003,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceIdProperties = 1000071004,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	ExternalMemoryBufferCreateInfo = 1000072000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	ExternalMemoryImageCreateInfo = 1000072001,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	ExportMemoryAllocateInfo = 1000072002,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceExternalFenceInfo = 1000112000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	ExternalFenceProperties = 1000112001,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	ExportFenceCreateInfo = 1000113000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	ExportSemaphoreCreateInfo = 1000077000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceExternalSemaphoreInfo = 1000076000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	ExternalSemaphoreProperties = 1000076001,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceSubgroupProperties = 1000094000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDevice16BitStorageFeatures = 1000083000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceVariablePointersFeatures = 1000120000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	DescriptorUpdateTemplateCreateInfo = 1000085000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceMaintenance3Properties = 1000168000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	DescriptorSetLayoutSupport = 1000168001,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	SamplerYCbCrConversionCreateInfo = 1000156000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	SamplerYCbCrConversionInfo = 1000156001,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	BindImagePlaneMemoryInfo = 1000156002,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	ImagePlaneMemoryRequirementsInfo = 1000156003,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceSamplerYCbCrConversionFeatures = 1000156004,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	SamplerYCbCrConversionImageFormatProperties = 1000156005,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	DeviceGroupRenderPassBeginInfo = 1000060003,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDevicePointClippingProperties = 1000117000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	RenderPassInputAttachmentAspectCreateInfo = 1000117001,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PipelineTessellationDomainOriginStateCreateInfo = 1000117003,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	RenderPassMultiviewCreateInfo = 1000053000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceMultiviewFeatures = 1000053001,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceMultiviewProperties = 1000053002,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceShaderDrawParametersFeatures = 1000063000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceDriverProperties = 1000196000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceVulkan11Features = 49,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceVulkan11Properties = 50,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceVulkan12Features = 51,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceVulkan12Properties = 52,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	ImageFormatListCreateInfo = 1000147000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceVulkanMemoryModelFeatures = 1000211000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceHostQueryResetFeatures = 1000261000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceTimelineSemaphoreFeatures = 1000207000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceTimelineSemaphoreProperties = 1000207001,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	SemaphoreTypeCreateInfo = 1000207002,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	TimelineSemaphoreSubmitInfo = 1000207003,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	SemaphoreWaitInfo = 1000207004,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	SemaphoreSignalInfo = 1000207005,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceBufferDeviceAddressFeatures = 1000257000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	BufferDeviceAddressInfo = 1000244001,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	BufferOpaqueCaptureAddressCreateInfo = 1000257002,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	MemoryOpaqueCaptureAddressAllocateInfo = 1000257003,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	DeviceMemoryOpaqueCaptureAddressInfo = 1000257004,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDevice8BitStorageFeatures = 1000177000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceShaderAtomicInt64Features = 1000180000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceShaderFloat16Int8Features = 1000082000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceFloatControlsProperties = 1000197000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	DescriptorSetLayoutBindingFlagsCreateInfo = 1000161000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceDescriptorIndexingFeatures = 1000161001,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceDescriptorIndexingProperties = 1000161002,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	DescriptorSetVariableDescriptorCountAllocateInfo = 1000161003,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	DescriptorSetVariableDescriptorCountLayoutSupport = 1000161004,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceScalarBlockLayoutFeatures = 1000221000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceSamplerFilterMinmaxProperties = 1000130000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	SamplerReductionModeCreateInfo = 1000130001,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceUniformBufferStandardLayoutFeatures = 1000253000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceShaderSubgroupExtendedTypesFeatures = 1000175000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	AttachmentDescription2 = 1000109000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	AttachmentReference2 = 1000109001,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	SubpassDescription2 = 1000109002,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	SubpassDependency2 = 1000109003,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	RenderPassCreateInfo2 = 1000109004,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	SubpassBeginInfo = 1000109005,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	SubpassEndInfo = 1000109006,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceDepthStencilResolveProperties = 1000199000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	SubpassDescriptionDepthStencilResolve = 1000199001,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	ImageStencilUsageCreateInfo = 1000246000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceImagelessFramebufferFeatures = 1000108000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	FramebufferAttachmentsCreateInfo = 1000108001,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	FramebufferAttachmentImageInfo = 1000108002,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	RenderPassAttachmentBeginInfo = 1000108003,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	PhysicalDeviceSeparateDepthStencilLayoutsFeatures = 1000241000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	AttachmentReferenceStencilLayout = 1000241001,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	AttachmentDescriptionStencilLayout = 1000241002,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDeviceVulkan13Features = 53,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDeviceVulkan13Properties = 54,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDeviceToolProperties = 1000245000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDevicePrivateDataFeatures = 1000295000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	DevicePrivateDataCreateInfo = 1000295001,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PrivateDataSlotCreateInfo = 1000295002,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	MemoryBarrier2 = 1000314000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	BufferMemoryBarrier2 = 1000314001,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ImageMemoryBarrier2 = 1000314002,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	DependencyInfo = 1000314003,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	SubmitInfo2 = 1000314004,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	SemaphoreSubmitInfo = 1000314005,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	CommandBufferSubmitInfo = 1000314006,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDeviceSynchronization2Features = 1000314007,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	CopyBufferInfo2 = 1000337000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	CopyImageInfo2 = 1000337001,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	CopyBufferToImageInfo2 = 1000337002,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	CopyImageToBufferInfo2 = 1000337003,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	BufferCopy2 = 1000337006,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ImageCopy2 = 1000337007,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	BufferImageCopy2 = 1000337009,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDeviceTextureCompressionAstcHDRFeatures = 1000066000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	FormatProperties3 = 1000360000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDeviceMaintenance4Features = 1000413000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDeviceMaintenance4Properties = 1000413001,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	DeviceBufferMemoryRequirements = 1000413002,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	DeviceImageMemoryRequirements = 1000413003,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PipelineCreationFeedbackCreateInfo = 1000192000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDeviceShaderTerminateInvocationFeatures = 1000215000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDeviceShaderDemoteToHelperInvocationFeatures = 1000276000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDevicePipelineCreationCacheControlFeatures = 1000297000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDeviceZeroInitializeWorkgroupMemoryFeatures = 1000325000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDeviceImageRobustnessFeatures = 1000335000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDeviceSubgroupSizeControlProperties = 1000225000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PipelineShaderStageRequiredSubgroupSizeCreateInfo = 1000225001,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDeviceSubgroupSizeControlFeatures = 1000225002,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDeviceInlineUniformBlockFeatures = 1000138000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDeviceInlineUniformBlockProperties = 1000138001,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	WriteDescriptorSetInlineUniformBlock = 1000138002,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	DescriptorPoolInlineUniformBlockCreateInfo = 1000138003,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDeviceShaderIntegerDotProductFeatures = 1000280000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDeviceShaderIntegerDotProductProperties = 1000280001,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDeviceTexelBufferAlignmentProperties = 1000281001,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	BlitImageInfo2 = 1000337004,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ResolveImageInfo2 = 1000337005,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ImageBlit2 = 1000337008,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ImageResolve2 = 1000337010,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	RenderingInfo = 1000044000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	RenderingAttachmentInfo = 1000044001,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PipelineRenderingCreateInfo = 1000044002,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PhysicalDeviceDynamicRenderingFeatures = 1000044003,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	CommandBufferInheritanceRenderingInfo = 1000044004,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDeviceVulkan14Features = 55,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDeviceVulkan14Properties = 56,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	DeviceQueueGlobalPriorityCreateInfo = 1000174000,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDeviceGlobalPriorityQueryFeatures = 1000388000,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	QueueFamilyGlobalPriorityProperties = 1000388001,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDeviceIndexTypeUInt8Features = 1000265000,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	MemoryMapInfo = 1000271000,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	MemoryUnmapInfo = 1000271001,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDeviceMaintenance5Features = 1000470000,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDeviceMaintenance5Properties = 1000470001,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	DeviceImageSubresourceInfo = 1000470004,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	SubresourceLayout2 = 1000338002,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	ImageSubresource2 = 1000338003,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	BufferUsageFlags2CreateInfo = 1000470006,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDeviceMaintenance6Features = 1000545000,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDeviceMaintenance6Properties = 1000545001,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	BindMemoryStatus = 1000545002,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDeviceHostImageCopyFeatures = 1000270000,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDeviceHostImageCopyProperties = 1000270001,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	MemoryToImageCopy = 1000270002,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	ImageToMemoryCopy = 1000270003,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	CopyImageToMemoryInfo = 1000270004,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	CopyMemoryToImageInfo = 1000270005,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	HostImageLayoutTransitionInfo = 1000270006,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	CopyImageToImageInfo = 1000270007,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	SubresourceHostMemcpySize = 1000270008,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	HostImageCopyDevicePerformanceQuery = 1000270009,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDeviceShaderSubgroupRotateFeatures = 1000416000,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDeviceShaderFloatControls2Features = 1000528000,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDeviceShaderExpectAssumeFeatures = 1000544000,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PipelineCreateFlags2CreateInfo = 1000470005,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDevicePushDescriptorProperties = 1000080000,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	BindDescriptorSetsInfo = 1000545003,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PushConstantsInfo = 1000545004,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PushDescriptorSetInfo = 1000545005,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PushDescriptorSetWithTemplateInfo = 1000545006,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDevicePipelineProtectedAccessFeatures = 1000466000,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PipelineRobustnessCreateInfo = 1000068000,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDevicePipelineRobustnessFeatures = 1000068001,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDevicePipelineRobustnessProperties = 1000068002,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDeviceLineRasterizationFeatures = 1000259000,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PipelineRasterizationLineStateCreateInfo = 1000259001,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDeviceLineRasterizationProperties = 1000259002,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDeviceVertexAttributeDivisorProperties = 1000525000,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PipelineVertexInputDivisorStateCreateInfo = 1000190001,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDeviceVertexAttributeDivisorFeatures = 1000190002,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	RenderingAreaInfo = 1000470003,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PhysicalDeviceDynamicRenderingLocalReadFeatures = 1000232000,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	RenderingAttachmentLocationInfo = 1000232001,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	RenderingInputAttachmentIndexInfo = 1000232002,
	/// <remarks>Provided by: VK_KHR_swapchain</remarks>
	SwapchainCreateInfoKHR = 1000001000,
	/// <remarks>Provided by: VK_KHR_swapchain</remarks>
	PresentInfoKHR = 1000001001,
	/// <remarks>Provided by: VK_VERSION_1_1 with VK_KHR_swapchain, VK_KHR_device_group with VK_KHR_surface</remarks>
	DeviceGroupPresentCapabilitiesKHR = 1000060007,
	/// <remarks>Provided by: VK_VERSION_1_1 with VK_KHR_swapchain, VK_KHR_device_group with VK_KHR_swapchain</remarks>
	ImageSwapchainCreateInfoKHR = 1000060008,
	/// <remarks>Provided by: VK_VERSION_1_1 with VK_KHR_swapchain, VK_KHR_device_group with VK_KHR_swapchain</remarks>
	BindImageMemorySwapchainInfoKHR = 1000060009,
	/// <remarks>Provided by: VK_VERSION_1_1 with VK_KHR_swapchain, VK_KHR_device_group with VK_KHR_swapchain</remarks>
	AcquireNextImageInfoKHR = 1000060010,
	/// <remarks>Provided by: VK_VERSION_1_1 with VK_KHR_swapchain, VK_KHR_device_group with VK_KHR_swapchain</remarks>
	DeviceGroupPresentInfoKHR = 1000060011,
	/// <remarks>Provided by: VK_VERSION_1_1 with VK_KHR_swapchain, VK_KHR_device_group with VK_KHR_swapchain</remarks>
	DeviceGroupSwapchainCreateInfoKHR = 1000060012,
	/// <remarks>Provided by: VK_KHR_display</remarks>
	DisplayModeCreateInfoKHR = 1000002000,
	/// <remarks>Provided by: VK_KHR_display</remarks>
	DisplaySurfaceCreateInfoKHR = 1000002001,
	/// <remarks>Provided by: VK_KHR_display_swapchain</remarks>
	DisplayPresentInfoKHR = 1000003000,
	/// <remarks>Provided by: VK_KHR_xlib_surface</remarks>
	XlibSurfaceCreateInfoKHR = 1000004000,
	/// <remarks>Provided by: VK_KHR_xcb_surface</remarks>
	XcbSurfaceCreateInfoKHR = 1000005000,
	/// <remarks>Provided by: VK_KHR_wayland_surface</remarks>
	WaylandSurfaceCreateInfoKHR = 1000006000,
	/// <remarks>Provided by: VK_KHR_android_surface</remarks>
	AndroidSurfaceCreateInfoKHR = 1000008000,
	/// <remarks>Provided by: VK_KHR_win32_surface</remarks>
	Win32SurfaceCreateInfoKHR = 1000009000,
	/// <remarks>Provided by: VK_EXT_debug_report</remarks>
	DebugReportCallbackCreateInfoEXT = 1000011000,
	/// <remarks>Provided by: VK_AMD_rasterization_order</remarks>
	PipelineRasterizationStateRasterizationOrderAMD = 1000018000,
	/// <remarks>Provided by: VK_EXT_debug_marker</remarks>
	DebugMarkerObjectNameInfoEXT = 1000022000,
	/// <remarks>Provided by: VK_EXT_debug_marker</remarks>
	DebugMarkerObjectTagInfoEXT = 1000022001,
	/// <remarks>Provided by: VK_EXT_debug_marker</remarks>
	DebugMarkerMarkerInfoEXT = 1000022002,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	VideoProfileInfoKHR = 1000023000,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	VideoCapabilitiesKHR = 1000023001,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	VideoPictureResourceInfoKHR = 1000023002,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	VideoSessionMemoryRequirementsKHR = 1000023003,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	BindVideoSessionMemoryInfoKHR = 1000023004,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	VideoSessionCreateInfoKHR = 1000023005,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	VideoSessionParametersCreateInfoKHR = 1000023006,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	VideoSessionParametersUpdateInfoKHR = 1000023007,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	VideoBeginCodingInfoKHR = 1000023008,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	VideoEndCodingInfoKHR = 1000023009,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	VideoCodingControlInfoKHR = 1000023010,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	VideoReferenceSlotInfoKHR = 1000023011,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	QueueFamilyVideoPropertiesKHR = 1000023012,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	VideoProfileListInfoKHR = 1000023013,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	PhysicalDeviceVideoFormatInfoKHR = 1000023014,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	VideoFormatPropertiesKHR = 1000023015,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	QueueFamilyQueryResultStatusPropertiesKHR = 1000023016,
	/// <remarks>Provided by: VK_KHR_video_decode_queue</remarks>
	VideoDecodeInfoKHR = 1000024000,
	/// <remarks>Provided by: VK_KHR_video_decode_queue</remarks>
	VideoDecodeCapabilitiesKHR = 1000024001,
	/// <remarks>Provided by: VK_KHR_video_decode_queue</remarks>
	VideoDecodeUsageInfoKHR = 1000024002,
	/// <remarks>Provided by: VK_NV_dedicated_allocation</remarks>
	DedicatedAllocationImageCreateInfoNV = 1000026000,
	/// <remarks>Provided by: VK_NV_dedicated_allocation</remarks>
	DedicatedAllocationBufferCreateInfoNV = 1000026001,
	/// <remarks>Provided by: VK_NV_dedicated_allocation</remarks>
	DedicatedAllocationMemoryAllocateInfoNV = 1000026002,
	/// <remarks>Provided by: VK_EXT_transform_feedback</remarks>
	PhysicalDeviceTransformFeedbackFeaturesEXT = 1000028000,
	/// <remarks>Provided by: VK_EXT_transform_feedback</remarks>
	PhysicalDeviceTransformFeedbackPropertiesEXT = 1000028001,
	/// <remarks>Provided by: VK_EXT_transform_feedback</remarks>
	PipelineRasterizationStateStreamCreateInfoEXT = 1000028002,
	/// <remarks>Provided by: VK_NVX_binary_import</remarks>
	CuModuleCreateInfoNVX = 1000029000,
	/// <remarks>Provided by: VK_NVX_binary_import</remarks>
	CuFunctionCreateInfoNVX = 1000029001,
	/// <remarks>Provided by: VK_NVX_binary_import</remarks>
	CuLaunchInfoNVX = 1000029002,
	/// <remarks>Provided by: VK_NVX_binary_import</remarks>
	CuModuleTexturingModeCreateInfoNVX = 1000029004,
	/// <remarks>Provided by: VK_NVX_image_view_handle</remarks>
	ImageViewHandleInfoNVX = 1000030000,
	/// <remarks>Provided by: VK_NVX_image_view_handle</remarks>
	ImageViewAddressPropertiesNVX = 1000030001,
	/// <remarks>Provided by: VK_KHR_video_encode_h264</remarks>
	VideoEncodeH264CapabilitiesKHR = 1000038000,
	/// <remarks>Provided by: VK_KHR_video_encode_h264</remarks>
	VideoEncodeH264SessionParametersCreateInfoKHR = 1000038001,
	/// <remarks>Provided by: VK_KHR_video_encode_h264</remarks>
	VideoEncodeH264SessionParametersAddInfoKHR = 1000038002,
	/// <remarks>Provided by: VK_KHR_video_encode_h264</remarks>
	VideoEncodeH264PictureInfoKHR = 1000038003,
	/// <remarks>Provided by: VK_KHR_video_encode_h264</remarks>
	VideoEncodeH264DpbSlotInfoKHR = 1000038004,
	/// <remarks>Provided by: VK_KHR_video_encode_h264</remarks>
	VideoEncodeH264NaluSliceInfoKHR = 1000038005,
	/// <remarks>Provided by: VK_KHR_video_encode_h264</remarks>
	VideoEncodeH264GopRemainingFrameInfoKHR = 1000038006,
	/// <remarks>Provided by: VK_KHR_video_encode_h264</remarks>
	VideoEncodeH264ProfileInfoKHR = 1000038007,
	/// <remarks>Provided by: VK_KHR_video_encode_h264</remarks>
	VideoEncodeH264RateControlInfoKHR = 1000038008,
	/// <remarks>Provided by: VK_KHR_video_encode_h264</remarks>
	VideoEncodeH264RateControlLayerInfoKHR = 1000038009,
	/// <remarks>Provided by: VK_KHR_video_encode_h264</remarks>
	VideoEncodeH264SessionCreateInfoKHR = 1000038010,
	/// <remarks>Provided by: VK_KHR_video_encode_h264</remarks>
	VideoEncodeH264QualityLevelPropertiesKHR = 1000038011,
	/// <remarks>Provided by: VK_KHR_video_encode_h264</remarks>
	VideoEncodeH264SessionParametersGetInfoKHR = 1000038012,
	/// <remarks>Provided by: VK_KHR_video_encode_h264</remarks>
	VideoEncodeH264SessionParametersFeedbackInfoKHR = 1000038013,
	/// <remarks>Provided by: VK_KHR_video_encode_h265</remarks>
	VideoEncodeH265CapabilitiesKHR = 1000039000,
	/// <remarks>Provided by: VK_KHR_video_encode_h265</remarks>
	VideoEncodeH265SessionParametersCreateInfoKHR = 1000039001,
	/// <remarks>Provided by: VK_KHR_video_encode_h265</remarks>
	VideoEncodeH265SessionParametersAddInfoKHR = 1000039002,
	/// <remarks>Provided by: VK_KHR_video_encode_h265</remarks>
	VideoEncodeH265PictureInfoKHR = 1000039003,
	/// <remarks>Provided by: VK_KHR_video_encode_h265</remarks>
	VideoEncodeH265DpbSlotInfoKHR = 1000039004,
	/// <remarks>Provided by: VK_KHR_video_encode_h265</remarks>
	VideoEncodeH265NaluSliceSegmentInfoKHR = 1000039005,
	/// <remarks>Provided by: VK_KHR_video_encode_h265</remarks>
	VideoEncodeH265GopRemainingFrameInfoKHR = 1000039006,
	/// <remarks>Provided by: VK_KHR_video_encode_h265</remarks>
	VideoEncodeH265ProfileInfoKHR = 1000039007,
	/// <remarks>Provided by: VK_KHR_video_encode_h265</remarks>
	VideoEncodeH265RateControlInfoKHR = 1000039009,
	/// <remarks>Provided by: VK_KHR_video_encode_h265</remarks>
	VideoEncodeH265RateControlLayerInfoKHR = 1000039010,
	/// <remarks>Provided by: VK_KHR_video_encode_h265</remarks>
	VideoEncodeH265SessionCreateInfoKHR = 1000039011,
	/// <remarks>Provided by: VK_KHR_video_encode_h265</remarks>
	VideoEncodeH265QualityLevelPropertiesKHR = 1000039012,
	/// <remarks>Provided by: VK_KHR_video_encode_h265</remarks>
	VideoEncodeH265SessionParametersGetInfoKHR = 1000039013,
	/// <remarks>Provided by: VK_KHR_video_encode_h265</remarks>
	VideoEncodeH265SessionParametersFeedbackInfoKHR = 1000039014,
	/// <remarks>Provided by: VK_KHR_video_decode_h264</remarks>
	VideoDecodeH264CapabilitiesKHR = 1000040000,
	/// <remarks>Provided by: VK_KHR_video_decode_h264</remarks>
	VideoDecodeH264PictureInfoKHR = 1000040001,
	/// <remarks>Provided by: VK_KHR_video_decode_h264</remarks>
	VideoDecodeH264ProfileInfoKHR = 1000040003,
	/// <remarks>Provided by: VK_KHR_video_decode_h264</remarks>
	VideoDecodeH264SessionParametersCreateInfoKHR = 1000040004,
	/// <remarks>Provided by: VK_KHR_video_decode_h264</remarks>
	VideoDecodeH264SessionParametersAddInfoKHR = 1000040005,
	/// <remarks>Provided by: VK_KHR_video_decode_h264</remarks>
	VideoDecodeH264DpbSlotInfoKHR = 1000040006,
	/// <remarks>Provided by: VK_AMD_texture_gather_bias_lod</remarks>
	TextureLodGatherFormatPropertiesAMD = 1000041000,
	/// <remarks>Provided by: VK_GGP_stream_descriptor_surface</remarks>
	StreamDescriptorSurfaceCreateInfoGGP = 1000049000,
	/// <remarks>Provided by: VK_NV_corner_sampled_image</remarks>
	PhysicalDeviceCornerSampledImageFeaturesNV = 1000050000,
	/// <remarks>Provided by: VK_NV_external_memory</remarks>
	ExternalMemoryImageCreateInfoNV = 1000056000,
	/// <remarks>Provided by: VK_NV_external_memory</remarks>
	ExportMemoryAllocateInfoNV = 1000056001,
	/// <remarks>Provided by: VK_NV_external_memory_win32</remarks>
	ImportMemoryWin32HandleInfoNV = 1000057000,
	/// <remarks>Provided by: VK_NV_external_memory_win32</remarks>
	ExportMemoryWin32HandleInfoNV = 1000057001,
	/// <remarks>Provided by: VK_NV_win32_keyed_mutex</remarks>
	Win32KeyedMutexAcquireReleaseInfoNV = 1000058000,
	/// <remarks>Provided by: VK_EXT_validation_flags</remarks>
	ValidationFlagsEXT = 1000061000,
	/// <remarks>Provided by: VK_NN_vi_surface</remarks>
	ViSurfaceCreateInfoNN = 1000062000,
	/// <remarks>Provided by: VK_EXT_astc_decode_mode</remarks>
	ImageViewAstcDecodeModeEXT = 1000067000,
	/// <remarks>Provided by: VK_EXT_astc_decode_mode</remarks>
	PhysicalDeviceAstcDecodeFeaturesEXT = 1000067001,
	/// <remarks>Provided by: VK_KHR_external_memory_win32</remarks>
	ImportMemoryWin32HandleInfoKHR = 1000073000,
	/// <remarks>Provided by: VK_KHR_external_memory_win32</remarks>
	ExportMemoryWin32HandleInfoKHR = 1000073001,
	/// <remarks>Provided by: VK_KHR_external_memory_win32</remarks>
	MemoryWin32HandlePropertiesKHR = 1000073002,
	/// <remarks>Provided by: VK_KHR_external_memory_win32</remarks>
	MemoryGetWin32HandleInfoKHR = 1000073003,
	/// <remarks>Provided by: VK_KHR_external_memory_fd</remarks>
	ImportMemoryFdInfoKHR = 1000074000,
	/// <remarks>Provided by: VK_KHR_external_memory_fd</remarks>
	MemoryFdPropertiesKHR = 1000074001,
	/// <remarks>Provided by: VK_KHR_external_memory_fd</remarks>
	MemoryGetFdInfoKHR = 1000074002,
	/// <remarks>Provided by: VK_KHR_win32_keyed_mutex</remarks>
	Win32KeyedMutexAcquireReleaseInfoKHR = 1000075000,
	/// <remarks>Provided by: VK_KHR_external_semaphore_win32</remarks>
	ImportSemaphoreWin32HandleInfoKHR = 1000078000,
	/// <remarks>Provided by: VK_KHR_external_semaphore_win32</remarks>
	ExportSemaphoreWin32HandleInfoKHR = 1000078001,
	/// <remarks>Provided by: VK_KHR_external_semaphore_win32</remarks>
	D3D12FenceSubmitInfoKHR = 1000078002,
	/// <remarks>Provided by: VK_KHR_external_semaphore_win32</remarks>
	SemaphoreGetWin32HandleInfoKHR = 1000078003,
	/// <remarks>Provided by: VK_KHR_external_semaphore_fd</remarks>
	ImportSemaphoreFdInfoKHR = 1000079000,
	/// <remarks>Provided by: VK_KHR_external_semaphore_fd</remarks>
	SemaphoreGetFdInfoKHR = 1000079001,
	/// <remarks>Provided by: VK_EXT_conditional_rendering</remarks>
	CommandBufferInheritanceConditionalRenderingInfoEXT = 1000081000,
	/// <remarks>Provided by: VK_EXT_conditional_rendering</remarks>
	PhysicalDeviceConditionalRenderingFeaturesEXT = 1000081001,
	/// <remarks>Provided by: VK_EXT_conditional_rendering</remarks>
	ConditionalRenderingBeginInfoEXT = 1000081002,
	/// <remarks>Provided by: VK_KHR_incremental_present</remarks>
	PresentRegionsKHR = 1000084000,
	/// <remarks>Provided by: VK_NV_clip_space_w_scaling</remarks>
	PipelineViewportWScalingStateCreateInfoNV = 1000087000,
	/// <remarks>Provided by: VK_EXT_display_surface_counter</remarks>
	SurfaceCapabilities2EXT = 1000090000,
	/// <remarks>Provided by: VK_EXT_display_control</remarks>
	DisplayPowerInfoEXT = 1000091000,
	/// <remarks>Provided by: VK_EXT_display_control</remarks>
	DeviceEventInfoEXT = 1000091001,
	/// <remarks>Provided by: VK_EXT_display_control</remarks>
	DisplayEventInfoEXT = 1000091002,
	/// <remarks>Provided by: VK_EXT_display_control</remarks>
	SwapchainCounterCreateInfoEXT = 1000091003,
	/// <remarks>Provided by: VK_GOOGLE_display_timing</remarks>
	PresentTimesInfoGOOGLE = 1000092000,
	/// <remarks>Provided by: VK_NVX_multiview_per_view_attributes</remarks>
	PhysicalDeviceMultiviewPerViewAttributesPropertiesNVX = 1000097000,
	/// <remarks>Provided by: VK_NVX_multiview_per_view_attributes with VK_VERSION_1_3 or VK_KHR_dynamic_rendering</remarks>
	MultiviewPerViewAttributesInfoNVX = 1000044009,
	/// <remarks>Provided by: VK_NV_viewport_swizzle</remarks>
	PipelineViewportSwizzleStateCreateInfoNV = 1000098000,
	/// <remarks>Provided by: VK_EXT_discard_rectangles</remarks>
	PhysicalDeviceDiscardRectanglePropertiesEXT = 1000099000,
	/// <remarks>Provided by: VK_EXT_discard_rectangles</remarks>
	PipelineDiscardRectangleStateCreateInfoEXT = 1000099001,
	/// <remarks>Provided by: VK_EXT_conservative_rasterization</remarks>
	PhysicalDeviceConservativeRasterizationPropertiesEXT = 1000101000,
	/// <remarks>Provided by: VK_EXT_conservative_rasterization</remarks>
	PipelineRasterizationConservativeStateCreateInfoEXT = 1000101001,
	/// <remarks>Provided by: VK_EXT_depth_clip_enable</remarks>
	PhysicalDeviceDepthClipEnableFeaturesEXT = 1000102000,
	/// <remarks>Provided by: VK_EXT_depth_clip_enable</remarks>
	PipelineRasterizationDepthClipStateCreateInfoEXT = 1000102001,
	/// <remarks>Provided by: VK_EXT_hdr_metadata</remarks>
	HDRMetadataEXT = 1000105000,
	/// <remarks>Provided by: VK_IMG_relaxed_line_rasterization</remarks>
	PhysicalDeviceRelaxedLineRasterizationFeaturesIMG = 1000110000,
	/// <remarks>Provided by: VK_KHR_shared_presentable_image</remarks>
	SharedPresentSurfaceCapabilitiesKHR = 1000111000,
	/// <remarks>Provided by: VK_KHR_external_fence_win32</remarks>
	ImportFenceWin32HandleInfoKHR = 1000114000,
	/// <remarks>Provided by: VK_KHR_external_fence_win32</remarks>
	ExportFenceWin32HandleInfoKHR = 1000114001,
	/// <remarks>Provided by: VK_KHR_external_fence_win32</remarks>
	FenceGetWin32HandleInfoKHR = 1000114002,
	/// <remarks>Provided by: VK_KHR_external_fence_fd</remarks>
	ImportFenceFdInfoKHR = 1000115000,
	/// <remarks>Provided by: VK_KHR_external_fence_fd</remarks>
	FenceGetFdInfoKHR = 1000115001,
	/// <remarks>Provided by: VK_KHR_performance_query</remarks>
	PhysicalDevicePerformanceQueryFeaturesKHR = 1000116000,
	/// <remarks>Provided by: VK_KHR_performance_query</remarks>
	PhysicalDevicePerformanceQueryPropertiesKHR = 1000116001,
	/// <remarks>Provided by: VK_KHR_performance_query</remarks>
	QueryPoolPerformanceCreateInfoKHR = 1000116002,
	/// <remarks>Provided by: VK_KHR_performance_query</remarks>
	PerformanceQuerySubmitInfoKHR = 1000116003,
	/// <remarks>Provided by: VK_KHR_performance_query</remarks>
	AcquireProfilingLockInfoKHR = 1000116004,
	/// <remarks>Provided by: VK_KHR_performance_query</remarks>
	PerformanceCounterKHR = 1000116005,
	/// <remarks>Provided by: VK_KHR_performance_query</remarks>
	PerformanceCounterDescriptionKHR = 1000116006,
	/// <remarks>Provided by: VK_KHR_get_surface_capabilities2</remarks>
	PhysicalDeviceSurfaceInfo2KHR = 1000119000,
	/// <remarks>Provided by: VK_KHR_get_surface_capabilities2</remarks>
	SurfaceCapabilities2KHR = 1000119001,
	/// <remarks>Provided by: VK_KHR_get_surface_capabilities2</remarks>
	SurfaceFormat2KHR = 1000119002,
	/// <remarks>Provided by: VK_KHR_get_display_properties2</remarks>
	DisplayProperties2KHR = 1000121000,
	/// <remarks>Provided by: VK_KHR_get_display_properties2</remarks>
	DisplayPlaneProperties2KHR = 1000121001,
	/// <remarks>Provided by: VK_KHR_get_display_properties2</remarks>
	DisplayModeProperties2KHR = 1000121002,
	/// <remarks>Provided by: VK_KHR_get_display_properties2</remarks>
	DisplayPlaneInfo2KHR = 1000121003,
	/// <remarks>Provided by: VK_KHR_get_display_properties2</remarks>
	DisplayPlaneCapabilities2KHR = 1000121004,
	/// <remarks>Provided by: VK_MVK_ios_surface</remarks>
	IOSSurfaceCreateInfoMVK = 1000122000,
	/// <remarks>Provided by: VK_MVK_macos_surface</remarks>
	MacOSSurfaceCreateInfoMVK = 1000123000,
	/// <remarks>Provided by: VK_EXT_debug_utils</remarks>
	DebugUtilsObjectNameInfoEXT = 1000128000,
	/// <remarks>Provided by: VK_EXT_debug_utils</remarks>
	DebugUtilsObjectTagInfoEXT = 1000128001,
	/// <remarks>Provided by: VK_EXT_debug_utils</remarks>
	DebugUtilsLabelEXT = 1000128002,
	/// <remarks>Provided by: VK_EXT_debug_utils</remarks>
	DebugUtilsMessengerCallbackDataEXT = 1000128003,
	/// <remarks>Provided by: VK_EXT_debug_utils</remarks>
	DebugUtilsMessengerCreateInfoEXT = 1000128004,
	/// <remarks>Provided by: VK_ANDROID_external_memory_android_hardware_buffer</remarks>
	AndroidHardwareBufferUsageANDROID = 1000129000,
	/// <remarks>Provided by: VK_ANDROID_external_memory_android_hardware_buffer</remarks>
	AndroidHardwareBufferPropertiesANDROID = 1000129001,
	/// <remarks>Provided by: VK_ANDROID_external_memory_android_hardware_buffer</remarks>
	AndroidHardwareBufferFormatPropertiesANDROID = 1000129002,
	/// <remarks>Provided by: VK_ANDROID_external_memory_android_hardware_buffer</remarks>
	ImportAndroidHardwareBufferInfoANDROID = 1000129003,
	/// <remarks>Provided by: VK_ANDROID_external_memory_android_hardware_buffer</remarks>
	MemoryGetAndroidHardwareBufferInfoANDROID = 1000129004,
	/// <remarks>Provided by: VK_ANDROID_external_memory_android_hardware_buffer</remarks>
	ExternalFormatANDROID = 1000129005,
	/// <remarks>Provided by: VK_ANDROID_external_memory_android_hardware_buffer with VK_KHR_format_feature_flags2 or VK_VERSION_1_3</remarks>
	AndroidHardwareBufferFormatProperties2ANDROID = 1000129006,
	/// <remarks>Provided by: VK_AMD_gpa_interface</remarks>
	PhysicalDeviceGpaFeaturesAMD = 1000133000,
	/// <remarks>Provided by: VK_AMD_gpa_interface</remarks>
	PhysicalDeviceGpaPropertiesAMD = 1000133001,
	/// <remarks>Provided by: VK_AMD_gpa_interface</remarks>
	GpaSampleBeginInfoAMD = 1000133002,
	/// <remarks>Provided by: VK_AMD_gpa_interface</remarks>
	GpaSessionCreateInfoAMD = 1000133003,
	/// <remarks>Provided by: VK_AMD_gpa_interface</remarks>
	GpaDeviceClockModeInfoAMD = 1000133004,
	/// <remarks>Provided by: VK_AMD_gpa_interface</remarks>
	PhysicalDeviceGpaProperties2AMD = 1000133005,
	/// <remarks>Provided by: VK_AMD_gpa_interface</remarks>
	GpaDeviceGetClockInfoAMD = 1000133006,
	/// <remarks>Provided by: VK_AMDX_shader_enqueue</remarks>
	PhysicalDeviceShaderEnqueueFeaturesAMDX = 1000134000,
	/// <remarks>Provided by: VK_AMDX_shader_enqueue</remarks>
	PhysicalDeviceShaderEnqueuePropertiesAMDX = 1000134001,
	/// <remarks>Provided by: VK_AMDX_shader_enqueue</remarks>
	ExecutionGraphPipelineScratchSizeAMDX = 1000134002,
	/// <remarks>Provided by: VK_AMDX_shader_enqueue</remarks>
	ExecutionGraphPipelineCreateInfoAMDX = 1000134003,
	/// <remarks>Provided by: VK_AMDX_shader_enqueue</remarks>
	PipelineShaderStageNodeCreateInfoAMDX = 1000134004,
	/// <remarks>Provided by: VK_EXT_descriptor_heap</remarks>
	TexelBufferDescriptorInfoEXT = 1000135000,
	/// <remarks>Provided by: VK_EXT_descriptor_heap</remarks>
	ImageDescriptorInfoEXT = 1000135001,
	/// <remarks>Provided by: VK_EXT_descriptor_heap</remarks>
	ResourceDescriptorInfoEXT = 1000135002,
	/// <remarks>Provided by: VK_EXT_descriptor_heap</remarks>
	BindHeapInfoEXT = 1000135003,
	/// <remarks>Provided by: VK_EXT_descriptor_heap</remarks>
	PushDataInfoEXT = 1000135004,
	/// <remarks>Provided by: VK_EXT_descriptor_heap</remarks>
	DescriptorSetAndBindingMappingEXT = 1000135005,
	/// <remarks>Provided by: VK_EXT_descriptor_heap</remarks>
	ShaderDescriptorSetAndBindingMappingInfoEXT = 1000135006,
	/// <remarks>Provided by: VK_EXT_descriptor_heap</remarks>
	OpaqueCaptureDataCreateInfoEXT = 1000135007,
	/// <remarks>Provided by: VK_EXT_descriptor_heap</remarks>
	PhysicalDeviceDescriptorHeapPropertiesEXT = 1000135008,
	/// <remarks>Provided by: VK_EXT_descriptor_heap</remarks>
	PhysicalDeviceDescriptorHeapFeaturesEXT = 1000135009,
	/// <remarks>Provided by: VK_EXT_descriptor_heap</remarks>
	CommandBufferInheritanceDescriptorHeapInfoEXT = 1000135010,
	/// <remarks>Provided by: VK_EXT_custom_border_color with VK_EXT_descriptor_heap</remarks>
	SamplerCustomBorderColorIndexCreateInfoEXT = 1000135011,
	/// <remarks>Provided by: VK_EXT_descriptor_heap with VK_NV_device_generated_commands</remarks>
	IndirectCommandsLayoutPushDataTokenNV = 1000135012,
	/// <remarks>Provided by: VK_EXT_descriptor_heap with VK_EXT_fragment_density_map</remarks>
	SubsampledImageFormatPropertiesEXT = 1000135013,
	/// <remarks>Provided by: VK_EXT_descriptor_heap with VK_ARM_tensors</remarks>
	PhysicalDeviceDescriptorHeapTensorPropertiesARM = 1000135014,
	/// <remarks>Provided by: VK_AMD_mixed_attachment_samples with VK_VERSION_1_3 or VK_KHR_dynamic_rendering</remarks>
	AttachmentSampleCountInfoAMD = 1000044008,
	/// <remarks>Provided by: VK_KHR_shader_bfloat16</remarks>
	PhysicalDeviceShaderBfloat16FeaturesKHR = 1000141000,
	/// <remarks>Provided by: VK_EXT_sample_locations</remarks>
	SampleLocationsInfoEXT = 1000143000,
	/// <remarks>Provided by: VK_EXT_sample_locations</remarks>
	RenderPassSampleLocationsBeginInfoEXT = 1000143001,
	/// <remarks>Provided by: VK_EXT_sample_locations</remarks>
	PipelineSampleLocationsStateCreateInfoEXT = 1000143002,
	/// <remarks>Provided by: VK_EXT_sample_locations</remarks>
	PhysicalDeviceSampleLocationsPropertiesEXT = 1000143003,
	/// <remarks>Provided by: VK_EXT_sample_locations</remarks>
	MultisamplePropertiesEXT = 1000143004,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	PhysicalDeviceBlendOperationAdvancedFeaturesEXT = 1000148000,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	PhysicalDeviceBlendOperationAdvancedPropertiesEXT = 1000148001,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	PipelineColorBlendAdvancedStateCreateInfoEXT = 1000148002,
	/// <remarks>Provided by: VK_NV_fragment_coverage_to_color</remarks>
	PipelineCoverageToColorStateCreateInfoNV = 1000149000,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	WriteDescriptorSetAccelerationStructureKHR = 1000150007,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	AccelerationStructureBuildGeometryInfoKHR = 1000150000,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	AccelerationStructureDeviceAddressInfoKHR = 1000150002,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	AccelerationStructureGeometryAabbsDataKHR = 1000150003,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	AccelerationStructureGeometryInstancesDataKHR = 1000150004,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	AccelerationStructureGeometryTrianglesDataKHR = 1000150005,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	AccelerationStructureGeometryKHR = 1000150006,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	AccelerationStructureVersionInfoKHR = 1000150009,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	CopyAccelerationStructureInfoKHR = 1000150010,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	CopyAccelerationStructureToMemoryInfoKHR = 1000150011,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	CopyMemoryToAccelerationStructureInfoKHR = 1000150012,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	PhysicalDeviceAccelerationStructureFeaturesKHR = 1000150013,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	PhysicalDeviceAccelerationStructurePropertiesKHR = 1000150014,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	AccelerationStructureCreateInfoKHR = 1000150017,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	AccelerationStructureBuildSizesInfoKHR = 1000150020,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	PhysicalDeviceRayTracingPipelineFeaturesKHR = 1000347000,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	PhysicalDeviceRayTracingPipelinePropertiesKHR = 1000347001,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	RayTracingPipelineCreateInfoKHR = 1000150015,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	RayTracingShaderGroupCreateInfoKHR = 1000150016,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	RayTracingPipelineInterfaceCreateInfoKHR = 1000150018,
	/// <remarks>Provided by: VK_KHR_ray_query</remarks>
	PhysicalDeviceRayQueryFeaturesKHR = 1000348013,
	/// <remarks>Provided by: VK_NV_framebuffer_mixed_samples</remarks>
	PipelineCoverageModulationStateCreateInfoNV = 1000152000,
	/// <remarks>Provided by: VK_NV_shader_sm_builtins</remarks>
	PhysicalDeviceShaderSmBuiltinsFeaturesNV = 1000154000,
	/// <remarks>Provided by: VK_NV_shader_sm_builtins</remarks>
	PhysicalDeviceShaderSmBuiltinsPropertiesNV = 1000154001,
	/// <remarks>Provided by: VK_EXT_image_drm_format_modifier</remarks>
	DrmFormatModifierPropertiesListEXT = 1000158000,
	/// <remarks>Provided by: VK_EXT_image_drm_format_modifier</remarks>
	PhysicalDeviceImageDrmFormatModifierInfoEXT = 1000158002,
	/// <remarks>Provided by: VK_EXT_image_drm_format_modifier</remarks>
	ImageDrmFormatModifierListCreateInfoEXT = 1000158003,
	/// <remarks>Provided by: VK_EXT_image_drm_format_modifier</remarks>
	ImageDrmFormatModifierExplicitCreateInfoEXT = 1000158004,
	/// <remarks>Provided by: VK_EXT_image_drm_format_modifier</remarks>
	ImageDrmFormatModifierPropertiesEXT = 1000158005,
	/// <remarks>Provided by: VK_EXT_image_drm_format_modifier with VK_KHR_format_feature_flags2 or VK_VERSION_1_3</remarks>
	DrmFormatModifierPropertiesList2EXT = 1000158006,
	/// <remarks>Provided by: VK_EXT_validation_cache</remarks>
	ValidationCacheCreateInfoEXT = 1000160000,
	/// <remarks>Provided by: VK_EXT_validation_cache</remarks>
	ShaderModuleValidationCacheCreateInfoEXT = 1000160001,
	/// <remarks>Provided by: VK_NV_shading_rate_image</remarks>
	PipelineViewportShadingRateImageStateCreateInfoNV = 1000164000,
	/// <remarks>Provided by: VK_NV_shading_rate_image</remarks>
	PhysicalDeviceShadingRateImageFeaturesNV = 1000164001,
	/// <remarks>Provided by: VK_NV_shading_rate_image</remarks>
	PhysicalDeviceShadingRateImagePropertiesNV = 1000164002,
	/// <remarks>Provided by: VK_NV_shading_rate_image</remarks>
	PipelineViewportCoarseSampleOrderStateCreateInfoNV = 1000164005,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	RayTracingPipelineCreateInfoNV = 1000165000,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	AccelerationStructureCreateInfoNV = 1000165001,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	GeometryNV = 1000165003,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	GeometryTrianglesNV = 1000165004,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	GeometryAabbNV = 1000165005,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	BindAccelerationStructureMemoryInfoNV = 1000165006,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	WriteDescriptorSetAccelerationStructureNV = 1000165007,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	AccelerationStructureMemoryRequirementsInfoNV = 1000165008,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	PhysicalDeviceRayTracingPropertiesNV = 1000165009,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	RayTracingShaderGroupCreateInfoNV = 1000165011,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	AccelerationStructureInfoNV = 1000165012,
	/// <remarks>Provided by: VK_NV_representative_fragment_test</remarks>
	PhysicalDeviceRepresentativeFragmentTestFeaturesNV = 1000166000,
	/// <remarks>Provided by: VK_NV_representative_fragment_test</remarks>
	PipelineRepresentativeFragmentTestStateCreateInfoNV = 1000166001,
	/// <remarks>Provided by: VK_EXT_filter_cubic</remarks>
	PhysicalDeviceImageViewImageFormatInfoEXT = 1000170000,
	/// <remarks>Provided by: VK_EXT_filter_cubic</remarks>
	FilterCubicImageViewImageFormatPropertiesEXT = 1000170001,
	/// <remarks>Provided by: VK_QCOM_cooperative_matrix_conversion</remarks>
	PhysicalDeviceCooperativeMatrixConversionFeaturesQCOM = 1000172000,
	/// <remarks>Provided by: VK_QCOM_elapsed_timer_query</remarks>
	PhysicalDeviceElapsedTimerQueryFeaturesQCOM = 1000173000,
	/// <remarks>Provided by: VK_EXT_external_memory_host</remarks>
	ImportMemoryHostPointerInfoEXT = 1000178000,
	/// <remarks>Provided by: VK_EXT_external_memory_host</remarks>
	MemoryHostPointerPropertiesEXT = 1000178001,
	/// <remarks>Provided by: VK_EXT_external_memory_host</remarks>
	PhysicalDeviceExternalMemoryHostPropertiesEXT = 1000178002,
	/// <remarks>Provided by: VK_KHR_shader_clock</remarks>
	PhysicalDeviceShaderClockFeaturesKHR = 1000181000,
	/// <remarks>Provided by: VK_AMD_pipeline_compiler_control</remarks>
	PipelineCompilerControlCreateInfoAMD = 1000183000,
	/// <remarks>Provided by: VK_AMD_shader_core_properties</remarks>
	PhysicalDeviceShaderCorePropertiesAMD = 1000185000,
	/// <remarks>Provided by: VK_KHR_video_decode_h265</remarks>
	VideoDecodeH265CapabilitiesKHR = 1000187000,
	/// <remarks>Provided by: VK_KHR_video_decode_h265</remarks>
	VideoDecodeH265SessionParametersCreateInfoKHR = 1000187001,
	/// <remarks>Provided by: VK_KHR_video_decode_h265</remarks>
	VideoDecodeH265SessionParametersAddInfoKHR = 1000187002,
	/// <remarks>Provided by: VK_KHR_video_decode_h265</remarks>
	VideoDecodeH265ProfileInfoKHR = 1000187003,
	/// <remarks>Provided by: VK_KHR_video_decode_h265</remarks>
	VideoDecodeH265PictureInfoKHR = 1000187004,
	/// <remarks>Provided by: VK_KHR_video_decode_h265</remarks>
	VideoDecodeH265DpbSlotInfoKHR = 1000187005,
	/// <remarks>Provided by: VK_AMD_memory_overallocation_behavior</remarks>
	DeviceMemoryOverallocationCreateInfoAMD = 1000189000,
	/// <remarks>Provided by: VK_EXT_vertex_attribute_divisor</remarks>
	PhysicalDeviceVertexAttributeDivisorPropertiesEXT = 1000190000,
	/// <remarks>Provided by: VK_GGP_frame_token</remarks>
	PresentFrameTokenGGP = 1000191000,
	/// <remarks>Provided by: VK_NV_mesh_shader</remarks>
	PhysicalDeviceMeshShaderFeaturesNV = 1000202000,
	/// <remarks>Provided by: VK_NV_mesh_shader</remarks>
	PhysicalDeviceMeshShaderPropertiesNV = 1000202001,
	/// <remarks>Provided by: VK_NV_shader_image_footprint</remarks>
	PhysicalDeviceShaderImageFootprintFeaturesNV = 1000204000,
	/// <remarks>Provided by: VK_NV_scissor_exclusive</remarks>
	PipelineViewportExclusiveScissorStateCreateInfoNV = 1000205000,
	/// <remarks>Provided by: VK_NV_scissor_exclusive</remarks>
	PhysicalDeviceExclusiveScissorFeaturesNV = 1000205002,
	/// <remarks>Provided by: VK_NV_device_diagnostic_checkpoints</remarks>
	CheckpointDataNV = 1000206000,
	/// <remarks>Provided by: VK_NV_device_diagnostic_checkpoints</remarks>
	QueueFamilyCheckpointPropertiesNV = 1000206001,
	/// <remarks>Provided by: VK_NV_device_diagnostic_checkpoints with VK_VERSION_1_3 or VK_KHR_synchronization2</remarks>
	QueueFamilyCheckpointProperties2NV = 1000314008,
	/// <remarks>Provided by: VK_NV_device_diagnostic_checkpoints with VK_VERSION_1_3 or VK_KHR_synchronization2</remarks>
	CheckpointData2NV = 1000314009,
	/// <remarks>Provided by: VK_EXT_present_timing</remarks>
	PhysicalDevicePresentTimingFeaturesEXT = 1000208000,
	/// <remarks>Provided by: VK_EXT_present_timing</remarks>
	SwapchainTimingPropertiesEXT = 1000208001,
	/// <remarks>Provided by: VK_EXT_present_timing</remarks>
	SwapchainTimeDomainPropertiesEXT = 1000208002,
	/// <remarks>Provided by: VK_EXT_present_timing</remarks>
	PresentTimingsInfoEXT = 1000208003,
	/// <remarks>Provided by: VK_EXT_present_timing</remarks>
	PresentTimingInfoEXT = 1000208004,
	/// <remarks>Provided by: VK_EXT_present_timing</remarks>
	PastPresentationTimingInfoEXT = 1000208005,
	/// <remarks>Provided by: VK_EXT_present_timing</remarks>
	PastPresentationTimingPropertiesEXT = 1000208006,
	/// <remarks>Provided by: VK_EXT_present_timing</remarks>
	PastPresentationTimingEXT = 1000208007,
	/// <remarks>Provided by: VK_EXT_present_timing</remarks>
	PresentTimingSurfaceCapabilitiesEXT = 1000208008,
	/// <remarks>Provided by: VK_EXT_present_timing</remarks>
	SwapchainCalibratedTimestampInfoEXT = 1000208009,
	/// <remarks>Provided by: VK_INTEL_shader_integer_functions2</remarks>
	PhysicalDeviceShaderIntegerFunctions2FeaturesINTEL = 1000209000,
	/// <remarks>Provided by: VK_INTEL_performance_query</remarks>
	QueryPoolPerformanceQueryCreateInfoINTEL = 1000210000,
	/// <remarks>Provided by: VK_INTEL_performance_query</remarks>
	InitializePerformanceApiInfoINTEL = 1000210001,
	/// <remarks>Provided by: VK_INTEL_performance_query</remarks>
	PerformanceMarkerInfoINTEL = 1000210002,
	/// <remarks>Provided by: VK_INTEL_performance_query</remarks>
	PerformanceStreamMarkerInfoINTEL = 1000210003,
	/// <remarks>Provided by: VK_INTEL_performance_query</remarks>
	PerformanceOverrideInfoINTEL = 1000210004,
	/// <remarks>Provided by: VK_INTEL_performance_query</remarks>
	PerformanceConfigurationAcquireInfoINTEL = 1000210005,
	/// <remarks>Provided by: VK_EXT_pci_bus_info</remarks>
	PhysicalDevicePciBusInfoPropertiesEXT = 1000212000,
	/// <remarks>Provided by: VK_AMD_display_native_hdr</remarks>
	DisplayNativeHDRSurfaceCapabilitiesAMD = 1000213000,
	/// <remarks>Provided by: VK_AMD_display_native_hdr</remarks>
	SwapchainDisplayNativeHDRCreateInfoAMD = 1000213001,
	/// <remarks>Provided by: VK_FUCHSIA_imagepipe_surface</remarks>
	ImagepipeSurfaceCreateInfoFUCHSIA = 1000214000,
	/// <remarks>Provided by: VK_EXT_metal_surface</remarks>
	MetalSurfaceCreateInfoEXT = 1000217000,
	/// <remarks>Provided by: VK_EXT_fragment_density_map</remarks>
	PhysicalDeviceFragmentDensityMapFeaturesEXT = 1000218000,
	/// <remarks>Provided by: VK_EXT_fragment_density_map</remarks>
	PhysicalDeviceFragmentDensityMapPropertiesEXT = 1000218001,
	/// <remarks>Provided by: VK_EXT_fragment_density_map</remarks>
	RenderPassFragmentDensityMapCreateInfoEXT = 1000218002,
	/// <remarks>Provided by: VK_EXT_fragment_density_map with VK_VERSION_1_3 or VK_KHR_dynamic_rendering</remarks>
	RenderingFragmentDensityMapAttachmentInfoEXT = 1000044007,
	/// <remarks>Provided by: VK_KHR_fragment_shading_rate</remarks>
	FragmentShadingRateAttachmentInfoKHR = 1000226000,
	/// <remarks>Provided by: VK_KHR_fragment_shading_rate</remarks>
	PipelineFragmentShadingRateStateCreateInfoKHR = 1000226001,
	/// <remarks>Provided by: VK_KHR_fragment_shading_rate</remarks>
	PhysicalDeviceFragmentShadingRatePropertiesKHR = 1000226002,
	/// <remarks>Provided by: VK_KHR_fragment_shading_rate</remarks>
	PhysicalDeviceFragmentShadingRateFeaturesKHR = 1000226003,
	/// <remarks>Provided by: VK_KHR_fragment_shading_rate</remarks>
	PhysicalDeviceFragmentShadingRateKHR = 1000226004,
	/// <remarks>Provided by: VK_KHR_fragment_shading_rate with VK_VERSION_1_3 or VK_KHR_dynamic_rendering</remarks>
	RenderingFragmentShadingRateAttachmentInfoKHR = 1000044006,
	/// <remarks>Provided by: VK_AMD_shader_core_properties2</remarks>
	PhysicalDeviceShaderCoreProperties2AMD = 1000227000,
	/// <remarks>Provided by: VK_AMD_device_coherent_memory</remarks>
	PhysicalDeviceCoherentMemoryFeaturesAMD = 1000229000,
	/// <remarks>Provided by: VK_KHR_shader_constant_data</remarks>
	PhysicalDeviceShaderConstantDataFeaturesKHR = 1000231000,
	/// <remarks>Provided by: VK_KHR_shader_abort</remarks>
	PhysicalDeviceShaderAbortFeaturesKHR = 1000233000,
	/// <remarks>Provided by: VK_KHR_shader_abort</remarks>
	DeviceFaultShaderAbortMessageInfoKHR = 1000233001,
	/// <remarks>Provided by: VK_KHR_shader_abort</remarks>
	PhysicalDeviceShaderAbortPropertiesKHR = 1000233002,
	/// <remarks>Provided by: VK_EXT_shader_image_atomic_int64</remarks>
	PhysicalDeviceShaderImageAtomicInt64FeaturesEXT = 1000234000,
	/// <remarks>Provided by: VK_KHR_shader_quad_control</remarks>
	PhysicalDeviceShaderQuadControlFeaturesKHR = 1000235000,
	/// <remarks>Provided by: VK_EXT_memory_budget</remarks>
	PhysicalDeviceMemoryBudgetPropertiesEXT = 1000237000,
	/// <remarks>Provided by: VK_EXT_memory_priority</remarks>
	PhysicalDeviceMemoryPriorityFeaturesEXT = 1000238000,
	/// <remarks>Provided by: VK_EXT_memory_priority</remarks>
	MemoryPriorityAllocateInfoEXT = 1000238001,
	/// <remarks>Provided by: VK_KHR_surface_protected_capabilities</remarks>
	SurfaceProtectedCapabilitiesKHR = 1000239000,
	/// <remarks>Provided by: VK_NV_dedicated_allocation_image_aliasing</remarks>
	PhysicalDeviceDedicatedAllocationImageAliasingFeaturesNV = 1000240000,
	/// <remarks>Provided by: VK_EXT_buffer_device_address</remarks>
	PhysicalDeviceBufferDeviceAddressFeaturesEXT = 1000244000,
	/// <remarks>Provided by: VK_EXT_buffer_device_address</remarks>
	BufferDeviceAddressCreateInfoEXT = 1000244002,
	/// <remarks>Provided by: VK_EXT_validation_features</remarks>
	ValidationFeaturesEXT = 1000247000,
	/// <remarks>Provided by: VK_KHR_present_wait</remarks>
	PhysicalDevicePresentWaitFeaturesKHR = 1000248000,
	/// <remarks>Provided by: VK_NV_cooperative_matrix</remarks>
	PhysicalDeviceCooperativeMatrixFeaturesNV = 1000249000,
	/// <remarks>Provided by: VK_NV_cooperative_matrix</remarks>
	CooperativeMatrixPropertiesNV = 1000249001,
	/// <remarks>Provided by: VK_NV_cooperative_matrix</remarks>
	PhysicalDeviceCooperativeMatrixPropertiesNV = 1000249002,
	/// <remarks>Provided by: VK_NV_coverage_reduction_mode</remarks>
	PhysicalDeviceCoverageReductionModeFeaturesNV = 1000250000,
	/// <remarks>Provided by: VK_NV_coverage_reduction_mode</remarks>
	PipelineCoverageReductionStateCreateInfoNV = 1000250001,
	/// <remarks>Provided by: VK_NV_coverage_reduction_mode</remarks>
	FramebufferMixedSamplesCombinationNV = 1000250002,
	/// <remarks>Provided by: VK_EXT_fragment_shader_interlock</remarks>
	PhysicalDeviceFragmentShaderInterlockFeaturesEXT = 1000251000,
	/// <remarks>Provided by: VK_EXT_ycbcr_image_arrays</remarks>
	PhysicalDeviceYCbCrImageArraysFeaturesEXT = 1000252000,
	/// <remarks>Provided by: VK_EXT_provoking_vertex</remarks>
	PhysicalDeviceProvokingVertexFeaturesEXT = 1000254000,
	/// <remarks>Provided by: VK_EXT_provoking_vertex</remarks>
	PipelineRasterizationProvokingVertexStateCreateInfoEXT = 1000254001,
	/// <remarks>Provided by: VK_EXT_provoking_vertex</remarks>
	PhysicalDeviceProvokingVertexPropertiesEXT = 1000254002,
	/// <remarks>Provided by: VK_EXT_full_screen_exclusive</remarks>
	SurfaceFullScreenExclusiveInfoEXT = 1000255000,
	/// <remarks>Provided by: VK_EXT_full_screen_exclusive</remarks>
	SurfaceCapabilitiesFullScreenExclusiveEXT = 1000255002,
	/// <remarks>Provided by: VK_KHR_win32_surface with VK_EXT_full_screen_exclusive</remarks>
	SurfaceFullScreenExclusiveWin32InfoEXT = 1000255001,
	/// <remarks>Provided by: VK_EXT_headless_surface</remarks>
	HeadlessSurfaceCreateInfoEXT = 1000256000,
	/// <remarks>Provided by: VK_EXT_shader_atomic_float</remarks>
	PhysicalDeviceShaderAtomicFloatFeaturesEXT = 1000260000,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state</remarks>
	PhysicalDeviceExtendedDynamicStateFeaturesEXT = 1000267000,
	/// <remarks>Provided by: VK_KHR_pipeline_executable_properties</remarks>
	PhysicalDevicePipelineExecutablePropertiesFeaturesKHR = 1000269000,
	/// <remarks>Provided by: VK_KHR_pipeline_executable_properties</remarks>
	PipelineInfoKHR = 1000269001,
	/// <remarks>Provided by: VK_KHR_pipeline_executable_properties</remarks>
	PipelineExecutablePropertiesKHR = 1000269002,
	/// <remarks>Provided by: VK_KHR_pipeline_executable_properties</remarks>
	PipelineExecutableInfoKHR = 1000269003,
	/// <remarks>Provided by: VK_KHR_pipeline_executable_properties</remarks>
	PipelineExecutableStatisticKHR = 1000269004,
	/// <remarks>Provided by: VK_KHR_pipeline_executable_properties</remarks>
	PipelineExecutableInternalRepresentationKHR = 1000269005,
	/// <remarks>Provided by: VK_EXT_map_memory_placed</remarks>
	PhysicalDeviceMapMemoryPlacedFeaturesEXT = 1000272000,
	/// <remarks>Provided by: VK_EXT_map_memory_placed</remarks>
	PhysicalDeviceMapMemoryPlacedPropertiesEXT = 1000272001,
	/// <remarks>Provided by: VK_EXT_map_memory_placed</remarks>
	MemoryMapPlacedInfoEXT = 1000272002,
	/// <remarks>Provided by: VK_EXT_shader_atomic_float2</remarks>
	PhysicalDeviceShaderAtomicFloat2FeaturesEXT = 1000273000,
	/// <remarks>Provided by: VK_NV_device_generated_commands</remarks>
	PhysicalDeviceDeviceGeneratedCommandsPropertiesNV = 1000277000,
	/// <remarks>Provided by: VK_NV_device_generated_commands</remarks>
	GraphicsShaderGroupCreateInfoNV = 1000277001,
	/// <remarks>Provided by: VK_NV_device_generated_commands</remarks>
	GraphicsPipelineShaderGroupsCreateInfoNV = 1000277002,
	/// <remarks>Provided by: VK_NV_device_generated_commands</remarks>
	IndirectCommandsLayoutTokenNV = 1000277003,
	/// <remarks>Provided by: VK_NV_device_generated_commands</remarks>
	IndirectCommandsLayoutCreateInfoNV = 1000277004,
	/// <remarks>Provided by: VK_NV_device_generated_commands</remarks>
	GeneratedCommandsInfoNV = 1000277005,
	/// <remarks>Provided by: VK_NV_device_generated_commands</remarks>
	GeneratedCommandsMemoryRequirementsInfoNV = 1000277006,
	/// <remarks>Provided by: VK_NV_device_generated_commands</remarks>
	PhysicalDeviceDeviceGeneratedCommandsFeaturesNV = 1000277007,
	/// <remarks>Provided by: VK_NV_inherited_viewport_scissor</remarks>
	PhysicalDeviceInheritedViewportScissorFeaturesNV = 1000278000,
	/// <remarks>Provided by: VK_NV_inherited_viewport_scissor</remarks>
	CommandBufferInheritanceViewportScissorInfoNV = 1000278001,
	/// <remarks>Provided by: VK_EXT_texel_buffer_alignment</remarks>
	PhysicalDeviceTexelBufferAlignmentFeaturesEXT = 1000281000,
	/// <remarks>Provided by: VK_QCOM_render_pass_transform</remarks>
	CommandBufferInheritanceRenderPassTransformInfoQCOM = 1000282000,
	/// <remarks>Provided by: VK_QCOM_render_pass_transform</remarks>
	RenderPassTransformBeginInfoQCOM = 1000282001,
	/// <remarks>Provided by: VK_EXT_depth_bias_control</remarks>
	PhysicalDeviceDepthBiasControlFeaturesEXT = 1000283000,
	/// <remarks>Provided by: VK_EXT_depth_bias_control</remarks>
	DepthBiasInfoEXT = 1000283001,
	/// <remarks>Provided by: VK_EXT_depth_bias_control</remarks>
	DepthBiasRepresentationInfoEXT = 1000283002,
	/// <remarks>Provided by: VK_EXT_device_memory_report</remarks>
	PhysicalDeviceDeviceMemoryReportFeaturesEXT = 1000284000,
	/// <remarks>Provided by: VK_EXT_device_memory_report</remarks>
	DeviceDeviceMemoryReportCreateInfoEXT = 1000284001,
	/// <remarks>Provided by: VK_EXT_device_memory_report</remarks>
	DeviceMemoryReportCallbackDataEXT = 1000284002,
	/// <remarks>Provided by: VK_EXT_custom_border_color</remarks>
	SamplerCustomBorderColorCreateInfoEXT = 1000287000,
	/// <remarks>Provided by: VK_EXT_custom_border_color</remarks>
	PhysicalDeviceCustomBorderColorPropertiesEXT = 1000287001,
	/// <remarks>Provided by: VK_EXT_custom_border_color</remarks>
	PhysicalDeviceCustomBorderColorFeaturesEXT = 1000287002,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	PhysicalDeviceTextureCompressionAstc3DFeaturesEXT = 1000288000,
	/// <remarks>Provided by: VK_KHR_pipeline_library</remarks>
	PipelineLibraryCreateInfoKHR = 1000290000,
	/// <remarks>Provided by: VK_NV_present_barrier</remarks>
	PhysicalDevicePresentBarrierFeaturesNV = 1000292000,
	/// <remarks>Provided by: VK_NV_present_barrier</remarks>
	SurfaceCapabilitiesPresentBarrierNV = 1000292001,
	/// <remarks>Provided by: VK_NV_present_barrier</remarks>
	SwapchainPresentBarrierCreateInfoNV = 1000292002,
	/// <remarks>Provided by: VK_KHR_present_id</remarks>
	PresentIdKHR = 1000294000,
	/// <remarks>Provided by: VK_KHR_present_id</remarks>
	PhysicalDevicePresentIdFeaturesKHR = 1000294001,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeInfoKHR = 1000299000,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeRateControlInfoKHR = 1000299001,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeRateControlLayerInfoKHR = 1000299002,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeCapabilitiesKHR = 1000299003,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeUsageInfoKHR = 1000299004,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	QueryPoolVideoEncodeFeedbackCreateInfoKHR = 1000299005,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	PhysicalDeviceVideoEncodeQualityLevelInfoKHR = 1000299006,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeQualityLevelPropertiesKHR = 1000299007,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeQualityLevelInfoKHR = 1000299008,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeSessionParametersGetInfoKHR = 1000299009,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeSessionParametersFeedbackInfoKHR = 1000299010,
	/// <remarks>Provided by: VK_NV_device_diagnostics_config</remarks>
	PhysicalDeviceDiagnosticsConfigFeaturesNV = 1000300000,
	/// <remarks>Provided by: VK_NV_device_diagnostics_config</remarks>
	DeviceDiagnosticsConfigCreateInfoNV = 1000300001,
	/// <remarks>Provided by: VK_QCOM_queue_perf_hint</remarks>
	PerfHintInfoQCOM = 1000302000,
	/// <remarks>Provided by: VK_QCOM_queue_perf_hint</remarks>
	PhysicalDeviceQueuePerfHintFeaturesQCOM = 1000302001,
	/// <remarks>Provided by: VK_QCOM_queue_perf_hint</remarks>
	PhysicalDeviceQueuePerfHintPropertiesQCOM = 1000302002,
	/// <remarks>Provided by: VK_QCOM_image_processing3</remarks>
	PhysicalDeviceImageProcessing3FeaturesQCOM = 1000303000,
	/// <remarks>Provided by: VK_QCOM_shader_multiple_wait_queues</remarks>
	PhysicalDeviceShaderMultipleWaitQueuesFeaturesQCOM = 1000304000,
	/// <remarks>Provided by: VK_QCOM_shader_multiple_wait_queues</remarks>
	PhysicalDeviceShaderMultipleWaitQueuesPropertiesQCOM = 1000304001,
	/// <remarks>Provided by: VK_EXT_shader_split_barrier</remarks>
	PhysicalDeviceShaderSplitBarrierFeaturesEXT = 1000305000,
	/// <remarks>Provided by: VK_EXT_shader_split_barrier</remarks>
	PhysicalDeviceShaderSplitBarrierPropertiesEXT = 1000305001,
	/// <remarks>Provided by: VK_NV_cuda_kernel_launch</remarks>
	CudaModuleCreateInfoNV = 1000307000,
	/// <remarks>Provided by: VK_NV_cuda_kernel_launch</remarks>
	CudaFunctionCreateInfoNV = 1000307001,
	/// <remarks>Provided by: VK_NV_cuda_kernel_launch</remarks>
	CudaLaunchInfoNV = 1000307002,
	/// <remarks>Provided by: VK_NV_cuda_kernel_launch</remarks>
	PhysicalDeviceCudaKernelLaunchFeaturesNV = 1000307003,
	/// <remarks>Provided by: VK_NV_cuda_kernel_launch</remarks>
	PhysicalDeviceCudaKernelLaunchPropertiesNV = 1000307004,
	/// <remarks>Provided by: VK_QCOM_tile_shading</remarks>
	PhysicalDeviceTileShadingFeaturesQCOM = 1000309000,
	/// <remarks>Provided by: VK_QCOM_tile_shading</remarks>
	PhysicalDeviceTileShadingPropertiesQCOM = 1000309001,
	/// <remarks>Provided by: VK_QCOM_tile_shading</remarks>
	RenderPassTileShadingCreateInfoQCOM = 1000309002,
	/// <remarks>Provided by: VK_QCOM_tile_shading</remarks>
	PerTileBeginInfoQCOM = 1000309003,
	/// <remarks>Provided by: VK_QCOM_tile_shading</remarks>
	PerTileEndInfoQCOM = 1000309004,
	/// <remarks>Provided by: VK_QCOM_tile_shading</remarks>
	DispatchTileInfoQCOM = 1000309005,
	/// <remarks>Provided by: VK_NV_low_latency</remarks>
	QueryLowLatencySupportNV = 1000310000,
	/// <remarks>Provided by: VK_EXT_metal_objects</remarks>
	ExportMetalObjectCreateInfoEXT = 1000311000,
	/// <remarks>Provided by: VK_EXT_metal_objects</remarks>
	ExportMetalObjectsInfoEXT = 1000311001,
	/// <remarks>Provided by: VK_EXT_metal_objects</remarks>
	ExportMetalDeviceInfoEXT = 1000311002,
	/// <remarks>Provided by: VK_EXT_metal_objects</remarks>
	ExportMetalCommandQueueInfoEXT = 1000311003,
	/// <remarks>Provided by: VK_EXT_metal_objects</remarks>
	ExportMetalBufferInfoEXT = 1000311004,
	/// <remarks>Provided by: VK_EXT_metal_objects</remarks>
	ImportMetalBufferInfoEXT = 1000311005,
	/// <remarks>Provided by: VK_EXT_metal_objects</remarks>
	ExportMetalTextureInfoEXT = 1000311006,
	/// <remarks>Provided by: VK_EXT_metal_objects</remarks>
	ImportMetalTextureInfoEXT = 1000311007,
	/// <remarks>Provided by: VK_EXT_metal_objects</remarks>
	ExportMetalIoSurfaceInfoEXT = 1000311008,
	/// <remarks>Provided by: VK_EXT_metal_objects</remarks>
	ImportMetalIoSurfaceInfoEXT = 1000311009,
	/// <remarks>Provided by: VK_EXT_metal_objects</remarks>
	ExportMetalSharedEventInfoEXT = 1000311010,
	/// <remarks>Provided by: VK_EXT_metal_objects</remarks>
	ImportMetalSharedEventInfoEXT = 1000311011,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	PhysicalDeviceDescriptorBufferPropertiesEXT = 1000316000,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	PhysicalDeviceDescriptorBufferDensityMapPropertiesEXT = 1000316001,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	PhysicalDeviceDescriptorBufferFeaturesEXT = 1000316002,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	DescriptorAddressInfoEXT = 1000316003,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	DescriptorGetInfoEXT = 1000316004,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	BufferCaptureDescriptorDataInfoEXT = 1000316005,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	ImageCaptureDescriptorDataInfoEXT = 1000316006,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	ImageViewCaptureDescriptorDataInfoEXT = 1000316007,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	SamplerCaptureDescriptorDataInfoEXT = 1000316008,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	OpaqueCaptureDescriptorDataCreateInfoEXT = 1000316010,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	DescriptorBufferBindingInfoEXT = 1000316011,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	DescriptorBufferBindingPushDescriptorBufferHandleEXT = 1000316012,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer with VK_KHR_acceleration_structure or VK_NV_ray_tracing</remarks>
	AccelerationStructureCaptureDescriptorDataInfoEXT = 1000316009,
	/// <remarks>Provided by: VK_KHR_device_address_commands</remarks>
	DeviceMemoryCopyKHR = 1000318000,
	/// <remarks>Provided by: VK_KHR_device_address_commands</remarks>
	CopyDeviceMemoryInfoKHR = 1000318001,
	/// <remarks>Provided by: VK_KHR_device_address_commands</remarks>
	DeviceMemoryImageCopyKHR = 1000318002,
	/// <remarks>Provided by: VK_KHR_device_address_commands</remarks>
	CopyDeviceMemoryImageInfoKHR = 1000318003,
	/// <remarks>Provided by: VK_KHR_device_address_commands</remarks>
	MemoryRangeBarriersInfoKHR = 1000318004,
	/// <remarks>Provided by: VK_KHR_device_address_commands</remarks>
	MemoryRangeBarrierKHR = 1000318005,
	/// <remarks>Provided by: VK_KHR_device_address_commands</remarks>
	PhysicalDeviceDeviceAddressCommandsFeaturesKHR = 1000318006,
	/// <remarks>Provided by: VK_KHR_device_address_commands</remarks>
	BindIndexBuffer3InfoKHR = 1000318007,
	/// <remarks>Provided by: VK_KHR_device_address_commands</remarks>
	BindVertexBuffer3InfoKHR = 1000318008,
	/// <remarks>Provided by: VK_KHR_device_address_commands</remarks>
	DrawIndirect2InfoKHR = 1000318009,
	/// <remarks>Provided by: VK_KHR_device_address_commands</remarks>
	DrawIndirectCount2InfoKHR = 1000318010,
	/// <remarks>Provided by: VK_KHR_device_address_commands</remarks>
	DispatchIndirect2InfoKHR = 1000318011,
	/// <remarks>Provided by: VK_KHR_device_address_commands with VK_EXT_conditional_rendering</remarks>
	ConditionalRenderingBeginInfo2EXT = 1000318012,
	/// <remarks>Provided by: VK_KHR_device_address_commands with VK_EXT_transform_feedback</remarks>
	BindTransformFeedbackBuffer2InfoEXT = 1000318013,
	/// <remarks>Provided by: VK_KHR_device_address_commands with VK_AMD_buffer_marker</remarks>
	MemoryMarkerInfoAMD = 1000318014,
	/// <remarks>Provided by: VK_KHR_acceleration_structure with VK_KHR_device_address_commands</remarks>
	AccelerationStructureCreateInfo2KHR = 1000318015,
	/// <remarks>Provided by: VK_EXT_graphics_pipeline_library</remarks>
	PhysicalDeviceGraphicsPipelineLibraryFeaturesEXT = 1000320000,
	/// <remarks>Provided by: VK_EXT_graphics_pipeline_library</remarks>
	PhysicalDeviceGraphicsPipelineLibraryPropertiesEXT = 1000320001,
	/// <remarks>Provided by: VK_EXT_graphics_pipeline_library</remarks>
	GraphicsPipelineLibraryCreateInfoEXT = 1000320002,
	/// <remarks>Provided by: VK_AMD_shader_early_and_late_fragment_tests</remarks>
	PhysicalDeviceShaderEarlyAndLateFragmentTestsFeaturesAMD = 1000321000,
	/// <remarks>Provided by: VK_KHR_fragment_shader_barycentric</remarks>
	PhysicalDeviceFragmentShaderBarycentricFeaturesKHR = 1000203000,
	/// <remarks>Provided by: VK_KHR_fragment_shader_barycentric with VK_EXT_provoking_vertex</remarks>
	PhysicalDeviceFragmentShaderBarycentricPropertiesKHR = 1000322000,
	/// <remarks>Provided by: VK_KHR_shader_subgroup_uniform_control_flow</remarks>
	PhysicalDeviceShaderSubgroupUniformControlFlowFeaturesKHR = 1000323000,
	/// <remarks>Provided by: VK_NV_fragment_shading_rate_enums</remarks>
	PhysicalDeviceFragmentShadingRateEnumsPropertiesNV = 1000326000,
	/// <remarks>Provided by: VK_NV_fragment_shading_rate_enums</remarks>
	PhysicalDeviceFragmentShadingRateEnumsFeaturesNV = 1000326001,
	/// <remarks>Provided by: VK_NV_fragment_shading_rate_enums</remarks>
	PipelineFragmentShadingRateEnumStateCreateInfoNV = 1000326002,
	/// <remarks>Provided by: VK_NV_ray_tracing_motion_blur</remarks>
	AccelerationStructureGeometryMotionTrianglesDataNV = 1000327000,
	/// <remarks>Provided by: VK_NV_ray_tracing_motion_blur</remarks>
	PhysicalDeviceRayTracingMotionBlurFeaturesNV = 1000327001,
	/// <remarks>Provided by: VK_NV_ray_tracing_motion_blur</remarks>
	AccelerationStructureMotionInfoNV = 1000327002,
	/// <remarks>Provided by: VK_EXT_mesh_shader</remarks>
	PhysicalDeviceMeshShaderFeaturesEXT = 1000328000,
	/// <remarks>Provided by: VK_EXT_mesh_shader</remarks>
	PhysicalDeviceMeshShaderPropertiesEXT = 1000328001,
	/// <remarks>Provided by: VK_EXT_ycbcr_2plane_444_formats</remarks>
	PhysicalDeviceYCbCr2Plane444FormatsFeaturesEXT = 1000330000,
	/// <remarks>Provided by: VK_EXT_fragment_density_map2</remarks>
	PhysicalDeviceFragmentDensityMap2FeaturesEXT = 1000332000,
	/// <remarks>Provided by: VK_EXT_fragment_density_map2</remarks>
	PhysicalDeviceFragmentDensityMap2PropertiesEXT = 1000332001,
	/// <remarks>Provided by: VK_QCOM_rotated_copy_commands</remarks>
	CopyCommandTransformInfoQCOM = 1000333000,
	/// <remarks>Provided by: VK_KHR_workgroup_memory_explicit_layout</remarks>
	PhysicalDeviceWorkgroupMemoryExplicitLayoutFeaturesKHR = 1000336000,
	/// <remarks>Provided by: VK_EXT_image_compression_control</remarks>
	PhysicalDeviceImageCompressionControlFeaturesEXT = 1000338000,
	/// <remarks>Provided by: VK_EXT_image_compression_control</remarks>
	ImageCompressionControlEXT = 1000338001,
	/// <remarks>Provided by: VK_EXT_image_compression_control</remarks>
	ImageCompressionPropertiesEXT = 1000338004,
	/// <remarks>Provided by: VK_EXT_attachment_feedback_loop_layout</remarks>
	PhysicalDeviceAttachmentFeedbackLoopLayoutFeaturesEXT = 1000339000,
	/// <remarks>Provided by: VK_EXT_4444_formats</remarks>
	PhysicalDevice4444FormatsFeaturesEXT = 1000340000,
	/// <remarks>Provided by: VK_EXT_device_fault</remarks>
	PhysicalDeviceFaultFeaturesEXT = 1000341000,
	/// <remarks>Provided by: VK_EXT_device_fault</remarks>
	DeviceFaultCountsEXT = 1000341001,
	/// <remarks>Provided by: VK_EXT_device_fault</remarks>
	DeviceFaultInfoEXT = 1000341002,
	/// <remarks>Provided by: VK_EXT_rgba10x6_formats</remarks>
	PhysicalDeviceRGBA10X6FormatsFeaturesEXT = 1000344000,
	/// <remarks>Provided by: VK_EXT_directfb_surface</remarks>
	DirectfbSurfaceCreateInfoEXT = 1000346000,
	/// <remarks>Provided by: VK_EXT_vertex_input_dynamic_state</remarks>
	PhysicalDeviceVertexInputDynamicStateFeaturesEXT = 1000352000,
	/// <remarks>Provided by: VK_EXT_shader_object, VK_EXT_vertex_input_dynamic_state</remarks>
	VertexInputBindingDescription2EXT = 1000352001,
	/// <remarks>Provided by: VK_EXT_shader_object, VK_EXT_vertex_input_dynamic_state</remarks>
	VertexInputAttributeDescription2EXT = 1000352002,
	/// <remarks>Provided by: VK_EXT_physical_device_drm</remarks>
	PhysicalDeviceDrmPropertiesEXT = 1000353000,
	/// <remarks>Provided by: VK_EXT_device_address_binding_report</remarks>
	PhysicalDeviceAddressBindingReportFeaturesEXT = 1000354000,
	/// <remarks>Provided by: VK_EXT_device_address_binding_report</remarks>
	DeviceAddressBindingCallbackDataEXT = 1000354001,
	/// <remarks>Provided by: VK_EXT_depth_clip_control</remarks>
	PhysicalDeviceDepthClipControlFeaturesEXT = 1000355000,
	/// <remarks>Provided by: VK_EXT_depth_clip_control</remarks>
	PipelineViewportDepthClipControlCreateInfoEXT = 1000355001,
	/// <remarks>Provided by: VK_EXT_primitive_topology_list_restart</remarks>
	PhysicalDevicePrimitiveTopologyListRestartFeaturesEXT = 1000356000,
	/// <remarks>Provided by: VK_FUCHSIA_external_memory</remarks>
	ImportMemoryZirconHandleInfoFUCHSIA = 1000364000,
	/// <remarks>Provided by: VK_FUCHSIA_external_memory</remarks>
	MemoryZirconHandlePropertiesFUCHSIA = 1000364001,
	/// <remarks>Provided by: VK_FUCHSIA_external_memory</remarks>
	MemoryGetZirconHandleInfoFUCHSIA = 1000364002,
	/// <remarks>Provided by: VK_FUCHSIA_external_semaphore</remarks>
	ImportSemaphoreZirconHandleInfoFUCHSIA = 1000365000,
	/// <remarks>Provided by: VK_FUCHSIA_external_semaphore</remarks>
	SemaphoreGetZirconHandleInfoFUCHSIA = 1000365001,
	/// <remarks>Provided by: VK_FUCHSIA_buffer_collection</remarks>
	BufferCollectionCreateInfoFUCHSIA = 1000366000,
	/// <remarks>Provided by: VK_FUCHSIA_buffer_collection</remarks>
	ImportMemoryBufferCollectionFUCHSIA = 1000366001,
	/// <remarks>Provided by: VK_FUCHSIA_buffer_collection</remarks>
	BufferCollectionImageCreateInfoFUCHSIA = 1000366002,
	/// <remarks>Provided by: VK_FUCHSIA_buffer_collection</remarks>
	BufferCollectionPropertiesFUCHSIA = 1000366003,
	/// <remarks>Provided by: VK_FUCHSIA_buffer_collection</remarks>
	BufferConstraintsInfoFUCHSIA = 1000366004,
	/// <remarks>Provided by: VK_FUCHSIA_buffer_collection</remarks>
	BufferCollectionBufferCreateInfoFUCHSIA = 1000366005,
	/// <remarks>Provided by: VK_FUCHSIA_buffer_collection</remarks>
	ImageConstraintsInfoFUCHSIA = 1000366006,
	/// <remarks>Provided by: VK_FUCHSIA_buffer_collection</remarks>
	ImageFormatConstraintsInfoFUCHSIA = 1000366007,
	/// <remarks>Provided by: VK_FUCHSIA_buffer_collection</remarks>
	SysmemColorSpaceFUCHSIA = 1000366008,
	/// <remarks>Provided by: VK_FUCHSIA_buffer_collection</remarks>
	BufferCollectionConstraintsInfoFUCHSIA = 1000366009,
	/// <remarks>Provided by: VK_HUAWEI_subpass_shading</remarks>
	SubpassShadingPipelineCreateInfoHUAWEI = 1000369000,
	/// <remarks>Provided by: VK_HUAWEI_subpass_shading</remarks>
	PhysicalDeviceSubpassShadingFeaturesHUAWEI = 1000369001,
	/// <remarks>Provided by: VK_HUAWEI_subpass_shading</remarks>
	PhysicalDeviceSubpassShadingPropertiesHUAWEI = 1000369002,
	/// <remarks>Provided by: VK_HUAWEI_invocation_mask</remarks>
	PhysicalDeviceInvocationMaskFeaturesHUAWEI = 1000370000,
	/// <remarks>Provided by: VK_NV_external_memory_rdma</remarks>
	MemoryGetRemoteAddressInfoNV = 1000371000,
	/// <remarks>Provided by: VK_NV_external_memory_rdma</remarks>
	PhysicalDeviceExternalMemoryRdmaFeaturesNV = 1000371001,
	/// <remarks>Provided by: VK_EXT_pipeline_properties</remarks>
	PipelinePropertiesIdentifierEXT = 1000372000,
	/// <remarks>Provided by: VK_EXT_pipeline_properties</remarks>
	PhysicalDevicePipelinePropertiesFeaturesEXT = 1000372001,
	/// <remarks>Provided by: VK_EXT_frame_boundary</remarks>
	PhysicalDeviceFrameBoundaryFeaturesEXT = 1000375000,
	/// <remarks>Provided by: VK_EXT_frame_boundary</remarks>
	FrameBoundaryEXT = 1000375001,
	/// <remarks>Provided by: VK_EXT_multisampled_render_to_single_sampled</remarks>
	PhysicalDeviceMultisampledRenderToSingleSampledFeaturesEXT = 1000376000,
	/// <remarks>Provided by: VK_EXT_multisampled_render_to_single_sampled</remarks>
	SubpassResolvePerformanceQueryEXT = 1000376001,
	/// <remarks>Provided by: VK_EXT_multisampled_render_to_single_sampled</remarks>
	MultisampledRenderToSingleSampledInfoEXT = 1000376002,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state2</remarks>
	PhysicalDeviceExtendedDynamicState2FeaturesEXT = 1000377000,
	/// <remarks>Provided by: VK_QNX_screen_surface</remarks>
	ScreenSurfaceCreateInfoQNX = 1000378000,
	/// <remarks>Provided by: VK_EXT_color_write_enable</remarks>
	PhysicalDeviceColorWriteEnableFeaturesEXT = 1000381000,
	/// <remarks>Provided by: VK_EXT_color_write_enable</remarks>
	PipelineColorWriteCreateInfoEXT = 1000381001,
	/// <remarks>Provided by: VK_EXT_primitives_generated_query</remarks>
	PhysicalDevicePrimitivesGeneratedQueryFeaturesEXT = 1000382000,
	/// <remarks>Provided by: VK_KHR_ray_tracing_maintenance1</remarks>
	PhysicalDeviceRayTracingMaintenance1FeaturesKHR = 1000386000,
	/// <remarks>Provided by: VK_KHR_shader_untyped_pointers</remarks>
	PhysicalDeviceShaderUntypedPointersFeaturesKHR = 1000387000,
	/// <remarks>Provided by: VK_VALVE_video_encode_rgb_conversion</remarks>
	PhysicalDeviceVideoEncodeRGBConversionFeaturesVALVE = 1000390000,
	/// <remarks>Provided by: VK_VALVE_video_encode_rgb_conversion</remarks>
	VideoEncodeRGBConversionCapabilitiesVALVE = 1000390001,
	/// <remarks>Provided by: VK_VALVE_video_encode_rgb_conversion</remarks>
	VideoEncodeProfileRGBConversionInfoVALVE = 1000390002,
	/// <remarks>Provided by: VK_VALVE_video_encode_rgb_conversion</remarks>
	VideoEncodeSessionRGBConversionCreateInfoVALVE = 1000390003,
	/// <remarks>Provided by: VK_EXT_image_view_min_lod</remarks>
	PhysicalDeviceImageViewMinLodFeaturesEXT = 1000391000,
	/// <remarks>Provided by: VK_EXT_image_view_min_lod</remarks>
	ImageViewMinLodCreateInfoEXT = 1000391001,
	/// <remarks>Provided by: VK_EXT_multi_draw</remarks>
	PhysicalDeviceMultiDrawFeaturesEXT = 1000392000,
	/// <remarks>Provided by: VK_EXT_multi_draw</remarks>
	PhysicalDeviceMultiDrawPropertiesEXT = 1000392001,
	/// <remarks>Provided by: VK_EXT_image_2d_view_of_3d</remarks>
	PhysicalDeviceImage2DViewOf3DFeaturesEXT = 1000393000,
	/// <remarks>Provided by: VK_EXT_shader_tile_image</remarks>
	PhysicalDeviceShaderTileImageFeaturesEXT = 1000395000,
	/// <remarks>Provided by: VK_EXT_shader_tile_image</remarks>
	PhysicalDeviceShaderTileImagePropertiesEXT = 1000395001,
	/// <remarks>Provided by: VK_EXT_opacity_micromap</remarks>
	MicromapBuildInfoEXT = 1000396000,
	/// <remarks>Provided by: VK_EXT_opacity_micromap</remarks>
	MicromapVersionInfoEXT = 1000396001,
	/// <remarks>Provided by: VK_EXT_opacity_micromap</remarks>
	CopyMicromapInfoEXT = 1000396002,
	/// <remarks>Provided by: VK_EXT_opacity_micromap</remarks>
	CopyMicromapToMemoryInfoEXT = 1000396003,
	/// <remarks>Provided by: VK_EXT_opacity_micromap</remarks>
	CopyMemoryToMicromapInfoEXT = 1000396004,
	/// <remarks>Provided by: VK_EXT_opacity_micromap</remarks>
	PhysicalDeviceOpacityMicromapFeaturesEXT = 1000396005,
	/// <remarks>Provided by: VK_EXT_opacity_micromap</remarks>
	PhysicalDeviceOpacityMicromapPropertiesEXT = 1000396006,
	/// <remarks>Provided by: VK_EXT_opacity_micromap</remarks>
	MicromapCreateInfoEXT = 1000396007,
	/// <remarks>Provided by: VK_EXT_opacity_micromap</remarks>
	MicromapBuildSizesInfoEXT = 1000396008,
	/// <remarks>Provided by: VK_EXT_opacity_micromap</remarks>
	AccelerationStructureTrianglesOpacityMicromapEXT = 1000396009,
	/// <remarks>Provided by: VK_NV_displacement_micromap</remarks>
	PhysicalDeviceDisplacementMicromapFeaturesNV = 1000397000,
	/// <remarks>Provided by: VK_NV_displacement_micromap</remarks>
	PhysicalDeviceDisplacementMicromapPropertiesNV = 1000397001,
	/// <remarks>Provided by: VK_NV_displacement_micromap</remarks>
	AccelerationStructureTrianglesDisplacementMicromapNV = 1000397002,
	/// <remarks>Provided by: VK_HUAWEI_cluster_culling_shader</remarks>
	PhysicalDeviceClusterCullingShaderFeaturesHUAWEI = 1000404000,
	/// <remarks>Provided by: VK_HUAWEI_cluster_culling_shader</remarks>
	PhysicalDeviceClusterCullingShaderPropertiesHUAWEI = 1000404001,
	/// <remarks>Provided by: VK_HUAWEI_cluster_culling_shader</remarks>
	PhysicalDeviceClusterCullingShaderVrsFeaturesHUAWEI = 1000404002,
	/// <remarks>Provided by: VK_EXT_border_color_swizzle</remarks>
	PhysicalDeviceBorderColorSwizzleFeaturesEXT = 1000411000,
	/// <remarks>Provided by: VK_EXT_border_color_swizzle</remarks>
	SamplerBorderColorComponentMappingCreateInfoEXT = 1000411001,
	/// <remarks>Provided by: VK_EXT_pageable_device_local_memory</remarks>
	PhysicalDevicePageableDeviceLocalMemoryFeaturesEXT = 1000412000,
	/// <remarks>Provided by: VK_ARM_shader_core_properties</remarks>
	PhysicalDeviceShaderCorePropertiesARM = 1000415000,
	/// <remarks>Provided by: VK_ARM_scheduling_controls</remarks>
	DeviceQueueShaderCoreControlCreateInfoARM = 1000417000,
	/// <remarks>Provided by: VK_ARM_scheduling_controls</remarks>
	PhysicalDeviceSchedulingControlsFeaturesARM = 1000417001,
	/// <remarks>Provided by: VK_ARM_scheduling_controls</remarks>
	PhysicalDeviceSchedulingControlsPropertiesARM = 1000417002,
	/// <remarks>Provided by: VK_ARM_scheduling_controls</remarks>
	DispatchParametersARM = 1000417003,
	/// <remarks>Provided by: VK_ARM_scheduling_controls</remarks>
	PhysicalDeviceSchedulingControlsDispatchParametersPropertiesARM = 1000417004,
	/// <remarks>Provided by: VK_EXT_image_sliced_view_of_3d</remarks>
	PhysicalDeviceImageSlicedViewOf3DFeaturesEXT = 1000418000,
	/// <remarks>Provided by: VK_EXT_image_sliced_view_of_3d</remarks>
	ImageViewSlicedCreateInfoEXT = 1000418001,
	/// <remarks>Provided by: VK_VALVE_descriptor_set_host_mapping</remarks>
	PhysicalDeviceDescriptorSetHostMappingFeaturesVALVE = 1000420000,
	/// <remarks>Provided by: VK_VALVE_descriptor_set_host_mapping</remarks>
	DescriptorSetBindingReferenceVALVE = 1000420001,
	/// <remarks>Provided by: VK_VALVE_descriptor_set_host_mapping</remarks>
	DescriptorSetLayoutHostMappingInfoVALVE = 1000420002,
	/// <remarks>Provided by: VK_EXT_non_seamless_cube_map</remarks>
	PhysicalDeviceNonSeamlessCubeMapFeaturesEXT = 1000422000,
	/// <remarks>Provided by: VK_ARM_render_pass_striped</remarks>
	PhysicalDeviceRenderPassStripedFeaturesARM = 1000424000,
	/// <remarks>Provided by: VK_ARM_render_pass_striped</remarks>
	PhysicalDeviceRenderPassStripedPropertiesARM = 1000424001,
	/// <remarks>Provided by: VK_ARM_render_pass_striped</remarks>
	RenderPassStripeBeginInfoARM = 1000424002,
	/// <remarks>Provided by: VK_ARM_render_pass_striped</remarks>
	RenderPassStripeInfoARM = 1000424003,
	/// <remarks>Provided by: VK_ARM_render_pass_striped</remarks>
	RenderPassStripeSubmitInfoARM = 1000424004,
	/// <remarks>Provided by: VK_NV_copy_memory_indirect</remarks>
	PhysicalDeviceCopyMemoryIndirectFeaturesNV = 1000426000,
	/// <remarks>Provided by: VK_NV_device_generated_commands_compute</remarks>
	PhysicalDeviceDeviceGeneratedCommandsComputeFeaturesNV = 1000428000,
	/// <remarks>Provided by: VK_NV_device_generated_commands_compute</remarks>
	ComputePipelineIndirectBufferInfoNV = 1000428001,
	/// <remarks>Provided by: VK_NV_device_generated_commands_compute</remarks>
	PipelineIndirectDeviceAddressInfoNV = 1000428002,
	/// <remarks>Provided by: VK_NV_ray_tracing_linear_swept_spheres</remarks>
	PhysicalDeviceRayTracingLinearSweptSpheresFeaturesNV = 1000429008,
	/// <remarks>Provided by: VK_NV_ray_tracing_linear_swept_spheres</remarks>
	AccelerationStructureGeometryLinearSweptSpheresDataNV = 1000429009,
	/// <remarks>Provided by: VK_NV_ray_tracing_linear_swept_spheres</remarks>
	AccelerationStructureGeometrySpheresDataNV = 1000429010,
	/// <remarks>Provided by: VK_NV_linear_color_attachment</remarks>
	PhysicalDeviceLinearColorAttachmentFeaturesNV = 1000430000,
	/// <remarks>Provided by: VK_NV_application_driver_state</remarks>
	PhysicalDeviceApplicationDriverStateFeaturesNV = 1000432000,
	/// <remarks>Provided by: VK_NV_application_driver_state</remarks>
	PhysicalDeviceApplicationDriverStatePropertiesNV = 1000432001,
	/// <remarks>Provided by: VK_NV_application_driver_state</remarks>
	ApplicationDriverStateRestoreInfoNV = 1000432002,
	/// <remarks>Provided by: VK_KHR_shader_maximal_reconvergence</remarks>
	PhysicalDeviceShaderMaximalReconvergenceFeaturesKHR = 1000434000,
	/// <remarks>Provided by: VK_EXT_image_compression_control_swapchain</remarks>
	PhysicalDeviceImageCompressionControlSwapchainFeaturesEXT = 1000437000,
	/// <remarks>Provided by: VK_QCOM_image_processing</remarks>
	PhysicalDeviceImageProcessingFeaturesQCOM = 1000440000,
	/// <remarks>Provided by: VK_QCOM_image_processing</remarks>
	PhysicalDeviceImageProcessingPropertiesQCOM = 1000440001,
	/// <remarks>Provided by: VK_QCOM_image_processing</remarks>
	ImageViewSampleWeightCreateInfoQCOM = 1000440002,
	/// <remarks>Provided by: VK_EXT_nested_command_buffer</remarks>
	PhysicalDeviceNestedCommandBufferFeaturesEXT = 1000451000,
	/// <remarks>Provided by: VK_EXT_nested_command_buffer</remarks>
	PhysicalDeviceNestedCommandBufferPropertiesEXT = 1000451001,
	/// <remarks>Provided by: VK_OHOS_external_memory</remarks>
	NativeBufferUsageOHOS = 1000452000,
	/// <remarks>Provided by: VK_OHOS_external_memory</remarks>
	NativeBufferPropertiesOHOS = 1000452001,
	/// <remarks>Provided by: VK_OHOS_external_memory</remarks>
	NativeBufferFormatPropertiesOHOS = 1000452002,
	/// <remarks>Provided by: VK_OHOS_external_memory</remarks>
	ImportNativeBufferInfoOHOS = 1000452003,
	/// <remarks>Provided by: VK_OHOS_external_memory</remarks>
	MemoryGetNativeBufferInfoOHOS = 1000452004,
	/// <remarks>Provided by: VK_OHOS_external_memory</remarks>
	ExternalFormatOHOS = 1000452005,
	/// <remarks>Provided by: VK_EXT_external_memory_acquire_unmodified</remarks>
	ExternalMemoryAcquireUnmodifiedEXT = 1000453000,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3</remarks>
	PhysicalDeviceExtendedDynamicState3FeaturesEXT = 1000455000,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3</remarks>
	PhysicalDeviceExtendedDynamicState3PropertiesEXT = 1000455001,
	/// <remarks>Provided by: VK_EXT_subpass_merge_feedback</remarks>
	PhysicalDeviceSubpassMergeFeedbackFeaturesEXT = 1000458000,
	/// <remarks>Provided by: VK_EXT_subpass_merge_feedback</remarks>
	RenderPassCreationControlEXT = 1000458001,
	/// <remarks>Provided by: VK_EXT_subpass_merge_feedback</remarks>
	RenderPassCreationFeedbackCreateInfoEXT = 1000458002,
	/// <remarks>Provided by: VK_EXT_subpass_merge_feedback</remarks>
	RenderPassSubpassFeedbackCreateInfoEXT = 1000458003,
	/// <remarks>Provided by: VK_LUNARG_direct_driver_loading</remarks>
	DirectDriverLoadingInfoLUNARG = 1000459000,
	/// <remarks>Provided by: VK_LUNARG_direct_driver_loading</remarks>
	DirectDriverLoadingListLUNARG = 1000459001,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	TensorCreateInfoARM = 1000460000,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	TensorViewCreateInfoARM = 1000460001,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	BindTensorMemoryInfoARM = 1000460002,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	WriteDescriptorSetTensorARM = 1000460003,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	PhysicalDeviceTensorPropertiesARM = 1000460004,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	TensorFormatPropertiesARM = 1000460005,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	TensorDescriptionARM = 1000460006,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	TensorMemoryRequirementsInfoARM = 1000460007,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	TensorMemoryBarrierARM = 1000460008,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	PhysicalDeviceTensorFeaturesARM = 1000460009,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	DeviceTensorMemoryRequirementsARM = 1000460010,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	CopyTensorInfoARM = 1000460011,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	TensorCopyARM = 1000460012,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	TensorDependencyInfoARM = 1000460013,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	MemoryDedicatedAllocateInfoTensorARM = 1000460014,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	PhysicalDeviceExternalTensorInfoARM = 1000460015,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	ExternalTensorPropertiesARM = 1000460016,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	ExternalMemoryTensorCreateInfoARM = 1000460017,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer with VK_ARM_tensors</remarks>
	PhysicalDeviceDescriptorBufferTensorFeaturesARM = 1000460018,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer with VK_ARM_tensors</remarks>
	PhysicalDeviceDescriptorBufferTensorPropertiesARM = 1000460019,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer with VK_ARM_tensors</remarks>
	DescriptorGetTensorInfoARM = 1000460020,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer with VK_ARM_tensors</remarks>
	TensorCaptureDescriptorDataInfoARM = 1000460021,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer with VK_ARM_tensors</remarks>
	TensorViewCaptureDescriptorDataInfoARM = 1000460022,
	/// <remarks>Provided by: VK_EXT_frame_boundary with VK_ARM_tensors</remarks>
	FrameBoundaryTensorsARM = 1000460023,
	/// <remarks>Provided by: VK_EXT_shader_module_identifier</remarks>
	PhysicalDeviceShaderModuleIdentifierFeaturesEXT = 1000462000,
	/// <remarks>Provided by: VK_EXT_shader_module_identifier</remarks>
	PhysicalDeviceShaderModuleIdentifierPropertiesEXT = 1000462001,
	/// <remarks>Provided by: VK_EXT_shader_module_identifier</remarks>
	PipelineShaderStageModuleIdentifierCreateInfoEXT = 1000462002,
	/// <remarks>Provided by: VK_EXT_shader_module_identifier</remarks>
	ShaderModuleIdentifierEXT = 1000462003,
	/// <remarks>Provided by: VK_EXT_rasterization_order_attachment_access</remarks>
	PhysicalDeviceRasterizationOrderAttachmentAccessFeaturesEXT = 1000342000,
	/// <remarks>Provided by: VK_NV_optical_flow</remarks>
	PhysicalDeviceOpticalFlowFeaturesNV = 1000464000,
	/// <remarks>Provided by: VK_NV_optical_flow</remarks>
	PhysicalDeviceOpticalFlowPropertiesNV = 1000464001,
	/// <remarks>Provided by: VK_NV_optical_flow</remarks>
	OpticalFlowImageFormatInfoNV = 1000464002,
	/// <remarks>Provided by: VK_NV_optical_flow</remarks>
	OpticalFlowImageFormatPropertiesNV = 1000464003,
	/// <remarks>Provided by: VK_NV_optical_flow</remarks>
	OpticalFlowSessionCreateInfoNV = 1000464004,
	/// <remarks>Provided by: VK_NV_optical_flow</remarks>
	OpticalFlowExecuteInfoNV = 1000464005,
	/// <remarks>Provided by: VK_NV_optical_flow</remarks>
	OpticalFlowSessionCreatePrivateDataInfoNV = 1000464010,
	/// <remarks>Provided by: VK_EXT_legacy_dithering</remarks>
	PhysicalDeviceLegacyDitheringFeaturesEXT = 1000465000,
	/// <remarks>Provided by: VK_ANDROID_external_format_resolve</remarks>
	PhysicalDeviceExternalFormatResolveFeaturesANDROID = 1000468000,
	/// <remarks>Provided by: VK_ANDROID_external_format_resolve</remarks>
	PhysicalDeviceExternalFormatResolvePropertiesANDROID = 1000468001,
	/// <remarks>Provided by: VK_ANDROID_external_format_resolve</remarks>
	AndroidHardwareBufferFormatResolvePropertiesANDROID = 1000468002,
	/// <remarks>Provided by: VK_AMD_anti_lag</remarks>
	PhysicalDeviceAntiLagFeaturesAMD = 1000476000,
	/// <remarks>Provided by: VK_AMD_anti_lag</remarks>
	AntiLagDataAMD = 1000476001,
	/// <remarks>Provided by: VK_AMD_anti_lag</remarks>
	AntiLagPresentationInfoAMD = 1000476002,
	/// <remarks>Provided by: VK_AMDX_dense_geometry_format</remarks>
	PhysicalDeviceDenseGeometryFormatFeaturesAMDX = 1000478000,
	/// <remarks>Provided by: VK_AMDX_dense_geometry_format</remarks>
	AccelerationStructureDenseGeometryFormatTrianglesDataAMDX = 1000478001,
	/// <remarks>Provided by: VK_KHR_present_id2</remarks>
	SurfaceCapabilitiesPresentId2KHR = 1000479000,
	/// <remarks>Provided by: VK_KHR_present_id2</remarks>
	PresentId2KHR = 1000479001,
	/// <remarks>Provided by: VK_KHR_present_id2</remarks>
	PhysicalDevicePresentId2FeaturesKHR = 1000479002,
	/// <remarks>Provided by: VK_KHR_present_wait2</remarks>
	SurfaceCapabilitiesPresentWait2KHR = 1000480000,
	/// <remarks>Provided by: VK_KHR_present_wait2</remarks>
	PhysicalDevicePresentWait2FeaturesKHR = 1000480001,
	/// <remarks>Provided by: VK_KHR_present_wait2</remarks>
	PresentWait2InfoKHR = 1000480002,
	/// <remarks>Provided by: VK_KHR_ray_tracing_position_fetch</remarks>
	PhysicalDeviceRayTracingPositionFetchFeaturesKHR = 1000481000,
	/// <remarks>Provided by: VK_EXT_shader_object</remarks>
	PhysicalDeviceShaderObjectFeaturesEXT = 1000482000,
	/// <remarks>Provided by: VK_EXT_shader_object</remarks>
	PhysicalDeviceShaderObjectPropertiesEXT = 1000482001,
	/// <remarks>Provided by: VK_EXT_shader_object</remarks>
	ShaderCreateInfoEXT = 1000482002,
	/// <remarks>Provided by: VK_KHR_pipeline_binary</remarks>
	PhysicalDevicePipelineBinaryFeaturesKHR = 1000483000,
	/// <remarks>Provided by: VK_KHR_pipeline_binary</remarks>
	PipelineBinaryCreateInfoKHR = 1000483001,
	/// <remarks>Provided by: VK_KHR_pipeline_binary</remarks>
	PipelineBinaryInfoKHR = 1000483002,
	/// <remarks>Provided by: VK_KHR_pipeline_binary</remarks>
	PipelineBinaryKeyKHR = 1000483003,
	/// <remarks>Provided by: VK_KHR_pipeline_binary</remarks>
	PhysicalDevicePipelineBinaryPropertiesKHR = 1000483004,
	/// <remarks>Provided by: VK_KHR_pipeline_binary</remarks>
	ReleaseCapturedPipelineDataInfoKHR = 1000483005,
	/// <remarks>Provided by: VK_KHR_pipeline_binary</remarks>
	PipelineBinaryDataInfoKHR = 1000483006,
	/// <remarks>Provided by: VK_KHR_pipeline_binary</remarks>
	PipelineCreateInfoKHR = 1000483007,
	/// <remarks>Provided by: VK_KHR_pipeline_binary</remarks>
	DevicePipelineBinaryInternalCacheControlKHR = 1000483008,
	/// <remarks>Provided by: VK_KHR_pipeline_binary</remarks>
	PipelineBinaryHandlesInfoKHR = 1000483009,
	/// <remarks>Provided by: VK_QCOM_tile_properties</remarks>
	PhysicalDeviceTilePropertiesFeaturesQCOM = 1000484000,
	/// <remarks>Provided by: VK_QCOM_tile_properties</remarks>
	TilePropertiesQCOM = 1000484001,
	/// <remarks>Provided by: VK_SEC_amigo_profiling</remarks>
	PhysicalDeviceAmigoProfilingFeaturesSEC = 1000485000,
	/// <remarks>Provided by: VK_SEC_amigo_profiling</remarks>
	AmigoProfilingSubmitInfoSEC = 1000485001,
	/// <remarks>Provided by: VK_KHR_surface_maintenance1</remarks>
	SurfacePresentModeKHR = 1000274000,
	/// <remarks>Provided by: VK_KHR_surface_maintenance1</remarks>
	SurfacePresentScalingCapabilitiesKHR = 1000274001,
	/// <remarks>Provided by: VK_KHR_surface_maintenance1</remarks>
	SurfacePresentModeCompatibilityKHR = 1000274002,
	/// <remarks>Provided by: VK_KHR_swapchain_maintenance1</remarks>
	PhysicalDeviceSwapchainMaintenance1FeaturesKHR = 1000275000,
	/// <remarks>Provided by: VK_KHR_swapchain_maintenance1</remarks>
	SwapchainPresentFenceInfoKHR = 1000275001,
	/// <remarks>Provided by: VK_KHR_swapchain_maintenance1</remarks>
	SwapchainPresentModesCreateInfoKHR = 1000275002,
	/// <remarks>Provided by: VK_KHR_swapchain_maintenance1</remarks>
	SwapchainPresentModeInfoKHR = 1000275003,
	/// <remarks>Provided by: VK_KHR_swapchain_maintenance1</remarks>
	SwapchainPresentScalingCreateInfoKHR = 1000275004,
	/// <remarks>Provided by: VK_KHR_swapchain_maintenance1</remarks>
	ReleaseSwapchainImagesInfoKHR = 1000275005,
	/// <remarks>Provided by: VK_QCOM_multiview_per_view_viewports</remarks>
	PhysicalDeviceMultiviewPerViewViewportsFeaturesQCOM = 1000488000,
	/// <remarks>Provided by: VK_NV_ray_tracing_invocation_reorder</remarks>
	PhysicalDeviceRayTracingInvocationReorderFeaturesNV = 1000490000,
	/// <remarks>Provided by: VK_NV_ray_tracing_invocation_reorder</remarks>
	PhysicalDeviceRayTracingInvocationReorderPropertiesNV = 1000490001,
	/// <remarks>Provided by: VK_NV_cooperative_vector</remarks>
	PhysicalDeviceCooperativeVectorFeaturesNV = 1000491000,
	/// <remarks>Provided by: VK_NV_extended_sparse_address_space</remarks>
	PhysicalDeviceExtendedSparseAddressSpaceFeaturesNV = 1000492000,
	/// <remarks>Provided by: VK_NV_extended_sparse_address_space</remarks>
	PhysicalDeviceExtendedSparseAddressSpacePropertiesNV = 1000492001,
	/// <remarks>Provided by: VK_EXT_mutable_descriptor_type</remarks>
	PhysicalDeviceMutableDescriptorTypeFeaturesEXT = 1000351000,
	/// <remarks>Provided by: VK_EXT_mutable_descriptor_type</remarks>
	MutableDescriptorTypeCreateInfoEXT = 1000351002,
	/// <remarks>Provided by: VK_EXT_legacy_vertex_attributes</remarks>
	PhysicalDeviceLegacyVertexAttributesFeaturesEXT = 1000495000,
	/// <remarks>Provided by: VK_EXT_legacy_vertex_attributes</remarks>
	PhysicalDeviceLegacyVertexAttributesPropertiesEXT = 1000495001,
	/// <remarks>Provided by: VK_EXT_layer_settings</remarks>
	LayerSettingsCreateInfoEXT = 1000496000,
	/// <remarks>Provided by: VK_ARM_shader_core_builtins</remarks>
	PhysicalDeviceShaderCoreBuiltinsFeaturesARM = 1000497000,
	/// <remarks>Provided by: VK_ARM_shader_core_builtins</remarks>
	PhysicalDeviceShaderCoreBuiltinsPropertiesARM = 1000497001,
	/// <remarks>Provided by: VK_EXT_dynamic_rendering_unused_attachments</remarks>
	PhysicalDeviceDynamicRenderingUnusedAttachmentsFeaturesEXT = 1000499000,
	/// <remarks>Provided by: VK_KHR_internally_synchronized_queues</remarks>
	PhysicalDeviceInternallySynchronizedQueuesFeaturesKHR = 1000504000,
	/// <remarks>Provided by: VK_NV_low_latency2</remarks>
	LatencySleepModeInfoNV = 1000505000,
	/// <remarks>Provided by: VK_NV_low_latency2</remarks>
	LatencySleepInfoNV = 1000505001,
	/// <remarks>Provided by: VK_NV_low_latency2</remarks>
	SetLatencyMarkerInfoNV = 1000505002,
	/// <remarks>Provided by: VK_NV_low_latency2</remarks>
	GetLatencyMarkerInfoNV = 1000505003,
	/// <remarks>Provided by: VK_NV_low_latency2</remarks>
	LatencyTimingsFrameReportNV = 1000505004,
	/// <remarks>Provided by: VK_NV_low_latency2</remarks>
	LatencySubmissionPresentIdNV = 1000505005,
	/// <remarks>Provided by: VK_NV_low_latency2</remarks>
	OutOfBandQueueTypeInfoNV = 1000505006,
	/// <remarks>Provided by: VK_NV_low_latency2</remarks>
	SwapchainLatencyCreateInfoNV = 1000505007,
	/// <remarks>Provided by: VK_NV_low_latency2</remarks>
	LatencySurfaceCapabilitiesNV = 1000505008,
	/// <remarks>Provided by: VK_KHR_cooperative_matrix</remarks>
	PhysicalDeviceCooperativeMatrixFeaturesKHR = 1000506000,
	/// <remarks>Provided by: VK_KHR_cooperative_matrix</remarks>
	CooperativeMatrixPropertiesKHR = 1000506001,
	/// <remarks>Provided by: VK_KHR_cooperative_matrix</remarks>
	PhysicalDeviceCooperativeMatrixPropertiesKHR = 1000506002,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	DataGraphPipelineCreateInfoARM = 1000507000,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	DataGraphPipelineSessionCreateInfoARM = 1000507001,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	DataGraphPipelineResourceInfoARM = 1000507002,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	DataGraphPipelineConstantARM = 1000507003,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	DataGraphPipelineSessionMemoryRequirementsInfoARM = 1000507004,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	BindDataGraphPipelineSessionMemoryInfoARM = 1000507005,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	PhysicalDeviceDataGraphFeaturesARM = 1000507006,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	DataGraphPipelineShaderModuleCreateInfoARM = 1000507007,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	DataGraphPipelinePropertyQueryResultARM = 1000507008,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	DataGraphPipelineInfoARM = 1000507009,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	DataGraphPipelineCompilerControlCreateInfoARM = 1000507010,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	DataGraphPipelineSessionBindPointRequirementsInfoARM = 1000507011,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	DataGraphPipelineSessionBindPointRequirementARM = 1000507012,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	DataGraphPipelineIdentifierCreateInfoARM = 1000507013,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	DataGraphPipelineDispatchInfoARM = 1000507014,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	DataGraphProcessingEngineCreateInfoARM = 1000507016,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	QueueFamilyDataGraphProcessingEnginePropertiesARM = 1000507017,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	QueueFamilyDataGraphPropertiesARM = 1000507018,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	PhysicalDeviceQueueFamilyDataGraphProcessingEngineInfoARM = 1000507019,
	/// <remarks>Provided by: VK_ARM_data_graph with VK_ARM_tensors</remarks>
	DataGraphPipelineConstantTensorSemiStructuredSparsityInfoARM = 1000507015,
	/// <remarks>Provided by: VK_ARM_data_graph_instruction_set_tosa</remarks>
	QueueFamilyDataGraphTosaPropertiesARM = 1000508000,
	/// <remarks>Provided by: VK_QCOM_multiview_per_view_render_areas</remarks>
	PhysicalDeviceMultiviewPerViewRenderAreasFeaturesQCOM = 1000510000,
	/// <remarks>Provided by: VK_QCOM_multiview_per_view_render_areas</remarks>
	MultiviewPerViewRenderAreasRenderPassBeginInfoQCOM = 1000510001,
	/// <remarks>Provided by: VK_KHR_compute_shader_derivatives</remarks>
	PhysicalDeviceComputeShaderDerivativesFeaturesKHR = 1000201000,
	/// <remarks>Provided by: VK_KHR_compute_shader_derivatives</remarks>
	PhysicalDeviceComputeShaderDerivativesPropertiesKHR = 1000511000,
	/// <remarks>Provided by: VK_KHR_video_decode_av1</remarks>
	VideoDecodeAv1CapabilitiesKHR = 1000512000,
	/// <remarks>Provided by: VK_KHR_video_decode_av1</remarks>
	VideoDecodeAv1PictureInfoKHR = 1000512001,
	/// <remarks>Provided by: VK_KHR_video_decode_av1</remarks>
	VideoDecodeAv1ProfileInfoKHR = 1000512003,
	/// <remarks>Provided by: VK_KHR_video_decode_av1</remarks>
	VideoDecodeAv1SessionParametersCreateInfoKHR = 1000512004,
	/// <remarks>Provided by: VK_KHR_video_decode_av1</remarks>
	VideoDecodeAv1DpbSlotInfoKHR = 1000512005,
	/// <remarks>Provided by: VK_KHR_video_encode_av1</remarks>
	VideoEncodeAv1CapabilitiesKHR = 1000513000,
	/// <remarks>Provided by: VK_KHR_video_encode_av1</remarks>
	VideoEncodeAv1SessionParametersCreateInfoKHR = 1000513001,
	/// <remarks>Provided by: VK_KHR_video_encode_av1</remarks>
	VideoEncodeAv1PictureInfoKHR = 1000513002,
	/// <remarks>Provided by: VK_KHR_video_encode_av1</remarks>
	VideoEncodeAv1DpbSlotInfoKHR = 1000513003,
	/// <remarks>Provided by: VK_KHR_video_encode_av1</remarks>
	PhysicalDeviceVideoEncodeAv1FeaturesKHR = 1000513004,
	/// <remarks>Provided by: VK_KHR_video_encode_av1</remarks>
	VideoEncodeAv1ProfileInfoKHR = 1000513005,
	/// <remarks>Provided by: VK_KHR_video_encode_av1</remarks>
	VideoEncodeAv1RateControlInfoKHR = 1000513006,
	/// <remarks>Provided by: VK_KHR_video_encode_av1</remarks>
	VideoEncodeAv1RateControlLayerInfoKHR = 1000513007,
	/// <remarks>Provided by: VK_KHR_video_encode_av1</remarks>
	VideoEncodeAv1QualityLevelPropertiesKHR = 1000513008,
	/// <remarks>Provided by: VK_KHR_video_encode_av1</remarks>
	VideoEncodeAv1SessionCreateInfoKHR = 1000513009,
	/// <remarks>Provided by: VK_KHR_video_encode_av1</remarks>
	VideoEncodeAv1GopRemainingFrameInfoKHR = 1000513010,
	/// <remarks>Provided by: VK_KHR_video_decode_vp9</remarks>
	PhysicalDeviceVideoDecodeVp9FeaturesKHR = 1000514000,
	/// <remarks>Provided by: VK_KHR_video_decode_vp9</remarks>
	VideoDecodeVp9CapabilitiesKHR = 1000514001,
	/// <remarks>Provided by: VK_KHR_video_decode_vp9</remarks>
	VideoDecodeVp9PictureInfoKHR = 1000514002,
	/// <remarks>Provided by: VK_KHR_video_decode_vp9</remarks>
	VideoDecodeVp9ProfileInfoKHR = 1000514003,
	/// <remarks>Provided by: VK_KHR_video_maintenance1</remarks>
	PhysicalDeviceVideoMaintenance1FeaturesKHR = 1000515000,
	/// <remarks>Provided by: VK_KHR_video_maintenance1</remarks>
	VideoInlineQueryInfoKHR = 1000515001,
	/// <remarks>Provided by: VK_NV_per_stage_descriptor_set</remarks>
	PhysicalDevicePerStageDescriptorSetFeaturesNV = 1000516000,
	/// <remarks>Provided by: VK_QCOM_image_processing2</remarks>
	PhysicalDeviceImageProcessing2FeaturesQCOM = 1000518000,
	/// <remarks>Provided by: VK_QCOM_image_processing2</remarks>
	PhysicalDeviceImageProcessing2PropertiesQCOM = 1000518001,
	/// <remarks>Provided by: VK_QCOM_image_processing2</remarks>
	SamplerBlockMatchWindowCreateInfoQCOM = 1000518002,
	/// <remarks>Provided by: VK_QCOM_filter_cubic_weights</remarks>
	SamplerCubicWeightsCreateInfoQCOM = 1000519000,
	/// <remarks>Provided by: VK_QCOM_filter_cubic_weights</remarks>
	PhysicalDeviceCubicWeightsFeaturesQCOM = 1000519001,
	/// <remarks>Provided by: VK_QCOM_filter_cubic_weights</remarks>
	BlitImageCubicWeightsInfoQCOM = 1000519002,
	/// <remarks>Provided by: VK_QCOM_ycbcr_degamma</remarks>
	PhysicalDeviceYCbCrDegammaFeaturesQCOM = 1000520000,
	/// <remarks>Provided by: VK_QCOM_ycbcr_degamma</remarks>
	SamplerYCbCrConversionYCbCrDegammaCreateInfoQCOM = 1000520001,
	/// <remarks>Provided by: VK_QCOM_filter_cubic_clamp</remarks>
	PhysicalDeviceCubicClampFeaturesQCOM = 1000521000,
	/// <remarks>Provided by: VK_EXT_attachment_feedback_loop_dynamic_state</remarks>
	PhysicalDeviceAttachmentFeedbackLoopDynamicStateFeaturesEXT = 1000524000,
	/// <remarks>Provided by: VK_KHR_unified_image_layouts</remarks>
	PhysicalDeviceUnifiedImageLayoutsFeaturesKHR = 1000527000,
	/// <remarks>Provided by: VK_KHR_unified_image_layouts with VK_EXT_attachment_feedback_loop_layout and (VK_VERSION_1_3 or VK_KHR_dynamic_rendering)</remarks>
	AttachmentFeedbackLoopInfoEXT = 1000527001,
	/// <remarks>Provided by: VK_QNX_external_memory_screen_buffer</remarks>
	ScreenBufferPropertiesQNX = 1000529000,
	/// <remarks>Provided by: VK_QNX_external_memory_screen_buffer</remarks>
	ScreenBufferFormatPropertiesQNX = 1000529001,
	/// <remarks>Provided by: VK_QNX_external_memory_screen_buffer</remarks>
	ImportScreenBufferInfoQNX = 1000529002,
	/// <remarks>Provided by: VK_QNX_external_memory_screen_buffer</remarks>
	ExternalFormatQNX = 1000529003,
	/// <remarks>Provided by: VK_QNX_external_memory_screen_buffer</remarks>
	PhysicalDeviceExternalMemoryScreenBufferFeaturesQNX = 1000529004,
	/// <remarks>Provided by: VK_MSFT_layered_driver</remarks>
	PhysicalDeviceLayeredDriverPropertiesMSFT = 1000530000,
	/// <remarks>Provided by: VK_KHR_calibrated_timestamps</remarks>
	CalibratedTimestampInfoKHR = 1000184000,
	/// <remarks>Provided by: VK_KHR_maintenance6 with VK_EXT_descriptor_buffer</remarks>
	SetDescriptorBufferOffsetsInfoEXT = 1000545007,
	/// <remarks>Provided by: VK_KHR_maintenance6 with VK_EXT_descriptor_buffer</remarks>
	BindDescriptorBufferEmbeddedSamplersInfoEXT = 1000545008,
	/// <remarks>Provided by: VK_NV_descriptor_pool_overallocation</remarks>
	PhysicalDeviceDescriptorPoolOverallocationFeaturesNV = 1000546000,
	/// <remarks>Provided by: VK_QCOM_tile_memory_heap</remarks>
	PhysicalDeviceTileMemoryHeapFeaturesQCOM = 1000547000,
	/// <remarks>Provided by: VK_QCOM_tile_memory_heap</remarks>
	PhysicalDeviceTileMemoryHeapPropertiesQCOM = 1000547001,
	/// <remarks>Provided by: VK_QCOM_tile_memory_heap</remarks>
	TileMemoryRequirementsQCOM = 1000547002,
	/// <remarks>Provided by: VK_QCOM_tile_memory_heap</remarks>
	TileMemoryBindInfoQCOM = 1000547003,
	/// <remarks>Provided by: VK_QCOM_tile_memory_heap with VK_QCOM_tile_properties</remarks>
	TileMemorySizeInfoQCOM = 1000547004,
	/// <remarks>Provided by: VK_KHR_copy_memory_indirect</remarks>
	PhysicalDeviceCopyMemoryIndirectFeaturesKHR = 1000549000,
	/// <remarks>Provided by: VK_KHR_copy_memory_indirect</remarks>
	PhysicalDeviceCopyMemoryIndirectPropertiesKHR = 1000426001,
	/// <remarks>Provided by: VK_KHR_copy_memory_indirect</remarks>
	CopyMemoryIndirectInfoKHR = 1000549002,
	/// <remarks>Provided by: VK_KHR_copy_memory_indirect</remarks>
	CopyMemoryToImageIndirectInfoKHR = 1000549003,
	/// <remarks>Provided by: VK_EXT_memory_decompression</remarks>
	PhysicalDeviceMemoryDecompressionFeaturesEXT = 1000427000,
	/// <remarks>Provided by: VK_EXT_memory_decompression</remarks>
	PhysicalDeviceMemoryDecompressionPropertiesEXT = 1000427001,
	/// <remarks>Provided by: VK_EXT_memory_decompression</remarks>
	DecompressMemoryInfoEXT = 1000550002,
	/// <remarks>Provided by: VK_NV_display_stereo</remarks>
	DisplaySurfaceStereoCreateInfoNV = 1000551000,
	/// <remarks>Provided by: VK_NV_display_stereo</remarks>
	DisplayModeStereoPropertiesNV = 1000551001,
	/// <remarks>Provided by: VK_KHR_video_encode_intra_refresh</remarks>
	VideoEncodeIntraRefreshCapabilitiesKHR = 1000552000,
	/// <remarks>Provided by: VK_KHR_video_encode_intra_refresh</remarks>
	VideoEncodeSessionIntraRefreshCreateInfoKHR = 1000552001,
	/// <remarks>Provided by: VK_KHR_video_encode_intra_refresh</remarks>
	VideoEncodeIntraRefreshInfoKHR = 1000552002,
	/// <remarks>Provided by: VK_KHR_video_encode_intra_refresh</remarks>
	VideoReferenceIntraRefreshInfoKHR = 1000552003,
	/// <remarks>Provided by: VK_KHR_video_encode_intra_refresh</remarks>
	PhysicalDeviceVideoEncodeIntraRefreshFeaturesKHR = 1000552004,
	/// <remarks>Provided by: VK_KHR_video_encode_quantization_map</remarks>
	VideoEncodeQuantizationMapCapabilitiesKHR = 1000553000,
	/// <remarks>Provided by: VK_KHR_video_encode_quantization_map</remarks>
	VideoFormatQuantizationMapPropertiesKHR = 1000553001,
	/// <remarks>Provided by: VK_KHR_video_encode_quantization_map</remarks>
	VideoEncodeQuantizationMapInfoKHR = 1000553002,
	/// <remarks>Provided by: VK_KHR_video_encode_quantization_map</remarks>
	VideoEncodeQuantizationMapSessionParametersCreateInfoKHR = 1000553005,
	/// <remarks>Provided by: VK_KHR_video_encode_quantization_map</remarks>
	PhysicalDeviceVideoEncodeQuantizationMapFeaturesKHR = 1000553009,
	/// <remarks>Provided by: VK_KHR_video_encode_h264 with VK_KHR_video_encode_quantization_map</remarks>
	VideoEncodeH264QuantizationMapCapabilitiesKHR = 1000553003,
	/// <remarks>Provided by: VK_KHR_video_encode_h265 with VK_KHR_video_encode_quantization_map</remarks>
	VideoEncodeH265QuantizationMapCapabilitiesKHR = 1000553004,
	/// <remarks>Provided by: VK_KHR_video_encode_h265 with VK_KHR_video_encode_quantization_map</remarks>
	VideoFormatH265QuantizationMapPropertiesKHR = 1000553006,
	/// <remarks>Provided by: VK_KHR_video_encode_av1 with VK_KHR_video_encode_quantization_map</remarks>
	VideoEncodeAv1QuantizationMapCapabilitiesKHR = 1000553007,
	/// <remarks>Provided by: VK_KHR_video_encode_av1 with VK_KHR_video_encode_quantization_map</remarks>
	VideoFormatAv1QuantizationMapPropertiesKHR = 1000553008,
	/// <remarks>Provided by: VK_NV_raw_access_chains</remarks>
	PhysicalDeviceRawAccessChainsFeaturesNV = 1000555000,
	/// <remarks>Provided by: VK_NV_external_compute_queue</remarks>
	ExternalComputeQueueDeviceCreateInfoNV = 1000556000,
	/// <remarks>Provided by: VK_NV_external_compute_queue</remarks>
	ExternalComputeQueueCreateInfoNV = 1000556001,
	/// <remarks>Provided by: VK_NV_external_compute_queue</remarks>
	ExternalComputeQueueDataParamsNV = 1000556002,
	/// <remarks>Provided by: VK_NV_external_compute_queue</remarks>
	PhysicalDeviceExternalComputeQueuePropertiesNV = 1000556003,
	/// <remarks>Provided by: VK_KHR_shader_relaxed_extended_instruction</remarks>
	PhysicalDeviceShaderRelaxedExtendedInstructionFeaturesKHR = 1000558000,
	/// <remarks>Provided by: VK_NV_command_buffer_inheritance</remarks>
	PhysicalDeviceCommandBufferInheritanceFeaturesNV = 1000559000,
	/// <remarks>Provided by: VK_KHR_maintenance7</remarks>
	PhysicalDeviceMaintenance7FeaturesKHR = 1000562000,
	/// <remarks>Provided by: VK_KHR_maintenance7</remarks>
	PhysicalDeviceMaintenance7PropertiesKHR = 1000562001,
	/// <remarks>Provided by: VK_KHR_maintenance7</remarks>
	PhysicalDeviceLayeredApiPropertiesListKHR = 1000562002,
	/// <remarks>Provided by: VK_KHR_maintenance7</remarks>
	PhysicalDeviceLayeredApiPropertiesKHR = 1000562003,
	/// <remarks>Provided by: VK_KHR_maintenance7</remarks>
	PhysicalDeviceLayeredApiVulkanPropertiesKHR = 1000562004,
	/// <remarks>Provided by: VK_NV_shader_atomic_float16_vector</remarks>
	PhysicalDeviceShaderAtomicFloat16VectorFeaturesNV = 1000563000,
	/// <remarks>Provided by: VK_EXT_shader_replicated_composites</remarks>
	PhysicalDeviceShaderReplicatedCompositesFeaturesEXT = 1000564000,
	/// <remarks>Provided by: VK_ARM_tensor_controls</remarks>
	TensorExplicitTilingFormatPropertiesARM = 1000565000,
	/// <remarks>Provided by: VK_ARM_tensor_controls</remarks>
	TensorRollingBackingCreateInfoARM = 1000565001,
	/// <remarks>Provided by: VK_EXT_shader_float8</remarks>
	PhysicalDeviceShaderFloat8FeaturesEXT = 1000567000,
	/// <remarks>Provided by: VK_NV_ray_tracing_validation</remarks>
	PhysicalDeviceRayTracingValidationFeaturesNV = 1000568000,
	/// <remarks>Provided by: VK_NV_cluster_acceleration_structure</remarks>
	PhysicalDeviceClusterAccelerationStructureFeaturesNV = 1000569000,
	/// <remarks>Provided by: VK_NV_cluster_acceleration_structure</remarks>
	PhysicalDeviceClusterAccelerationStructurePropertiesNV = 1000569001,
	/// <remarks>Provided by: VK_NV_cluster_acceleration_structure</remarks>
	ClusterAccelerationStructureClustersBottomLevelInputNV = 1000569002,
	/// <remarks>Provided by: VK_NV_cluster_acceleration_structure</remarks>
	ClusterAccelerationStructureTriangleClusterInputNV = 1000569003,
	/// <remarks>Provided by: VK_NV_cluster_acceleration_structure</remarks>
	ClusterAccelerationStructureMoveObjectsInputNV = 1000569004,
	/// <remarks>Provided by: VK_NV_cluster_acceleration_structure</remarks>
	ClusterAccelerationStructureInputInfoNV = 1000569005,
	/// <remarks>Provided by: VK_NV_cluster_acceleration_structure</remarks>
	ClusterAccelerationStructureCommandsInfoNV = 1000569006,
	/// <remarks>Provided by: VK_NV_cluster_acceleration_structure</remarks>
	RayTracingPipelineClusterAccelerationStructureCreateInfoNV = 1000569007,
	/// <remarks>Provided by: VK_NV_partitioned_acceleration_structure</remarks>
	PhysicalDevicePartitionedAccelerationStructureFeaturesNV = 1000570000,
	/// <remarks>Provided by: VK_NV_partitioned_acceleration_structure</remarks>
	PhysicalDevicePartitionedAccelerationStructurePropertiesNV = 1000570001,
	/// <remarks>Provided by: VK_NV_partitioned_acceleration_structure</remarks>
	WriteDescriptorSetPartitionedAccelerationStructureNV = 1000570002,
	/// <remarks>Provided by: VK_NV_partitioned_acceleration_structure</remarks>
	PartitionedAccelerationStructureInstancesInputNV = 1000570003,
	/// <remarks>Provided by: VK_NV_partitioned_acceleration_structure</remarks>
	BuildPartitionedAccelerationStructureInfoNV = 1000570004,
	/// <remarks>Provided by: VK_NV_partitioned_acceleration_structure</remarks>
	PartitionedAccelerationStructureFlagsNV = 1000570005,
	/// <remarks>Provided by: VK_EXT_device_generated_commands</remarks>
	PhysicalDeviceDeviceGeneratedCommandsFeaturesEXT = 1000572000,
	/// <remarks>Provided by: VK_EXT_device_generated_commands</remarks>
	PhysicalDeviceDeviceGeneratedCommandsPropertiesEXT = 1000572001,
	/// <remarks>Provided by: VK_EXT_device_generated_commands</remarks>
	GeneratedCommandsMemoryRequirementsInfoEXT = 1000572002,
	/// <remarks>Provided by: VK_EXT_device_generated_commands</remarks>
	IndirectExecutionSetCreateInfoEXT = 1000572003,
	/// <remarks>Provided by: VK_EXT_device_generated_commands</remarks>
	GeneratedCommandsInfoEXT = 1000572004,
	/// <remarks>Provided by: VK_EXT_device_generated_commands</remarks>
	IndirectCommandsLayoutCreateInfoEXT = 1000572006,
	/// <remarks>Provided by: VK_EXT_device_generated_commands</remarks>
	IndirectCommandsLayoutTokenEXT = 1000572007,
	/// <remarks>Provided by: VK_EXT_device_generated_commands</remarks>
	WriteIndirectExecutionSetPipelineEXT = 1000572008,
	/// <remarks>Provided by: VK_EXT_device_generated_commands</remarks>
	WriteIndirectExecutionSetShaderEXT = 1000572009,
	/// <remarks>Provided by: VK_EXT_device_generated_commands</remarks>
	IndirectExecutionSetPipelineInfoEXT = 1000572010,
	/// <remarks>Provided by: VK_EXT_device_generated_commands</remarks>
	IndirectExecutionSetShaderInfoEXT = 1000572011,
	/// <remarks>Provided by: VK_EXT_device_generated_commands</remarks>
	IndirectExecutionSetShaderLayoutInfoEXT = 1000572012,
	/// <remarks>Provided by: VK_EXT_device_generated_commands</remarks>
	GeneratedCommandsPipelineInfoEXT = 1000572013,
	/// <remarks>Provided by: VK_EXT_device_generated_commands</remarks>
	GeneratedCommandsShaderInfoEXT = 1000572014,
	/// <remarks>Provided by: VK_KHR_device_fault</remarks>
	PhysicalDeviceFaultFeaturesKHR = 1000573000,
	/// <remarks>Provided by: VK_KHR_device_fault</remarks>
	PhysicalDeviceFaultPropertiesKHR = 1000573001,
	/// <remarks>Provided by: VK_KHR_device_fault</remarks>
	DeviceFaultInfoKHR = 1000573002,
	/// <remarks>Provided by: VK_KHR_device_fault</remarks>
	DeviceFaultDebugInfoKHR = 1000573003,
	/// <remarks>Provided by: VK_KHR_maintenance8</remarks>
	PhysicalDeviceMaintenance8FeaturesKHR = 1000574000,
	/// <remarks>Provided by: VK_KHR_maintenance8</remarks>
	MemoryBarrierAccessFlags3KHR = 1000574002,
	/// <remarks>Provided by: VK_MESA_image_alignment_control</remarks>
	PhysicalDeviceImageAlignmentControlFeaturesMESA = 1000575000,
	/// <remarks>Provided by: VK_MESA_image_alignment_control</remarks>
	PhysicalDeviceImageAlignmentControlPropertiesMESA = 1000575001,
	/// <remarks>Provided by: VK_MESA_image_alignment_control</remarks>
	ImageAlignmentControlCreateInfoMESA = 1000575002,
	/// <remarks>Provided by: VK_KHR_shader_fma</remarks>
	PhysicalDeviceShaderFmaFeaturesKHR = 1000579000,
	/// <remarks>Provided by: VK_NV_push_constant_bank</remarks>
	PushConstantBankInfoNV = 1000580000,
	/// <remarks>Provided by: VK_NV_push_constant_bank</remarks>
	PhysicalDevicePushConstantBankFeaturesNV = 1000580001,
	/// <remarks>Provided by: VK_NV_push_constant_bank</remarks>
	PhysicalDevicePushConstantBankPropertiesNV = 1000580002,
	/// <remarks>Provided by: VK_EXT_ray_tracing_invocation_reorder</remarks>
	PhysicalDeviceRayTracingInvocationReorderFeaturesEXT = 1000581000,
	/// <remarks>Provided by: VK_EXT_ray_tracing_invocation_reorder</remarks>
	PhysicalDeviceRayTracingInvocationReorderPropertiesEXT = 1000581001,
	/// <remarks>Provided by: VK_EXT_depth_clamp_control</remarks>
	PhysicalDeviceDepthClampControlFeaturesEXT = 1000582000,
	/// <remarks>Provided by: VK_EXT_depth_clamp_control</remarks>
	PipelineViewportDepthClampControlCreateInfoEXT = 1000582001,
	/// <remarks>Provided by: VK_KHR_maintenance9</remarks>
	PhysicalDeviceMaintenance9FeaturesKHR = 1000584000,
	/// <remarks>Provided by: VK_KHR_maintenance9</remarks>
	PhysicalDeviceMaintenance9PropertiesKHR = 1000584001,
	/// <remarks>Provided by: VK_KHR_maintenance9</remarks>
	QueueFamilyOwnershipTransferPropertiesKHR = 1000584002,
	/// <remarks>Provided by: VK_KHR_video_maintenance2</remarks>
	PhysicalDeviceVideoMaintenance2FeaturesKHR = 1000586000,
	/// <remarks>Provided by: VK_KHR_video_decode_h264 with VK_KHR_video_maintenance2</remarks>
	VideoDecodeH264InlineSessionParametersInfoKHR = 1000586001,
	/// <remarks>Provided by: VK_KHR_video_decode_h265 with VK_KHR_video_maintenance2</remarks>
	VideoDecodeH265InlineSessionParametersInfoKHR = 1000586002,
	/// <remarks>Provided by: VK_KHR_video_decode_av1 with VK_KHR_video_maintenance2</remarks>
	VideoDecodeAv1InlineSessionParametersInfoKHR = 1000586003,
	/// <remarks>Provided by: VK_OHOS_surface</remarks>
	SurfaceCreateInfoOHOS = 1000685000,
	/// <remarks>Provided by: VK_HUAWEI_hdr_vivid</remarks>
	PhysicalDeviceHDRVividFeaturesHUAWEI = 1000590000,
	/// <remarks>Provided by: VK_HUAWEI_hdr_vivid</remarks>
	HDRVividDynamicMetadataHUAWEI = 1000590001,
	/// <remarks>Provided by: VK_NV_cooperative_matrix2</remarks>
	PhysicalDeviceCooperativeMatrix2FeaturesNV = 1000593000,
	/// <remarks>Provided by: VK_NV_cooperative_matrix2</remarks>
	CooperativeMatrixFlexibleDimensionsPropertiesNV = 1000593001,
	/// <remarks>Provided by: VK_NV_cooperative_matrix2</remarks>
	PhysicalDeviceCooperativeMatrix2PropertiesNV = 1000593002,
	/// <remarks>Provided by: VK_ARM_pipeline_opacity_micromap</remarks>
	PhysicalDevicePipelineOpacityMicromapFeaturesARM = 1000596000,
	/// <remarks>Provided by: VK_KHR_video_encode_feedback2</remarks>
	PhysicalDeviceVideoEncodeFeedback2FeaturesKHR = 1000598000,
	/// <remarks>Provided by: VK_KHR_video_encode_feedback2</remarks>
	VideoEncodeFeedback2CapabilitiesKHR = 1000598001,
	/// <remarks>Provided by: VK_KHR_video_encode_feedback2</remarks>
	QueryPoolVideoEncodePerPartitionFeedbackCreateInfoKHR = 1000598002,
	/// <remarks>Provided by: VK_EXT_external_memory_metal</remarks>
	ImportMemoryMetalHandleInfoEXT = 1000602000,
	/// <remarks>Provided by: VK_EXT_external_memory_metal</remarks>
	MemoryMetalHandlePropertiesEXT = 1000602001,
	/// <remarks>Provided by: VK_EXT_external_memory_metal</remarks>
	MemoryGetMetalHandleInfoEXT = 1000602002,
	/// <remarks>Provided by: VK_KHR_depth_clamp_zero_one</remarks>
	PhysicalDeviceDepthClampZeroOneFeaturesKHR = 1000421000,
	/// <remarks>Provided by: VK_ARM_performance_counters_by_region</remarks>
	PhysicalDevicePerformanceCountersByRegionFeaturesARM = 1000605000,
	/// <remarks>Provided by: VK_ARM_performance_counters_by_region</remarks>
	PhysicalDevicePerformanceCountersByRegionPropertiesARM = 1000605001,
	/// <remarks>Provided by: VK_ARM_performance_counters_by_region</remarks>
	PerformanceCounterARM = 1000605002,
	/// <remarks>Provided by: VK_ARM_performance_counters_by_region</remarks>
	PerformanceCounterDescriptionARM = 1000605003,
	/// <remarks>Provided by: VK_ARM_performance_counters_by_region</remarks>
	RenderPassPerformanceCountersByRegionBeginInfoARM = 1000605004,
	/// <remarks>Provided by: VK_ARM_shader_instrumentation</remarks>
	PhysicalDeviceShaderInstrumentationFeaturesARM = 1000607000,
	/// <remarks>Provided by: VK_ARM_shader_instrumentation</remarks>
	PhysicalDeviceShaderInstrumentationPropertiesARM = 1000607001,
	/// <remarks>Provided by: VK_ARM_shader_instrumentation</remarks>
	ShaderInstrumentationCreateInfoARM = 1000607002,
	/// <remarks>Provided by: VK_ARM_shader_instrumentation</remarks>
	ShaderInstrumentationMetricDescriptionARM = 1000607003,
	/// <remarks>Provided by: VK_EXT_vertex_attribute_robustness</remarks>
	PhysicalDeviceVertexAttributeRobustnessFeaturesEXT = 1000608000,
	/// <remarks>Provided by: VK_ARM_format_pack</remarks>
	PhysicalDeviceFormatPackFeaturesARM = 1000609000,
	/// <remarks>Provided by: VK_VALVE_fragment_density_map_layered</remarks>
	PhysicalDeviceFragmentDensityMapLayeredFeaturesVALVE = 1000611000,
	/// <remarks>Provided by: VK_VALVE_fragment_density_map_layered</remarks>
	PhysicalDeviceFragmentDensityMapLayeredPropertiesVALVE = 1000611001,
	/// <remarks>Provided by: VK_VALVE_fragment_density_map_layered</remarks>
	PipelineFragmentDensityMapLayeredCreateInfoVALVE = 1000611002,
	/// <remarks>Provided by: VK_KHR_robustness2</remarks>
	PhysicalDeviceRobustness2FeaturesKHR = 1000286000,
	/// <remarks>Provided by: VK_KHR_robustness2</remarks>
	PhysicalDeviceRobustness2PropertiesKHR = 1000286001,
	/// <remarks>Provided by: VK_NV_present_metering</remarks>
	SetPresentConfigNV = 1000613000,
	/// <remarks>Provided by: VK_NV_present_metering</remarks>
	PhysicalDevicePresentMeteringFeaturesNV = 1000613001,
	/// <remarks>Provided by: VK_EXT_multisampled_render_to_swapchain</remarks>
	PhysicalDeviceMultisampledRenderToSwapchainFeaturesEXT = 1000616000,
	/// <remarks>Provided by: VK_EXT_multisampled_render_to_swapchain</remarks>
	SwapchainFlagsSurfaceCapabilitiesEXT = 1000616001,
	/// <remarks>Provided by: VK_EXT_fragment_density_map_offset</remarks>
	PhysicalDeviceFragmentDensityMapOffsetFeaturesEXT = 1000425000,
	/// <remarks>Provided by: VK_EXT_fragment_density_map_offset</remarks>
	PhysicalDeviceFragmentDensityMapOffsetPropertiesEXT = 1000425001,
	/// <remarks>Provided by: VK_EXT_fragment_density_map_offset</remarks>
	RenderPassFragmentDensityMapOffsetEndInfoEXT = 1000425002,
	/// <remarks>Provided by: VK_EXT_zero_initialize_device_memory</remarks>
	PhysicalDeviceZeroInitializeDeviceMemoryFeaturesEXT = 1000620000,
	/// <remarks>Provided by: VK_KHR_present_mode_fifo_latest_ready</remarks>
	PhysicalDevicePresentModeFifoLatestReadyFeaturesKHR = 1000361000,
	/// <remarks>Provided by: VK_KHR_opacity_micromap</remarks>
	PhysicalDeviceOpacityMicromapFeaturesKHR = 1000623000,
	/// <remarks>Provided by: VK_KHR_opacity_micromap</remarks>
	PhysicalDeviceOpacityMicromapPropertiesKHR = 1000623001,
	/// <remarks>Provided by: VK_KHR_opacity_micromap</remarks>
	AccelerationStructureGeometryMicromapDataKHR = 1000623002,
	/// <remarks>Provided by: VK_KHR_opacity_micromap</remarks>
	AccelerationStructureTrianglesOpacityMicromapKHR = 1000623003,
	/// <remarks>Provided by: VK_EXT_shader_64bit_indexing</remarks>
	PhysicalDeviceShader64BitIndexingFeaturesEXT = 1000627000,
	/// <remarks>Provided by: VK_EXT_custom_resolve</remarks>
	PhysicalDeviceCustomResolveFeaturesEXT = 1000628000,
	/// <remarks>Provided by: VK_EXT_custom_resolve with VK_KHR_dynamic_rendering or VK_VERSION_1_3</remarks>
	BeginCustomResolveInfoEXT = 1000628001,
	/// <remarks>Provided by: VK_EXT_custom_resolve with VK_KHR_dynamic_rendering or VK_VERSION_1_3</remarks>
	CustomResolveCreateInfoEXT = 1000628002,
	/// <remarks>Provided by: VK_QCOM_data_graph_model</remarks>
	PhysicalDeviceDataGraphModelFeaturesQCOM = 1000629000,
	/// <remarks>Provided by: VK_QCOM_data_graph_model</remarks>
	DataGraphPipelineBuiltinModelCreateInfoQCOM = 1000629001,
	/// <remarks>Provided by: VK_KHR_maintenance10</remarks>
	PhysicalDeviceMaintenance10FeaturesKHR = 1000630000,
	/// <remarks>Provided by: VK_KHR_maintenance10</remarks>
	PhysicalDeviceMaintenance10PropertiesKHR = 1000630001,
	/// <remarks>Provided by: VK_KHR_maintenance10</remarks>
	RenderingAttachmentFlagsInfoKHR = 1000630002,
	/// <remarks>Provided by: VK_KHR_maintenance10</remarks>
	RenderingEndInfoKHR = 1000619003,
	/// <remarks>Provided by: VK_KHR_maintenance10</remarks>
	ResolveImageModeInfoKHR = 1000630004,
	/// <remarks>Provided by: VK_ARM_data_graph_optical_flow</remarks>
	PhysicalDeviceDataGraphOpticalFlowFeaturesARM = 1000631000,
	/// <remarks>Provided by: VK_ARM_data_graph_optical_flow</remarks>
	QueueFamilyDataGraphOpticalFlowPropertiesARM = 1000631001,
	/// <remarks>Provided by: VK_ARM_data_graph_optical_flow</remarks>
	DataGraphOpticalFlowImageFormatInfoARM = 1000631003,
	/// <remarks>Provided by: VK_ARM_data_graph_optical_flow</remarks>
	DataGraphOpticalFlowImageFormatPropertiesARM = 1000631004,
	/// <remarks>Provided by: VK_ARM_data_graph_optical_flow</remarks>
	DataGraphPipelineOpticalFlowDispatchInfoARM = 1000631005,
	/// <remarks>Provided by: VK_ARM_data_graph_optical_flow</remarks>
	DataGraphPipelineOpticalFlowCreateInfoARM = 1000631002,
	/// <remarks>Provided by: VK_ARM_data_graph_optical_flow</remarks>
	DataGraphPipelineResourceInfoImageLayoutARM = 1000631006,
	/// <remarks>Provided by: VK_ARM_data_graph_optical_flow</remarks>
	DataGraphPipelineSingleNodeCreateInfoARM = 1000631007,
	/// <remarks>Provided by: VK_ARM_data_graph_optical_flow</remarks>
	DataGraphPipelineSingleNodeConnectionARM = 1000631008,
	/// <remarks>Provided by: VK_EXT_shader_long_vector</remarks>
	PhysicalDeviceShaderLongVectorFeaturesEXT = 1000635000,
	/// <remarks>Provided by: VK_EXT_shader_long_vector</remarks>
	PhysicalDeviceShaderLongVectorPropertiesEXT = 1000635001,
	/// <remarks>Provided by: VK_SEC_pipeline_cache_incremental_mode</remarks>
	PhysicalDevicePipelineCacheIncrementalModeFeaturesSEC = 1000637000,
	/// <remarks>Provided by: VK_EXT_shader_uniform_buffer_unsized_array</remarks>
	PhysicalDeviceShaderUniformBufferUnsizedArrayFeaturesEXT = 1000642000,
	/// <remarks>Provided by: VK_NV_compute_occupancy_priority</remarks>
	ComputeOccupancyPriorityParametersNV = 1000645000,
	/// <remarks>Provided by: VK_NV_compute_occupancy_priority</remarks>
	PhysicalDeviceComputeOccupancyPriorityFeaturesNV = 1000645001,
	/// <remarks>Provided by: VK_AMDX_multi_level_acceleration_structure</remarks>
	PhysicalDeviceMultiLevelAccelerationStructureFeaturesAMDX = 1000648000,
	/// <remarks>Provided by: VK_KHR_pipeline_library_group_handles</remarks>
	PhysicalDevicePipelineLibraryGroupHandlesFeaturesKHR = 1000498000,
	/// <remarks>Provided by: VK_KHR_maintenance11</remarks>
	PhysicalDeviceMaintenance11FeaturesKHR = 1000657000,
	/// <remarks>Provided by: VK_KHR_maintenance11</remarks>
	QueueFamilyOptimalImageTransferGranularityPropertiesKHR = 1000657001,
	/// <remarks>Provided by: VK_EXT_cooperative_matrix_maintenance1</remarks>
	PhysicalDeviceCooperativeMatrixMaintenance1FeaturesEXT = 1000659000,
	/// <remarks>Provided by: VK_EXT_cooperative_matrix_maintenance1</remarks>
	PhysicalDeviceCooperativeMatrixInfo2EXT = 1000659001,
	/// <remarks>Provided by: VK_EXT_cooperative_matrix_maintenance1</remarks>
	CooperativeMatrixProperties2EXT = 1000659002,
	/// <remarks>Provided by: VK_EXT_shader_subgroup_partitioned</remarks>
	PhysicalDeviceShaderSubgroupPartitionedFeaturesEXT = 1000662000,
	/// <remarks>Provided by: VK_SEC_ubm_surface</remarks>
	UbmSurfaceCreateInfoSEC = 1000664000,
	/// <remarks>Provided by: VK_KHR_extended_flags</remarks>
	FormatProperties4KHR = 1000668000,
	/// <remarks>Provided by: VK_KHR_extended_flags</remarks>
	ImageCreateFlags2CreateInfoKHR = 1000668001,
	/// <remarks>Provided by: VK_KHR_extended_flags</remarks>
	ImageUsageFlags2CreateInfoKHR = 1000668002,
	/// <remarks>Provided by: VK_KHR_extended_flags</remarks>
	ImageViewUsage2CreateInfoKHR = 1000668003,
	/// <remarks>Provided by: VK_KHR_extended_flags</remarks>
	PhysicalDeviceExtendedFlagsFeaturesKHR = 1000668004,
	/// <remarks>Provided by: VK_KHR_extended_flags with VK_VERSION_1_2 or VK_EXT_separate_stencil_usage</remarks>
	ImageStencilUsage2CreateInfoKHR = 1000668005,
	/// <remarks>Provided by: VK_KHR_extended_flags with VK_KHR_shared_presentable_image</remarks>
	SharedPresentSurfaceCapabilities2KHR = 1000668006,
	/// <remarks>Provided by: VK_ARM_cooperative_matrix_layouts</remarks>
	PhysicalDeviceCooperativeMatrixLayoutsFeaturesARM = 1000670000,
	/// <remarks>Provided by: VK_EXT_shader_ocp_microscaling_types</remarks>
	PhysicalDeviceShaderOcpMicroscalingTypesFeaturesEXT = 1000672000,
	/// <remarks>Provided by: VK_VALVE_shader_mixed_float_dot_product</remarks>
	PhysicalDeviceShaderMixedFloatDotProductFeaturesVALVE = 1000673000,
	/// <remarks>Provided by: VK_SEC_throttle_hint</remarks>
	PhysicalDeviceThrottleHintFeaturesSEC = 1000674000,
	/// <remarks>Provided by: VK_SEC_throttle_hint</remarks>
	ThrottleHintSubmitInfoSEC = 1000674001,
	/// <remarks>Provided by: VK_ARM_data_graph_neural_accelerator_statistics</remarks>
	DataGraphPipelineNeuralStatisticsCreateInfoARM = 1000676000,
	/// <remarks>Provided by: VK_ARM_data_graph_neural_accelerator_statistics</remarks>
	DataGraphPipelineSessionNeuralStatisticsCreateInfoARM = 1000676001,
	/// <remarks>Provided by: VK_ARM_data_graph_neural_accelerator_statistics</remarks>
	PhysicalDeviceDataGraphNeuralAcceleratorStatisticsFeaturesARM = 1000676002,
	/// <remarks>Provided by: VK_EXT_external_semaphore_drm_syncobj</remarks>
	PhysicalDeviceExternalSemaphoreDrmSyncobjFeaturesEXT = 1000677000,
	/// <remarks>Provided by: VK_EXT_primitive_restart_index</remarks>
	PhysicalDevicePrimitiveRestartIndexFeaturesEXT = 1000678000,
	/// <remarks>Provided by: VK_EXT_vertex_address_binding_unrestricted</remarks>
	PhysicalDeviceVertexAddressBindingUnrestrictedFeaturesEXT = 1000679000,
	/// <remarks>Provided by: VK_KHR_maintenance12</remarks>
	PhysicalDeviceMaintenance12FeaturesKHR = 1000680000,
	/// <remarks>Provided by: VK_KHR_maintenance12</remarks>
	PhysicalDeviceMaintenance12PropertiesKHR = 1000680001,
	/// <remarks>Provided by: VK_EXT_image_tiling_control</remarks>
	PhysicalDeviceImageTilingControlFeaturesEXT = 1000687000,
	/// <remarks>Provided by: VK_EXT_image_tiling_control</remarks>
	ImageTilingControlCreateInfoEXT = 1000687001,
	/// <remarks>Provided by: VK_NV_cooperative_matrix_decode_vector</remarks>
	PhysicalDeviceCooperativeMatrixDecodeVectorFeaturesNV = 1000689000,
	/// <remarks>Provided by: VK_EXT_cooperative_vector</remarks>
	PhysicalDeviceCooperativeVectorFeaturesEXT = 1000699000,
	/// <remarks>Provided by: VK_EXT_cooperative_vector</remarks>
	PhysicalDeviceCooperativeVectorPropertiesEXT = 1000491001,
	/// <remarks>Provided by: VK_EXT_cooperative_vector</remarks>
	CooperativeVectorPropertiesEXT = 1000491002,
	/// <remarks>Provided by: VK_EXT_cooperative_vector</remarks>
	ConvertCooperativeVectorMatrixInfoEXT = 1000491004,
	/// <remarks>Provided by: VK_EXT_shader_early_and_late_fragment_tests</remarks>
	PhysicalDeviceShaderEarlyAndLateFragmentTestsFeaturesEXT = 1000705000,
	/// <remarks>Provided by: VK_NV_private_data_base_handle</remarks>
	PhysicalDevicePrivateDataBaseHandleFeaturesNV = 1000707000,
	/// <remarks>Provided by: VK_INTEL_device_info</remarks>
	PhysicalDeviceInfoPropertiesINTEL = 1000708000,
	/// <remarks>Provided by: VK_VALVE_buffer_device_address_allocation_alignment</remarks>
	PhysicalDeviceBufferDeviceAddressAllocationAlignmentFeaturesVALVE = 1000709000,
	/// <remarks>Provided by: VK_VALVE_buffer_device_address_allocation_alignment</remarks>
	PhysicalDeviceBufferDeviceAddressAllocationAlignmentPropertiesVALVE = 1000709001,
	/// <remarks>Provided by: VK_VALVE_buffer_device_address_allocation_alignment</remarks>
	BufferDeviceAddressAlignmentAllocateInfoVALVE = 1000709002,
	/// <remarks>Provided by: VK_NV_ycbcr_image_mipmaps</remarks>
	PhysicalDeviceYCbCrImageMipmapsFeaturesNV = 1000714000,
	/// <remarks>Provided by: VK_NV_ycbcr_image_mipmaps</remarks>
	YCbCrImageMipmapsImageFormatPropertiesNV = 1000714001,
	/// <remarks>Provided by: VK_NV_video_encode_downsampled_pictures</remarks>
	PhysicalDeviceVideoEncodeDownsampledPicturesFeaturesNV = 1000715000,
	/// <remarks>Provided by: VK_NV_video_encode_downsampled_pictures</remarks>
	VideoEncodeDownsampledPicturesCapabilitiesNV = 1000715001,
	/// <remarks>Provided by: VK_NV_video_encode_downsampled_pictures</remarks>
	VideoEncodeQualityLevelDownsampledPicturesPropertiesNV = 1000715002,
	/// <remarks>Provided by: VK_NV_video_encode_downsampled_pictures</remarks>
	VideoEncodeDownsampledPicturesInfoNV = 1000715003,
	/// <remarks>Provided by: VK_NV_video_encode_downsampled_pictures</remarks>
	VideoEncodeDownsampledPicturesSessionCreateInfoNV = 1000715005,
	/// <remarks>Provided by: VK_NV_video_encode_downsampled_pictures</remarks>
	VideoEncodeDownsampledPictureImageCreateInfoNV = 1000715006,
	/// <remarks>Provided by: VK_NV_video_encode_rate_limited_quantization_map</remarks>
	PhysicalDeviceVideoEncodeRateLimitedQuantizationMapFeaturesNV = 1000717000,
	/// <remarks>Provided by: VK_NV_video_encode_rate_limited_quantization_map</remarks>
	VideoEncodeRateLimitedQuantizationMapCapabilitiesNV = 1000717001,
	/// <remarks>Provided by: VK_NV_video_encode_rate_limited_quantization_map</remarks>
	VideoEncodeRateLimitedQuantizationMapInfoNV = 1000717002,
	/// <remarks>Provided by: VK_GOOGLE_hdr_smpte_st_209450_metadata</remarks>
	PhysicalDeviceHDRSMPTEST209450FeaturesGOOGLE = 1000718000,
	/// <remarks>Provided by: VK_GOOGLE_hdr_smpte_st_209450_metadata</remarks>
	HDRSMPTEST209450GOOGLE = 1000718001,
	/// <remarks>Provided by: VK_GOOGLE_hdr_smpte_st_209450_metadata</remarks>
	SurfaceCapabilitiesHDRSMPTEST209450GOOGLE = 1000718002,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceVariablePointerFeatures = PhysicalDeviceVariablePointersFeatures,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	PhysicalDeviceShaderDrawParameterFeatures = PhysicalDeviceShaderDrawParametersFeatures,
	/// <remarks>Provided by: VK_KHR_dynamic_rendering</remarks>
	RenderingInfoKHR = RenderingInfo,
	/// <remarks>Provided by: VK_KHR_dynamic_rendering</remarks>
	RenderingAttachmentInfoKHR = RenderingAttachmentInfo,
	/// <remarks>Provided by: VK_KHR_dynamic_rendering</remarks>
	PipelineRenderingCreateInfoKHR = PipelineRenderingCreateInfo,
	/// <remarks>Provided by: VK_KHR_dynamic_rendering</remarks>
	PhysicalDeviceDynamicRenderingFeaturesKHR = PhysicalDeviceDynamicRenderingFeatures,
	/// <remarks>Provided by: VK_KHR_dynamic_rendering</remarks>
	CommandBufferInheritanceRenderingInfoKHR = CommandBufferInheritanceRenderingInfo,
	/// <remarks>Provided by: VK_KHR_multiview</remarks>
	RenderPassMultiviewCreateInfoKHR = RenderPassMultiviewCreateInfo,
	/// <remarks>Provided by: VK_KHR_multiview</remarks>
	PhysicalDeviceMultiviewFeaturesKHR = PhysicalDeviceMultiviewFeatures,
	/// <remarks>Provided by: VK_KHR_multiview</remarks>
	PhysicalDeviceMultiviewPropertiesKHR = PhysicalDeviceMultiviewProperties,
	/// <remarks>Provided by: VK_KHR_get_physical_device_properties2</remarks>
	PhysicalDeviceFeatures2KHR = PhysicalDeviceFeatures2,
	/// <remarks>Provided by: VK_KHR_get_physical_device_properties2</remarks>
	PhysicalDeviceProperties2KHR = PhysicalDeviceProperties2,
	/// <remarks>Provided by: VK_KHR_get_physical_device_properties2</remarks>
	FormatProperties2KHR = FormatProperties2,
	/// <remarks>Provided by: VK_KHR_get_physical_device_properties2</remarks>
	ImageFormatProperties2KHR = ImageFormatProperties2,
	/// <remarks>Provided by: VK_KHR_get_physical_device_properties2</remarks>
	PhysicalDeviceImageFormatInfo2KHR = PhysicalDeviceImageFormatInfo2,
	/// <remarks>Provided by: VK_KHR_get_physical_device_properties2</remarks>
	QueueFamilyProperties2KHR = QueueFamilyProperties2,
	/// <remarks>Provided by: VK_KHR_get_physical_device_properties2</remarks>
	PhysicalDeviceMemoryProperties2KHR = PhysicalDeviceMemoryProperties2,
	/// <remarks>Provided by: VK_KHR_get_physical_device_properties2</remarks>
	SparseImageFormatProperties2KHR = SparseImageFormatProperties2,
	/// <remarks>Provided by: VK_KHR_get_physical_device_properties2</remarks>
	PhysicalDeviceSparseImageFormatInfo2KHR = PhysicalDeviceSparseImageFormatInfo2,
	/// <remarks>Provided by: VK_KHR_device_group</remarks>
	MemoryAllocateFlagsInfoKHR = MemoryAllocateFlagsInfo,
	/// <remarks>Provided by: VK_KHR_device_group</remarks>
	DeviceGroupRenderPassBeginInfoKHR = DeviceGroupRenderPassBeginInfo,
	/// <remarks>Provided by: VK_KHR_device_group</remarks>
	DeviceGroupCommandBufferBeginInfoKHR = DeviceGroupCommandBufferBeginInfo,
	/// <remarks>Provided by: VK_KHR_device_group</remarks>
	DeviceGroupSubmitInfoKHR = DeviceGroupSubmitInfo,
	/// <remarks>Provided by: VK_KHR_device_group</remarks>
	DeviceGroupBindSparseInfoKHR = DeviceGroupBindSparseInfo,
	/// <remarks>Provided by: VK_KHR_bind_memory2 with VK_KHR_device_group</remarks>
	BindBufferMemoryDeviceGroupInfoKHR = BindBufferMemoryDeviceGroupInfo,
	/// <remarks>Provided by: VK_KHR_bind_memory2 with VK_KHR_device_group</remarks>
	BindImageMemoryDeviceGroupInfoKHR = BindImageMemoryDeviceGroupInfo,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_hdr</remarks>
	PhysicalDeviceTextureCompressionAstcHDRFeaturesEXT = PhysicalDeviceTextureCompressionAstcHDRFeatures,
	/// <remarks>Provided by: VK_EXT_pipeline_robustness</remarks>
	PipelineRobustnessCreateInfoEXT = PipelineRobustnessCreateInfo,
	/// <remarks>Provided by: VK_EXT_pipeline_robustness</remarks>
	PhysicalDevicePipelineRobustnessFeaturesEXT = PhysicalDevicePipelineRobustnessFeatures,
	/// <remarks>Provided by: VK_EXT_pipeline_robustness</remarks>
	PhysicalDevicePipelineRobustnessPropertiesEXT = PhysicalDevicePipelineRobustnessProperties,
	/// <remarks>Provided by: VK_KHR_device_group_creation</remarks>
	PhysicalDeviceGroupPropertiesKHR = PhysicalDeviceGroupProperties,
	/// <remarks>Provided by: VK_KHR_device_group_creation</remarks>
	DeviceGroupDeviceCreateInfoKHR = DeviceGroupDeviceCreateInfo,
	/// <remarks>Provided by: VK_KHR_external_memory_capabilities</remarks>
	PhysicalDeviceExternalImageFormatInfoKHR = PhysicalDeviceExternalImageFormatInfo,
	/// <remarks>Provided by: VK_KHR_external_memory_capabilities</remarks>
	ExternalImageFormatPropertiesKHR = ExternalImageFormatProperties,
	/// <remarks>Provided by: VK_KHR_external_memory_capabilities</remarks>
	PhysicalDeviceExternalBufferInfoKHR = PhysicalDeviceExternalBufferInfo,
	/// <remarks>Provided by: VK_KHR_external_memory_capabilities</remarks>
	ExternalBufferPropertiesKHR = ExternalBufferProperties,
	/// <remarks>Provided by: VK_KHR_external_fence_capabilities, VK_KHR_external_memory_capabilities, VK_KHR_external_semaphore_capabilities</remarks>
	PhysicalDeviceIdPropertiesKHR = PhysicalDeviceIdProperties,
	/// <remarks>Provided by: VK_KHR_external_memory</remarks>
	ExternalMemoryBufferCreateInfoKHR = ExternalMemoryBufferCreateInfo,
	/// <remarks>Provided by: VK_KHR_external_memory</remarks>
	ExternalMemoryImageCreateInfoKHR = ExternalMemoryImageCreateInfo,
	/// <remarks>Provided by: VK_KHR_external_memory</remarks>
	ExportMemoryAllocateInfoKHR = ExportMemoryAllocateInfo,
	/// <remarks>Provided by: VK_KHR_external_semaphore_capabilities</remarks>
	PhysicalDeviceExternalSemaphoreInfoKHR = PhysicalDeviceExternalSemaphoreInfo,
	/// <remarks>Provided by: VK_KHR_external_semaphore_capabilities</remarks>
	ExternalSemaphorePropertiesKHR = ExternalSemaphoreProperties,
	/// <remarks>Provided by: VK_KHR_external_semaphore</remarks>
	ExportSemaphoreCreateInfoKHR = ExportSemaphoreCreateInfo,
	/// <remarks>Provided by: VK_KHR_push_descriptor</remarks>
	PhysicalDevicePushDescriptorPropertiesKHR = PhysicalDevicePushDescriptorProperties,
	/// <remarks>Provided by: VK_KHR_shader_float16_int8</remarks>
	PhysicalDeviceShaderFloat16Int8FeaturesKHR = PhysicalDeviceShaderFloat16Int8Features,
	/// <remarks>Provided by: VK_KHR_shader_float16_int8</remarks>
	PhysicalDeviceFloat16Int8FeaturesKHR = PhysicalDeviceShaderFloat16Int8Features,
	/// <remarks>Provided by: VK_KHR_16bit_storage</remarks>
	PhysicalDevice16BitStorageFeaturesKHR = PhysicalDevice16BitStorageFeatures,
	/// <remarks>Provided by: VK_KHR_descriptor_update_template</remarks>
	DescriptorUpdateTemplateCreateInfoKHR = DescriptorUpdateTemplateCreateInfo,
	/// <remarks>Provided by: VK_KHR_imageless_framebuffer</remarks>
	PhysicalDeviceImagelessFramebufferFeaturesKHR = PhysicalDeviceImagelessFramebufferFeatures,
	/// <remarks>Provided by: VK_KHR_imageless_framebuffer</remarks>
	FramebufferAttachmentsCreateInfoKHR = FramebufferAttachmentsCreateInfo,
	/// <remarks>Provided by: VK_KHR_imageless_framebuffer</remarks>
	FramebufferAttachmentImageInfoKHR = FramebufferAttachmentImageInfo,
	/// <remarks>Provided by: VK_KHR_imageless_framebuffer</remarks>
	RenderPassAttachmentBeginInfoKHR = RenderPassAttachmentBeginInfo,
	/// <remarks>Provided by: VK_KHR_create_renderpass2</remarks>
	AttachmentDescription2KHR = AttachmentDescription2,
	/// <remarks>Provided by: VK_KHR_create_renderpass2</remarks>
	AttachmentReference2KHR = AttachmentReference2,
	/// <remarks>Provided by: VK_KHR_create_renderpass2</remarks>
	SubpassDescription2KHR = SubpassDescription2,
	/// <remarks>Provided by: VK_KHR_create_renderpass2</remarks>
	SubpassDependency2KHR = SubpassDependency2,
	/// <remarks>Provided by: VK_KHR_create_renderpass2</remarks>
	RenderPassCreateInfo2KHR = RenderPassCreateInfo2,
	/// <remarks>Provided by: VK_KHR_create_renderpass2</remarks>
	SubpassBeginInfoKHR = SubpassBeginInfo,
	/// <remarks>Provided by: VK_KHR_create_renderpass2</remarks>
	SubpassEndInfoKHR = SubpassEndInfo,
	/// <remarks>Provided by: VK_KHR_external_fence_capabilities</remarks>
	PhysicalDeviceExternalFenceInfoKHR = PhysicalDeviceExternalFenceInfo,
	/// <remarks>Provided by: VK_KHR_external_fence_capabilities</remarks>
	ExternalFencePropertiesKHR = ExternalFenceProperties,
	/// <remarks>Provided by: VK_KHR_external_fence</remarks>
	ExportFenceCreateInfoKHR = ExportFenceCreateInfo,
	/// <remarks>Provided by: VK_KHR_maintenance2</remarks>
	PhysicalDevicePointClippingPropertiesKHR = PhysicalDevicePointClippingProperties,
	/// <remarks>Provided by: VK_KHR_maintenance2</remarks>
	RenderPassInputAttachmentAspectCreateInfoKHR = RenderPassInputAttachmentAspectCreateInfo,
	/// <remarks>Provided by: VK_KHR_maintenance2</remarks>
	ImageViewUsageCreateInfoKHR = ImageViewUsageCreateInfo,
	/// <remarks>Provided by: VK_KHR_maintenance2</remarks>
	PipelineTessellationDomainOriginStateCreateInfoKHR = PipelineTessellationDomainOriginStateCreateInfo,
	/// <remarks>Provided by: VK_KHR_variable_pointers</remarks>
	PhysicalDeviceVariablePointersFeaturesKHR = PhysicalDeviceVariablePointersFeatures,
	/// <remarks>Provided by: VK_KHR_variable_pointers</remarks>
	PhysicalDeviceVariablePointerFeaturesKHR = PhysicalDeviceVariablePointersFeaturesKHR,
	/// <remarks>Provided by: VK_KHR_dedicated_allocation</remarks>
	MemoryDedicatedRequirementsKHR = MemoryDedicatedRequirements,
	/// <remarks>Provided by: VK_KHR_dedicated_allocation</remarks>
	MemoryDedicatedAllocateInfoKHR = MemoryDedicatedAllocateInfo,
	/// <remarks>Provided by: VK_EXT_sampler_filter_minmax</remarks>
	PhysicalDeviceSamplerFilterMinmaxPropertiesEXT = PhysicalDeviceSamplerFilterMinmaxProperties,
	/// <remarks>Provided by: VK_EXT_sampler_filter_minmax</remarks>
	SamplerReductionModeCreateInfoEXT = SamplerReductionModeCreateInfo,
	/// <remarks>Provided by: VK_EXT_inline_uniform_block</remarks>
	PhysicalDeviceInlineUniformBlockFeaturesEXT = PhysicalDeviceInlineUniformBlockFeatures,
	/// <remarks>Provided by: VK_EXT_inline_uniform_block</remarks>
	PhysicalDeviceInlineUniformBlockPropertiesEXT = PhysicalDeviceInlineUniformBlockProperties,
	/// <remarks>Provided by: VK_EXT_inline_uniform_block</remarks>
	WriteDescriptorSetInlineUniformBlockEXT = WriteDescriptorSetInlineUniformBlock,
	/// <remarks>Provided by: VK_EXT_inline_uniform_block</remarks>
	DescriptorPoolInlineUniformBlockCreateInfoEXT = DescriptorPoolInlineUniformBlockCreateInfo,
	/// <remarks>Provided by: VK_KHR_get_memory_requirements2</remarks>
	BufferMemoryRequirementsInfo2KHR = BufferMemoryRequirementsInfo2,
	/// <remarks>Provided by: VK_KHR_get_memory_requirements2</remarks>
	ImageMemoryRequirementsInfo2KHR = ImageMemoryRequirementsInfo2,
	/// <remarks>Provided by: VK_KHR_get_memory_requirements2</remarks>
	ImageSparseMemoryRequirementsInfo2KHR = ImageSparseMemoryRequirementsInfo2,
	/// <remarks>Provided by: VK_KHR_get_memory_requirements2</remarks>
	MemoryRequirements2KHR = MemoryRequirements2,
	/// <remarks>Provided by: VK_KHR_get_memory_requirements2</remarks>
	SparseImageMemoryRequirements2KHR = SparseImageMemoryRequirements2,
	/// <remarks>Provided by: VK_KHR_image_format_list</remarks>
	ImageFormatListCreateInfoKHR = ImageFormatListCreateInfo,
	/// <remarks>Provided by: VK_NV_framebuffer_mixed_samples with VK_VERSION_1_3 or VK_KHR_dynamic_rendering</remarks>
	AttachmentSampleCountInfoNV = AttachmentSampleCountInfoAMD,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	SamplerYCbCrConversionCreateInfoKHR = SamplerYCbCrConversionCreateInfo,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	SamplerYCbCrConversionInfoKHR = SamplerYCbCrConversionInfo,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	BindImagePlaneMemoryInfoKHR = BindImagePlaneMemoryInfo,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	ImagePlaneMemoryRequirementsInfoKHR = ImagePlaneMemoryRequirementsInfo,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	PhysicalDeviceSamplerYCbCrConversionFeaturesKHR = PhysicalDeviceSamplerYCbCrConversionFeatures,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	SamplerYCbCrConversionImageFormatPropertiesKHR = SamplerYCbCrConversionImageFormatProperties,
	/// <remarks>Provided by: VK_KHR_bind_memory2</remarks>
	BindBufferMemoryInfoKHR = BindBufferMemoryInfo,
	/// <remarks>Provided by: VK_KHR_bind_memory2</remarks>
	BindImageMemoryInfoKHR = BindImageMemoryInfo,
	/// <remarks>Provided by: VK_EXT_descriptor_indexing</remarks>
	DescriptorSetLayoutBindingFlagsCreateInfoEXT = DescriptorSetLayoutBindingFlagsCreateInfo,
	/// <remarks>Provided by: VK_EXT_descriptor_indexing</remarks>
	PhysicalDeviceDescriptorIndexingFeaturesEXT = PhysicalDeviceDescriptorIndexingFeatures,
	/// <remarks>Provided by: VK_EXT_descriptor_indexing</remarks>
	PhysicalDeviceDescriptorIndexingPropertiesEXT = PhysicalDeviceDescriptorIndexingProperties,
	/// <remarks>Provided by: VK_EXT_descriptor_indexing</remarks>
	DescriptorSetVariableDescriptorCountAllocateInfoEXT = DescriptorSetVariableDescriptorCountAllocateInfo,
	/// <remarks>Provided by: VK_EXT_descriptor_indexing</remarks>
	DescriptorSetVariableDescriptorCountLayoutSupportEXT = DescriptorSetVariableDescriptorCountLayoutSupport,
	/// <remarks>Provided by: VK_KHR_maintenance3</remarks>
	PhysicalDeviceMaintenance3PropertiesKHR = PhysicalDeviceMaintenance3Properties,
	/// <remarks>Provided by: VK_KHR_maintenance3</remarks>
	DescriptorSetLayoutSupportKHR = DescriptorSetLayoutSupport,
	/// <remarks>Provided by: VK_EXT_global_priority</remarks>
	DeviceQueueGlobalPriorityCreateInfoEXT = DeviceQueueGlobalPriorityCreateInfo,
	/// <remarks>Provided by: VK_KHR_shader_subgroup_extended_types</remarks>
	PhysicalDeviceShaderSubgroupExtendedTypesFeaturesKHR = PhysicalDeviceShaderSubgroupExtendedTypesFeatures,
	/// <remarks>Provided by: VK_KHR_8bit_storage</remarks>
	PhysicalDevice8BitStorageFeaturesKHR = PhysicalDevice8BitStorageFeatures,
	/// <remarks>Provided by: VK_KHR_shader_atomic_int64</remarks>
	PhysicalDeviceShaderAtomicInt64FeaturesKHR = PhysicalDeviceShaderAtomicInt64Features,
	/// <remarks>Provided by: VK_EXT_calibrated_timestamps</remarks>
	CalibratedTimestampInfoEXT = CalibratedTimestampInfoKHR,
	/// <remarks>Provided by: VK_KHR_global_priority</remarks>
	DeviceQueueGlobalPriorityCreateInfoKHR = DeviceQueueGlobalPriorityCreateInfo,
	/// <remarks>Provided by: VK_KHR_global_priority</remarks>
	PhysicalDeviceGlobalPriorityQueryFeaturesKHR = PhysicalDeviceGlobalPriorityQueryFeatures,
	/// <remarks>Provided by: VK_KHR_global_priority</remarks>
	QueueFamilyGlobalPriorityPropertiesKHR = QueueFamilyGlobalPriorityProperties,
	/// <remarks>Provided by: VK_EXT_vertex_attribute_divisor</remarks>
	PipelineVertexInputDivisorStateCreateInfoEXT = PipelineVertexInputDivisorStateCreateInfo,
	/// <remarks>Provided by: VK_EXT_vertex_attribute_divisor</remarks>
	PhysicalDeviceVertexAttributeDivisorFeaturesEXT = PhysicalDeviceVertexAttributeDivisorFeatures,
	/// <remarks>Provided by: VK_EXT_pipeline_creation_feedback</remarks>
	PipelineCreationFeedbackCreateInfoEXT = PipelineCreationFeedbackCreateInfo,
	/// <remarks>Provided by: VK_KHR_driver_properties</remarks>
	PhysicalDeviceDriverPropertiesKHR = PhysicalDeviceDriverProperties,
	/// <remarks>Provided by: VK_KHR_shader_float_controls</remarks>
	PhysicalDeviceFloatControlsPropertiesKHR = PhysicalDeviceFloatControlsProperties,
	/// <remarks>Provided by: VK_KHR_depth_stencil_resolve</remarks>
	PhysicalDeviceDepthStencilResolvePropertiesKHR = PhysicalDeviceDepthStencilResolveProperties,
	/// <remarks>Provided by: VK_KHR_depth_stencil_resolve</remarks>
	SubpassDescriptionDepthStencilResolveKHR = SubpassDescriptionDepthStencilResolve,
	/// <remarks>Provided by: VK_NV_compute_shader_derivatives</remarks>
	PhysicalDeviceComputeShaderDerivativesFeaturesNV = PhysicalDeviceComputeShaderDerivativesFeaturesKHR,
	/// <remarks>Provided by: VK_NV_fragment_shader_barycentric</remarks>
	PhysicalDeviceFragmentShaderBarycentricFeaturesNV = PhysicalDeviceFragmentShaderBarycentricFeaturesKHR,
	/// <remarks>Provided by: VK_KHR_timeline_semaphore</remarks>
	PhysicalDeviceTimelineSemaphoreFeaturesKHR = PhysicalDeviceTimelineSemaphoreFeatures,
	/// <remarks>Provided by: VK_KHR_timeline_semaphore</remarks>
	PhysicalDeviceTimelineSemaphorePropertiesKHR = PhysicalDeviceTimelineSemaphoreProperties,
	/// <remarks>Provided by: VK_KHR_timeline_semaphore</remarks>
	SemaphoreTypeCreateInfoKHR = SemaphoreTypeCreateInfo,
	/// <remarks>Provided by: VK_KHR_timeline_semaphore</remarks>
	TimelineSemaphoreSubmitInfoKHR = TimelineSemaphoreSubmitInfo,
	/// <remarks>Provided by: VK_KHR_timeline_semaphore</remarks>
	SemaphoreWaitInfoKHR = SemaphoreWaitInfo,
	/// <remarks>Provided by: VK_KHR_timeline_semaphore</remarks>
	SemaphoreSignalInfoKHR = SemaphoreSignalInfo,
	/// <remarks>Provided by: VK_KHR_vulkan_memory_model</remarks>
	PhysicalDeviceVulkanMemoryModelFeaturesKHR = PhysicalDeviceVulkanMemoryModelFeatures,
	/// <remarks>Provided by: VK_KHR_shader_terminate_invocation</remarks>
	PhysicalDeviceShaderTerminateInvocationFeaturesKHR = PhysicalDeviceShaderTerminateInvocationFeatures,
	/// <remarks>Provided by: VK_EXT_scalar_block_layout</remarks>
	PhysicalDeviceScalarBlockLayoutFeaturesEXT = PhysicalDeviceScalarBlockLayoutFeatures,
	/// <remarks>Provided by: VK_EXT_subgroup_size_control</remarks>
	PhysicalDeviceSubgroupSizeControlPropertiesEXT = PhysicalDeviceSubgroupSizeControlProperties,
	/// <remarks>Provided by: VK_EXT_subgroup_size_control</remarks>
	PipelineShaderStageRequiredSubgroupSizeCreateInfoEXT = PipelineShaderStageRequiredSubgroupSizeCreateInfo,
	/// <remarks>Provided by: VK_EXT_subgroup_size_control</remarks>
	PhysicalDeviceSubgroupSizeControlFeaturesEXT = PhysicalDeviceSubgroupSizeControlFeatures,
	/// <remarks>Provided by: VK_KHR_dynamic_rendering_local_read</remarks>
	PhysicalDeviceDynamicRenderingLocalReadFeaturesKHR = PhysicalDeviceDynamicRenderingLocalReadFeatures,
	/// <remarks>Provided by: VK_KHR_dynamic_rendering_local_read</remarks>
	RenderingAttachmentLocationInfoKHR = RenderingAttachmentLocationInfo,
	/// <remarks>Provided by: VK_KHR_dynamic_rendering_local_read</remarks>
	RenderingInputAttachmentIndexInfoKHR = RenderingInputAttachmentIndexInfo,
	/// <remarks>Provided by: VK_KHR_separate_depth_stencil_layouts</remarks>
	PhysicalDeviceSeparateDepthStencilLayoutsFeaturesKHR = PhysicalDeviceSeparateDepthStencilLayoutsFeatures,
	/// <remarks>Provided by: VK_KHR_separate_depth_stencil_layouts</remarks>
	AttachmentReferenceStencilLayoutKHR = AttachmentReferenceStencilLayout,
	/// <remarks>Provided by: VK_KHR_separate_depth_stencil_layouts</remarks>
	AttachmentDescriptionStencilLayoutKHR = AttachmentDescriptionStencilLayout,
	/// <remarks>Provided by: VK_EXT_buffer_device_address</remarks>
	PhysicalDeviceBufferAddressFeaturesEXT = PhysicalDeviceBufferDeviceAddressFeaturesEXT,
	/// <remarks>Provided by: VK_EXT_buffer_device_address</remarks>
	BufferDeviceAddressInfoEXT = BufferDeviceAddressInfo,
	/// <remarks>Provided by: VK_EXT_tooling_info</remarks>
	PhysicalDeviceToolPropertiesEXT = PhysicalDeviceToolProperties,
	/// <remarks>Provided by: VK_EXT_separate_stencil_usage</remarks>
	ImageStencilUsageCreateInfoEXT = ImageStencilUsageCreateInfo,
	/// <remarks>Provided by: VK_KHR_uniform_buffer_standard_layout</remarks>
	PhysicalDeviceUniformBufferStandardLayoutFeaturesKHR = PhysicalDeviceUniformBufferStandardLayoutFeatures,
	/// <remarks>Provided by: VK_KHR_buffer_device_address</remarks>
	PhysicalDeviceBufferDeviceAddressFeaturesKHR = PhysicalDeviceBufferDeviceAddressFeatures,
	/// <remarks>Provided by: VK_KHR_buffer_device_address</remarks>
	BufferDeviceAddressInfoKHR = BufferDeviceAddressInfo,
	/// <remarks>Provided by: VK_KHR_buffer_device_address</remarks>
	BufferOpaqueCaptureAddressCreateInfoKHR = BufferOpaqueCaptureAddressCreateInfo,
	/// <remarks>Provided by: VK_KHR_buffer_device_address</remarks>
	MemoryOpaqueCaptureAddressAllocateInfoKHR = MemoryOpaqueCaptureAddressAllocateInfo,
	/// <remarks>Provided by: VK_KHR_buffer_device_address</remarks>
	DeviceMemoryOpaqueCaptureAddressInfoKHR = DeviceMemoryOpaqueCaptureAddressInfo,
	/// <remarks>Provided by: VK_EXT_line_rasterization</remarks>
	PhysicalDeviceLineRasterizationFeaturesEXT = PhysicalDeviceLineRasterizationFeatures,
	/// <remarks>Provided by: VK_EXT_line_rasterization</remarks>
	PipelineRasterizationLineStateCreateInfoEXT = PipelineRasterizationLineStateCreateInfo,
	/// <remarks>Provided by: VK_EXT_line_rasterization</remarks>
	PhysicalDeviceLineRasterizationPropertiesEXT = PhysicalDeviceLineRasterizationProperties,
	/// <remarks>Provided by: VK_EXT_host_query_reset</remarks>
	PhysicalDeviceHostQueryResetFeaturesEXT = PhysicalDeviceHostQueryResetFeatures,
	/// <remarks>Provided by: VK_EXT_index_type_uint8</remarks>
	PhysicalDeviceIndexTypeUInt8FeaturesEXT = PhysicalDeviceIndexTypeUInt8Features,
	/// <remarks>Provided by: VK_EXT_host_image_copy</remarks>
	PhysicalDeviceHostImageCopyFeaturesEXT = PhysicalDeviceHostImageCopyFeatures,
	/// <remarks>Provided by: VK_EXT_host_image_copy</remarks>
	PhysicalDeviceHostImageCopyPropertiesEXT = PhysicalDeviceHostImageCopyProperties,
	/// <remarks>Provided by: VK_EXT_host_image_copy</remarks>
	MemoryToImageCopyEXT = MemoryToImageCopy,
	/// <remarks>Provided by: VK_EXT_host_image_copy</remarks>
	ImageToMemoryCopyEXT = ImageToMemoryCopy,
	/// <remarks>Provided by: VK_EXT_host_image_copy</remarks>
	CopyImageToMemoryInfoEXT = CopyImageToMemoryInfo,
	/// <remarks>Provided by: VK_EXT_host_image_copy</remarks>
	CopyMemoryToImageInfoEXT = CopyMemoryToImageInfo,
	/// <remarks>Provided by: VK_EXT_host_image_copy</remarks>
	HostImageLayoutTransitionInfoEXT = HostImageLayoutTransitionInfo,
	/// <remarks>Provided by: VK_EXT_host_image_copy</remarks>
	CopyImageToImageInfoEXT = CopyImageToImageInfo,
	/// <remarks>Provided by: VK_EXT_host_image_copy</remarks>
	SubresourceHostMemcpySizeEXT = SubresourceHostMemcpySize,
	/// <remarks>Provided by: VK_EXT_host_image_copy</remarks>
	HostImageCopyDevicePerformanceQueryEXT = HostImageCopyDevicePerformanceQuery,
	/// <remarks>Provided by: VK_KHR_map_memory2</remarks>
	MemoryMapInfoKHR = MemoryMapInfo,
	/// <remarks>Provided by: VK_KHR_map_memory2</remarks>
	MemoryUnmapInfoKHR = MemoryUnmapInfo,
	/// <remarks>Provided by: VK_EXT_surface_maintenance1</remarks>
	SurfacePresentModeEXT = SurfacePresentModeKHR,
	/// <remarks>Provided by: VK_EXT_surface_maintenance1</remarks>
	SurfacePresentScalingCapabilitiesEXT = SurfacePresentScalingCapabilitiesKHR,
	/// <remarks>Provided by: VK_EXT_surface_maintenance1</remarks>
	SurfacePresentModeCompatibilityEXT = SurfacePresentModeCompatibilityKHR,
	/// <remarks>Provided by: VK_EXT_swapchain_maintenance1</remarks>
	PhysicalDeviceSwapchainMaintenance1FeaturesEXT = PhysicalDeviceSwapchainMaintenance1FeaturesKHR,
	/// <remarks>Provided by: VK_EXT_swapchain_maintenance1</remarks>
	SwapchainPresentFenceInfoEXT = SwapchainPresentFenceInfoKHR,
	/// <remarks>Provided by: VK_EXT_swapchain_maintenance1</remarks>
	SwapchainPresentModesCreateInfoEXT = SwapchainPresentModesCreateInfoKHR,
	/// <remarks>Provided by: VK_EXT_swapchain_maintenance1</remarks>
	SwapchainPresentModeInfoEXT = SwapchainPresentModeInfoKHR,
	/// <remarks>Provided by: VK_EXT_swapchain_maintenance1</remarks>
	SwapchainPresentScalingCreateInfoEXT = SwapchainPresentScalingCreateInfoKHR,
	/// <remarks>Provided by: VK_EXT_swapchain_maintenance1</remarks>
	ReleaseSwapchainImagesInfoEXT = ReleaseSwapchainImagesInfoKHR,
	/// <remarks>Provided by: VK_EXT_shader_demote_to_helper_invocation</remarks>
	PhysicalDeviceShaderDemoteToHelperInvocationFeaturesEXT = PhysicalDeviceShaderDemoteToHelperInvocationFeatures,
	/// <remarks>Provided by: VK_KHR_shader_integer_dot_product</remarks>
	PhysicalDeviceShaderIntegerDotProductFeaturesKHR = PhysicalDeviceShaderIntegerDotProductFeatures,
	/// <remarks>Provided by: VK_KHR_shader_integer_dot_product</remarks>
	PhysicalDeviceShaderIntegerDotProductPropertiesKHR = PhysicalDeviceShaderIntegerDotProductProperties,
	/// <remarks>Provided by: VK_EXT_texel_buffer_alignment</remarks>
	PhysicalDeviceTexelBufferAlignmentPropertiesEXT = PhysicalDeviceTexelBufferAlignmentProperties,
	/// <remarks>Provided by: VK_EXT_robustness2</remarks>
	PhysicalDeviceRobustness2FeaturesEXT = PhysicalDeviceRobustness2FeaturesKHR,
	/// <remarks>Provided by: VK_EXT_robustness2</remarks>
	PhysicalDeviceRobustness2PropertiesEXT = PhysicalDeviceRobustness2PropertiesKHR,
	/// <remarks>Provided by: VK_EXT_private_data</remarks>
	PhysicalDevicePrivateDataFeaturesEXT = PhysicalDevicePrivateDataFeatures,
	/// <remarks>Provided by: VK_EXT_private_data</remarks>
	DevicePrivateDataCreateInfoEXT = DevicePrivateDataCreateInfo,
	/// <remarks>Provided by: VK_EXT_private_data</remarks>
	PrivateDataSlotCreateInfoEXT = PrivateDataSlotCreateInfo,
	/// <remarks>Provided by: VK_EXT_pipeline_creation_cache_control</remarks>
	PhysicalDevicePipelineCreationCacheControlFeaturesEXT = PhysicalDevicePipelineCreationCacheControlFeatures,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	MemoryBarrier2KHR = MemoryBarrier2,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	BufferMemoryBarrier2KHR = BufferMemoryBarrier2,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	ImageMemoryBarrier2KHR = ImageMemoryBarrier2,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	DependencyInfoKHR = DependencyInfo,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	SubmitInfo2KHR = SubmitInfo2,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	SemaphoreSubmitInfoKHR = SemaphoreSubmitInfo,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	CommandBufferSubmitInfoKHR = CommandBufferSubmitInfo,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	PhysicalDeviceSynchronization2FeaturesKHR = PhysicalDeviceSynchronization2Features,
	/// <remarks>Provided by: VK_KHR_zero_initialize_workgroup_memory</remarks>
	PhysicalDeviceZeroInitializeWorkgroupMemoryFeaturesKHR = PhysicalDeviceZeroInitializeWorkgroupMemoryFeatures,
	/// <remarks>Provided by: VK_EXT_image_robustness</remarks>
	PhysicalDeviceImageRobustnessFeaturesEXT = PhysicalDeviceImageRobustnessFeatures,
	/// <remarks>Provided by: VK_KHR_copy_commands2</remarks>
	CopyBufferInfo2KHR = CopyBufferInfo2,
	/// <remarks>Provided by: VK_KHR_copy_commands2</remarks>
	CopyImageInfo2KHR = CopyImageInfo2,
	/// <remarks>Provided by: VK_KHR_copy_commands2</remarks>
	CopyBufferToImageInfo2KHR = CopyBufferToImageInfo2,
	/// <remarks>Provided by: VK_KHR_copy_commands2</remarks>
	CopyImageToBufferInfo2KHR = CopyImageToBufferInfo2,
	/// <remarks>Provided by: VK_KHR_copy_commands2</remarks>
	BlitImageInfo2KHR = BlitImageInfo2,
	/// <remarks>Provided by: VK_KHR_copy_commands2</remarks>
	ResolveImageInfo2KHR = ResolveImageInfo2,
	/// <remarks>Provided by: VK_KHR_copy_commands2</remarks>
	BufferCopy2KHR = BufferCopy2,
	/// <remarks>Provided by: VK_KHR_copy_commands2</remarks>
	ImageCopy2KHR = ImageCopy2,
	/// <remarks>Provided by: VK_KHR_copy_commands2</remarks>
	ImageBlit2KHR = ImageBlit2,
	/// <remarks>Provided by: VK_KHR_copy_commands2</remarks>
	BufferImageCopy2KHR = BufferImageCopy2,
	/// <remarks>Provided by: VK_KHR_copy_commands2</remarks>
	ImageResolve2KHR = ImageResolve2,
	/// <remarks>Provided by: VK_EXT_image_compression_control</remarks>
	SubresourceLayout2EXT = SubresourceLayout2,
	/// <remarks>Provided by: VK_EXT_image_compression_control</remarks>
	ImageSubresource2EXT = ImageSubresource2,
	/// <remarks>Provided by: VK_ARM_rasterization_order_attachment_access</remarks>
	PhysicalDeviceRasterizationOrderAttachmentAccessFeaturesARM = PhysicalDeviceRasterizationOrderAttachmentAccessFeaturesEXT,
	/// <remarks>Provided by: VK_VALVE_mutable_descriptor_type</remarks>
	PhysicalDeviceMutableDescriptorTypeFeaturesVALVE = PhysicalDeviceMutableDescriptorTypeFeaturesEXT,
	/// <remarks>Provided by: VK_VALVE_mutable_descriptor_type</remarks>
	MutableDescriptorTypeCreateInfoVALVE = MutableDescriptorTypeCreateInfoEXT,
	/// <remarks>Provided by: VK_KHR_format_feature_flags2</remarks>
	FormatProperties3KHR = FormatProperties3,
	/// <remarks>Provided by: VK_EXT_present_mode_fifo_latest_ready</remarks>
	PhysicalDevicePresentModeFifoLatestReadyFeaturesEXT = PhysicalDevicePresentModeFifoLatestReadyFeaturesKHR,
	/// <remarks>Provided by: VK_EXT_pipeline_properties</remarks>
	PipelineInfoEXT = PipelineInfoKHR,
	/// <remarks>Provided by: VK_EXT_global_priority_query</remarks>
	PhysicalDeviceGlobalPriorityQueryFeaturesEXT = PhysicalDeviceGlobalPriorityQueryFeatures,
	/// <remarks>Provided by: VK_EXT_global_priority_query</remarks>
	QueueFamilyGlobalPriorityPropertiesEXT = QueueFamilyGlobalPriorityProperties,
	/// <remarks>Provided by: VK_KHR_maintenance4</remarks>
	PhysicalDeviceMaintenance4FeaturesKHR = PhysicalDeviceMaintenance4Features,
	/// <remarks>Provided by: VK_KHR_maintenance4</remarks>
	PhysicalDeviceMaintenance4PropertiesKHR = PhysicalDeviceMaintenance4Properties,
	/// <remarks>Provided by: VK_KHR_maintenance4</remarks>
	DeviceBufferMemoryRequirementsKHR = DeviceBufferMemoryRequirements,
	/// <remarks>Provided by: VK_KHR_maintenance4</remarks>
	DeviceImageMemoryRequirementsKHR = DeviceImageMemoryRequirements,
	/// <remarks>Provided by: VK_KHR_shader_subgroup_rotate</remarks>
	PhysicalDeviceShaderSubgroupRotateFeaturesKHR = PhysicalDeviceShaderSubgroupRotateFeatures,
	/// <remarks>Provided by: VK_EXT_depth_clamp_zero_one</remarks>
	PhysicalDeviceDepthClampZeroOneFeaturesEXT = PhysicalDeviceDepthClampZeroOneFeaturesKHR,
	/// <remarks>Provided by: VK_QCOM_fragment_density_map_offset</remarks>
	PhysicalDeviceFragmentDensityMapOffsetFeaturesQCOM = PhysicalDeviceFragmentDensityMapOffsetFeaturesEXT,
	/// <remarks>Provided by: VK_QCOM_fragment_density_map_offset</remarks>
	PhysicalDeviceFragmentDensityMapOffsetPropertiesQCOM = PhysicalDeviceFragmentDensityMapOffsetPropertiesEXT,
	/// <remarks>Provided by: VK_QCOM_fragment_density_map_offset</remarks>
	SubpassFragmentDensityMapOffsetEndInfoQCOM = RenderPassFragmentDensityMapOffsetEndInfoEXT,
	/// <remarks>Provided by: VK_NV_copy_memory_indirect</remarks>
	PhysicalDeviceCopyMemoryIndirectPropertiesNV = PhysicalDeviceCopyMemoryIndirectPropertiesKHR,
	/// <remarks>Provided by: VK_NV_memory_decompression</remarks>
	PhysicalDeviceMemoryDecompressionFeaturesNV = PhysicalDeviceMemoryDecompressionFeaturesEXT,
	/// <remarks>Provided by: VK_NV_memory_decompression</remarks>
	PhysicalDeviceMemoryDecompressionPropertiesNV = PhysicalDeviceMemoryDecompressionPropertiesEXT,
	/// <remarks>Provided by: VK_EXT_pipeline_protected_access</remarks>
	PhysicalDevicePipelineProtectedAccessFeaturesEXT = PhysicalDevicePipelineProtectedAccessFeatures,
	/// <remarks>Provided by: VK_KHR_maintenance5</remarks>
	PhysicalDeviceMaintenance5FeaturesKHR = PhysicalDeviceMaintenance5Features,
	/// <remarks>Provided by: VK_KHR_maintenance5</remarks>
	PhysicalDeviceMaintenance5PropertiesKHR = PhysicalDeviceMaintenance5Properties,
	/// <remarks>Provided by: VK_KHR_maintenance5</remarks>
	RenderingAreaInfoKHR = RenderingAreaInfo,
	/// <remarks>Provided by: VK_KHR_maintenance5</remarks>
	DeviceImageSubresourceInfoKHR = DeviceImageSubresourceInfo,
	/// <remarks>Provided by: VK_KHR_maintenance5</remarks>
	SubresourceLayout2KHR = SubresourceLayout2,
	/// <remarks>Provided by: VK_KHR_maintenance5</remarks>
	ImageSubresource2KHR = ImageSubresource2,
	/// <remarks>Provided by: VK_KHR_extended_flags, VK_KHR_maintenance5</remarks>
	PipelineCreateFlags2CreateInfoKHR = PipelineCreateFlags2CreateInfo,
	/// <remarks>Provided by: VK_KHR_extended_flags, VK_KHR_maintenance5</remarks>
	BufferUsageFlags2CreateInfoKHR = BufferUsageFlags2CreateInfo,
	/// <remarks>Provided by: VK_EXT_shader_object</remarks>
	ShaderRequiredSubgroupSizeCreateInfoEXT = PipelineShaderStageRequiredSubgroupSizeCreateInfo,
	/// <remarks>Provided by: VK_NV_cooperative_vector</remarks>
	PhysicalDeviceCooperativeVectorPropertiesNV = PhysicalDeviceCooperativeVectorPropertiesEXT,
	/// <remarks>Provided by: VK_NV_cooperative_vector</remarks>
	CooperativeVectorPropertiesNV = CooperativeVectorPropertiesEXT,
	/// <remarks>Provided by: VK_NV_cooperative_vector</remarks>
	ConvertCooperativeVectorMatrixInfoNV = ConvertCooperativeVectorMatrixInfoEXT,
	/// <remarks>Provided by: VK_EXT_pipeline_library_group_handles</remarks>
	PhysicalDevicePipelineLibraryGroupHandlesFeaturesEXT = PhysicalDevicePipelineLibraryGroupHandlesFeaturesKHR,
	/// <remarks>Provided by: VK_KHR_vertex_attribute_divisor</remarks>
	PhysicalDeviceVertexAttributeDivisorPropertiesKHR = PhysicalDeviceVertexAttributeDivisorProperties,
	/// <remarks>Provided by: VK_KHR_vertex_attribute_divisor</remarks>
	PipelineVertexInputDivisorStateCreateInfoKHR = PipelineVertexInputDivisorStateCreateInfo,
	/// <remarks>Provided by: VK_KHR_vertex_attribute_divisor</remarks>
	PhysicalDeviceVertexAttributeDivisorFeaturesKHR = PhysicalDeviceVertexAttributeDivisorFeatures,
	/// <remarks>Provided by: VK_KHR_shader_float_controls2</remarks>
	PhysicalDeviceShaderFloatControls2FeaturesKHR = PhysicalDeviceShaderFloatControls2Features,
	/// <remarks>Provided by: VK_KHR_index_type_uint8</remarks>
	PhysicalDeviceIndexTypeUInt8FeaturesKHR = PhysicalDeviceIndexTypeUInt8Features,
	/// <remarks>Provided by: VK_KHR_line_rasterization</remarks>
	PhysicalDeviceLineRasterizationFeaturesKHR = PhysicalDeviceLineRasterizationFeatures,
	/// <remarks>Provided by: VK_KHR_line_rasterization</remarks>
	PipelineRasterizationLineStateCreateInfoKHR = PipelineRasterizationLineStateCreateInfo,
	/// <remarks>Provided by: VK_KHR_line_rasterization</remarks>
	PhysicalDeviceLineRasterizationPropertiesKHR = PhysicalDeviceLineRasterizationProperties,
	/// <remarks>Provided by: VK_KHR_shader_expect_assume</remarks>
	PhysicalDeviceShaderExpectAssumeFeaturesKHR = PhysicalDeviceShaderExpectAssumeFeatures,
	/// <remarks>Provided by: VK_KHR_maintenance6</remarks>
	PhysicalDeviceMaintenance6FeaturesKHR = PhysicalDeviceMaintenance6Features,
	/// <remarks>Provided by: VK_KHR_maintenance6</remarks>
	PhysicalDeviceMaintenance6PropertiesKHR = PhysicalDeviceMaintenance6Properties,
	/// <remarks>Provided by: VK_KHR_maintenance6</remarks>
	BindMemoryStatusKHR = BindMemoryStatus,
	/// <remarks>Provided by: VK_KHR_maintenance6</remarks>
	BindDescriptorSetsInfoKHR = BindDescriptorSetsInfo,
	/// <remarks>Provided by: VK_KHR_maintenance6</remarks>
	PushConstantsInfoKHR = PushConstantsInfo,
	/// <remarks>Provided by: VK_KHR_maintenance6 with VK_KHR_push_descriptor</remarks>
	PushDescriptorSetInfoKHR = PushDescriptorSetInfo,
	/// <remarks>Provided by: VK_KHR_maintenance6 with VK_KHR_push_descriptor</remarks>
	PushDescriptorSetWithTemplateInfoKHR = PushDescriptorSetWithTemplateInfo,
	/// <remarks>Provided by: VK_EXT_fragment_density_map_offset</remarks>
	RenderingEndInfoEXT = RenderingEndInfoKHR,
}
