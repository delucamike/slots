using Il2CppDummyDll;

namespace Bhvr.ResourceManager;

[Token(Token = "0x200076B")]
public abstract class Resources<T> : BaseResources where T : Resources<T>
{
	[Token(Token = "0x6002A1D")]
	protected Resources()
	{
	}

	[Token(Token = "0x6002A1E")]
	public static T GetResources(ResourceAccess[] resourcesAccesses)
	{
		return null;
	}
}
