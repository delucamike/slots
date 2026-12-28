using Il2CppDummyDll;
using UnityEngine;

namespace DeltaDNA;

[Token(Token = "0x2000817")]
public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
	[Token(Token = "0x400298F")]
	[FieldOffset(Offset = "0x0")]
	private static T _instance;

	[Token(Token = "0x4002990")]
	[FieldOffset(Offset = "0x0")]
	private static object _lock;

	[Token(Token = "0x4002991")]
	[FieldOffset(Offset = "0x0")]
	private static bool applicationIsQuitting;

	[Token(Token = "0x1700051B")]
	public static T Instance
	{
		[Token(Token = "0x6002F9F")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002F9E")]
	public Singleton()
	{
	}

	[Token(Token = "0x6002FA0")]
	public virtual void OnDestroy()
	{
	}
}
