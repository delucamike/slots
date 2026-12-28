using System;
using Il2CppDummyDll;
using UnityEngine;

namespace AK.Wwise;

[Serializable]
[Token(Token = "0x20009EC")]
public class RTPC : BaseType
{
	[Token(Token = "0x60046F6")]
	[Address(RVA = "0x1979E4C", Offset = "0x1979E4C", VA = "0x1979E4C")]
	public RTPC()
	{
	}

	[Token(Token = "0x60046F7")]
	[Address(RVA = "0x1979E54", Offset = "0x1979E54", VA = "0x1979E54")]
	public void SetValue(GameObject gameObject, float value)
	{
	}

	[Token(Token = "0x60046F8")]
	[Address(RVA = "0x1979F0C", Offset = "0x1979F0C", VA = "0x1979F0C")]
	public void SetGlobalValue(float value)
	{
	}
}
