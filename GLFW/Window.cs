using System;
using System.Runtime.InteropServices;

using static GLFW.Constants;

namespace GLFW;

public sealed class Window : IDisposable
{
	private readonly WindowHandle window;

	internal WindowHandle Handle => window;
	public nint NativeHandle => (nint)window; // since it may be required outside this project (for example creating a surface in vulkan)

	public event KeyEventHandler? OnKey;
	public event CharEventHandler? OnChar;
	public event MouseButtonEventHandler? OnMouseButton;
	public event CursorPositionEventHandler? OnCursorPosition;
	public event CursorEnterEventHandler? OnCursorEnter;
	public event ScrollEventHandler? OnScroll;
	public event DropEventHandler? OnDrop;
	public event PositionEventHandler? OnPosition;
	public event SizeEventHandler? OnSize;
	public event CloseEventHandler? OnClose;
	public event RefreshEventHandler? OnRefresh;
	public event FocusEventHandler? OnFocus;
	public event IconifyEventHandler? OnIconify;
	public event MaximizeEventHandler? OnMaximize;
	public event ContentScaleEventHandler? OnContentScale;
	public event FramebufferSizeEventHandler? OnFramebufferSize;

	private readonly KeyCallback keyCallback;
	private readonly CharCallback charCallback;
	private readonly MouseButtonCallback mouseButtonCallback;
	private readonly CursorPositionCallback cursorPositionCallback;
	private readonly CursorEnterCallback cursorEnterCallback;
	private readonly ScrollCallback scrollCallback;
	private readonly DropCallback dropCallback;
	private readonly PositionCallback positionCallback;
	private readonly SizeCallback sizeCallback;
	private readonly CloseCallback closeCallback;
	private readonly RefreshCallback refreshCallback;
	private readonly FocusCallback focusCallback;
	private readonly IconifyCallback iconifyCallback;
	private readonly MaximizeCallback maximizeCallback;
	private readonly ContentScaleCallback contentScaleCallback;
	private readonly FramebufferSizeCallback framebufferSizeCallback;

	public string Title
	{
		set
		{
			glfwSetWindowTitle(window, value);

			[DllImport(GLFW_LIB)] static extern void glfwSetWindowTitle(WindowHandle window, string title);
		}
	}

	public nint UserPointer
	{
		set
		{
			glfwSetWindowUserPointer(window, value);

			[DllImport(GLFW_LIB)] static extern void glfwSetWindowUserPointer(WindowHandle window, nint pointer);
		}
		get
		{
			return glfwGetWindowUserPointer(window);

			[DllImport(GLFW_LIB)] static extern nint glfwGetWindowUserPointer(WindowHandle window);
		}
	}

	public bool ShouldClose
	{
		set
		{
			glfwSetWindowShouldClose(window, value);

			[DllImport(GLFW_LIB)] static extern void glfwSetWindowShouldClose(WindowHandle window, bool shouldClose);
		}
		get
		{
			return glfwWindowShouldClose(window);

			[DllImport(GLFW_LIB)] static extern bool glfwWindowShouldClose(WindowHandle window);
		}
	}

	public float Opacity
	{
		set
		{
			glfwSetWindowOpacity(window, value);

			[DllImport(GLFW_LIB)] static extern void glfwSetWindowOpacity(WindowHandle window, float opacity);
		}
		get
		{
			return glfwGetWindowOpacity(window);

			[DllImport(GLFW_LIB)] static extern float glfwGetWindowOpacity(WindowHandle window);
		}
	}

	public (int, int) Position
	{
		set
		{
			(int x, int y) = value;
			glfwSetWindowPos(window, x, y);

			[DllImport(GLFW_LIB)] static extern void glfwSetWindowPos(WindowHandle window, int x, int y);
		}
		get
		{
			glfwGetWindowPos(window, out int x, out int y);
			return (x, y);

			[DllImport(GLFW_LIB)] static extern void glfwGetWindowPos(WindowHandle window, out int x, out int y);
		}
	}

