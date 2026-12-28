using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr;

[Token(Token = "0x20007A9")]
public abstract class ManagerSingleton : MonoBehaviour
{
	[Token(Token = "0x6002BCF")]
	[Address(RVA = "0x1924710", Offset = "0x1924710", VA = "0x1924710")]
	protected ManagerSingleton()
	{
	}
}
[Token(Token = "0x20007B4")]
public abstract class ManagerSingleton<T> : ManagerSingleton where T : MonoBehaviour, new()
{
	[Token(Token = "0x400281E")]
	[FieldOffset(Offset = "0x0")]
	private static T _sInstance;

	[Token(Token = "0x400281F")]
	[FieldOffset(Offset = "0x0")]
	private static object _sLock;

	[Token(Token = "0x4002820")]
	[FieldOffset(Offset = "0x0")]
	private static bool _sApplicationIsQuitting;

	[Token(Token = "0x4002821")]
	[FieldOffset(Offset = "0x0")]
	private static int sCreatedInstances;

	[Token(Token = "0x1700048D")]
	public static bool IsInstantiated
	{
		[Token(Token = "0x6002C3B")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700048E")]
	public static bool IsInstantiating
	{
		[Token(Token = "0x6002C3C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700048F")]
	public static bool Exists
	{
		[Token(Token = "0x6002C3D")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000490")]
	public static T Instance
	{
		[Token(Token = "0x6002C3E")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002C3A")]
	protected ManagerSingleton()
	{
	}

	[Token(Token = "0x6002C3F")]
	protected virtual void Start()
	{
	}

	[Token(Token = "0x6002C40")]
	protected virtual void Awake()
	{
	}

	[Token(Token = "0x6002C41")]
	private static T GetInstance(bool existOnly = false)
	{
		return null;
	}

	[Token(Token = "0x6002C42")]
	[GameObjectUtils.IgnoreWebGLWarning]
	protected virtual void OnApplicationQuit()
	{
	}

	[Token(Token = "0x6002C43")]
	protected virtual void OnDestroy()
	{
	}
}
