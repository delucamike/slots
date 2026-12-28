using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003CF")]
public class CrowdCheersEqualizerController : MonoBehaviour
{
	[Token(Token = "0x2000CD5")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x837908", Offset = "0x837908")]
	private sealed class _003CUpdateEqualizer_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004022")]
		[FieldOffset(Offset = "0x10")]
		internal int toFrame;

		[Token(Token = "0x4004023")]
		[FieldOffset(Offset = "0x14")]
		internal int fromFrame;

		[Token(Token = "0x4004024")]
		[FieldOffset(Offset = "0x18")]
		internal int _003CcurrentFrame_003E__1;

		[Token(Token = "0x4004025")]
		[FieldOffset(Offset = "0x20")]
		internal CrowdCheersEqualizerController _0024this;

		[Token(Token = "0x4004026")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4004027")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4004028")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000C0F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600545A")]
			[Address(RVA = "0x94F4B4", Offset = "0x94F4B4", VA = "0x94F4B4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C10")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600545B")]
			[Address(RVA = "0x94F4BC", Offset = "0x94F4BC", VA = "0x94F4BC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005458")]
		[Address(RVA = "0x94F29C", Offset = "0x94F29C", VA = "0x94F29C")]
		[DebuggerHidden]
		public _003CUpdateEqualizer_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005459")]
		[Address(RVA = "0x94F2B8", Offset = "0x94F2B8", VA = "0x94F2B8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600545C")]
		[Address(RVA = "0x94F4C4", Offset = "0x94F4C4", VA = "0x94F4C4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600545D")]
		[Address(RVA = "0x94F4D8", Offset = "0x94F4D8", VA = "0x94F4D8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40016B1")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Animator _animator;

	[Token(Token = "0x40016B2")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _stickyWildSound;

	[Token(Token = "0x40016B3")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x83777C", Offset = "0x83777C")]
	[SerializeField]
	private float _speedMovement;

	[Token(Token = "0x40016B4")]
	[FieldOffset(Offset = "0x2C")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x8377C8", Offset = "0x8377C8")]
	[SerializeField]
	private int _maxSymbols;

	[Token(Token = "0x40016B5")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x837814", Offset = "0x837814")]
	[SerializeField]
	private int _minBar;

	[Token(Token = "0x40016B6")]
	[FieldOffset(Offset = "0x34")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x837860", Offset = "0x837860")]
	[SerializeField]
	private int _maxBar;

	[Token(Token = "0x40016B7")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x8378AC", Offset = "0x8378AC")]
	[SerializeField]
	private int _buffer;

	[Token(Token = "0x40016B8")]
	[FieldOffset(Offset = "0x40")]
	private AnimationClip _animationClip;

	[Token(Token = "0x40016B9")]
	[FieldOffset(Offset = "0x48")]
	private string _animationClipName;

	[Token(Token = "0x40016BA")]
	[FieldOffset(Offset = "0x50")]
	private int _nbStickiedSymbols;

	[Token(Token = "0x40016BB")]
	[FieldOffset(Offset = "0x58")]
	private System.Random _random;

	[Token(Token = "0x40016BC")]
	[FieldOffset(Offset = "0x60")]
	private float _currentTime;

	[Token(Token = "0x40016BD")]
	[FieldOffset(Offset = "0x64")]
	private int _nbMaxFrames;

	[Token(Token = "0x40016BE")]
	[FieldOffset(Offset = "0x68")]
	private int _framePerStickiedSymbol;

	[Token(Token = "0x40016BF")]
	[FieldOffset(Offset = "0x6C")]
	private int _nbMinFrame;

	[Token(Token = "0x40016C0")]
	[FieldOffset(Offset = "0x70")]
	private int _lastCurrentFrame;

	[Token(Token = "0x40016C1")]
	[FieldOffset(Offset = "0x74")]
	private float _routineTime;

	[Token(Token = "0x40016C2")]
	[FieldOffset(Offset = "0x78")]
	private SimpleRoutine _updateEqualizerRoutine;

	[Token(Token = "0x60017F8")]
	[Address(RVA = "0x94ECE8", Offset = "0x94ECE8", VA = "0x94ECE8")]
	public CrowdCheersEqualizerController()
	{
	}

	[Token(Token = "0x60017F9")]
	[Address(RVA = "0x94ED58", Offset = "0x94ED58", VA = "0x94ED58")]
	private void Start()
	{
	}

	[Token(Token = "0x60017FA")]
	[Address(RVA = "0x94EFE4", Offset = "0x94EFE4", VA = "0x94EFE4")]
	public void InitRandomWithSeed(int seed)
	{
	}

	[Token(Token = "0x60017FB")]
	[Address(RVA = "0x94F054", Offset = "0x94F054", VA = "0x94F054")]
	public void UpdateStickiedSymbols(int nbStickiedSymbols)
	{
	}

	[Token(Token = "0x60017FC")]
	[Address(RVA = "0x94F244", Offset = "0x94F244", VA = "0x94F244")]
	private void Update()
	{
	}

	[Token(Token = "0x60017FD")]
	[Address(RVA = "0x94EF4C", Offset = "0x94EF4C", VA = "0x94EF4C")]
	[DebuggerHidden]
	private IEnumerator UpdateEqualizer(int fromFrame, int toFrame)
	{
		return null;
	}

	[Token(Token = "0x60017FE")]
	[Address(RVA = "0x94F138", Offset = "0x94F138", VA = "0x94F138")]
	private void UpdateEqualizer(bool forceUp)
	{
	}

	[Token(Token = "0x60017FF")]
	[Address(RVA = "0x94F2A4", Offset = "0x94F2A4", VA = "0x94F2A4")]
	private float GetRelativeFrameValue(int frame)
	{
		return default;
	}
}
