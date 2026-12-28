using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000442")]
public class MajorsRaceHUDPanel : BasePanel<MajorsRaceHUDPanel>
{
	[Serializable]
	[Token(Token = "0x2000443")]
	public struct Contestant
	{
		[Token(Token = "0x4001991")]
		[FieldOffset(Offset = "0x0")]
		public string MajorSymbol;

		[Token(Token = "0x4001992")]
		[FieldOffset(Offset = "0x8")]
		public Sprite Visual;
	}

	[Token(Token = "0x2000D26")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B640", Offset = "0x83B640")]
	private sealed class _003CShowTallyScreen_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40041B5")]
		[FieldOffset(Offset = "0x10")]
		internal int rankPlayer;

		[Token(Token = "0x40041B6")]
		[FieldOffset(Offset = "0x18")]
		internal string _003ClocKey_003E__1;

		[Token(Token = "0x40041B7")]
		[FieldOffset(Offset = "0x20")]
		internal long winCredits;

		[Token(Token = "0x40041B8")]
		[FieldOffset(Offset = "0x28")]
		internal MajorsRaceHUDPanel _0024this;

		[Token(Token = "0x40041B9")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x40041BA")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x40041BB")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000C75")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60055D4")]
			[Address(RVA = "0x1944BDC", Offset = "0x1944BDC", VA = "0x1944BDC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C76")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60055D5")]
			[Address(RVA = "0x1944BE4", Offset = "0x1944BE4", VA = "0x1944BE4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60055D2")]
		[Address(RVA = "0x19448F0", Offset = "0x19448F0", VA = "0x19448F0")]
		[DebuggerHidden]
		public _003CShowTallyScreen_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60055D3")]
		[Address(RVA = "0x19449A4", Offset = "0x19449A4", VA = "0x19449A4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60055D6")]
		[Address(RVA = "0x1944BEC", Offset = "0x1944BEC", VA = "0x1944BEC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60055D7")]
		[Address(RVA = "0x1944C00", Offset = "0x1944C00", VA = "0x1944C00", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001980")]
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	private GameObject _tallyScreen;

	[Token(Token = "0x4001981")]
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	private Contestant[] _contestants;

	[Token(Token = "0x4001982")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	private Text _winner;

	[Token(Token = "0x4001983")]
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	private Text _winCredits;

	[Token(Token = "0x4001984")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private float _durationShowingTally;

	[Token(Token = "0x4001985")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private Button _choiceButton;

	[Token(Token = "0x4001986")]
	private const string _kRankFirstLocalizationKey = "Slot_W04_S02_ranking_01";

	[Token(Token = "0x4001987")]
	private const string _kRankSecondLocalizationKey = "Slot_W04_S02_ranking_02";

	[Token(Token = "0x4001988")]
	private const string _kRankThirdLocalizationKey = "Slot_W04_S02_ranking_03";

	[Token(Token = "0x4001989")]
	private const string _kChangeCatTitleLocalizationKey = "Slot_W04_S02_changecat_title";

	[Token(Token = "0x400198A")]
	private const string _kChangeCatDescLocalizationKey = "Slot_W04_S02_changecat_desc";

	[Token(Token = "0x400198B")]
	private const string _kButtonOkLocalizationKey = "btn_ok";

	[Token(Token = "0x400198C")]
	private const string _kButtonCancelLocalizationKey = "btn_cancel";

	[Token(Token = "0x400198D")]
	[FieldOffset(Offset = "0xD8")]
	private MessageBoxPanel _confirmPopup;

	[Token(Token = "0x400198E")]
	[FieldOffset(Offset = "0xE0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B56C", Offset = "0x83B56C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83B56C", Offset = "0x83B56C")]
	private Action m_OnChangeChoice;

	[Token(Token = "0x400198F")]
	[FieldOffset(Offset = "0xE8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B5A8", Offset = "0x83B5A8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83B5A8", Offset = "0x83B5A8")]
	private Action m_OnAskToChangeChoice;

	[Token(Token = "0x4001990")]
	[FieldOffset(Offset = "0xF0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B5E4", Offset = "0x83B5E4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83B5E4", Offset = "0x83B5E4")]
	private Action m_OnBlockableElementsRefreshed;

	[Token(Token = "0x140000BA")]
	public event Action OnChangeChoice
	{
		[Token(Token = "0x6001A64")]
		[Address(RVA = "0x193CE98", Offset = "0x193CE98", VA = "0x193CE98")]
		add
		{
		}
		[Token(Token = "0x6001A65")]
		[Address(RVA = "0x193C89C", Offset = "0x193C89C", VA = "0x193C89C")]
		remove
		{
		}
	}

	[Token(Token = "0x140000BB")]
	public event Action OnAskToChangeChoice
	{
		[Token(Token = "0x6001A66")]
		[Address(RVA = "0x193CF80", Offset = "0x193CF80", VA = "0x193CF80")]
		add
		{
		}
		[Token(Token = "0x6001A67")]
		[Address(RVA = "0x193C984", Offset = "0x193C984", VA = "0x193C984")]
		remove
		{
		}
	}

	[Token(Token = "0x140000BC")]
	public event Action OnBlockableElementsRefreshed
	{
		[Token(Token = "0x6001A68")]
		[Address(RVA = "0x193D068", Offset = "0x193D068", VA = "0x193D068")]
		add
		{
		}
		[Token(Token = "0x6001A69")]
		[Address(RVA = "0x193CA6C", Offset = "0x193CA6C", VA = "0x193CA6C")]
		remove
		{
		}
	}

	[Token(Token = "0x6001A63")]
	[Address(RVA = "0x1944430", Offset = "0x1944430", VA = "0x1944430")]
	public MajorsRaceHUDPanel()
	{
	}

	[Token(Token = "0x6001A6A")]
	[Address(RVA = "0x1944488", Offset = "0x1944488", VA = "0x1944488", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001A6B")]
	[Address(RVA = "0x1944514", Offset = "0x1944514", VA = "0x1944514", Slot = "8")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6001A6C")]
	[Address(RVA = "0x193DBA8", Offset = "0x193DBA8", VA = "0x193DBA8")]
	public void AskForChoiceConfirmation()
	{
	}

	[Token(Token = "0x6001A6D")]
	[Address(RVA = "0x194461C", Offset = "0x194461C", VA = "0x194461C")]
	public void OnChangeChoiceButtonClicked()
	{
	}

	[Token(Token = "0x6001A6E")]
	[Address(RVA = "0x19446B4", Offset = "0x19446B4", VA = "0x19446B4")]
	public void OnShowChoicePicker()
	{
	}

	[Token(Token = "0x6001A6F")]
	[Address(RVA = "0x1944724", Offset = "0x1944724", VA = "0x1944724", Slot = "9")]
	protected override void RegisterKeyboardMapping()
	{
	}

	[Token(Token = "0x6001A70")]
	[Address(RVA = "0x1944728", Offset = "0x1944728", VA = "0x1944728")]
	public void OnCancelChoicePicker()
	{
	}

	[Token(Token = "0x6001A71")]
	[Address(RVA = "0x1944818", Offset = "0x1944818", VA = "0x1944818")]
	private void SetSpinInteractableAfterPicker()
	{
	}

	[Token(Token = "0x6001A72")]
	[Address(RVA = "0x193F4B4", Offset = "0x193F4B4", VA = "0x193F4B4")]
	[DebuggerHidden]
	public IEnumerator ShowTallyScreen(int rankPlayer, long winCredits)
	{
		return null;
	}

	[Token(Token = "0x6001A73")]
	[Address(RVA = "0x19448F8", Offset = "0x19448F8", VA = "0x19448F8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B630", Offset = "0x83B630")]
	private void _003CAwake_003Em__0()
	{
	}
}
