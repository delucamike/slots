using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000549")]
public class SymbolsSectionVisuals : SectionVisualsBase
{
	[Token(Token = "0x4001EEF")]
	[FieldOffset(Offset = "0x50")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x843510", Offset = "0x843510")]
	[SerializeField]
	private SymbolsSectionLine _normalSymbolsLineReference;

	[Token(Token = "0x4001EF0")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private SymbolsSectionLine _tallSymbolsLineReference;

	[Token(Token = "0x4001EF1")]
	[FieldOffset(Offset = "0x60")]
	private List<SymbolsSectionLine> _symbolLinePool;

	[Token(Token = "0x4001EF2")]
	[FieldOffset(Offset = "0x68")]
	private RectTransform _normalGridRect;

	[Token(Token = "0x4001EF3")]
	[FieldOffset(Offset = "0x70")]
	private RectTransform _tallGridRect;

	[Token(Token = "0x4001EF4")]
	[FieldOffset(Offset = "0x78")]
	private SymbolsSectionLine[] _currentSymbolLines;

	[Token(Token = "0x4001EF5")]
	private const string kSymbolPayoutFormat = "<color=#FEE682>{0}-</color> {1}";

	[Token(Token = "0x170002DC")]
	private List<SymbolsSectionLine> SymbolLinePool
	{
		[Token(Token = "0x6001FF7")]
		[Address(RVA = "0xA4EA18", Offset = "0xA4EA18", VA = "0xA4EA18")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170002DD")]
	private RectTransform NormalGridRect
	{
		[Token(Token = "0x6001FF8")]
		[Address(RVA = "0xA4EA8C", Offset = "0xA4EA8C", VA = "0xA4EA8C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170002DE")]
	private RectTransform TallGridRect
	{
		[Token(Token = "0x6001FF9")]
		[Address(RVA = "0xA4EB54", Offset = "0xA4EB54", VA = "0xA4EB54")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001FF6")]
	[Address(RVA = "0xA4EA10", Offset = "0xA4EA10", VA = "0xA4EA10")]
	public SymbolsSectionVisuals()
	{
	}

	[Token(Token = "0x6001FFA")]
	[Address(RVA = "0xA4EC1C", Offset = "0xA4EC1C", VA = "0xA4EC1C", Slot = "5")]
	public override void UpdateVisualsForPaytable(SlotPaytableSection paytableSection, PaytableTemplateData templateData)
	{
	}

	[Token(Token = "0x6001FFB")]
	[Address(RVA = "0xA4F61C", Offset = "0xA4F61C", VA = "0xA4F61C")]
	private SymbolsSectionLine UnpoolSymbolLine(bool isTall)
	{
		return null;
	}

	[Token(Token = "0x6001FFC")]
	[Address(RVA = "0xA4F8E0", Offset = "0xA4F8E0", VA = "0xA4F8E0")]
	private void PoolSymbolLine(SymbolsSectionLine symbolLine)
	{
	}

	[Token(Token = "0x6001FFD")]
	[Address(RVA = "0xA4F940", Offset = "0xA4F940", VA = "0xA4F940", Slot = "6")]
	public override void HandlePoolRequest()
	{
	}
}
