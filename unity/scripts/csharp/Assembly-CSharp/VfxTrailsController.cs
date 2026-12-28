using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000040")]
public class VfxTrailsController : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000041")]
	public class VfxTrailAndTargetItem
	{
		[Token(Token = "0x400011F")]
		[FieldOffset(Offset = "0x10")]
		public RectTransform VfxTarget;

		[Token(Token = "0x4000120")]
		[FieldOffset(Offset = "0x18")]
		public AnimationCurveContainer VfxCurves;

		[Token(Token = "0x4000121")]
		[FieldOffset(Offset = "0x20")]
		public GameObject ObjectToActivateOnTargetReached;

		[Token(Token = "0x6000136")]
		[Address(RVA = "0x9D1A10", Offset = "0x9D1A10", VA = "0x9D1A10")]
		public VfxTrailAndTargetItem()
		{
		}
	}

	[Token(Token = "0x2000A42")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819228", Offset = "0x819228")]
	private sealed class _003CActivateTrailVFX_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000A43")]
		private sealed class _003CActivateTrailVFX_003Ec__AnonStorey1
		{
			[Token(Token = "0x400339E")]
			[FieldOffset(Offset = "0x10")]
			internal bool targetReached;

			[Token(Token = "0x400339F")]
			[FieldOffset(Offset = "0x18")]
			internal VfxTrailAndTargetItem vfxTargetObject;

			[Token(Token = "0x40033A0")]
			[FieldOffset(Offset = "0x20")]
			internal _003CActivateTrailVFX_003Ec__Iterator0 _003C_003Ef__ref_00240;

			[Token(Token = "0x6004879")]
			[Address(RVA = "0x9D1914", Offset = "0x9D1914", VA = "0x9D1914")]
			public _003CActivateTrailVFX_003Ec__AnonStorey1()
			{
			}

			[Token(Token = "0x600487A")]
			[Address(RVA = "0x9D19A4", Offset = "0x9D19A4", VA = "0x9D19A4")]
			internal void _003C_003Em__0()
			{
			}

			[Token(Token = "0x600487B")]
			[Address(RVA = "0x9D1A08", Offset = "0x9D1A08", VA = "0x9D1A08")]
			internal bool _003C_003Em__1()
			{
				return default;
			}
		}

		[Token(Token = "0x4003394")]
		[FieldOffset(Offset = "0x10")]
		internal GameObject _003CvfxTrail_003E__0;

		[Token(Token = "0x4003395")]
		[FieldOffset(Offset = "0x18")]
		internal Transform sourcePos;

		[Token(Token = "0x4003396")]
		[FieldOffset(Offset = "0x20")]
		internal int vfxTargetIndex;

		[Token(Token = "0x4003397")]
		[FieldOffset(Offset = "0x28")]
		internal AnimationCurveContainer _003CanimationCurveContainer_003E__0;

		[Token(Token = "0x4003398")]
		[FieldOffset(Offset = "0x30")]
		internal MoveToTargetXAndY _003CmoveToTarget_003E__0;

		[Token(Token = "0x4003399")]
		[FieldOffset(Offset = "0x38")]
		internal VfxTrailsController _0024this;

		[Token(Token = "0x400339A")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x400339B")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x400339C")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x400339D")]
		[FieldOffset(Offset = "0x50")]
		private _003CActivateTrailVFX_003Ec__AnonStorey1 _0024locvar0;

		[Token(Token = "0x170008DF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004875")]
			[Address(RVA = "0x9D191C", Offset = "0x9D191C", VA = "0x9D191C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170008E0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004876")]
			[Address(RVA = "0x9D1924", Offset = "0x9D1924", VA = "0x9D1924", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004873")]
		[Address(RVA = "0x9D11B4", Offset = "0x9D11B4", VA = "0x9D11B4")]
		[DebuggerHidden]
		public _003CActivateTrailVFX_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004874")]
		[Address(RVA = "0x9D13CC", Offset = "0x9D13CC", VA = "0x9D13CC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004877")]
		[Address(RVA = "0x9D192C", Offset = "0x9D192C", VA = "0x9D192C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004878")]
		[Address(RVA = "0x9D1940", Offset = "0x9D1940", VA = "0x9D1940", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000119")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObject _vfxTrailPrefab;

	[Token(Token = "0x400011A")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private float _delayBeforeActivation;

	[Token(Token = "0x400011B")]
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	private float _delayBeforeDeactivation;

	[Token(Token = "0x400011C")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private VfxTrailAndTargetItem[] _vfxTargets;

	[Token(Token = "0x400011D")]
	[FieldOffset(Offset = "0x30")]
	private Queue<GameObject> _vfxTrailsPool;

	[Token(Token = "0x400011E")]
	[FieldOffset(Offset = "0x38")]
	private bool _shouldSpeedUpRoutine;

	[Token(Token = "0x600012E")]
	[Address(RVA = "0x9D0E8C", Offset = "0x9D0E8C", VA = "0x9D0E8C")]
	public VfxTrailsController()
	{
	}

	[Token(Token = "0x600012F")]
	[Address(RVA = "0x9D0F04", Offset = "0x9D0F04", VA = "0x9D0F04")]
	public void ClearPool()
	{
	}

	[Token(Token = "0x6000130")]
	[Address(RVA = "0x9D1070", Offset = "0x9D1070", VA = "0x9D1070")]
	public void DeactivateTargetObject(int objectIndex)
	{
	}

	[Token(Token = "0x6000131")]
	[Address(RVA = "0x9D1114", Offset = "0x9D1114", VA = "0x9D1114")]
	[DebuggerHidden]
	public IEnumerator ActivateTrailVFX(Transform sourcePos, int vfxTargetIndex)
	{
		return null;
	}

	[Token(Token = "0x6000132")]
	[Address(RVA = "0x9D11BC", Offset = "0x9D11BC", VA = "0x9D11BC")]
	public void SpeedUpRoutine()
	{
	}

	[Token(Token = "0x6000133")]
	[Address(RVA = "0x9D11C8", Offset = "0x9D11C8", VA = "0x9D11C8")]
	public void ActivateTargetObject(int targetObjectIndex)
	{
	}

	[Token(Token = "0x6000134")]
	[Address(RVA = "0x9D1268", Offset = "0x9D1268", VA = "0x9D1268")]
	private void PoolVFX(Queue<GameObject> pool, GameObject vfx)
	{
	}

	[Token(Token = "0x6000135")]
	[Address(RVA = "0x9D12E8", Offset = "0x9D12E8", VA = "0x9D12E8")]
	private GameObject UnpoolVFX(Queue<GameObject> vfxPool, GameObject vfxPrefab)
	{
		return null;
	}
}
