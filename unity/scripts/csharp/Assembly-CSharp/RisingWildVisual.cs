using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000344")]
public class RisingWildVisual : MonoBehaviour
{
	[Token(Token = "0x2000CA4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834750", Offset = "0x834750")]
	private sealed class _003CMoveNoteToCellRoutine_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003F04")]
		[FieldOffset(Offset = "0x10")]
		internal Vector3 _003CworldPosVFX_003E__0;

		[Token(Token = "0x4003F05")]
		[FieldOffset(Offset = "0x20")]
		internal Transform cellControllerTransform;

		[Token(Token = "0x4003F06")]
		[FieldOffset(Offset = "0x28")]
		internal RisingWildVisual _0024this;

		[Token(Token = "0x4003F07")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003F08")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F09")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000BC3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005353")]
			[Address(RVA = "0xA32488", Offset = "0xA32488", VA = "0xA32488", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BC4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005354")]
			[Address(RVA = "0xA32490", Offset = "0xA32490", VA = "0xA32490", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005351")]
		[Address(RVA = "0xA31F28", Offset = "0xA31F28", VA = "0xA31F28")]
		[DebuggerHidden]
		public _003CMoveNoteToCellRoutine_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005352")]
		[Address(RVA = "0xA31F30", Offset = "0xA31F30", VA = "0xA31F30", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005355")]
		[Address(RVA = "0xA32498", Offset = "0xA32498", VA = "0xA32498", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005356")]
		[Address(RVA = "0xA324AC", Offset = "0xA324AC", VA = "0xA324AC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40013CC")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private float _particleDuration;

	[Token(Token = "0x40013CD")]
	[FieldOffset(Offset = "0x1C")]
	[SerializeField]
	private float _speedMultiplierSlamStop;

	[Token(Token = "0x40013CE")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _riseAnimBooleanName;

	[Token(Token = "0x40013D0")]
	[FieldOffset(Offset = "0x30")]
	private Transform _dummyTransform;

	[Token(Token = "0x40013D1")]
	[FieldOffset(Offset = "0x38")]
	private float _speed;

	[Token(Token = "0x40013D2")]
	[FieldOffset(Offset = "0x40")]
	private Animator _animator;

	[Token(Token = "0x40013D3")]
	[FieldOffset(Offset = "0x48")]
	private SimpleRoutine _moveRoutine;

	[Token(Token = "0x17000234")]
	[field: Token(Token = "0x40013CF")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8346E4", Offset = "0x8346E4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8346E4", Offset = "0x8346E4")]
	public CellReplacementData.CellCoordinates CellCoords
	{
		[Token(Token = "0x60014C3")]
		[Address(RVA = "0xA2EEEC", Offset = "0xA2EEEC", VA = "0xA2EEEC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834720", Offset = "0x834720")]
		get
		{
			return null;
		}
		[Token(Token = "0x60014C4")]
		[Address(RVA = "0xA31CB0", Offset = "0xA31CB0", VA = "0xA31CB0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834730", Offset = "0x834730")]
		set
		{
		}
	}

	[Token(Token = "0x17000235")]
	public Transform DummyTransform
	{
		[Token(Token = "0x60014C5")]
		[Address(RVA = "0xA2EDE0", Offset = "0xA2EDE0", VA = "0xA2EDE0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60014C2")]
	[Address(RVA = "0xA31C4C", Offset = "0xA31C4C", VA = "0xA31C4C")]
	public RisingWildVisual()
	{
	}

	[Token(Token = "0x60014C6")]
	[Address(RVA = "0xA31CB8", Offset = "0xA31CB8", VA = "0xA31CB8")]
	private void Start()
	{
	}

	[Token(Token = "0x60014C7")]
	[Address(RVA = "0xA31D10", Offset = "0xA31D10", VA = "0xA31D10")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60014C8")]
	[Address(RVA = "0xA2E378", Offset = "0xA2E378", VA = "0xA2E378")]
	public void Setup(CellReplacementData.CellCoordinates coords, Transform cellControllerTransform)
	{
	}

	[Token(Token = "0x60014C9")]
	[Address(RVA = "0xA2E740", Offset = "0xA2E740", VA = "0xA2E740")]
	public void SetupAndMoveTowardsCell(CellReplacementData.CellCoordinates coords, Transform cellControllerTransform, Transform spawnParent)
	{
	}

	[Token(Token = "0x60014CA")]
	[Address(RVA = "0xA2DF1C", Offset = "0xA2DF1C", VA = "0xA2DF1C")]
	public void SlamStop()
	{
	}

	[Token(Token = "0x60014CB")]
	[Address(RVA = "0xA2E9DC", Offset = "0xA2E9DC", VA = "0xA2E9DC")]
	public void MoveNoteToCell(CellReplacementData.CellCoordinates oldCellCoords, CellReplacementData.CellCoordinates newCellCoords, Transform cellControllerTransform)
	{
	}

	[Token(Token = "0x60014CC")]
	[Address(RVA = "0xA31D5C", Offset = "0xA31D5C", VA = "0xA31D5C")]
	private void MoveDummyToTarget(Transform cellControllerTransform)
	{
	}

	[Token(Token = "0x60014CD")]
	[Address(RVA = "0xA31E9C", Offset = "0xA31E9C", VA = "0xA31E9C")]
	[DebuggerHidden]
	private IEnumerator MoveNoteToCellRoutine(Transform cellControllerTransform)
	{
		return null;
	}
}
