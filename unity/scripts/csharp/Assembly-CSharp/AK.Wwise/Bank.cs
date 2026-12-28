using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace AK.Wwise;

[Serializable]
[Token(Token = "0x20009F1")]
public class Bank : BaseType
{
	[Token(Token = "0x4003267")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	public string name;

	[Token(Token = "0x6004700")]
	[Address(RVA = "0x197903C", Offset = "0x197903C", VA = "0x197903C")]
	public Bank()
	{
	}

	[Token(Token = "0x6004701")]
	[Address(RVA = "0x1979044", Offset = "0x1979044", VA = "0x1979044")]
	public void Load(bool decodeBank = false, bool saveDecodedBank = false)
	{
	}

	[Token(Token = "0x6004702")]
	[Address(RVA = "0x19792EC", Offset = "0x19792EC", VA = "0x19792EC")]
	public void LoadAsync([Optional] AkCallbackManager.BankCallback callback)
	{
	}

	[Token(Token = "0x6004703")]
	[Address(RVA = "0x1979550", Offset = "0x1979550", VA = "0x1979550")]
	public void Unload()
	{
	}

	[Token(Token = "0x6004704")]
	[Address(RVA = "0x197974C", Offset = "0x197974C", VA = "0x197974C", Slot = "4")]
	public override bool IsValid()
	{
		return default;
	}
}
