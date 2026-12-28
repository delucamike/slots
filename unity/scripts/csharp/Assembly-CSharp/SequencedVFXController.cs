using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000497")]
public class SequencedVFXController : MonoBehaviour
{
	[Token(Token = "0x2000498")]
	public enum Mode
	{
		[Token(Token = "0x4001C5D")]
		Default,
		[Token(Token = "0x4001C5E")]
		FreeSpinsTrigger
	}

	[Token(Token = "0x2000D76")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83F7C8", Offset = "0x83F7C8")]
	private sealed class _003CActivateVFXForMode_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004370")]
		[FieldOffset(Offset = "0x10")]
		internal int vfxIdx;

		[Token(Token = "0x4004371")]
		[FieldOffset(Offset = "0x18")]
		internal ParticleSystem _003Cvfx_003E__0;

		[Token(Token = "0x4004372")]
		[FieldOffset(Offset = "0x20")]
		internal SequencedVFXChildController[] _003CsequencedVFX_003E__0;

		[Token(Token = "0x4004373")]
		[FieldOffset(Offset = "0x28")]
		internal SequencedVFXChildController[] _0024locvar0;

		[Token(Token = "0x4004374")]
		[FieldOffset(Offset = "0x30")]
		internal int _0024locvar1;

		[Token(Token = "0x4004375")]
		[FieldOffset(Offset = "0x34")]
		internal Mode activationMode;

		[Token(Token = "0x4004376")]
		[FieldOffset(Offset = "0x38")]
		internal SequencedVFXController _0024this;

		[Token(Token = "0x4004377")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x4004378")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x4004379")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000CFB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005792")]
			[Address(RVA = "0x969D88", Offset = "0x969D88", VA = "0x969D88", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CFC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005793")]
			[Address(RVA = "0x969D90", Offset = "0x969D90", VA = "0x969D90", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005790")]
		[Address(RVA = "0x969934", Offset = "0x969934", VA = "0x969934")]
		[DebuggerHidden]
		public _003CActivateVFXForMode_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005791")]
		[Address(RVA = "0x969A04", Offset = "0x969A04", VA = "0x969A04", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005794")]
		[Address(RVA = "0x969D98", Offset = "0x969D98", VA = "0x969D98", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005795")]
		[Address(RVA = "0x969DAC", Offset = "0x969DAC", VA = "0x969DAC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D77")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83F828", Offset = "0x83F828")]
	private sealed class _003CActivateVFXSequenceForMode_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400437A")]
		[FieldOffset(Offset = "0x10")]
		internal List<SimpleRoutine> _003Croutines_003E__0;

		[Token(Token = "0x400437B")]
		[FieldOffset(Offset = "0x18")]
		internal List<int> vfxIndexes;

		[Token(Token = "0x400437C")]
		[FieldOffset(Offset = "0x20")]
		internal List<int>.Enumerator _0024locvar0;

		[Token(Token = "0x400437D")]
		[FieldOffset(Offset = "0x38")]
		internal int _003CvfxIdx_003E__1;

		[Token(Token = "0x400437E")]
		[FieldOffset(Offset = "0x3C")]
		internal Mode activationMode;

		[Token(Token = "0x400437F")]
		[FieldOffset(Offset = "0x40")]
		internal SimpleRoutine _003Croutine_003E__2;

		[Token(Token = "0x4004380")]
		[FieldOffset(Offset = "0x48")]
		internal bool applyDelay;

		[Token(Token = "0x4004381")]
		[FieldOffset(Offset = "0x50")]
		internal SequencedVFXController _0024this;

		[Token(Token = "0x4004382")]
		[FieldOffset(Offset = "0x58")]
		internal object _0024current;

		[Token(Token = "0x4004383")]
		[FieldOffset(Offset = "0x60")]
		internal bool _0024disposing;

		[Token(Token = "0x4004384")]
		[FieldOffset(Offset = "0x64")]
		internal int _0024PC;

		[Token(Token = "0x17000CFD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005798")]
			[Address(RVA = "0x96A0D8", Offset = "0x96A0D8", VA = "0x96A0D8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CFE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005799")]
			[Address(RVA = "0x96A0E0", Offset = "0x96A0E0", VA = "0x96A0E0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005796")]
		[Address(RVA = "0x9699FC", Offset = "0x9699FC", VA = "0x9699FC")]
		[DebuggerHidden]
		public _003CActivateVFXSequenceForMode_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005797")]
		[Address(RVA = "0x969E10", Offset = "0x969E10", VA = "0x969E10", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600579A")]
		[Address(RVA = "0x96A0E8", Offset = "0x96A0E8", VA = "0x96A0E8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600579B")]
		[Address(RVA = "0x96A160", Offset = "0x96A160", VA = "0x96A160", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001C57")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83F6A4", Offset = "0x83F6A4")]
	[SerializeField]
	private ParticleSystem[] _vfxSequence;

	[Token(Token = "0x4001C58")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83F6F0", Offset = "0x83F6F0")]
	[SerializeField]
	private string[] _vfxSoundEffects;

	[Token(Token = "0x4001C59")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private float _delayBetweenVFXInSequence;

	[Token(Token = "0x4001C5A")]
	[FieldOffset(Offset = "0x2C")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x83F74C", Offset = "0x83F74C")]
	[SerializeField]
	private float _durationVFX;

	[Token(Token = "0x4001C5B")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private bool DisableVFXOnAwake;

	[Token(Token = "0x6001CDF")]
	[Address(RVA = "0x969780", Offset = "0x969780", VA = "0x969780")]
	public SequencedVFXController()
	{
	}

	[Token(Token = "0x6001CE0")]
	[Address(RVA = "0x969798", Offset = "0x969798", VA = "0x969798")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001CE1")]
	[Address(RVA = "0x969898", Offset = "0x969898", VA = "0x969898")]
	[DebuggerHidden]
	public IEnumerator ActivateVFXForMode(int vfxIdx, Mode activationMode)
	{
		return null;
	}

	[Token(Token = "0x6001CE2")]
	[Address(RVA = "0x96993C", Offset = "0x96993C", VA = "0x96993C")]
	[DebuggerHidden]
	public IEnumerator ActivateVFXSequenceForMode(List<int> vfxIndexes, Mode activationMode, bool applyDelay = true)
	{
		return null;
	}
}
