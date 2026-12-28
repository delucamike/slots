using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004D7")]
public class WinsSplashController : MonoBehaviour
{
	[Token(Token = "0x2000D9B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8417F0", Offset = "0x8417F0")]
	private sealed class _003CStartSequence_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004436")]
		[FieldOffset(Offset = "0x10")]
		internal WinsPanel _003CwinsRoot_003E__0;

		[Token(Token = "0x4004437")]
		[FieldOffset(Offset = "0x18")]
		internal GameObject _003Croot_003E__0;

		[Token(Token = "0x4004438")]
		[FieldOffset(Offset = "0x20")]
		internal Animator _003CrootAnimator_003E__0;

		[Token(Token = "0x4004439")]
		[FieldOffset(Offset = "0x28")]
		internal WinsSplashController _0024this;

		[Token(Token = "0x400443A")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x400443B")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x400443C")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000D2F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005847")]
			[Address(RVA = "0x9EF77C", Offset = "0x9EF77C", VA = "0x9EF77C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D30")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005848")]
			[Address(RVA = "0x9EF784", Offset = "0x9EF784", VA = "0x9EF784", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005845")]
		[Address(RVA = "0x9EF400", Offset = "0x9EF400", VA = "0x9EF400")]
		[DebuggerHidden]
		public _003CStartSequence_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005846")]
		[Address(RVA = "0x9EF408", Offset = "0x9EF408", VA = "0x9EF408", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005849")]
		[Address(RVA = "0x9EF78C", Offset = "0x9EF78C", VA = "0x9EF78C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600584A")]
		[Address(RVA = "0x9EF7A0", Offset = "0x9EF7A0", VA = "0x9EF7A0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001D8A")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _rootName;

	[Token(Token = "0x4001D8B")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _splashWinOutro;

	[Token(Token = "0x4001D8C")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _sfxSequenceStart;

	[Token(Token = "0x4001D8D")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8417A4", Offset = "0x8417A4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8417A4", Offset = "0x8417A4")]
	private Action<WinsPanel> m_OnCreated;

	[Token(Token = "0x140000CF")]
	public event Action<WinsPanel> OnCreated
	{
		[Token(Token = "0x6001E3D")]
		[Address(RVA = "0x9EF144", Offset = "0x9EF144", VA = "0x9EF144")]
		add
		{
		}
		[Token(Token = "0x6001E3E")]
		[Address(RVA = "0x9EF22C", Offset = "0x9EF22C", VA = "0x9EF22C")]
		remove
		{
		}
	}

	[Token(Token = "0x6001E3C")]
	[Address(RVA = "0x9EF0DC", Offset = "0x9EF0DC", VA = "0x9EF0DC")]
	public WinsSplashController()
	{
	}

	[Token(Token = "0x6001E3F")]
	[Address(RVA = "0x9EF314", Offset = "0x9EF314", VA = "0x9EF314")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001E40")]
	[Address(RVA = "0x9EF394", Offset = "0x9EF394", VA = "0x9EF394")]
	[DebuggerHidden]
	private IEnumerator StartSequence()
	{
		return null;
	}
}
