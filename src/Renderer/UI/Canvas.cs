using System;

using Vulkan;
using Renderer;

namespace Renderer.UI;

public class Canvas : Panel
{
	public int Width { private set; get; }
	public int Height { private set; get; }
	public float Scale { private set; get; } = 1;

	public CameraLayer CameraLayer
	{
		set
		{
			field = value;
			camera.Layer = value;
		}
		get;
	} = CameraLayer.UI;

	public CameraLayer TextureLayer
	{
		set
		{
			field = value;
			canvasTexture.Layer = value;
		}
		get;
	} = CameraLayer.Main;

	private readonly Camera camera;
	private readonly SceneObject canvasTexture;
	private readonly RectTransform rectTransform;

	private readonly Buffer maskBuffer;

	private Texture colorTexture, maskTexture;

	public void Resize(Extent2D extent, float scale)
	{
		this.Width = (int)extent.Width;
		this.Height = (int)extent.Height;
		this.Scale = scale;

		float w = Scale * (Width / 2f);
		float h = Scale * (Height / 2f);

		var projection = Matrix4x4.Orthographic(
			left: -w,
			right: w,
			bottom: -h,
			top: h,
			near: -1,
			far: 1
		);

		colorTexture = Texture.Create(Width, Height, format: Format.R8G8B8A8UNorm, usage: ImageUsage.ColorAttachment | ImageUsage.TransferSrc | ImageUsage.Sampled, aspect: ImageAspect.Color);
		maskTexture = Texture.Create(Width, Height, format: Format.R8G8B8A8UInt, usage: ImageUsage.ColorAttachment | ImageUsage.TransferSrc, aspect: ImageAspect.Color);

		camera.Projection = projection;
		camera.Target = RenderTarget.Create(
			new RenderTarget.Frame(
				Width,
				Height,
				colorAttachments:
				[
					new(
						colorTexture,
						AttachmentLoadOp.Clear,
						AttachmentStoreOp.Store,
						new ClearValue(new ClearColorValue(0f, 0f, 0f, 0f)),
						null
					),
					new(
						maskTexture,
						AttachmentLoadOp.Clear,
						AttachmentStoreOp.Store,
						new ClearValue(new ClearColorValue(0u, 0u, 0u, 0u)),
						new(
							blendEnable: false,
							srcColorBlendFactor: default,
							dstColorBlendFactor: default,
							colorBlendOp: default,
							srcAlphaBlendFactor: default,
							dstAlphaBlendFactor: default,
							alphaBlendOp: default,
							colorWriteMask: ColorComponent.R | ColorComponent.G | ColorComponent.B | ColorComponent.A
						)
					)
				],
				depthAttachment: null,
				stencilAttachment: null,
				beginDependencies: [
					new RenderTarget.TextureDependency(
						colorTexture,
						ImageLayout.ShaderReadOnlyOptimal,
						ImageLayout.ColorAttachmentOptimal,
						PipelineStage2.None,
						Access2.None,
						PipelineStage2.ColorAttachmentOutput,
						Access2.ColorAttachmentWrite
					),
					new RenderTarget.TextureDependency(
						maskTexture,
						ImageLayout.TransferSrcOptimal,
						ImageLayout.ColorAttachmentOptimal,
						PipelineStage2.None,
						Access2.None,
						PipelineStage2.ColorAttachmentOutput,
						Access2.ColorAttachmentWrite
					)
				],
				endDependencies: [
					new RenderTarget.TextureDependency(
						colorTexture,
						ImageLayout.ColorAttachmentOptimal,
						ImageLayout.ShaderReadOnlyOptimal,
						PipelineStage2.ColorAttachmentOutput,
						Access2.ColorAttachmentWrite,
						PipelineStage2.BottomOfPipe,
						Access2.None
					),
					new RenderTarget.TextureDependency(
						maskTexture,
						ImageLayout.ColorAttachmentOptimal,
						ImageLayout.TransferSrcOptimal,
						PipelineStage2.ColorAttachmentOutput,
						Access2.ColorAttachmentWrite,
						PipelineStage2.BottomOfPipe,
						Access2.None
					)
				]
			)
		);

		colorTexture.TransitionLayout(ImageLayout.Undefined, ImageLayout.ShaderReadOnlyOptimal).Wait();
		maskTexture.TransitionLayout(ImageLayout.Undefined, ImageLayout.TransferSrcOptimal).Wait();

		canvasTexture.GetComponent<MeshRenderer>().Material["texture0"] = colorTexture;

		rectTransform.Rect = new(x: -(Width * Scale) / 2f, y: (Height * Scale) / 2f, width: (Width * Scale), height: (Height * Scale));
		ComputeLayout();
	}

	private uint SampleId((double x, double y) position) => SampleId((int)position.x, (int)position.y);
	private uint SampleId((int x, int y) position) => SampleId(position.x, position.y);
	private uint SampleId(int x, int y)
	{
		maskTexture.CopyToAsync(maskBuffer, imageOffset: new(x: x, y: y, z: 0), imageExtent: new(width: 1, height: 1, depth: 1)).Wait();

		var map = maskBuffer.Map<uint>();
		var id = map[0];
		maskBuffer.Unmap();

		return id;
	}

	public Canvas(Scene scene) : base(scene)
	{
		base.Layer = CameraLayer.None;

		rectTransform = GetComponent<RectTransform>();

		camera = new Camera(base.Scene) { Layer = this.CameraLayer };
		colorTexture = null!;
		maskTexture = null!;

		CanvasVertex[] vertices = [
			new() { Position = new(-1, 1, 0), UV = new(0, 0) },
			new() { Position = new(1, 1, 0), UV = new(1, 0) },
			new() { Position = new(1, -1, 0), UV = new(1, 1) },
			new() { Position = new(-1, -1, 0), UV = new(0, 1) }
		];

		byte[] indices = [0, 2, 1, 2, 0, 3];

		canvasTexture = new SceneObject(this.Scene,
			new Transform(),
			new MeshFilter(Mesh.CreateAsync<CanvasVertex>(vertices, indices).Result),
			new MeshRenderer(Material.Create(shaders: ["Shaders/canvas.vert.hlsl", "Shaders/canvas.frag.hlsl"], uniforms: [new("texture0", typeof(Texture))]))
		)
		{ Layer = this.TextureLayer };

		Resize(scene.Size, this.Scale);

		this.maskBuffer = Buffer.Create(sizeof(uint), BufferUsage.TransferDst, MemoryProperty.HostVisible | MemoryProperty.HostCoherent);

		// for now maskBuffer and maskMemory will leak
		maskBuffer.VkBuffer.Name = "maskBuffer";
		maskBuffer.Memory.Name = "maskMemory";

		this.Scene.Window.OnMouseButton += (s, e) =>
		{
			uint id = SampleId(this.Scene.Window.CursorPosition);
			Console.WriteLine($"id: {id}");

			if (id == 0)
				return;

			RaiseEvent(new(EventType.MouseButton, EventPropagationType.Tunnel, s, e, id));
		};

		this.Scene.Window.OnFramebufferSize += (s, e) => Resize(scene.Size, this.Scale);

		AddChild(canvasTexture);
		AddChild(camera);
	}
}
