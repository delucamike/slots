using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Store;

namespace AppStoresSupport;

[Serializable]
[Token(Token = "0x200007C")]
public class AppStoreSettings : ScriptableObject
{
	[Token(Token = "0x40001C5")]
	[FieldOffset(Offset = "0x18")]
	public string UnityClientID;

	[Token(Token = "0x40001C6")]
	[FieldOffset(Offset = "0x20")]
	public string UnityClientKey;

	[Token(Token = "0x40001C7")]
	[FieldOffset(Offset = "0x28")]
	public string UnityClientRSAPublicKey;

	[Token(Token = "0x40001C8")]
	[FieldOffset(Offset = "0x30")]
	public AppStoreSetting XiaomiAppStoreSetting;

	[Token(Token = "0x6000319")]
	[Address(RVA = "0xD1C5D0", Offset = "0xD1C5D0", VA = "0xD1C5D0")]
	public AppStoreSettings()
	{
	}

	[Token(Token = "0x600031A")]
	[Address(RVA = "0xD1C684", Offset = "0xD1C684", VA = "0xD1C684")]
	public AppInfo getAppInfo()
	{
		return null;
	}
}
