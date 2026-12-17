namespace Vulkan;

public interface IChainable
{
	ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable;
}
