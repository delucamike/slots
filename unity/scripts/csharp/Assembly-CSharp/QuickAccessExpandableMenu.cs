using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003EF")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x83850C", Offset = "0x83850C")]
public class QuickAccessExpandableMenu : MonoBehaviour
{
	[Token(Token = "0x2000CE2")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8386AC", Offset = "0x8386AC")]
	private sealed class _003CBreakIdleAnimation_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004053")]
		[FieldOffset(Offset = "0x10")]
		internal Vector3 _003CfromPosition_003E__0;

		[Token(Token = "0x4004054")]
		[FieldOffset(Offset = "0x1C")]
		internal Vector3 _003CcurrentPosition_003E__0;

		[Token(Token = "0x4004055")]
		[FieldOffset(Offset = "0x28")]
		internal Keyframe _003ClastKeyframe_003E__0;

		[Token(Token = "0x4004056")]
		[FieldOffset(Offset = "0x38")]
		internal float _003CdurationAnim_003E__0;

		[Token(Token = "0x4004057")]
		[FieldOffset(Offset = "0x40")]
		internal QuickAccessExpandableMenu _0024this;

		[Token(Token = "0x4004058")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x4004059")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x400405A")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x17000C19")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005488")]
			[Address(RVA = "0x99A578", Offset = "0x99A578", VA = "0x99A578", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C1A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005489")]
			[Address(RVA = "0x99A580", Offset = "0x99A580", VA = "0x99A580", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005486")]
		[Address(RVA = "0x999F78", Offset = "0x999F78", VA = "0x999F78")]
		[DebuggerHidden]
		public _003CBreakIdleAnimation_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005487")]
		[Address(RVA = "0x99A29C", Offset = "0x99A29C", VA = "0x99A29C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600548A")]
		[Address(RVA = "0x99A588", Offset = "0x99A588", VA = "0x99A588", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600548B")]
		[Address(RVA = "0x99A59C", Offset = "0x99A59C", VA = "0x99A59C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CE3")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83870C", Offset = "0x83870C")]
	private sealed class _003CToggleMenuCoroutine_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400405B")]
		[FieldOffset(Offset = "0x10")]
		internal bool animate;

		[Token(Token = "0x400405C")]
		[FieldOffset(Offset = "0x14")]
		internal float _003Coffset_003E__1;

		[Token(Token = "0x400405D")]
		[FieldOffset(Offset = "0x18")]
		internal Vector3 _003CtoPosition_003E__1;

		[Token(Token = "0x400405E")]
		[FieldOffset(Offset = "0x24")]
		internal bool opening;

		[Token(Token = "0x400405F")]
		[FieldOffset(Offset = "0x28")]
		internal Vector3 _003CfromPosition_003E__1;

		[Token(Token = "0x4004060")]
		[FieldOffset(Offset = "0x34")]
		internal Vector3 _003Cdiff_003E__1;

		[Token(Token = "0x4004061")]
		[FieldOffset(Offset = "0x40")]
		internal QuickAccessExpandableMenu _0024this;

		[Token(Token = "0x4004062")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x4004063")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x4004064")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x17000C1B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600548E")]
			[Address(RVA = "0x99ADC8", Offset = "0x99ADC8", VA = "0x99ADC8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C1C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600548F")]
			[Address(RVA = "0x99ADD0", Offset = "0x99ADD0", VA = "0x99ADD0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600548C")]
		[Address(RVA = "0x99A154", Offset = "0x99A154", VA = "0x99A154")]
		[DebuggerHidden]
		public _003CToggleMenuCoroutine_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x600548D")]
		[Address(RVA = "0x99A600", Offset = "0x99A600", VA = "0x99A600", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005490")]
		[Address(RVA = "0x99ADD8", Offset = "0x99ADD8", VA = "0x99ADD8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005491")]
		[Address(RVA = "0x99ADEC", Offset = "0x99ADEC", VA = "0x99ADEC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400175A")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private RectTransform _openCloseButtonRoot;

	[Token(Token = "0x400175B")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Button _openCloseButton;

	[Token(Token = "0x400175C")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Image _arrow;

	[Token(Token = "0x400175D")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Sprite _arrowClose;

	[Token(Token = "0x400175E")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Sprite _arrowOpen;

	[Token(Token = "0x400175F")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x8385C0", Offset = "0x8385C0")]
	[SerializeField]
	private float _closeOffset;

	[Token(Token = "0x4001760")]
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	private float _scrollRectEndOffset;

	[Token(Token = "0x4001761")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private RectTransform _buttonsGrid;

	[Token(Token = "0x4001762")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private AnimationCurve _openCloseAnimationPositionOpen;

	[Token(Token = "0x4001763")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private AnimationCurve _openCloseAnimationPositionClose;

	[Token(Token = "0x4001764")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private AnimationCurve _openCloseAnimationSpeed;

	[Token(Token = "0x4001765")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private AnimationCurve _idleAnimation;

	[Token(Token = "0x4001766")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private float _idleAnimationSpeed;

	[Token(Token = "0x4001767")]
	[FieldOffset(Offset = "0x74")]
	[SerializeField]
	private float _breakIdleAnimationDelay;

	[Token(Token = "0x4001768")]
	private const string _kOpenMenuSound = "Play_UI_ExpandableBar_Open";

	[Token(Token = "0x4001769")]
	private const string _kCloseMenuSound = "Play_UI_ExpandableBar_Close";

	[Token(Token = "0x400176A")]
	[FieldOffset(Offset = "0x78")]
	private bool _isIdle;

	[Token(Token = "0x400176B")]
	[FieldOffset(Offset = "0x79")]
	private bool _isOpened;

	[Token(Token = "0x400176C")]
	[FieldOffset(Offset = "0x7A")]
	private bool _layoutUpdateNeeded;

	[Token(Token = "0x400176D")]
	[FieldOffset(Offset = "0x7C")]
	private float _elapsedTime;

	[Token(Token = "0x400176E")]
	[FieldOffset(Offset = "0x80")]
	private float _curveSpeedTimer;

	[Token(Token = "0x400176F")]
	[FieldOffset(Offset = "0x88")]
	private RectTransform _rectTransform;

	[Token(Token = "0x4001770")]
	[FieldOffset(Offset = "0x90")]
	private ScrollRect _scrollRect;

	[Token(Token = "0x4001771")]
	[FieldOffset(Offset = "0x98")]
	private QuickAccessButtons _quickAccessButtons;

	[Token(Token = "0x4001772")]
	[FieldOffset(Offset = "0xA0")]
	private LevelLockFeatureComponent[] _tooltips;

	[Token(Token = "0x4001773")]
	[FieldOffset(Offset = "0xA8")]
	private SimpleRoutine _toggleMenuRoutine;

	[Token(Token = "0x4001774")]
	[FieldOffset(Offset = "0xB0")]
	private SimpleRoutine _idleAnimationRoutine;

	[Token(Token = "0x600186B")]
	[Address(RVA = "0x999834", Offset = "0x999834", VA = "0x999834")]
	public QuickAccessExpandableMenu()
	{
	}

	[Token(Token = "0x600186C")]
	[Address(RVA = "0x999854", Offset = "0x999854", VA = "0x999854")]
	private void Start()
	{
	}

	[Token(Token = "0x600186D")]
	[Address(RVA = "0x999D1C", Offset = "0x999D1C", VA = "0x999D1C")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600186E")]
	[Address(RVA = "0x999DF4", Offset = "0x999DF4", VA = "0x999DF4")]
	private void Update()
	{
	}

	[Token(Token = "0x600186F")]
	[Address(RVA = "0x999F48", Offset = "0x999F48", VA = "0x999F48")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6001870")]
	[Address(RVA = "0x999EDC", Offset = "0x999EDC", VA = "0x999EDC")]
	[DebuggerHidden]
	private IEnumerator BreakIdleAnimation()
	{
		return null;
	}

	[Token(Token = "0x6001871")]
	[Address(RVA = "0x999F80", Offset = "0x999F80", VA = "0x999F80")]
	public void ToggleMenu()
	{
	}

	[Token(Token = "0x6001872")]
	[Address(RVA = "0x99A110", Offset = "0x99A110", VA = "0x99A110")]
	public void ForceClose()
	{
	}

	[Token(Token = "0x6001873")]
	[Address(RVA = "0x999C70", Offset = "0x999C70", VA = "0x999C70")]
	[DebuggerHidden]
	private IEnumerator ToggleMenuCoroutine(bool opening, bool animate = true)
	{
		return null;
	}

	[Token(Token = "0x6001874")]
	[Address(RVA = "0x99A15C", Offset = "0x99A15C", VA = "0x99A15C")]
	private void TryEnableScrollRect(bool openMenu)
	{
	}

	[Token(Token = "0x6001875")]
	[Address(RVA = "0x99A290", Offset = "0x99A290", VA = "0x99A290")]
	private void SetLayoutDirty()
	{
	}

	[Token(Token = "0x6001876")]
	[Address(RVA = "0x999A50", Offset = "0x999A50", VA = "0x999A50")]
	private void UpdateLayout()
	{
	}
}
