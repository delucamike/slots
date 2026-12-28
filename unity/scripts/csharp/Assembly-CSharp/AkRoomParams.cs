using System;
using Il2CppDummyDll;

[Token(Token = "0x20009BC")]
public class AkRoomParams : IDisposable
{
	[Token(Token = "0x40031FB")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x40031FC")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x17000885")]
	public AkVector Up
	{
		[Token(Token = "0x6004588")]
		[Address(RVA = "0xB44938", Offset = "0xB44938", VA = "0xB44938")]
		get
		{
			return null;
		}
		[Token(Token = "0x6004587")]
		[Address(RVA = "0xB4589C", Offset = "0xB4589C", VA = "0xB4589C")]
		set
		{
		}
	}

	[Token(Token = "0x17000886")]
	public AkVector Front
	{
		[Token(Token = "0x600458A")]
		[Address(RVA = "0xB449F0", Offset = "0xB449F0", VA = "0xB449F0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6004589")]
		[Address(RVA = "0xB45A6C", Offset = "0xB45A6C", VA = "0xB45A6C")]
		set
		{
		}
	}

	[Token(Token = "0x17000887")]
	public uint ReverbAuxBus
	{
		[Token(Token = "0x600458C")]
		[Address(RVA = "0xB45CE4", Offset = "0xB45CE4", VA = "0xB45CE4")]
		get
		{
			return default;
		}
		[Token(Token = "0x600458B")]
		[Address(RVA = "0xB44AA8", Offset = "0xB44AA8", VA = "0xB44AA8")]
		set
		{
		}
	}

	[Token(Token = "0x17000888")]
	public float ReverbLevel
	{
		[Token(Token = "0x600458E")]
		[Address(RVA = "0xB45E8C", Offset = "0xB45E8C", VA = "0xB45E8C")]
		get
		{
			return default;
		}
		[Token(Token = "0x600458D")]
		[Address(RVA = "0xB44B20", Offset = "0xB44B20", VA = "0xB44B20")]
		set
		{
		}
	}

	[Token(Token = "0x17000889")]
	public float WallOcclusion
	{
		[Token(Token = "0x6004590")]
		[Address(RVA = "0xB46034", Offset = "0xB46034", VA = "0xB46034")]
		get
		{
			return default;
		}
		[Token(Token = "0x600458F")]
		[Address(RVA = "0xB44B98", Offset = "0xB44B98", VA = "0xB44B98")]
		set
		{
		}
	}

	[Token(Token = "0x1700088A")]
	public int Priority
	{
		[Token(Token = "0x6004592")]
		[Address(RVA = "0xB46254", Offset = "0xB46254", VA = "0xB46254")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004591")]
		[Address(RVA = "0xB46134", Offset = "0xB46134", VA = "0xB46134")]
		set
		{
		}
	}

	[Token(Token = "0x1700088B")]
	public float RoomGameObj_AuxSendLevelToSelf
	{
		[Token(Token = "0x6004594")]
		[Address(RVA = "0xB46474", Offset = "0xB46474", VA = "0xB46474")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004593")]
		[Address(RVA = "0xB46354", Offset = "0xB46354", VA = "0xB46354")]
		set
		{
		}
	}

	[Token(Token = "0x1700088C")]
	public bool RoomGameObj_KeepRegistered
	{
		[Token(Token = "0x6004596")]
		[Address(RVA = "0xB46694", Offset = "0xB46694", VA = "0xB46694")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004595")]
		[Address(RVA = "0xB46574", Offset = "0xB46574", VA = "0xB46574")]
		set
		{
		}
	}

	[Token(Token = "0x6004581")]
	[Address(RVA = "0xB45548", Offset = "0xB45548", VA = "0xB45548")]
	internal AkRoomParams(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x6004582")]
	[Address(RVA = "0xB448B8", Offset = "0xB448B8", VA = "0xB448B8")]
	public AkRoomParams()
	{
	}

	[Token(Token = "0x6004583")]
	[Address(RVA = "0xB45610", Offset = "0xB45610", VA = "0xB45610")]
	internal static IntPtr getCPtr(AkRoomParams obj)
	{
		return default;
	}

	[Token(Token = "0x6004584")]
	[Address(RVA = "0xB45660", Offset = "0xB45660", VA = "0xB45660", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x6004585")]
	[Address(RVA = "0xB45694", Offset = "0xB45694", VA = "0xB45694", Slot = "1")]
	~AkRoomParams()
	{
	}

	[Token(Token = "0x6004586")]
	[Address(RVA = "0xB45700", Offset = "0xB45700", VA = "0xB45700", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