	public (int, int) Size
	{
		set
		{
			(int width, int height) = value;
			glfwSetWindowSize(window, width, height);

			[DllImport(GLFW_LIB)] static extern void glfwSetWindowSize(WindowHandle window, int width, int height);
		}
		get
		{
			glfwGetWindowSize(window, out int width, out int height);
			return (width, height);

			[DllImport(GLFW_LIB)] static extern void glfwGetWindowSize(WindowHandle window, out int width, out int height);
		}
	}

	public (double, double) CursorPosition
	{
		set
		{
			(double x, double y) = value;
			glfwSetCursorPos(window, x, y);

			[DllImport(GLFW_LIB)] static extern void glfwSetCursorPos(WindowHandle window, double x, double y);
		}
		get
		{
			glfwGetCursorPos(window, out double x, out double y);
			return (x, y);

			[DllImport(GLFW_LIB)] static extern void glfwGetCursorPos(WindowHandle window, out double x, out double y);
		}
	}

	public (int, int) FramebufferSize
	{
		get
		{
			glfwGetFramebufferSize(window, out int width, out int height);
			return (width, height);

			[DllImport(GLFW_LIB)] static extern void glfwGetFramebufferSize(WindowHandle window, out int width, out int height);
		}
	}

	public (float, float) ContentScale
	{
		get
		{
			glfwGetWindowContentScale(window, out float x, out float y);
			return (x, y);

			[DllImport(GLFW_LIB)] static extern void glfwGetWindowContentScale(WindowHandle window, out float x, out float y);
		}
	}

	public unsafe string ClipboardText
	{
		set
		{
			glfwSetClipboardString(window, value);

			[DllImport(GLFW_LIB)] static extern void glfwSetClipboardString(WindowHandle window, string text);
		}
		get
		{
			return new(glfwGetClipboardString(window));

			[DllImport(GLFW_LIB)] static extern sbyte* glfwGetClipboardString(WindowHandle window);
		}
	}

	public Image Icon
	{
		set
		{
			glfwSetWindowIcon(window, 1, value.Handle);

			[DllImport(GLFW_LIB)] static extern void glfwSetWindowIcon(WindowHandle window, int count, ImageHandle image);
		}
	}

	public Cursor Cursor
	{
		set
		{
			glfwSetCursor(window, value.Handle);

			[DllImport(GLFW_LIB)] static extern void glfwSetCursor(WindowHandle window, CursorHandle cursor);
		}
	}

	public Monitor Monitor
	{
		get
		{
			return new(glfwGetWindowMonitor(window));

			[DllImport(GLFW_LIB)] static extern MonitorHandle glfwGetWindowMonitor(WindowHandle window);
		}
	}

	public void SetMonitor(Monitor monitor, int x, int y, int width, int height, int refreshRate)
	{
		glfwSetWindowMonitor(window, monitor.Handle, x, y, width, height, refreshRate);

		[DllImport(GLFW_LIB)] static extern void glfwSetWindowMonitor(WindowHandle window, MonitorHandle monitor, int x, int y, int width, int height, int refreshRate);
	}

	public bool GetKey(KeyCode key)
	{
		return glfwGetKey(window, key);

		[DllImport(GLFW_LIB)] static extern bool glfwGetKey(WindowHandle window, KeyCode key);
	}

	public bool GetMouseButton(KeyCode button)
	{
		return glfwGetKey(window, button);

		[DllImport(GLFW_LIB)] static extern bool glfwGetKey(WindowHandle window, KeyCode button);
	}

	public void SetInputMode(InputMode mode, int value)
	{
		glfwSetInputMode(window, mode, value);

		[DllImport(GLFW_LIB)] static extern void glfwSetInputMode(WindowHandle window, InputMode mode, int value);
	}

	public int GetInputMode(InputMode mode)
	{
		return glfwGetInputMode(window, mode);

		[DllImport(GLFW_LIB)] static extern int glfwGetInputMode(WindowHandle window, InputMode mode);
	}

