using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000541")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x8433C0", Offset = "0x8433C0")]
public class SlotPaytableUtility : BasePanel
{
	[Token(Token = "0x2000542")]
	public enum PaytableSectionType
	{
		[Token(Token = "0x4001ED5")]
		Features = 0,
		[Token(Token = "0x4001ED6")]
		FreeGame = 1,
		[Token(Token = "0x4001ED7")]
		Intro = 5,
		[Token(Token = "0x4001ED8")]
		Paylines = 2,
		[Token(Token = "0x4001ED9")]
		Symbols = 3,
		[Token(Token = "0x4001EDA")]
		Unique = 4
	}

	[Serializable]
	[Token(Token = "0x2000543")]
	public class PaytableSectionData
	{
		[Serializable]
		[Token(Token = "0x2000544")]
		public class CommonSectionAttributes
		{
			[Token(Token = "0x4001EE2")]
			[FieldOffset(Offset = "0x10")]
			public string TitleID;

			[Token(Token = "0x4001EE3")]
			[FieldOffset(Offset = "0x18")]
			public string DescriptionID;

			[Token(Token = "0x4001EE4")]
			[FieldOffset(Offset = "0x20")]
			public Sprite ImageSprite;

			[Token(Token = "0x6001FEB")]
			[Address(RVA = "0xA7DEFC", Offset = "0xA7DEFC", VA = "0xA7DEFC")]
			public CommonSectionAttributes()
			{
			}
		}

		[Serializable]
		[Token(Token = "0x2000545")]
		public class SymbolData
		{
			[Serializable]
			[Token(Token = "0x2000546")]
			public class ExplicitPayoutData
			{
				[Token(Token = "0x4001EE8")]
				[FieldOffset(Offset = "0x10")]
				public int SymbolAmount;

				[Token(Token = "0x4001EE9")]
				[FieldOffset(Offset = "0x14")]
				public int SymbolPayout;

				[Token(Token = "0x6001FED")]
				[Address(RVA = "0xA7E010", Offset = "0xA7E010", VA = "0xA7E010")]
				public ExplicitPayoutData()
				{
				}
			}

			[Token(Token = "0x4001EE5")]
			[FieldOffset(Offset = "0x10")]
			public CommonSectionAttributes SymbolAttributes;

			[Token(Token = "0x4001EE6")]
			[FieldOffset(Offset = "0x18")]
			public bool SetExplicitPayouts;

			[Token(Token = "0x4001EE7")]
			[FieldOffset(Offset = "0x20")]
			public List<ExplicitPayoutData> PayoutPerAmount;

			[Token(Token = "0x6001FEC")]
			[Address(RVA = "0xA7DF84", Offset = "0xA7DF84", VA = "0xA7DF84")]
			public SymbolData()
			{
			}
		}

		[Serializable]
		[Token(Token = "0x2000547")]
		public class SymbolLineData
		{
			[Token(Token = "0x4001EEA")]
			[FieldOffset(Offset = "0x10")]
			public bool UseTallImages;

			[Token(Token = "0x4001EEB")]
			[FieldOffset(Offset = "0x18")]
			public List<SymbolData> SymbolsData;

			[Token(Token = "0x6001FEE")]
			[Address(RVA = "0xA7E018", Offset = "0xA7E018", VA = "0xA7E018")]
			public SymbolLineData()
			{
			}
		}

		[Token(Token = "0x4001EDB")]
		[FieldOffset(Offset = "0x10")]
		public PaytableSectionType SectionType;

		[Token(Token = "0x4001EDC")]
		[FieldOffset(Offset = "0x18")]
		public CommonSectionAttributes Data;

		[Token(Token = "0x4001EDD")]
		[FieldOffset(Offset = "0x20")]
		public List<CommonSectionAttributes> Items;

		[Token(Token = "0x4001EDE")]
		[FieldOffset(Offset = "0x28")]
		public bool UseSideImagesLayout;

		[Token(Token = "0x4001EDF")]
		[FieldOffset(Offset = "0x30")]
		public List<SymbolLineData> SymbolLines;

		[Token(Token = "0x4001EE0")]
		[FieldOffset(Offset = "0x38")]
		public string SubtitleID;

		[Token(Token = "0x4001EE1")]
		[FieldOffset(Offset = "0x40")]
		public int TotalPaylines;

