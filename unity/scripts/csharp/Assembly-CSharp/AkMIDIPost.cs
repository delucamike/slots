using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20009A3")]
public class AkMIDIPost : AkMIDIEvent
{
	[Token(Token = "0x400310F")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr swigCPtr;

	[Token(Token = "0x17000848")]
	public uint uOffset
	{
		[Token(Token = "0x600449C")]
		[Address(RVA = "0xB33068", Offset = "0xB33068", VA = "0xB33068")]
		get
		{
			return default;
		}
		[Token(Token = "0x600449B")]
		[Address(RVA = "0xB32F48", Offset = "0xB32F48", VA = "0xB32F48")]
		set
		{
		}
	}

	[Token(Token = "0x6004495")]
	[Address(RVA = "0xB32A3C", Offset = "0xB32A3C", VA = "0xB32A3C")]
	internal AkMIDIPost(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x6004496")]
	[Address(RVA = "0xB32B64", Offset = "0xB32B64", VA = "0xB32B64")]
	public AkMIDIPost()
	{
	}

	[Token(Token = "0x6004497")]
	[Address(RVA = "0xB32C5C", Offset = "0xB32C5C", VA = "0xB32C5C")]
	internal static IntPtr getCPtr(AkMIDIPost obj)
	{
		return default;
	}

	[Token(Token = "0x6004498")]
	[Address(RVA = "0xB32CAC", Offset = "0xB32CAC", VA = "0xB32CAC", Slot = "5")]
	internal override void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x6004499")]
	[Address(RVA = "0xB32D34", Offset = "0xB32D34", VA = "0xB32D34", Slot = "1")]
	~AkMIDIPost()
	{
	}

	[Token(Token = "0x600449A")]
	[Address(RVA = "0xB32DA0", Offset = "0xB32DA0", VA = "0xB32DA0", Slot = "6")]
	public override void Dispose()
	{
	}

	[Token(Token = "0x600449D")]
	[Address(RVA = "0xB33168", Offset = "0xB33168", VA = "0xB33168")]
	public AKRESULT PostOnEvent(uint in_eventID, GameObject in_gameObjectID, uint in_uNumPosts)
	{
		return default;
	}

	[Token(Token = "0x600449E")]
	[Address(RVA = "0xB333E4", Offset = "0xB333E4", VA = "0xB333E4")]
	public void Clone(AkMIDIPost other)
	{
	}

	[Token(Token = "0x600449F")]
	[Address(RVA = "0xB33538", Offset = "0xB33538", VA = "0xB33538")]
	public static int GetSizeOf()
	{
		return default;
	}
}
