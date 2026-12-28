using System.Collections;
using Il2CppDummyDll;

namespace Bhvr.ResourceManager;

[Token(Token = "0x2000766")]
public sealed class DownloadResourcesRequest : IEnumerator
{
	[Token(Token = "0x400271A")]
	[FieldOffset(Offset = "0x14")]
	private float _progression;

	[Token(Token = "0x400271B")]
	[FieldOffset(Offset = "0x18")]
	private long _cachedSize;

	[Token(Token = "0x1700042A")]
	[field: Token(Token = "0x4002719")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848C04", Offset = "0x848C04")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x848C04", Offset = "0x848C04")]
	public float TotalLoadingTime
	{
		[Token(Token = "0x60029F1")]
		[Address(RVA = "0x1929A08", Offset = "0x1929A08", VA = "0x1929A08")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848D30", Offset = "0x848D30")]
		get
		{
			return default;
		}
		[Token(Token = "0x60029F2")]
		[Address(RVA = "0x1929A10", Offset = "0x1929A10", VA = "0x1929A10")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848D40", Offset = "0x848D40")]
		internal set
		{
		}
	}

	[Token(Token = "0x1700042B")]
	public float Progression
	{
		[Token(Token = "0x60029F3")]
		[Address(RVA = "0x1929A18", Offset = "0x1929A18", VA = "0x1929A18")]
		get
		{
			return default;
		}
		[Token(Token = "0x60029F4")]
		[Address(RVA = "0x1929A20", Offset = "0x1929A20", VA = "0x1929A20")]
		internal set
		{
		}
	}

	[Token(Token = "0x1700042C")]
	public long CachedSize
	{
		[Token(Token = "0x60029F5")]
		[Address(RVA = "0x1929AB4", Offset = "0x1929AB4", VA = "0x1929AB4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60029F6")]
		[Address(RVA = "0x1929ABC", Offset = "0x1929ABC", VA = "0x1929ABC")]
		internal set
		{
		}
	}

	[Token(Token = "0x1700042D")]
	[field: Token(Token = "0x400271C")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848C40", Offset = "0x848C40")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x848C40", Offset = "0x848C40")]
	public long InitialUnCachedSize
	{
		[Token(Token = "0x60029F7")]
		[Address(RVA = "0x1929B14", Offset = "0x1929B14", VA = "0x1929B14")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848D50", Offset = "0x848D50")]
		get
		{
			return default;
		}
		[Token(Token = "0x60029F8")]
		[Address(RVA = "0x1929B1C", Offset = "0x1929B1C", VA = "0x1929B1C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848D60", Offset = "0x848D60")]
		internal set
		{
		}
	}

	[Token(Token = "0x1700042E")]
	[field: Token(Token = "0x400271D")]
	[field: FieldOffset(Offset = "0x28")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848C7C", Offset = "0x848C7C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x848C7C", Offset = "0x848C7C")]
	public bool IsDone
	{
		[Token(Token = "0x60029F9")]
		[Address(RVA = "0x1929B24", Offset = "0x1929B24", VA = "0x1929B24")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848D70", Offset = "0x848D70")]
		get
		{
			return default;
		}
		[Token(Token = "0x60029FA")]
		[Address(RVA = "0x1929B2C", Offset = "0x1929B2C", VA = "0x1929B2C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848D80", Offset = "0x848D80")]
		internal set
		{
		}
	}

	[Token(Token = "0x1700042F")]
	[field: Token(Token = "0x400271E")]
	[field: FieldOffset(Offset = "0x29")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848CB8", Offset = "0x848CB8")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x848CB8", Offset = "0x848CB8")]
	public bool IsError
	{
		[Token(Token = "0x60029FB")]
		[Address(RVA = "0x1929B38", Offset = "0x1929B38", VA = "0x1929B38")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848D90", Offset = "0x848D90")]
		get
		{
			return default;
		}
		[Token(Token = "0x60029FC")]
		[Address(RVA = "0x1929B40", Offset = "0x1929B40", VA = "0x1929B40")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848DA0", Offset = "0x848DA0")]
		internal set
		{
		}
	}

	[Token(Token = "0x17000430")]
	[field: Token(Token = "0x400271F")]
	[field: FieldOffset(Offset = "0x30")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848CF4", Offset = "0x848CF4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x848CF4", Offset = "0x848CF4")]
	public string Error
	{
		[Token(Token = "0x60029FD")]
		[Address(RVA = "0x1929B4C", Offset = "0x1929B4C", VA = "0x1929B4C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848DB0", Offset = "0x848DB0")]
		get
		{
			return null;
		}
		[Token(Token = "0x60029FE")]
		[Address(RVA = "0x1929B54", Offset = "0x1929B54", VA = "0x1929B54")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848DC0", Offset = "0x848DC0")]
		internal set
		{
		}
	}

	[Token(Token = "0x17000431")]
	public object Current
	{
		[Token(Token = "0x60029FF")]
		[Address(RVA = "0x1929B5C", Offset = "0x1929B5C", VA = "0x1929B5C", Slot = "4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60029F0")]
	[Address(RVA = "0x1929A00", Offset = "0x1929A00", VA = "0x1929A00")]
	public DownloadResourcesRequest()
	{
	}

	[Token(Token = "0x6002A00")]
	[Address(RVA = "0x1929B64", Offset = "0x1929B64", VA = "0x1929B64", Slot = "5")]
	public bool MoveNext()
	{
		return default;
	}

	[Token(Token = "0x6002A01")]
	[Address(RVA = "0x1929B74", Offset = "0x1929B74", VA = "0x1929B74", Slot = "6")]
	public void Reset()
	{
	}
}
