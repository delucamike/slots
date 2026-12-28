using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004E8")]
public class RequestPermissionCallback : AndroidJavaProxy
{
	[Token(Token = "0x4001DE7")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x841D74", Offset = "0x841D74")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x841D74", Offset = "0x841D74")]
	private Action<Dictionary<string, int>> m_OnRequestCompletedAction;

	[Token(Token = "0x140000D2")]
	private event Action<Dictionary<string, int>> OnRequestCompletedAction
	{
		[Token(Token = "0x6001E90")]
		[Address(RVA = "0xA22FB8", Offset = "0xA22FB8", VA = "0xA22FB8")]
		add
		{
		}
		[Token(Token = "0x6001E91")]
		[Address(RVA = "0xA230A0", Offset = "0xA230A0", VA = "0xA230A0")]
		remove
		{
		}
	}

	[Token(Token = "0x6001E8F")]
	[Address(RVA = "0xA22F2C", Offset = "0xA22F2C", VA = "0xA22F2C")]
	public RequestPermissionCallback(Action<Dictionary<string, int>> onRequestGranted)
	{
	}

	[Token(Token = "0x6001E92")]
	[Address(RVA = "0xA23188", Offset = "0xA23188", VA = "0xA23188")]
	public void OnRequestCompleted(string permissions)
	{
	}
}
