using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200033D")]
public class ExplodingWildsController : MonoBehaviour
{
	[Token(Token = "0x2000C93")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x833EC0", Offset = "0x833EC0")]
	private sealed class _003CInstantiateTrail_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003EB8")]
		[FieldOffset(Offset = "0x10")]
		internal Transform _003CdummyTransform_003E__0;

		[Token(Token = "0x4003EB9")]
		[FieldOffset(Offset = "0x18")]
		internal Transform newWild;

		[Token(Token = "0x4003EBA")]
		[FieldOffset(Offset = "0x20")]
		internal Transform _003Ctrail_003E__0;

		[Token(Token = "0x4003EBB")]
		[FieldOffset(Offset = "0x28")]
		internal Transform explodingWild;

		[Token(Token = "0x4003EBC")]
		[FieldOffset(Offset = "0x30")]
		internal float _003Cspeed_003E__0;

		[Token(Token = "0x4003EBD")]
		[FieldOffset(Offset = "0x38")]
		internal GameObject _003Cnote_003E__0;

		[Token(Token = "0x4003EBE")]
		[FieldOffset(Offset = "0x40")]
		internal ExplodingWildsController _0024this;

		[Token(Token = "0x4003EBF")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x4003EC0")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x4003EC1")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x17000BAF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005308")]
			[Address(RVA = "0x9FA8D0", Offset = "0x9FA8D0", VA = "0x9FA8D0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BB0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005309")]
			[Address(RVA = "0x9FA8D8", Offset = "0x9FA8D8", VA = "0x9FA8D8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005306")]
		[Address(RVA = "0x9FA340", Offset = "0x9FA340", VA = "0x9FA340")]
		[DebuggerHidden]
		public _003CInstantiateTrail_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005307")]
		[Address(RVA = "0x9FA348", Offset = "0x9FA348", VA = "0x9FA348", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600530A")]
		[Address(RVA = "0x9FA8E0", Offset = "0x9FA8E0", VA = "0x9FA8E0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600530B")]
		[Address(RVA = "0x9FA8F4", Offset = "0x9FA8F4", VA = "0x9FA8F4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400137B")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObject _explosionPrefab;

	[Token(Token = "0x400137C")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject _trailPrefab;

	[Token(Token = "0x400137D")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private GameObject _notePrefab;

	[Token(Token = "0x400137E")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x833E54", Offset = "0x833E54")]
	private float _particleDuration;

	[Token(Token = "0x400137F")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private RisingWildsController _risingWildsController;

	[Token(Token = "0x4001380")]
	private const float _kMinDistanceThreshold = 0.1f;

	[Token(Token = "0x4001381")]
	[FieldOffset(Offset = "0x40")]
	private List<GameObject> _vfx;

	[Token(Token = "0x600146C")]
	[Address(RVA = "0x9F9EF4", Offset = "0x9F9EF4", VA = "0x9F9EF4")]
	public ExplodingWildsController()
	{
	}

	[Token(Token = "0x600146D")]
	[Address(RVA = "0x9F9F04", Offset = "0x9F9F04", VA = "0x9F9F04")]
	private void Awake()
	{
	}

	[Token(Token = "0x600146E")]
	[Address(RVA = "0x9F9F6C", Offset = "0x9F9F6C", VA = "0x9F9F6C")]
	public void OnStartSpin()
	{
	}

	[Token(Token = "0x600146F")]
	[Address(RVA = "0x9FA0BC", Offset = "0x9FA0BC", VA = "0x9FA0BC")]
	public void ExplodeWilds(CellReplacementData.CellCoordinates explosionCenter, List<Transform> newWilds)
	{
	}

	[Token(Token = "0x6001470")]
	[Address(RVA = "0x9FA2A0", Offset = "0x9FA2A0", VA = "0x9FA2A0")]
	[DebuggerHidden]
	private IEnumerator InstantiateTrail(Transform explodingWild, Transform newWild)
	{
		return null;
	}
}
