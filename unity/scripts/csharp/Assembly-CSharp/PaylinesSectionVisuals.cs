using System;
using System.Collections.Generic;
using Bhvr;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200053D")]
public class PaylinesSectionVisuals : SectionVisualsBase
{
	[Serializable]
	[Token(Token = "0x200053E")]
	public class PaylineMatrixData
	{
		[Token(Token = "0x4001EB0")]
		[FieldOffset(Offset = "0x10")]
		public int TotalRows;

		[Token(Token = "0x4001EB1")]
		[FieldOffset(Offset = "0x14")]
		public int TotalReels;

		[Token(Token = "0x4001EB2")]
		[FieldOffset(Offset = "0x18")]
		public Tuple<Color, Sprite>[][] ColorAndSpriteMatrix;

		[Token(Token = "0x6001FD3")]
		[Address(RVA = "0x186C6FC", Offset = "0x186C6FC", VA = "0x186C6FC")]
		public PaylineMatrixData(PatternListPattern pattern, int totalReels, int[] rowsPerReel, int maxRows, PaytableTemplateData template)
		{
		}
	}

	[Token(Token = "0x4001EAB")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x8430D4", Offset = "0x8430D4")]
	private PaylinePattern _referencePattern;

	[Token(Token = "0x4001EAC")]
	[FieldOffset(Offset = "0x58")]
	private List<PaylinePattern> _patternImagesPool;

	[Token(Token = "0x4001EAD")]
	[FieldOffset(Offset = "0x60")]
	private GridLayoutGroup _patternsGrid;

	[Token(Token = "0x4001EAE")]
	[FieldOffset(Offset = "0x68")]
	private int _paylinesToDisplay;

	[Token(Token = "0x4001EAF")]
	private const float _kBottomOffset = 200f;

	[Token(Token = "0x170002D1")]
	private List<PaylinePattern> PatternsPool
	{
		[Token(Token = "0x6001FCC")]
		[Address(RVA = "0x186BC18", Offset = "0x186BC18", VA = "0x186BC18")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170002D2")]
	private GridLayoutGroup PatternsGrid
	{
		[Token(Token = "0x6001FCD")]
		[Address(RVA = "0x186BC8C", Offset = "0x186BC8C", VA = "0x186BC8C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001FCB")]
	[Address(RVA = "0x186BC10", Offset = "0x186BC10", VA = "0x186BC10")]
	public PaylinesSectionVisuals()
	{
	}

	[Token(Token = "0x6001FCE")]
	[Address(RVA = "0x186BD68", Offset = "0x186BD68", VA = "0x186BD68")]
	private PaylinePattern UnpoolPattern()
	{
		return null;
	}

	[Token(Token = "0x6001FCF")]
	[Address(RVA = "0x186BFF8", Offset = "0x186BFF8", VA = "0x186BFF8")]
	private void PoolPattern(PaylinePattern symbol)
	{
	}

	[Token(Token = "0x6001FD0")]
	[Address(RVA = "0x186C040", Offset = "0x186C040", VA = "0x186C040", Slot = "4")]
	public override void UpdateSectionVisuals(SlotPaytableUtility.PaytableSectionData sectionData, TMP_SpriteAsset tmpSpriteAsset)
	{
	}

	[Token(Token = "0x6001FD1")]
	[Address(RVA = "0x186C078", Offset = "0x186C078", VA = "0x186C078", Slot = "5")]
	public override void UpdateVisualsForPaytable(SlotPaytableSection paytableSection, PaytableTemplateData templateData)
	{
	}

	[Token(Token = "0x6001FD2")]
	[Address(RVA = "0x186CAA0", Offset = "0x186CAA0", VA = "0x186CAA0", Slot = "6")]
	public override void HandlePoolRequest()
	{
	}
}
