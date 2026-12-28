using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

namespace IGT.Gemini.LogicFramework.BetDataObjects;

[Token(Token = "0x20008AB")]
public abstract class BetDataBase
{
	[Token(Token = "0x4002BF2")]
	[FieldOffset(Offset = "0x10")]
	protected bool PlaceBonusBetNextTime;

	[Token(Token = "0x4002BF7")]
	[FieldOffset(Offset = "0x24")]
	private uint currentItemsBet;

	[Token(Token = "0x4002BF8")]
	[FieldOffset(Offset = "0x28")]
	private ulong currentBetPer;

	[Token(Token = "0x4002BF9")]
	[FieldOffset(Offset = "0x30")]
	private ulong currentBonusBet;

	[Token(Token = "0x17000612")]
	[field: Token(Token = "0x4002BF3")]
	[field: FieldOffset(Offset = "0x11")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8552E4", Offset = "0x8552E4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8552E4", Offset = "0x8552E4")]
	public bool StartGame
	{
		[Token(Token = "0x6003494")]
		[Address(RVA = "0x8F8184", Offset = "0x8F8184", VA = "0x8F8184")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8553D4", Offset = "0x8553D4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003495")]
		[Address(RVA = "0x8F818C", Offset = "0x8F818C", VA = "0x8F818C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8553E4", Offset = "0x8553E4")]
		protected set
		{
		}
	}

	[Token(Token = "0x17000613")]
	public virtual string BetItemName
	{
		[Token(Token = "0x6003496")]
		[Address(RVA = "0x8F8198", Offset = "0x8F8198", VA = "0x8F8198", Slot = "4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000614")]
	[field: Token(Token = "0x4002BF4")]
	[field: FieldOffset(Offset = "0x14")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855320", Offset = "0x855320")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x855320", Offset = "0x855320")]
	public uint MaxItems
	{
		[Token(Token = "0x6003497")]
		[Address(RVA = "0x8F81E0", Offset = "0x8F81E0", VA = "0x8F81E0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8553F4", Offset = "0x8553F4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003498")]
		[Address(RVA = "0x8F81E8", Offset = "0x8F81E8", VA = "0x8F81E8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855404", Offset = "0x855404")]
		set
		{
		}
	}

	[Token(Token = "0x17000615")]
	[field: Token(Token = "0x4002BF5")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85535C", Offset = "0x85535C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85535C", Offset = "0x85535C")]
	public ulong MaxBetPer
	{
		[Token(Token = "0x6003499")]
		[Address(RVA = "0x8F81F0", Offset = "0x8F81F0", VA = "0x8F81F0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855414", Offset = "0x855414")]
		get
		{
			return default;
		}
		[Token(Token = "0x600349A")]
		[Address(RVA = "0x8F81F8", Offset = "0x8F81F8", VA = "0x8F81F8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855424", Offset = "0x855424")]
		set
		{
		}
	}

	[Token(Token = "0x17000616")]
	[field: Token(Token = "0x4002BF6")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855398", Offset = "0x855398")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x855398", Offset = "0x855398")]
	public uint ConfiguredBonusBet
	{
		[Token(Token = "0x600349B")]
		[Address(RVA = "0x8F8200", Offset = "0x8F8200", VA = "0x8F8200")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855434", Offset = "0x855434")]
		get
		{
			return default;
		}
		[Token(Token = "0x600349C")]
		[Address(RVA = "0x8F8208", Offset = "0x8F8208", VA = "0x8F8208")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855444", Offset = "0x855444")]
		set
		{
		}
	}

	[Token(Token = "0x17000617")]
	public uint CurrentItemsBet
	{
		[Token(Token = "0x600349D")]
		[Address(RVA = "0x8F8210", Offset = "0x8F8210", VA = "0x8F8210")]
		get
		{
			return default;
		}
		[Token(Token = "0x600349E")]
		[Address(RVA = "0x8F8218", Offset = "0x8F8218", VA = "0x8F8218")]
		set
		{
		}
	}

	[Token(Token = "0x17000618")]
	public ulong CurrentBetPer
	{
		[Token(Token = "0x600349F")]
		[Address(RVA = "0x8F82CC", Offset = "0x8F82CC", VA = "0x8F82CC")]
		get
		{
			return default;
		}
		[Token(Token = "0x60034A0")]
		[Address(RVA = "0x8F82D4", Offset = "0x8F82D4", VA = "0x8F82D4")]
		set
		{
		}
	}

	[Token(Token = "0x17000619")]
	public ulong CurrentBonusBet
	{
		[Token(Token = "0x60034A1")]
		[Address(RVA = "0x8F82F4", Offset = "0x8F82F4", VA = "0x8F82F4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60034A2")]
		[Address(RVA = "0x8F82FC", Offset = "0x8F82FC", VA = "0x8F82FC")]
		set
		{
		}
	}

	[Token(Token = "0x1700061A")]
	protected ulong MaxBet
	{
		[Token(Token = "0x60034A3")]
		[Address(RVA = "0x8F833C", Offset = "0x8F833C", VA = "0x8F833C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700061B")]
	public bool IsMaxBet
	{
		[Token(Token = "0x60034A4")]
		[Address(RVA = "0x8F8354", Offset = "0x8F8354", VA = "0x8F8354")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700061C")]
	public ulong Total
	{
		[Token(Token = "0x60034A5")]
		[Address(RVA = "0x8F837C", Offset = "0x8F837C", VA = "0x8F837C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6003493")]
	[Address(RVA = "0x8F817C", Offset = "0x8F817C", VA = "0x8F817C")]
	protected BetDataBase()
	{
	}

	[Token(Token = "0x60034A6")]
	[Address(RVA = "0x8F8390", Offset = "0x8F8390", VA = "0x8F8390")]
	public void BetMax()
	{
	}

	[Token(Token = "0x60034A7")]
	[Address(RVA = "0x8F841C", Offset = "0x8F841C", VA = "0x8F841C", Slot = "5")]
	public virtual void IncrementBet()
	{
	}

	[Token(Token = "0x60034A8")]
	[Address(RVA = "0x8F8234", Offset = "0x8F8234", VA = "0x8F8234")]
	private void UpdateBonusBet()
	{
	}

	[Token(Token = "0x60034A9")]
	public abstract BetDefinitionList GetBetDefinitionList();
}
