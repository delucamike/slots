using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20009CF")]
[AttributeAttribute(Name = "DefaultMemberAttribute", RVA = "0x85A790", Offset = "0x85A790")]
public class AkAuxSendArray : IDisposable
{
	[Token(Token = "0x4003222")]
	private const int MAX_COUNT = 4;

	[Token(Token = "0x4003223")]
	[FieldOffset(Offset = "0x10")]
	private readonly int SIZE_OF_AKAUXSENDVALUE;

	[Token(Token = "0x4003224")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Buffer;

	[Token(Token = "0x4003225")]
	[FieldOffset(Offset = "0x20")]
	private int m_Count;

	// C# has no syntax for parameterized property 'Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x170008B3")]
	[Token(Token = "0x6004653")]
	[Address(RVA = "0x197F590", Offset = "0x197F590", VA = "0x197F590")]
	public AkAuxSendValue get_Item(int index)
	{
		return null;
	}

	[Token(Token = "0x170008B4")]
	public bool isFull
	{
		[Token(Token = "0x6004654")]
		[Address(RVA = "0x197F700", Offset = "0x197F700", VA = "0x197F700")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6004652")]
	[Address(RVA = "0x197F4D8", Offset = "0x197F4D8", VA = "0x197F4D8")]
	public AkAuxSendArray()
	{
	}

	[Token(Token = "0x6004655")]
	[Address(RVA = "0x197F76C", Offset = "0x197F76C", VA = "0x197F76C", Slot = "4")]
	public void Dispose()
	{
	}

	[Token(Token = "0x6004656")]
	[Address(RVA = "0x197F800", Offset = "0x197F800", VA = "0x197F800", Slot = "1")]
	~AkAuxSendArray()
	{
	}

	[Token(Token = "0x6004657")]
	[Address(RVA = "0x197F870", Offset = "0x197F870", VA = "0x197F870")]
	public void Reset()
	{
	}

	[Token(Token = "0x6004658")]
	[Address(RVA = "0x197F878", Offset = "0x197F878", VA = "0x197F878")]
	public bool Add(GameObject in_listenerGameObj, uint in_AuxBusID, float in_fValue)
	{
		return default;
	}

	[Token(Token = "0x6004659")]
	[Address(RVA = "0x197F9A0", Offset = "0x197F9A0", VA = "0x197F9A0")]
	public bool Add(uint in_AuxBusID, float in_fValue)
	{
		return default;
	}

	[Token(Token = "0x600465A")]
	[Address(RVA = "0x197FA8C", Offset = "0x197FA8C", VA = "0x197FA8C")]
	public bool Contains(GameObject in_listenerGameObj, uint in_AuxBusID)
	{
		return default;
	}

	[Token(Token = "0x600465B")]
	[Address(RVA = "0x197FBE4", Offset = "0x197FBE4", VA = "0x197FBE4")]
	public bool Contains(uint in_AuxBusID)
	{
		return default;
	}

	[Token(Token = "0x600465C")]
	[Address(RVA = "0x197FCF0", Offset = "0x197FCF0", VA = "0x197FCF0")]
	public AKRESULT SetValues(GameObject gameObject)
	{
		return default;
	}

	[Token(Token = "0x600465D")]
	[Address(RVA = "0x197FDB0", Offset = "0x197FDB0", VA = "0x197FDB0")]
	public AKRESULT GetValues(GameObject gameObject)
	{
		return default;
	}

	[Token(Token = "0x600465E")]
	[Address(RVA = "0x197FE88", Offset = "0x197FE88", VA = "0x197FE88")]
	public IntPtr GetBuffer()
	{
		return default;
	}

	[Token(Token = "0x600465F")]
	[Address(RVA = "0x197FE90", Offset = "0x197FE90", VA = "0x197FE90")]
	public int Count()
	{
		return default;
	}

	[Token(Token = "0x6004660")]
	[Address(RVA = "0x197F67C", Offset = "0x197F67C", VA = "0x197F67C")]
	private IntPtr GetObjectPtr(int index)
	{
		return default;
	}
}
