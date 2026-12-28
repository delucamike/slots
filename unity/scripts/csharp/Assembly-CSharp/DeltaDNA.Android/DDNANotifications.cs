using Il2CppDummyDll;
using UnityEngine;

namespace DeltaDNA.Android;

[Token(Token = "0x2000828")]
internal class DDNANotifications
{
	[Token(Token = "0x40029D3")]
	[FieldOffset(Offset = "0x10")]
	private AndroidJavaClass ddnaNotifications;

	[Token(Token = "0x600302F")]
	[Address(RVA = "0x95F044", Offset = "0x95F044", VA = "0x95F044")]
	public DDNANotifications()
	{
	}

	[Token(Token = "0x6003030")]
	[Address(RVA = "0x95F0BC", Offset = "0x95F0BC", VA = "0x95F0BC")]
	public void MarkUnityLoaded()
	{
	}

	[Token(Token = "0x6003031")]
	[Address(RVA = "0x95F14C", Offset = "0x95F14C", VA = "0x95F14C")]
	public void Register(AndroidJavaObject context, bool secondary)
	{
	}
}
