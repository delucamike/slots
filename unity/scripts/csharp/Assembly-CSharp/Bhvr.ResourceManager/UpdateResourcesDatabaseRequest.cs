using System.Collections;
using Il2CppDummyDll;

namespace Bhvr.ResourceManager;

[Token(Token = "0x2000764")]
public sealed class UpdateResourcesDatabaseRequest : IEnumerator
{
	[Token(Token = "0x2000765")]
	public enum StatusCode
	{
		[Token(Token = "0x400270F")]
		None = 0,
		[Token(Token = "0x4002710")]
		AlreadyUpToDate = 1,
		[Token(Token = "0x4002711")]
		Updated = 2,
		[Token(Token = "0x4002712")]
		ErrorFetchingVersionOnServer = 100,
		[Token(Token = "0x4002713")]
		ErrorReadingVersion = 101,
		[Token(Token = "0x4002714")]
		ErrorFetchingDatabaseOnServer = 102,
		[Token(Token = "0x4002715")]
		ErrorReadingDatabase = 103,
		[Token(Token = "0x4002716")]
		VersionMismatch = 104,
		[Token(Token = "0x4002717")]
		IncompatibleNewVersion = 105,
		[Token(Token = "0x4002718")]
		UpdateAvailable = 106
	}

	[Token(Token = "0x17000423")]
	[field: Token(Token = "0x4002709")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848A38", Offset = "0x848A38")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x848A38", Offset = "0x848A38")]
	public int SpecificVersion
	{
		[Token(Token = "0x60029E2")]
		[Address(RVA = "0x1958438", Offset = "0x1958438", VA = "0x1958438")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848B64", Offset = "0x848B64")]
		get
		{
			return default;
		}
		[Token(Token = "0x60029E3")]
		[Address(RVA = "0x195C8DC", Offset = "0x195C8DC", VA = "0x195C8DC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848B74", Offset = "0x848B74")]
		private set
		{
		}
	}

	[Token(Token = "0x17000424")]
	[field: Token(Token = "0x400270A")]
	[field: FieldOffset(Offset = "0x14")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848A74", Offset = "0x848A74")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x848A74", Offset = "0x848A74")]
	public bool OnlyGetVersion
	{
		[Token(Token = "0x60029E4")]
		[Address(RVA = "0x19584F0", Offset = "0x19584F0", VA = "0x19584F0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848B84", Offset = "0x848B84")]
		get
		{
			return default;
		}
		[Token(Token = "0x60029E5")]
		[Address(RVA = "0x195C8E4", Offset = "0x195C8E4", VA = "0x195C8E4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848B94", Offset = "0x848B94")]
		private set
		{
		}
	}

	[Token(Token = "0x17000425")]
	[field: Token(Token = "0x400270B")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848AB0", Offset = "0x848AB0")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x848AB0", Offset = "0x848AB0")]
	public StatusCode Status
	{
		[Token(Token = "0x60029E6")]
		[Address(RVA = "0x195C8F0", Offset = "0x195C8F0", VA = "0x195C8F0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848BA4", Offset = "0x848BA4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60029E7")]
		[Address(RVA = "0x19584E0", Offset = "0x19584E0", VA = "0x19584E0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848BB4", Offset = "0x848BB4")]
		internal set
		{
		}
	}

	[Token(Token = "0x17000426")]
	[field: Token(Token = "0x400270C")]
	[field: FieldOffset(Offset = "0x1C")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848AEC", Offset = "0x848AEC")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x848AEC", Offset = "0x848AEC")]
	public bool IsDone
	{
		[Token(Token = "0x60029E8")]
		[Address(RVA = "0x195C8F8", Offset = "0x195C8F8", VA = "0x195C8F8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848BC4", Offset = "0x848BC4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60029E9")]
		[Address(RVA = "0x1957918", Offset = "0x1957918", VA = "0x1957918")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848BD4", Offset = "0x848BD4")]
		internal set
		{
		}
	}

	[Token(Token = "0x17000427")]
	public bool IsError
	{
		[Token(Token = "0x60029EA")]
		[Address(RVA = "0x195C900", Offset = "0x195C900", VA = "0x195C900")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000428")]
	[field: Token(Token = "0x400270D")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848B28", Offset = "0x848B28")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x848B28", Offset = "0x848B28")]
	public float TotalLoadingTime
	{
		[Token(Token = "0x60029EB")]
		[Address(RVA = "0x195C910", Offset = "0x195C910", VA = "0x195C910")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848BE4", Offset = "0x848BE4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60029EC")]
		[Address(RVA = "0x1957910", Offset = "0x1957910", VA = "0x1957910")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x848BF4", Offset = "0x848BF4")]
		internal set
		{
		}
	}

	[Token(Token = "0x17000429")]
	public object Current
	{
		[Token(Token = "0x60029ED")]
		[Address(RVA = "0x195C918", Offset = "0x195C918", VA = "0x195C918", Slot = "4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60029E1")]
	[Address(RVA = "0x195C840", Offset = "0x195C840", VA = "0x195C840")]
	public UpdateResourcesDatabaseRequest(int specificVersion = -1, bool onlyGetVersion = false)
	{
	}

	[Token(Token = "0x60029EE")]
	[Address(RVA = "0x195C920", Offset = "0x195C920", VA = "0x195C920", Slot = "5")]
	public bool MoveNext()
	{
		return default;
	}

	[Token(Token = "0x60029EF")]
	[Address(RVA = "0x195C930", Offset = "0x195C930", VA = "0x195C930", Slot = "6")]
	public void Reset()
	{
	}
}
