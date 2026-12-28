using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x2000029")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x818A34", Offset = "0x818A34")]
public class MoveToTarget : MonoBehaviour
{
	[Token(Token = "0x2000A3C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x818BFC", Offset = "0x818BFC")]
	private sealed class _003CTweenRoutine_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400337F")]
		[FieldOffset(Offset = "0x10")]
		internal float _003CstartTime_003E__0;

		[Token(Token = "0x4003380")]
		[FieldOffset(Offset = "0x14")]
		internal Vector3 _003CstartPosition_003E__0;

		[Token(Token = "0x4003381")]
		[FieldOffset(Offset = "0x20")]
		internal float _003Cduration_003E__0;

		[Token(Token = "0x4003382")]
		[FieldOffset(Offset = "0x24")]
		internal float _003Cratio_003E__1;

		[Token(Token = "0x4003383")]
		[FieldOffset(Offset = "0x28")]
		internal MoveToTarget _0024this;

		[Token(Token = "0x4003384")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003385")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003386")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x170008DB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004863")]
			[Address(RVA = "0xAD1D0C", Offset = "0xAD1D0C", VA = "0xAD1D0C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170008DC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004864")]
			[Address(RVA = "0xAD1D14", Offset = "0xAD1D14", VA = "0xAD1D14", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004861")]
		[Address(RVA = "0xAD1450", Offset = "0xAD1450", VA = "0xAD1450")]
		[DebuggerHidden]
		public _003CTweenRoutine_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004862")]
		[Address(RVA = "0xAD160C", Offset = "0xAD160C", VA = "0xAD160C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004865")]
		[Address(RVA = "0xAD1D1C", Offset = "0xAD1D1C", VA = "0xAD1D1C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004866")]
		[Address(RVA = "0xAD1D30", Offset = "0xAD1D30", VA = "0xAD1D30", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40000B2")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x818A98", Offset = "0x818A98")]
	public RectTransform Target;

	[Token(Token = "0x40000B3")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	protected string _targetReferenceID;

	[Token(Token = "0x40000B4")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x818AE0", Offset = "0x818AE0")]
	[SerializeField]
	protected bool _reparentToTarget;

	[Token(Token = "0x40000B5")]
	[FieldOffset(Offset = "0x30")]
	public AnimationCurve Transition;

	[Token(Token = "0x40000B6")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x818B2C", Offset = "0x818B2C")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x818B2C", Offset = "0x818B2C")]
	[SerializeField]
	protected float _delayedDestruction;

	[Token(Token = "0x40000B7")]
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	protected bool _destroyOnEnd;

	[Token(Token = "0x40000B8")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	protected float _endingDelay;

	[Token(Token = "0x40000B9")]
	[FieldOffset(Offset = "0x48")]
	public UnityEvent OnTargetReached;

	[Token(Token = "0x40000BA")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	protected float _ratioToBeReachedForEvent;

	[Token(Token = "0x40000BB")]
	[FieldOffset(Offset = "0x58")]
	public UnityEvent OnRatioReached;

	[Token(Token = "0x40000BC")]
	[FieldOffset(Offset = "0x60")]
	public UnityEvent OnEnded;

	[Token(Token = "0x40000BD")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private bool _isManuallyActivated;

	[Token(Token = "0x40000BE")]
	[FieldOffset(Offset = "0x6C")]
	protected Vector2 _startPosition;

	[Token(Token = "0x40000BF")]
	[FieldOffset(Offset = "0x78")]
	protected RectTransform _transform;

	[Token(Token = "0x40000C0")]
	[FieldOffset(Offset = "0x80")]
	protected bool _targetReached;

	[Token(Token = "0x40000C1")]
	[FieldOffset(Offset = "0x88")]
	private SimpleRoutine _routine;

	[Token(Token = "0x40000C2")]
	[FieldOffset(Offset = "0x90")]
	private bool _hasReachedRatio;

	[Token(Token = "0x1700001D")]
	public string TargetReferenceId
	{
		[Token(Token = "0x60000DA")]
		[Address(RVA = "0xAD1070", Offset = "0xAD1070", VA = "0xAD1070")]
		get
		{
			return null;
		}
		[Token(Token = "0x60000DB")]
		[Address(RVA = "0xAD1078", Offset = "0xAD1078", VA = "0xAD1078")]
		set
		{
		}
	}

	[Token(Token = "0x60000D9")]
	[Address(RVA = "0xAD0F50", Offset = "0xAD0F50", VA = "0xAD0F50")]
	public MoveToTarget()
	{
	}

	[Token(Token = "0x60000DC")]
	[Address(RVA = "0xAD1080", Offset = "0xAD1080", VA = "0xAD1080")]
	private void Awake()
	{
	}

	[Token(Token = "0x60000DD")]
	[Address(RVA = "0xAD1110", Offset = "0xAD1110", VA = "0xAD1110")]
	public void Activate()
	{
	}

	[Token(Token = "0x60000DE")]
	[Address(RVA = "0xAD1114", Offset = "0xAD1114", VA = "0xAD1114")]
	public void TweenToTarget()
	{
	}

	[Token(Token = "0x60000DF")]
	[Address(RVA = "0xAD1374", Offset = "0xAD1374", VA = "0xAD1374")]
	public void StopTween()
	{
	}

	[Token(Token = "0x60000E0")]
	[Address(RVA = "0xAD13E4", Offset = "0xAD13E4", VA = "0xAD13E4", Slot = "4")]
	[DebuggerHidden]
	protected virtual IEnumerator TweenRoutine()
	{
		return null;
	}

	[Token(Token = "0x60000E1")]
	[Address(RVA = "0xAD1458", Offset = "0xAD1458", VA = "0xAD1458")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60000E2")]
	[Address(RVA = "0xAD1468", Offset = "0xAD1468", VA = "0xAD1468")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60000E3")]
	[Address(RVA = "0xAD146C", Offset = "0xAD146C", VA = "0xAD146C")]
	public void Reset()
	{
	}

	[Token(Token = "0x60000E4")]
	[Address(RVA = "0xAD1578", Offset = "0xAD1578", VA = "0xAD1578")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x818BEC", Offset = "0x818BEC")]
	private bool _003CTweenToTarget_003Em__0(MoveToTargetReference obj)
	{
		return default;
	}
}