	public void SwapBuffers()
	{
		glfwSwapBuffers(window);

		[DllImport(GLFW_LIB)] static extern void glfwSwapBuffers(WindowHandle window);
	}

	public void MakeCurrentContext()
	{
		glfwMakeContextCurrent(window);

		[DllImport(GLFW_LIB)] static extern void glfwMakeContextCurrent(WindowHandle window);
	}

	public void Iconify()
	{
		glfwIconifyWindow(window);

		[DllImport(GLFW_LIB)] static extern void glfwIconifyWindow(WindowHandle window);
	}

	public void Restore()
	{
		glfwRestoreWindow(window);

		[DllImport(GLFW_LIB)] static extern void glfwRestoreWindow(WindowHandle window);
	}

	public void Maximize()
	{
		glfwMaximizeWindow(window);

		[DllImport(GLFW_LIB)] static extern void glfwMaximizeWindow(WindowHandle window);
	}

	public void Show()
	{
		glfwShowWindow(window);

		[DllImport(GLFW_LIB)] static extern void glfwShowWindow(WindowHandle window);
	}

	public void Hide()
	{
		glfwHideWindow(window);

		[DllImport(GLFW_LIB)] static extern void glfwHideWindow(WindowHandle window);
	}

	public void Focus()
	{
		glfwFocusWindow(window);

		[DllImport(GLFW_LIB)] static extern void glfwFocusWindow(WindowHandle window);
	}

	public void RequestAttention()
	{
		glfwRequestWindowAttention(window);

		[DllImport(GLFW_LIB)] static extern void glfwRequestWindowAttention(WindowHandle window);
	}

	public static void ResetHints()
	{
		glfwDefaultWindowHints();

		[DllImport(GLFW_LIB)] static extern void glfwDefaultWindowHints();
	}

	public static void SetHint(Hint hint, int value)
	{
		glfwWindowHint(hint, value);

		[DllImport(GLFW_LIB)] static extern void glfwWindowHint(Hint hint, int value);
	}

	public static void SetHint(Hint hint, string value)
	{
		glfwWindowHintString(hint, value);

		[DllImport(GLFW_LIB)] static extern void glfwWindowHintString(Hint hint, string value);
	}

	public void Dispose()
	{
		glfwDestroyWindow(window);

		[DllImport(GLFW_LIB)] static extern void glfwDestroyWindow(WindowHandle window);
	}

	public override string ToString() => window.ToString();

