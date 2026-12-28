using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200044C")]
public class NoCurrencyPopupPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x200044D")]
	public class NoCurrencyPopupDefinition : PlayerFeedbackManager.PlayerFeedbackDefinition
	{
		[Token(Token = "0x40019E8")]
		[FieldOffset(Offset = "0x10")]
		public PopupData.PopupDefinition PopupInfo;

		[Token(Token = "0x6001AC7")]
		[Address(RVA = "0xBC98CC", Offset = "0xBC98CC", VA = "0xBC98CC")]
		public NoCurrencyPopupDefinition()
		{
		}
	}

	[Token(Token = "0x2000D2C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83BCB8", Offset = "0x83BCB8")]
	private sealed class _003CWaitAndDeletePanel_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40041CF")]
		[FieldOffset(Offset = "0x10")]
		internal NoCurrencyPopupPanel _0024this;

		[Token(Token = "0x40041D0")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40041D1")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40041D2")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000C7D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60055F0")]
			[Address(RVA = "0xBC9844", Offset = "0xBC9844", VA = "0xBC9844", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C7E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60055F1")]
			[Address(RVA = "0xBC984C", Offset = "0xBC984C", VA = "0xBC984C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60055EE")]
		[Address(RVA = "0xBC8ECC", Offset = "0xBC8ECC", VA = "0xBC8ECC")]
		[DebuggerHidden]
		public _003CWaitAndDeletePanel_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60055EF")]
		[Address(RVA = "0xBC9670", Offset = "0xBC9670", VA = "0xBC9670", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60055F2")]
		[Address(RVA = "0xBC9854", Offset = "0xBC9854", VA = "0xBC9854", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60055F3")]
		[Address(RVA = "0xBC9868", Offset = "0xBC9868", VA = "0xBC9868", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D2D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83BD18", Offset = "0x83BD18")]
	private sealed class _003CLoadIconAsync_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40041D3")]
		[FieldOffset(Offset = "0x10")]
		internal SoftReference iconRef;

		[Token(Token = "0x40041D4")]
		[FieldOffset(Offset = "0x18")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__0;

		[Token(Token = "0x40041D5")]
		[FieldOffset(Offset = "0x20")]
		internal Sprite _003CloadedSprite_003E__0;

		[Token(Token = "0x40041D6")]
		[FieldOffset(Offset = "0x28")]
		internal NoCurrencyPopupPanel _0024this;

		[Token(Token = "0x40041D7")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x40041D8")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x40041D9")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000C7F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60055F6")]
			[Address(RVA = "0xBC9598", Offset = "0xBC9598", VA = "0xBC9598", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C80")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60055F7")]
			[Address(RVA = "0xBC95A0", Offset = "0xBC95A0", VA = "0xBC95A0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60055F4")]
		[Address(RVA = "0xBC8ED4", Offset = "0xBC8ED4", VA = "0xBC8ED4")]
		[DebuggerHidden]
		public _003CLoadIconAsync_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60055F5")]
		[Address(RVA = "0xBC9120", Offset = "0xBC9120", VA = "0xBC9120", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60055F8")]
		[Address(RVA = "0xBC95A8", Offset = "0xBC95A8", VA = "0xBC95A8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60055F9")]
		[Address(RVA = "0xBC95BC", Offset = "0xBC95BC", VA = "0xBC95BC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40019D6")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private string _endStateName;

	[Token(Token = "0x40019D7")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private Image _icon;

	[Token(Token = "0x40019D8")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private Text _title;

	[Token(Token = "0x40019D9")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private Text _description;

	[Token(Token = "0x40019DA")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private Button _button;

	[Token(Token = "0x40019DB")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private Text _buttonText;

	[Token(Token = "0x40019DC")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private GameObject _timerGroup;

	[Token(Token = "0x40019DD")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private Text _timerReturnBonus;

	[Token(Token = "0x40019DE")]
	private const string _kTimerLeftLocalizationKey = "GenericTimer_Left";

	[Token(Token = "0x40019DF")]
	[FieldOffset(Offset = "0x108")]
	private int _iconMaxSizeToRescale;

	[Token(Token = "0x40019E0")]
	[FieldOffset(Offset = "0x10C")]
	private bool _hasTimer;

	[Token(Token = "0x40019E1")]
	[FieldOffset(Offset = "0x110")]
	private string _timerLeftText;

	[Token(Token = "0x40019E2")]
	[FieldOffset(Offset = "0x118")]
	private SimpleRoutine _iconLoadRoutine;

	[Token(Token = "0x40019E3")]
	[FieldOffset(Offset = "0x120")]
	private float _delayBetweenTimerUpdates;

	[Token(Token = "0x40019E4")]
	[FieldOffset(Offset = "0x124")]
	private float _elapsedTime;

	[Token(Token = "0x40019E5")]
	[FieldOffset(Offset = "0x128")]
	private KeyboardMapping _keyboardMapping;

	[Token(Token = "0x40019E6")]
	[FieldOffset(Offset = "0x130")]
	private KeyboardManager.Action _closeAction;

	[Token(Token = "0x40019E7")]
	[FieldOffset(Offset = "0x138")]
	private KeyboardManager.Action _okAction;

	[Token(Token = "0x6001ABC")]
	[Address(RVA = "0xBC8154", Offset = "0xBC8154", VA = "0xBC8154")]
	public NoCurrencyPopupPanel()
	{
	}

	[Token(Token = "0x6001ABD")]
	[Address(RVA = "0xBC81BC", Offset = "0xBC81BC", VA = "0xBC81BC", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001ABE")]
	[Address(RVA = "0xBC8310", Offset = "0xBC8310", VA = "0xBC8310", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001ABF")]
	[Address(RVA = "0xBC83F8", Offset = "0xBC83F8", VA = "0xBC83F8")]
	private void Update()
	{
	}

	[Token(Token = "0x6001AC0")]
	[Address(RVA = "0xBC85B8", Offset = "0xBC85B8", VA = "0xBC85B8", Slot = "20")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition populationInfo)
	{
	}

	[Token(Token = "0x6001AC1")]
	[Address(RVA = "0xBC8D6C", Offset = "0xBC8D6C", VA = "0xBC8D6C")]
	public void Close()
	{
	}

	[Token(Token = "0x6001AC2")]
	[Address(RVA = "0xBC8E60", Offset = "0xBC8E60", VA = "0xBC8E60")]
	[DebuggerHidden]
	private IEnumerator WaitAndDeletePanel()
	{
		return null;
	}

	[Token(Token = "0x6001AC3")]
	[Address(RVA = "0xBC8CE0", Offset = "0xBC8CE0", VA = "0xBC8CE0")]
	[DebuggerHidden]
	private IEnumerator LoadIconAsync(SoftReference iconRef)
	{
		return null;
	}

	[Token(Token = "0x6001AC4")]
	[Address(RVA = "0xBC8EDC", Offset = "0xBC8EDC", VA = "0xBC8EDC")]
	private void OnReturnBonusIncentive()
	{
	}

	[Token(Token = "0x6001AC5")]
	[Address(RVA = "0xBC8FD0", Offset = "0xBC8FD0", VA = "0xBC8FD0")]
	private void OnGoToShop()
	{
	}

	[Token(Token = "0x6001AC6")]
	[Address(RVA = "0xBC9094", Offset = "0xBC9094", VA = "0xBC9094")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83BC98", Offset = "0x83BC98")]
	private void _003CAwake_003Em__0()
	{
	}
}
