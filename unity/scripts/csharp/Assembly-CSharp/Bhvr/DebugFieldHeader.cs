using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr;

[Token(Token = "0x20005C6")]
public class DebugFieldHeader : DebugField
{
	[Token(Token = "0x4002184")]
	[FieldOffset(Offset = "0x40")]
	public Transform FieldsParent;

	[Token(Token = "0x6002140")]
	[Address(RVA = "0x191BE1C", Offset = "0x191BE1C", VA = "0x191BE1C")]
	public DebugFieldHeader()
	{
	}

	[Token(Token = "0x6002141")]
	[Address(RVA = "0x191BE24", Offset = "0x191BE24", VA = "0x191BE24")]
	private void Awake()
	{
	}

	[Token(Token = "0x6002142")]
	[Address(RVA = "0x191BE6C", Offset = "0x191BE6C", VA = "0x191BE6C")]
	public void HeaderClicked()
	{
	}
}