	public unsafe Window(int width, int height, string title = "Managed GLFW Window", Monitor? monitor = null, Window? share = null)
	{
		if (width <= 0 || height <= 0)
			throw new ArgumentOutOfRangeException();

		if (title == null)
			throw new ArgumentNullException();

		this.window = glfwCreateWindow(
			width,
			height,
			title,
			(monitor != null) ? monitor.Handle : default,
			(share != null) ? share.Handle : default
		);

		keyCallback = (window, key, scancode, state, modifiers) => OnKey?.Invoke(this, new(key, scancode, state, modifiers));
		charCallback = (window, codepoint) => OnChar?.Invoke(this, new(codepoint));
		mouseButtonCallback = (window, button, state, modifiers) => OnMouseButton?.Invoke(this, new(button, state, modifiers));
		cursorPositionCallback = (window, x, y) => OnCursorPosition?.Invoke(this, new(x, y));
		cursorEnterCallback = (window, entered) => OnCursorEnter?.Invoke(this, new(entered));
		scrollCallback = (window, x, y) => OnScroll?.Invoke(this, new(x, y));
		dropCallback = (window, count, paths) =>
		{
			var strings = new string[count];

			for (int i = 0; i < strings.Length; i++)
				strings[i] = new(paths[i]);

			OnDrop?.Invoke(this, new(strings));
		};
		positionCallback = (window, x, y) => OnPosition?.Invoke(this, new(x, y));
		sizeCallback = (window, width, height) => OnSize?.Invoke(this, new(width, height));
		closeCallback = (window) => OnClose?.Invoke(this, new());
		refreshCallback = (window) => OnRefresh?.Invoke(this, new());
		focusCallback = (window, focused) => OnFocus?.Invoke(this, new(focused));
		iconifyCallback = (window, iconified) => OnIconify?.Invoke(this, new(iconified));
		maximizeCallback = (window, maximized) => OnMaximize?.Invoke(this, new(maximized));
		contentScaleCallback = (window, x, y) => OnContentScale?.Invoke(this, new(x, y));
		framebufferSizeCallback = (window, width, height) => OnFramebufferSize?.Invoke(this, new(width, height));

		glfwSetKeyCallback(window, keyCallback);
		glfwSetCharCallback(window, charCallback);
		glfwSetMouseButtonCallback(window, mouseButtonCallback);
		glfwSetCursorPosCallback(window, cursorPositionCallback);
		glfwSetCursorEnterCallback(window, cursorEnterCallback);
		glfwSetScrollCallback(window, scrollCallback);
		glfwSetDropCallback(window, dropCallback);
		glfwSetWindowPosCallback(window, positionCallback);
		glfwSetWindowSizeCallback(window, sizeCallback);
		glfwSetWindowCloseCallback(window, closeCallback);
		glfwSetWindowRefreshCallback(window, refreshCallback);
		glfwSetWindowFocusCallback(window, focusCallback);
		glfwSetWindowIconifyCallback(window, iconifyCallback);
		glfwSetWindowMaximizeCallback(window, maximizeCallback);
		glfwSetWindowContentScaleCallback(window, contentScaleCallback);
		glfwSetFramebufferSizeCallback(window, framebufferSizeCallback);

		[DllImport(GLFW_LIB)] static extern void glfwSetKeyCallback(WindowHandle window, KeyCallback? callback);
		[DllImport(GLFW_LIB)] static extern void glfwSetCharCallback(WindowHandle window, CharCallback? callback);
		[DllImport(GLFW_LIB)] static extern void glfwSetMouseButtonCallback(WindowHandle window, MouseButtonCallback? callback);
		[DllImport(GLFW_LIB)] static extern void glfwSetCursorPosCallback(WindowHandle window, CursorPositionCallback? callback);
		[DllImport(GLFW_LIB)] static extern void glfwSetCursorEnterCallback(WindowHandle window, CursorEnterCallback? callback);
		[DllImport(GLFW_LIB)] static extern void glfwSetScrollCallback(WindowHandle window, ScrollCallback? callback);
		[DllImport(GLFW_LIB)] static extern void glfwSetDropCallback(WindowHandle window, DropCallback? callback);
		[DllImport(GLFW_LIB)] static extern void glfwSetWindowPosCallback(WindowHandle window, PositionCallback? callback);
		[DllImport(GLFW_LIB)] static extern void glfwSetWindowSizeCallback(WindowHandle window, SizeCallback? callback);
		[DllImport(GLFW_LIB)] static extern void glfwSetWindowCloseCallback(WindowHandle window, CloseCallback? callback);
		[DllImport(GLFW_LIB)] static extern void glfwSetWindowRefreshCallback(WindowHandle window, RefreshCallback? callback);
		[DllImport(GLFW_LIB)] static extern void glfwSetWindowFocusCallback(WindowHandle window, FocusCallback? callback);
		[DllImport(GLFW_LIB)] static extern void glfwSetWindowIconifyCallback(WindowHandle window, IconifyCallback? callback);
		[DllImport(GLFW_LIB)] static extern void glfwSetWindowMaximizeCallback(WindowHandle window, MaximizeCallback? callback);
		[DllImport(GLFW_LIB)] static extern void glfwSetWindowContentScaleCallback(WindowHandle window, ContentScaleCallback? callback);
		[DllImport(GLFW_LIB)] static extern void glfwSetFramebufferSizeCallback(WindowHandle window, FramebufferSizeCallback? callback);

		[DllImport(GLFW_LIB)] static extern WindowHandle glfwCreateWindow(int width, int height, string title, MonitorHandle monitor, WindowHandle share);
	}
}
