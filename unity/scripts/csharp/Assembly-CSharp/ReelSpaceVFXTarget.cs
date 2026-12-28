using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000492")]
public class ReelSpaceVFXTarget : MonoBehaviour
{
	[Token(Token = "0x2000D73")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83F510", Offset = "0x83F510")]
	private sealed class _003CAnimateVFXCoroutine_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004352")]
		[FieldOffset(Offset = "0x10")]
		internal ReelSpaceVFXSource.AnimatedParticleData vfxData;

		[Token(Token = "0x4004353")]
		[FieldOffset(Offset = "0x18")]
		internal Transform _003CsourceTransform_003E__0;

		[Token(Token = "0x4004354")]
		[FieldOffset(Offset = "0x20")]
		internal GameObject _003CvfxGO_003E__0;

		[Token(Token = "0x4004355")]
		[FieldOffset(Offset = "0x28")]
		internal RectTransform _003CvfxRectTransform_003E__0;

		[Token(Token = "0x4004356")]
		[FieldOffset(Offset = "0x30")]
		internal Transform _003CtransformToScale_003E__0;

		[Token(Token = "0x4004357")]
		[FieldOffset(Offset = "0x38")]
		internal DynamicVFX _003CdynamicVFX_003E__0;

		[Token(Token = "0x4004358")]
		[FieldOffset(Offset = "0x40")]
		internal float _003CscalingStep_003E__0;

		[Token(Token = "0x4004359")]
		[FieldOffset(Offset = "0x44")]
		internal float _003Cspeed_003E__0;

		[Token(Token = "0x400435A")]
		[FieldOffset(Offset = "0x48")]
		internal ReelSpaceVFXTarget _0024this;

		[Token(Token = "0x400435B")]
		[FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x400435C")]
		[FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x400435D")]
		[FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x17000CF7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005784")]
			[Address(RVA = "0xA1C688", Offset = "0xA1C688", VA = "0xA1C688", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CF8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005785")]
			[Address(RVA = "0xA1C690", Offset = "0xA1C690", VA = "0xA1C690", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005782")]
		[Address(RVA = "0xA1BC9C", Offset = "0xA1BC9C", VA = "0xA1BC9C")]
		[DebuggerHidden]
		public _003CAnimateVFXCoroutine_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005783")]
		[Address(RVA = "0xA1BCDC", Offset = "0xA1BCDC", VA = "0xA1BCDC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005786")]
		[Address(RVA = "0xA1C698", Offset = "0xA1C698", VA = "0xA1C698", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005787")]
		[Address(RVA = "0xA1C6AC", Offset = "0xA1C6AC", VA = "0xA1C6AC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001C41")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83F3DC", Offset = "0x83F3DC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83F3DC", Offset = "0x83F3DC")]
	private Action m_OnVFXAnimationCompleted;

	[Token(Token = "0x4001C42")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _targetID;

	[Token(Token = "0x4001C43")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83F428", Offset = "0x83F428")]
	private Animator _targetAnimator;

	[Token(Token = "0x4001C44")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private string _triggerName;

	[Token(Token = "0x4001C45")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83F484", Offset = "0x83F484")]
	private RectTransform _rawImageRect;

	[Token(Token = "0x4001C46")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Transform _scalingReference;

	[Token(Token = "0x4001C47")]
	[FieldOffset(Offset = "0x48")]
	private List<GameObject> _activeVFXList;

	[Token(Token = "0x4001C48")]
	private const float kMinDistanceTreshold = 1f;

	[Token(Token = "0x4001C49")]
	private const float kCanvasSpaceAcceletator = 100f;

	[Token(Token = "0x4001C4A")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83F4E0", Offset = "0x83F4E0")]
	private static Action _003C_003Ef__am_0024cache0;

	[Token(Token = "0x1700029D")]
	public string TargetID
	{
		[Token(Token = "0x6001CC4")]
		[Address(RVA = "0xA1B66C", Offset = "0xA1B66C", VA = "0xA1B66C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x140000C5")]
	public event Action OnVFXAnimationCompleted
	{
		[Token(Token = "0x6001CC2")]
		[Address(RVA = "0xA1B7D8", Offset = "0xA1B7D8", VA = "0xA1B7D8")]
		add
		{
		}
		[Token(Token = "0x6001CC3")]
		[Address(RVA = "0xA1B8C0", Offset = "0xA1B8C0", VA = "0xA1B8C0")]
		remove
		{
		}
	}

	[Token(Token = "0x6001CC1")]
	[Address(RVA = "0xA1B70C", Offset = "0xA1B70C", VA = "0xA1B70C")]
	public ReelSpaceVFXTarget()
	{
	}

	[Token(Token = "0x6001CC5")]
	[Address(RVA = "0xA1B9A8", Offset = "0xA1B9A8", VA = "0xA1B9A8")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001CC6")]
	[Address(RVA = "0xA1BA10", Offset = "0xA1BA10", VA = "0xA1BA10")]
	private void Start()
	{
	}

	[Token(Token = "0x6001CC7")]
	[Address(RVA = "0xA1BAB4", Offset = "0xA1BAB4", VA = "0xA1BAB4")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001CC8")]
	[Address(RVA = "0xA1B4BC", Offset = "0xA1B4BC", VA = "0xA1B4BC")]
	public void AnimateVFX(ReelSpaceVFXSource.AnimatedParticleData vfxData)
	{
	}

	[Token(Token = "0x6001CC9")]
	[Address(RVA = "0xA1BC10", Offset = "0xA1BC10", VA = "0xA1BC10")]
	[DebuggerHidden]
	private IEnumerator AnimateVFXCoroutine(ReelSpaceVFXSource.AnimatedParticleData vfxData)
	{
		return null;
	}

	[Token(Token = "0x6001CCA")]
	[Address(RVA = "0xA1BCA4", Offset = "0xA1BCA4", VA = "0xA1BCA4")]
	private bool IsInsideReelsViewport(Vector2 viewportPosition)
	{
		return default;
	}

	[Token(Token = "0x6001CCB")]
	[Address(RVA = "0xA1BCD8", Offset = "0xA1BCD8", VA = "0xA1BCD8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83F500", Offset = "0x83F500")]
	private static void _003COnVFXAnimationCompleted_003Em__0()
	{
	}
}
