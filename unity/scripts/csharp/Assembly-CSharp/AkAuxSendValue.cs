using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200097A")]
public class AkAuxSendValue : IDisposable
{
	[Token(Token = "0x400301D")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x400301E")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x170007D1")]
	public ulong listenerID
	{
		[Token(Token = "0x600430A")]
		[Address(RVA = "0x1980114", Offset = "0x1980114", VA = "0x1980114")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004309")]
		[Address(RVA = "0x1980094", Offset = "0x1980094", VA = "0x1980094")]
		set
		{
		}
	}

	[Token(Token = "0x170007D2")]
	public uint auxBusID
	{
		[Token(Token = "0x600430C")]
		[Address(RVA = "0x1980204", Offset = "0x1980204", VA = "0x1980204")]
		get
		{
			return default;
		}
		[Token(Token = "0x600430B")]
		[Address(RVA = "0x1980184", Offset = "0x1980184", VA = "0x1980184")]
		set
		{
		}
	}

	[Token(Token = "0x170007D3")]
	public float fControlValue
	{
		[Token(Token = "0x600430E")]
		[Address(RVA = "0x19802F4", Offset = "0x19802F4", VA = "0x19802F4")]
		get
		{
			return default;
		}
		[Token(Token = "0x600430D")]
		[Address(RVA = "0x1980274", Offset = "0x1980274", VA = "0x1980274")]
		set
		{
		}
	}

	[Token(Token = "0x6004304")]
	[Address(RVA = "0x197F6C0", Offset = "0x197F6C0", VA = "0x197F6C0")]
	internal AkAuxSendValue(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x6004305")]
	[Address(RVA = "0x197FE98", Offset = "0x197FE98", VA = "0x197FE98")]
	internal static IntPtr getCPtr(AkAuxSendValue obj)
	{
		return default;
	}

	[Token(Token = "0x6004306")]
	[Address(RVA = "0x197FEE8", Offset = "0x197FEE8", VA = "0x197FEE8", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x6004307")]
	[Address(RVA = "0x197FF1C", Offset = "0x197FF1C", VA = "0x197FF1C", Slot = "1")]
	~AkAuxSendValue()
	{
	}

	[Token(Token = "0x6004308")]
	[Address(RVA = "0x197FF88", Offset = "0x197FF88", VA = "0x197FF88", Slot = "6")]
	public virtual void Dispose()
	{
	}

	[Token(Token = "0x600430F")]
	[Address(RVA = "0x1980364", Offset = "0x1980364", VA = "0x1980364")]
	public void Set(GameObject listener, uint id, float value)
	{
	}

	[Token(Token = "0x6004310")]
	[Address(RVA = "0x1980444", Offset = "0x1980444", VA = "0x1980444")]
	public bool IsSame(GameObject listener, uint id)
	{
		return default;
	}

	[Token(Token = "0x6004311")]
	[Address(RVA = "0x1980514", Offset = "0x1980514", VA = "0x1980514")]
	public static int GetSizeOf()
	{
		return default;
	}

	[Token(Token = "0x6004312")]
	[Address(RVA = "0x1980578", Offset = "0x1980578", VA = "0x1980578")]
	public AKRESULT SetGameObjectAuxSendValues(GameObject in_gameObjectID, uint in_uNumSendValues)
	{
		return default;
	}

	[Token(Token = "0x6004313")]
	[Address(RVA = "0x1980648", Offset = "0x1980648", VA = "0x1980648")]
	public AKRESULT GetGameObjectAuxSendValues(GameObject in_gameObjectID, ref uint io_ruNumSendValues)
	{
		return default;
	}
}