		[Token(Token = "0x6001FEA")]
		[Address(RVA = "0xA7DE18", Offset = "0xA7DE18", VA = "0xA7DE18")]
		public PaytableSectionData()
		{
		}
	}

	[Token(Token = "0x4001EC6")]
	[FieldOffset(Offset = "0xA8")]
	[HideInInspector]
	public string PaytableTitleID;

	[Token(Token = "0x4001EC7")]
	[FieldOffset(Offset = "0xB0")]
	[HideInInspector]
	public PaytableSectionData IntroSection;

	[Token(Token = "0x4001EC8")]
	[FieldOffset(Offset = "0xB8")]
	[HideInInspector]
	public TMP_SpriteAsset TMPSpriteAsset;

	[Token(Token = "0x4001EC9")]
	[FieldOffset(Offset = "0xC0")]
	[HideInInspector]
	public List<PaytableSectionData> Sections;

	[Token(Token = "0x4001ECA")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private PaytableTemplateData _paytableTemplateData;

	[Token(Token = "0x4001ECB")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private RectTransform _scrollContent;

	[Token(Token = "0x4001ECC")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private Text _titleLabel;

	[Token(Token = "0x4001ECD")]
	[FieldOffset(Offset = "0xE0")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4001ECE")]
	[FieldOffset(Offset = "0xE8")]
	private RectTransform _paytableRect;

	[Token(Token = "0x4001ED0")]
	[FieldOffset(Offset = "0xF0")]
	private Transform _defaultParent;

	[Token(Token = "0x4001ED1")]
	[FieldOffset(Offset = "0xF8")]
	private SpinController _referenceSpinController;

	[Token(Token = "0x4001ED2")]
	[FieldOffset(Offset = "0x100")]
	private List<SectionVisualsBase> _paytableSections;

	[Token(Token = "0x4001ED3")]
	[FieldOffset(Offset = "0x4")]
	private static readonly Vector2 _sDefaultSectionAnchor;

	[Token(Token = "0x170002D7")]
	private SlotMachine CurrentSlotMachine
	{
		[Token(Token = "0x6001FE0")]
		[Address(RVA = "0x189C314", Offset = "0x189C314", VA = "0x189C314")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170002D8")]
	public RectTransform PaytableRect
	{
		[Token(Token = "0x6001FE1")]
		[Address(RVA = "0x189C3D4", Offset = "0x189C3D4", VA = "0x189C3D4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170002D9")]
	[field: Token(Token = "0x4001ECF")]
	[field: FieldOffset(Offset = "0x0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x843494", Offset = "0x843494")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x843494", Offset = "0x843494")]
	public static bool sIsDisplayingPaytable
	{
		[Token(Token = "0x6001FE2")]
		[Address(RVA = "0x1892488", Offset = "0x1892488", VA = "0x1892488")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8434D0", Offset = "0x8434D0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001FE3")]
		[Address(RVA = "0x189C474", Offset = "0x189C474", VA = "0x189C474")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8434E0", Offset = "0x8434E0")]
		private set
		{
		}
	}

	[Token(Token = "0x6001FDF")]
	[Address(RVA = "0x189C284", Offset = "0x189C284", VA = "0x189C284")]
	public SlotPaytableUtility()
	{
	}

	[Token(Token = "0x6001FE4")]
	[Address(RVA = "0x189C4E4", Offset = "0x189C4E4", VA = "0x189C4E4")]
	public void ShowPaytable()
	{
	}

	[Token(Token = "0x6001FE5")]
	[Address(RVA = "0x189D3C8", Offset = "0x189D3C8", VA = "0x189D3C8")]
	public void HidePaytable()
	{
	}

	[Token(Token = "0x6001FE6")]
	[Address(RVA = "0x189D624", Offset = "0x189D624", VA = "0x189D624", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001FE7")]
	[Address(RVA = "0x189D654", Offset = "0x189D654", VA = "0x189D654")]
	public void SetReferenceSpinController(SpinController spinController)
	{
	}

	[Token(Token = "0x6001FE8")]
	[Address(RVA = "0x189CE58", Offset = "0x189CE58", VA = "0x189CE58")]
	private SectionVisualsBase LoadPaytableSection(PaytableSectionData section)
	{
		return null;
	}
}
