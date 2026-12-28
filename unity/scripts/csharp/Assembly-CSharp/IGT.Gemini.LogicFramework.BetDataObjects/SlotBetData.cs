using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

namespace IGT.Gemini.LogicFramework.BetDataObjects;

[Token(Token = "0x20008B0")]
public class SlotBetData : BetDataBase
{
	[Token(Token = "0x17000620")]
	[field: Token(Token = "0x4002BFD")]
	[field: FieldOffset(Offset = "0x38")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85550C", Offset = "0x85550C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85550C", Offset = "0x85550C")]
	private List<string> LinePatternNames
	{
		[Token(Token = "0x60034BB")]
		[Address(RVA = "0x8F8A74", Offset = "0x8F8A74", VA = "0x8F8A74")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8555C0", Offset = "0x8555C0")]
		get
		{
			return null;
		}
		[Token(Token = "0x60034BC")]
		[Address(RVA = "0x8F8A7C", Offset = "0x8F8A7C", VA = "0x8F8A7C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8555D0", Offset = "0x8555D0")]
		set
		{
		}
	}

	[Token(Token = "0x17000621")]
	[field: Token(Token = "0x4002BFE")]
	[field: FieldOffset(Offset = "0x40")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855548", Offset = "0x855548")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x855548", Offset = "0x855548")]
	private List<string> ScatterPatternNames
	{
		[Token(Token = "0x60034BD")]
		[Address(RVA = "0x8F8A84", Offset = "0x8F8A84", VA = "0x8F8A84")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8555E0", Offset = "0x8555E0")]
		get
		{
			return null;
		}
		[Token(Token = "0x60034BE")]
		[Address(RVA = "0x8F8A8C", Offset = "0x8F8A8C", VA = "0x8F8A8C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8555F0", Offset = "0x8555F0")]
		set
		{
		}
	}

	[Token(Token = "0x17000622")]
	[field: Token(Token = "0x4002BFF")]
	[field: FieldOffset(Offset = "0x48")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855584", Offset = "0x855584")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x855584", Offset = "0x855584")]
	private List<string> MultiwayPatternNames
	{
		[Token(Token = "0x60034BF")]
		[Address(RVA = "0x8F8A94", Offset = "0x8F8A94", VA = "0x8F8A94")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855600", Offset = "0x855600")]
		get
		{
			return null;
		}
		[Token(Token = "0x60034C0")]
		[Address(RVA = "0x8F8A9C", Offset = "0x8F8A9C", VA = "0x8F8A9C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855610", Offset = "0x855610")]
		set
		{
		}
	}

	[Token(Token = "0x60034BA")]
	[Address(RVA = "0x8F8544", Offset = "0x8F8544", VA = "0x8F8544")]
	public SlotBetData(SlotPaytableSection slotPaytableSection, uint maxItems, ulong maxBetPerItem, uint bonusBet)
	{
	}

	[Token(Token = "0x60034C1")]
	[Address(RVA = "0x8F859C", Offset = "0x8F859C", VA = "0x8F859C")]
	private void Initialize(SlotPaytableSection slotPaytableSection, uint maxItems, ulong maxBetPerItem, uint bonusBet)
	{
	}

	[Token(Token = "0x60034C2")]
	[Address(RVA = "0x8F8AA4", Offset = "0x8F8AA4", VA = "0x8F8AA4", Slot = "6")]
	public override BetDefinitionList GetBetDefinitionList()
	{
		return null;
	}
}
