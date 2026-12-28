using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200002B")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x818CD0", Offset = "0x818CD0")]
public class MoveToTargetXAndY : MoveToTarget
{
	[Token(Token = "0x2000A3D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x818D44", Offset = "0x818D44")]
	private sealed class _003CTweenRoutine_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003387")]
		[FieldOffset(Offset = "0x10")]
		internal float _003CstartTime_003E__0;

		[Token(Token = "0x4003388")]
		[FieldOffset(Offset = "0x14")]
		internal Vector3 _003CstartPosition_003E__0;

		[Token(Token = "0x4003389")]
		[FieldOffset(Offset = "0x20")]
		internal float _003Cduration_003E__0;

		[Token(Token = "0x400338A")]
		[FieldOffset(Offset = "0x24")]
		internal Vector3 _003CtargetToStartVector_003E__0;

		[Token(Token = "0x400338B")]
		[FieldOffset(Offset = "0x30")]
		internal float _003Ctime_003E__1;

		[Token(Token = "0x400338C")]
		[FieldOffset(Offset = "0x38")]
		internal MoveToTargetXAndY _0024this;

		[Token(Token = "0x400338D")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x400338E")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x400338F")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x170008DD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004869")]
			[Address(RVA = "0xAD278C", Offset = "0xAD278C", VA = "0xAD278C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170008DE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600486A")]
			[Address(RVA = "0xAD2794", Offset = "0xAD2794", VA = "0xAD2794", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004867")]
		[Address(RVA = "0xAD1FF8", Offset = "0xAD1FF8", VA = "0xAD1FF8")]
		[DebuggerHidden]
		public _003CTweenRoutine_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004868")]
		[Address(RVA = "0xAD200C", Offset = "0xAD200C", VA = "0xAD200C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600486B")]
		[Address(RVA = "0xAD279C", Offset = "0xAD279C", VA = "0xAD279C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600486C")]
		[Address(RVA = "0xAD27B0", Offset = "0xAD27B0", VA = "0xAD27B0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40000C4")]
	[FieldOffset(Offset = "0x98")]
	public AnimationCurve PositionX;

	[Token(Token = "0x40000C5")]
	[FieldOffset(Offset = "0xA0")]
	public AnimationCurve PositionY;

	[Token(Token = "0x40000C6")]
	[FieldOffset(Offset = "0xA8")]
	private float _speed;

	[Token(Token = "0x40000C7")]
	[FieldOffset(Offset = "0xAC")]
	private float _fastSpeed;

	[Token(Token = "0x40000C8")]
	[FieldOffset(Offset = "0xB0")]
	private float _regularSpeed;

	[Token(Token = "0x40000C9")]
	[FieldOffset(Offset = "0xB4")]
	private Vector3 _ratio;

	[Token(Token = "0x60000E7")]
	[Address(RVA = "0xAD1D9C", Offset = "0xAD1D9C", VA = "0xAD1D9C")]
	public MoveToTargetXAndY()
	{
	}

	[Token(Token = "0x60000E8")]
	[Address(RVA = "0xAD1F74", Offset = "0xAD1F74", VA = "0xAD1F74")]
	private void Start()
	{
	}

	[Token(Token = "0x60000E9")]
	[Address(RVA = "0xAD1F80", Offset = "0xAD1F80", VA = "0xAD1F80")]
	public void SpeedUpRoutine()
	{
	}

	[Token(Token = "0x60000EA")]
	[Address(RVA = "0xAD1F8C", Offset = "0xAD1F8C", VA = "0xAD1F8C", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator TweenRoutine()
	{
		return null;
	}

	[Token(Token = "0x60000EB")]
	[Address(RVA = "0xAD2000", Offset = "0xAD2000", VA = "0xAD2000")]
	public void ResumeRegularSpeed()
	{
	}
}
