using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20007B1")]
public class DestroyOnReboot : MonoBehaviour
{
	[Token(Token = "0x4002817")]
	[FieldOffset(Offset = "0x0")]
	private static List<GameObject> _sGameObjects;

	[Token(Token = "0x6002C16")]
	[Address(RVA = "0x92AEF4", Offset = "0x92AEF4", VA = "0x92AEF4")]
	public DestroyOnReboot()
	{
	}

	[Token(Token = "0x6002C17")]
	[Address(RVA = "0x92AEFC", Offset = "0x92AEFC", VA = "0x92AEFC")]
	public void Awake()
	{
	}

	[Token(Token = "0x6002C18")]
	[Address(RVA = "0x92AF94", Offset = "0x92AF94", VA = "0x92AF94")]
	public static void DeleteAllObjects()
	{
	}
}
