using System;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Serializable]
[Token(Token = "0x200005F")]
public class Price : ISerializationCallbackReceiver
{
	[Token(Token = "0x4000102")]
	[FieldOffset(Offset = "0x10")]
	public decimal value;

	[Token(Token = "0x4000103")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private int[] data;

	[Token(Token = "0x4000104")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private double num;

	[Token(Token = "0x600015B")]
	[Address(RVA = "0x19A8AE0", Offset = "0x19A8AE0", VA = "0x19A8AE0", Slot = "4")]
	public void OnBeforeSerialize()
	{
	}

	[Token(Token = "0x600015C")]
	[Address(RVA = "0x19A8B78", Offset = "0x19A8B78", VA = "0x19A8B78", Slot = "5")]
	public void OnAfterDeserialize()
	{
	}

	[Token(Token = "0x600015D")]
	[Address(RVA = "0x19A8BC8", Offset = "0x19A8BC8", VA = "0x19A8BC8")]
	public Price()
	{
	}
}
