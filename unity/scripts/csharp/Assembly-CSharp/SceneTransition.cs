using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

[Token(Token = "0x2000529")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x842D30", Offset = "0x842D30")]
public class SceneTransition : MonoBehaviour
{
	[Token(Token = "0x2000DAF")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x842DA4", Offset = "0x842DA4")]
	private sealed class _003CTransit_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40044A2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal EventSystem _003C_initialEventSystem_003E__0;

		[Token(Token = "0x40044A3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal Action OnFadeInComplete;

		[Token(Token = "0x40044A4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal EventSystem _003C_eventsystem_003E__0;

		[Token(Token = "0x40044A5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal Action OnFadeOutComplete;

		[Token(Token = "0x40044A6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal SceneTransition _0024this;

		[Token(Token = "0x40044A7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x40044A8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x40044A9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000D53")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60058B8")]
			[Address(RVA = "0x9647CC", Offset = "0x9647CC", VA = "0x9647CC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D54")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60058B9")]
			[Address(RVA = "0x9647D4", Offset = "0x9647D4", VA = "0x9647D4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60058B6")]
		[Address(RVA = "0x9642F8", Offset = "0x9642F8", VA = "0x9642F8")]
		[DebuggerHidden]
		public _003CTransit_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60058B7")]
		[Address(RVA = "0x96434C", Offset = "0x96434C", VA = "0x96434C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60058BA")]
		[Address(RVA = "0x9647DC", Offset = "0x9647DC", VA = "0x9647DC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60058BB")]
		[Address(RVA = "0x9647F0", Offset = "0x9647F0", VA = "0x9647F0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001E7A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private bool _fadingIn;

	[Token(Token = "0x4001E7B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x19")]
	private bool _idle;

	[Token(Token = "0x4001E7C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1A")]
	private bool _fadingOut;

	[Token(Token = "0x4001E7D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private Animator _animator;

	[Token(Token = "0x4001E7E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private SimpleRoutine _routine;

	[Token(Token = "0x6001F8B")]
	[Address(RVA = "0x964158", Offset = "0x964158", VA = "0x964158")]
	public SceneTransition()
	{
	}

	[Token(Token = "0x6001F8C")]
	[Address(RVA = "0x964160", Offset = "0x964160", VA = "0x964160")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001F8D")]
	[Address(RVA = "0x9641B8", Offset = "0x9641B8", VA = "0x9641B8")]
	public void StartTransition([Optional] Action OnFadeInComplete, [Optional] Action OnFadeOutComplete)
	{
	}

	[Token(Token = "0x6001F8E")]
	[Address(RVA = "0x964258", Offset = "0x964258", VA = "0x964258")]
	[DebuggerHidden]
	private IEnumerator Transit(Action OnFadeInComplete, Action OnFadeOutComplete)
	{
		return null;
	}

	[Token(Token = "0x6001F8F")]
	[Address(RVA = "0x964300", Offset = "0x964300", VA = "0x964300")]
	public void AnimatorFinishedTransitionIn()
	{
	}

	[Token(Token = "0x6001F90")]
	[Address(RVA = "0x964308", Offset = "0x964308", VA = "0x964308")]
	public void FinishedLoading()
	{
	}

	[Token(Token = "0x6001F91")]
	[Address(RVA = "0x964310", Offset = "0x964310", VA = "0x964310")]
	public void AnimatorFinishedTransitionOut()
	{
	}

	[Token(Token = "0x6001F92")]
	[Address(RVA = "0x964318", Offset = "0x964318", VA = "0x964318")]
	private void OnDestroy()
	{
	}
}
