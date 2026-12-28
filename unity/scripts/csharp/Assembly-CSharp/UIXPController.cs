using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004D0")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x841254", Offset = "0x841254")]
public class UIXPController : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20004D1")]
	private struct XPFillVFXData
	{
		[Token(Token = "0x4001D67")]
		[FieldOffset(Offset = "0x0")]
		public RectTransform FillParticleEffectTransform;

		[Token(Token = "0x4001D68")]
		[FieldOffset(Offset = "0x8")]
		public float MinFillEffectPositionX;

		[Token(Token = "0x4001D69")]
		[FieldOffset(Offset = "0xC")]
		public float MaxFillEffectPositionX;

		[Token(Token = "0x4001D6A")]
		[FieldOffset(Offset = "0x10")]
		public Vector3 MinFillEffectScale;

		[Token(Token = "0x4001D6B")]
		[FieldOffset(Offset = "0x1C")]
		public Vector3 MaxFillEffectScale;

		[Token(Token = "0x4001D6C")]
		[FieldOffset(Offset = "0x28")]
		public float TransitionDuration;

		[Token(Token = "0x4001D6D")]
		[FieldOffset(Offset = "0x30")]
		public Transform LevelUpVfxTransform;

		[Token(Token = "0x4001D6E")]
		[FieldOffset(Offset = "0x38")]
		public Text LevelNumberLabel;

		[Token(Token = "0x4001D6F")]
		[FieldOffset(Offset = "0x40")]
		public float DelayBeforeVFXDestruction;
	}

	[Token(Token = "0x2000D97")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x841504", Offset = "0x841504")]
	private sealed class _003CUpdateVfxRoutine_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400441B")]
		[FieldOffset(Offset = "0x10")]
		internal float _003CnewXPRatio_003E__0;

		[Token(Token = "0x400441C")]
		[FieldOffset(Offset = "0x14")]
		internal float _003CscalingStep_003E__0;

		[Token(Token = "0x400441D")]
		[FieldOffset(Offset = "0x18")]
		internal float _003CfillEffectSpeed_003E__0;

		[Token(Token = "0x400441E")]
		[FieldOffset(Offset = "0x1C")]
		internal Vector3 _003CfinalFillEffectScale_003E__0;

		[Token(Token = "0x400441F")]
		[FieldOffset(Offset = "0x28")]
		internal Vector3 _003CfinalFillEffectPosition_003E__0;

		[Token(Token = "0x4004420")]
		[FieldOffset(Offset = "0x34")]
		internal float _003CfillAmountStep_003E__0;

		[Token(Token = "0x4004421")]
		[FieldOffset(Offset = "0x38")]
		internal float _003CchangePerSecond_003E__0;

		[Token(Token = "0x4004422")]
		[FieldOffset(Offset = "0x3C")]
		internal float _003CvfxTimer_003E__0;

		[Token(Token = "0x4004423")]
		[FieldOffset(Offset = "0x40")]
		internal RectTransform _003CfillEffect_003E__1;

		[Token(Token = "0x4004424")]
		[FieldOffset(Offset = "0x48")]
		internal UIXPController _0024this;

		[Token(Token = "0x4004425")]
		[FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x4004426")]
		[FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x4004427")]
		[FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x17000D27")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600582F")]
			[Address(RVA = "0x8E92C8", Offset = "0x8E92C8", VA = "0x8E92C8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D28")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005830")]
			[Address(RVA = "0x8E92D0", Offset = "0x8E92D0", VA = "0x8E92D0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600582D")]
		[Address(RVA = "0x8E8064", Offset = "0x8E8064", VA = "0x8E8064")]
		[DebuggerHidden]
		public _003CUpdateVfxRoutine_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600582E")]
		[Address(RVA = "0x8E893C", Offset = "0x8E893C", VA = "0x8E893C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005831")]
		[Address(RVA = "0x8E92D8", Offset = "0x8E92D8", VA = "0x8E92D8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005832")]
		[Address(RVA = "0x8E92EC", Offset = "0x8E92EC", VA = "0x8E92EC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D98")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x841564", Offset = "0x841564")]
	private sealed class _003CDestroyMoveToTargetVFX_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004428")]
		[FieldOffset(Offset = "0x10")]
		internal float _003Cduration_003E__0;

		[Token(Token = "0x4004429")]
		[FieldOffset(Offset = "0x18")]
		internal UIXPController _0024this;

		[Token(Token = "0x400442A")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400442B")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400442C")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000D29")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005835")]
			[Address(RVA = "0x8E8710", Offset = "0x8E8710", VA = "0x8E8710", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D2A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005836")]
			[Address(RVA = "0x8E8718", Offset = "0x8E8718", VA = "0x8E8718", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005833")]
		[Address(RVA = "0x8E806C", Offset = "0x8E806C", VA = "0x8E806C")]
		[DebuggerHidden]
		public _003CDestroyMoveToTargetVFX_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005834")]
		[Address(RVA = "0x8E85C8", Offset = "0x8E85C8", VA = "0x8E85C8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005837")]
		[Address(RVA = "0x8E8720", Offset = "0x8E8720", VA = "0x8E8720", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005838")]
		[Address(RVA = "0x8E8734", Offset = "0x8E8734", VA = "0x8E8734", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D99")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8415C4", Offset = "0x8415C4")]
	private sealed class _003CRetriggerVFX_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400442D")]
		[FieldOffset(Offset = "0x10")]
		internal UIXPController _0024this;

		[Token(Token = "0x400442E")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x400442F")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4004430")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000D2B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600583B")]
			[Address(RVA = "0x8E88B4", Offset = "0x8E88B4", VA = "0x8E88B4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D2C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600583C")]
			[Address(RVA = "0x8E88BC", Offset = "0x8E88BC", VA = "0x8E88BC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005839")]
		[Address(RVA = "0x8E8074", Offset = "0x8E8074", VA = "0x8E8074")]
		[DebuggerHidden]
		public _003CRetriggerVFX_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x600583A")]
		[Address(RVA = "0x8E8798", Offset = "0x8E8798", VA = "0x8E8798", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600583D")]
		[Address(RVA = "0x8E88C4", Offset = "0x8E88C4", VA = "0x8E88C4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600583E")]
		[Address(RVA = "0x8E88D8", Offset = "0x8E88D8", VA = "0x8E88D8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001D50")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8412B8", Offset = "0x8412B8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8412B8", Offset = "0x8412B8")]
	private static Action<int> m_OnLevelVisualUpdate;

	[Token(Token = "0x4001D51")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Text _levelPreviewText;

	[Token(Token = "0x4001D52")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x841304", Offset = "0x841304")]
	[SerializeField]
	private XPFillVFXData _vfxData;

	[Token(Token = "0x4001D53")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x841350", Offset = "0x841350")]
	private Animator _levelPreviewAnim;

	[Token(Token = "0x4001D54")]
	[FieldOffset(Offset = "0x70")]
	[ReadOnly]
	[SerializeField]
	private string _openLevelPreviewTriggerName;

	[Token(Token = "0x4001D55")]
	[FieldOffset(Offset = "0x78")]
	[ReadOnly]
	[SerializeField]
	private string _closeLevelPreviewTriggerName;

	[Token(Token = "0x4001D56")]
	[FieldOffset(Offset = "0x80")]
	[ReadOnly]
	[SerializeField]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x84140C", Offset = "0x84140C")]
	private string _nextLevelXPLocalizationKey;

	[Token(Token = "0x4001D57")]
	[FieldOffset(Offset = "0x88")]
	[ReadOnly]
	[SerializeField]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x841468", Offset = "0x841468")]
	private string _maxLevelReachedLocalizationKey;

	[Token(Token = "0x4001D58")]
	[FieldOffset(Offset = "0x90")]
	private MoveToTarget _moveToTargetVFX;

	[Token(Token = "0x4001D59")]
	[FieldOffset(Offset = "0x98")]
	private long _delayedCurrentXp;

	[Token(Token = "0x4001D5A")]
	[FieldOffset(Offset = "0xA0")]
	private ParticleSystem _levelUpVfx;

	[Token(Token = "0x4001D5B")]
	[FieldOffset(Offset = "0xA8")]
	private ParticleSystem _fillParticleVfx;

	[Token(Token = "0x4001D5C")]
	[FieldOffset(Offset = "0xB0")]
	private Image _xpImage;

	[Token(Token = "0x4001D5D")]
	[FieldOffset(Offset = "0xB8")]
	private long _lastLevelXp;

	[Token(Token = "0x4001D5E")]
	[FieldOffset(Offset = "0xC0")]
	private long _nextLevelXp;

	[Token(Token = "0x4001D5F")]
	[FieldOffset(Offset = "0xC8")]
	private long _currentXP;

	[Token(Token = "0x4001D60")]
	[FieldOffset(Offset = "0xD0")]
	private bool _isLevelPreviewOpened;

	[Token(Token = "0x4001D61")]
	[FieldOffset(Offset = "0xD1")]
	private bool _hasLeveledUp;

	[Token(Token = "0x4001D62")]
	[FieldOffset(Offset = "0xD2")]
	private bool _cancelVFX;

	[Token(Token = "0x4001D63")]
	[FieldOffset(Offset = "0xD3")]
	private bool _isAnimatingVFX;

	[Token(Token = "0x4001D64")]
	[FieldOffset(Offset = "0xD4")]
	private int _maxLevel;

	[Token(Token = "0x4001D65")]
	[FieldOffset(Offset = "0xD8")]
	public Color PartyXpColor;

	[Token(Token = "0x4001D66")]
	[FieldOffset(Offset = "0xE8")]
	[HideInInspector]
	private Color _normalXpColor;

	[Token(Token = "0x170002AF")]
	private ParticleSystem LevelUpVfx
	{
		[Token(Token = "0x6001E15")]
		[Address(RVA = "0x8E6E98", Offset = "0x8E6E98", VA = "0x8E6E98")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170002B0")]
	private ParticleSystem FillParticleVfx
	{
		[Token(Token = "0x6001E16")]
		[Address(RVA = "0x8E6F78", Offset = "0x8E6F78", VA = "0x8E6F78")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170002B1")]
	private bool IsMoveToTargetVFXEnabled
	{
		[Token(Token = "0x6001E17")]
		[Address(RVA = "0x8E7058", Offset = "0x8E7058", VA = "0x8E7058")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x140000CE")]
	public static event Action<int> OnLevelVisualUpdate
	{
		[Token(Token = "0x6001E13")]
		[Address(RVA = "0x8DB278", Offset = "0x8DB278", VA = "0x8DB278")]
		add
		{
		}
		[Token(Token = "0x6001E14")]
		[Address(RVA = "0x8DB674", Offset = "0x8DB674", VA = "0x8DB674")]
		remove
		{
		}
	}

	[Token(Token = "0x6001E12")]
	[Address(RVA = "0x8E6E10", Offset = "0x8E6E10", VA = "0x8E6E10")]
	public UIXPController()
	{
	}

	[Token(Token = "0x6001E18")]
	[Address(RVA = "0x8E70CC", Offset = "0x8E70CC", VA = "0x8E70CC")]
	private void Start()
	{
	}

	[Token(Token = "0x6001E19")]
	[Address(RVA = "0x8E78F4", Offset = "0x8E78F4", VA = "0x8E78F4")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001E1A")]
	[Address(RVA = "0x8E7BB8", Offset = "0x8E7BB8", VA = "0x8E7BB8")]
	private void OnUpdateXP(long xp)
	{
	}

	[Token(Token = "0x6001E1B")]
	[Address(RVA = "0x8E7654", Offset = "0x8E7654", VA = "0x8E7654")]
	private void OnUpdateXP(long xp, bool updateVisual)
	{
	}

	[Token(Token = "0x6001E1C")]
	[Address(RVA = "0x8E7C2C", Offset = "0x8E7C2C", VA = "0x8E7C2C")]
	private void OnTargetReachedHandler()
	{
	}

	[Token(Token = "0x6001E1D")]
	[Address(RVA = "0x8E77B8", Offset = "0x8E77B8", VA = "0x8E77B8")]
	private void UpdateXPBarInstantly()
	{
	}

	[Token(Token = "0x6001E1E")]
	[Address(RVA = "0x8E7DDC", Offset = "0x8E7DDC", VA = "0x8E7DDC")]
	private float GetNewXPRatio()
	{
		return default;
	}

	[Token(Token = "0x6001E1F")]
	[Address(RVA = "0x8E7F80", Offset = "0x8E7F80", VA = "0x8E7F80")]
	private Vector3 GetFillEffectScale(float newXPRatio)
	{
		return default;
	}

	[Token(Token = "0x6001E20")]
	[Address(RVA = "0x8E7EE0", Offset = "0x8E7EE0", VA = "0x8E7EE0")]
	private Vector3 GetFillEffectPosition(float newXPRatio)
	{
		return default;
	}

	[Token(Token = "0x6001E21")]
	[Address(RVA = "0x8E7D70", Offset = "0x8E7D70", VA = "0x8E7D70")]
	[DebuggerHidden]
	private IEnumerator UpdateVfxRoutine()
	{
		return null;
	}

	[Token(Token = "0x6001E22")]
	[Address(RVA = "0x8E7D04", Offset = "0x8E7D04", VA = "0x8E7D04")]
	[DebuggerHidden]
	private IEnumerator DestroyMoveToTargetVFX()
	{
		return null;
	}

	[Token(Token = "0x6001E23")]
	[Address(RVA = "0x8E7BC0", Offset = "0x8E7BC0", VA = "0x8E7BC0")]
	[DebuggerHidden]
	private IEnumerator RetriggerVFX()
	{
		return null;
	}

	[Token(Token = "0x6001E24")]
	[Address(RVA = "0x8E807C", Offset = "0x8E807C", VA = "0x8E807C")]
	private void OnUpdateLevel(int levelGain)
	{
	}

	[Token(Token = "0x6001E25")]
	[Address(RVA = "0x8E75B8", Offset = "0x8E75B8", VA = "0x8E75B8")]
	private void OnUpdateLevel(int levelGain, bool updateVisual)
	{
	}

	[Token(Token = "0x6001E26")]
	[Address(RVA = "0x8E8198", Offset = "0x8E8198", VA = "0x8E8198")]
	public void ShowLevelPreview()
	{
	}

	[Token(Token = "0x6001E27")]
	[Address(RVA = "0x8E81A8", Offset = "0x8E81A8", VA = "0x8E81A8")]
	public void ShowLevelPreview(bool shouldShow)
	{
	}

	[Token(Token = "0x6001E28")]
	[Address(RVA = "0x8E8464", Offset = "0x8E8464", VA = "0x8E8464")]
	public void ChangeNormalXPColor()
	{
	}

	[Token(Token = "0x6001E29")]
	[Address(RVA = "0x8E84C8", Offset = "0x8E84C8", VA = "0x8E84C8")]
	public void ChangePartyXpColor()
	{
	}

	[Token(Token = "0x6001E2A")]
	[Address(RVA = "0x8E852C", Offset = "0x8E852C", VA = "0x8E852C")]
	public void SetMoveToTargetVFX(MoveToTarget moveToTarget)
	{
	}

	[Token(Token = "0x6001E2B")]
	[Address(RVA = "0x8E72C8", Offset = "0x8E72C8", VA = "0x8E72C8")]
	private void Init()
	{
	}

	[Token(Token = "0x6001E2C")]
	[Address(RVA = "0x8E82A0", Offset = "0x8E82A0", VA = "0x8E82A0")]
	private string GetLevelPreviewMessage()
	{
		return null;
	}
}
