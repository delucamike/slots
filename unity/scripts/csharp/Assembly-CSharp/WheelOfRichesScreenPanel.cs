using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x2000481")]
public class WheelOfRichesScreenPanel : BaseTemplatePanel
{
	[Token(Token = "0x2000D67")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83E93C", Offset = "0x83E93C")]
	private sealed class _003CWaitForPlayerInput_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000D6A")]
		private sealed class _003CWaitForPlayerInput_003Ec__AnonStorey3
		{
			[Token(Token = "0x4004309")]
			[FieldOffset(Offset = "0x10")]
			internal bool wait;

			[Token(Token = "0x400430A")]
			[FieldOffset(Offset = "0x18")]
			internal _003CWaitForPlayerInput_003Ec__Iterator0 _003C_003Ef__ref_00240;

			[Token(Token = "0x6005751")]
			[Address(RVA = "0x9DF470", Offset = "0x9DF470", VA = "0x9DF470")]
			public _003CWaitForPlayerInput_003Ec__AnonStorey3()
			{
			}

			[Token(Token = "0x6005752")]
			[Address(RVA = "0x9DF500", Offset = "0x9DF500", VA = "0x9DF500")]
			internal void _003C_003Em__0()
			{
			}
		}

		[Token(Token = "0x40042F5")]
		[FieldOffset(Offset = "0x10")]
		internal Button _003Cbtn_003E__0;

		[Token(Token = "0x40042F6")]
		[FieldOffset(Offset = "0x18")]
		internal UnityAction _003Caction_003E__0;

		[Token(Token = "0x40042F7")]
		[FieldOffset(Offset = "0x20")]
		internal KeyboardManager.Action _003CkeyboardAction_003E__0;

		[Token(Token = "0x40042F8")]
		[FieldOffset(Offset = "0x28")]
		internal WheelOfRichesScreenPanel _0024this;

		[Token(Token = "0x40042F9")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x40042FA")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x40042FB")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x40042FC")]
		[FieldOffset(Offset = "0x40")]
		private _003CWaitForPlayerInput_003Ec__AnonStorey3 _0024locvar0;

		[Token(Token = "0x17000CE3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005741")]
			[Address(RVA = "0x9DF478", Offset = "0x9DF478", VA = "0x9DF478", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CE4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005742")]
			[Address(RVA = "0x9DF480", Offset = "0x9DF480", VA = "0x9DF480", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600573F")]
		[Address(RVA = "0x9DEE64", Offset = "0x9DEE64", VA = "0x9DEE64")]
		[DebuggerHidden]
		public _003CWaitForPlayerInput_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005740")]
		[Address(RVA = "0x9DF0A0", Offset = "0x9DF0A0", VA = "0x9DF0A0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005743")]
		[Address(RVA = "0x9DF488", Offset = "0x9DF488", VA = "0x9DF488", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005744")]
		[Address(RVA = "0x9DF49C", Offset = "0x9DF49C", VA = "0x9DF49C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D68")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83E99C", Offset = "0x83E99C")]
	private sealed class _003CWaitForWheelAnimation_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40042FD")]
		[FieldOffset(Offset = "0x10")]
		internal int wheelIndex;

		[Token(Token = "0x40042FE")]
		[FieldOffset(Offset = "0x14")]
		internal Quaternion _003CparentRotation_003E__0;

		[Token(Token = "0x40042FF")]
		[FieldOffset(Offset = "0x24")]
		internal Quaternion _003CanchorRotation_003E__0;

		[Token(Token = "0x4004300")]
		[FieldOffset(Offset = "0x34")]
		internal Quaternion _003CendRot_003E__0;

		[Token(Token = "0x4004301")]
		[FieldOffset(Offset = "0x48")]
		internal WheelOfRichesScreenPanel _0024this;

		[Token(Token = "0x4004302")]
		[FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x4004303")]
		[FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x4004304")]
		[FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x17000CE5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005747")]
			[Address(RVA = "0x9DF838", Offset = "0x9DF838", VA = "0x9DF838", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CE6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005748")]
			[Address(RVA = "0x9DF840", Offset = "0x9DF840", VA = "0x9DF840", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005745")]
		[Address(RVA = "0x9DEE6C", Offset = "0x9DEE6C", VA = "0x9DEE6C")]
		[DebuggerHidden]
		public _003CWaitForWheelAnimation_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005746")]
		[Address(RVA = "0x9DF508", Offset = "0x9DF508", VA = "0x9DF508", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005749")]
		[Address(RVA = "0x9DF848", Offset = "0x9DF848", VA = "0x9DF848", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600574A")]
		[Address(RVA = "0x9DF85C", Offset = "0x9DF85C", VA = "0x9DF85C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D69")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83E9FC", Offset = "0x83E9FC")]
	private sealed class _003CWaitForCongratulationsScreen_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004305")]
		[FieldOffset(Offset = "0x10")]
		internal WinsPanel _003CwinsRoot_003E__0;

		[Token(Token = "0x4004306")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4004307")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4004308")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000CE7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600574D")]
			[Address(RVA = "0x9DF018", Offset = "0x9DF018", VA = "0x9DF018", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CE8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600574E")]
			[Address(RVA = "0x9DF020", Offset = "0x9DF020", VA = "0x9DF020", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600574B")]
		[Address(RVA = "0x9DEE74", Offset = "0x9DEE74", VA = "0x9DEE74")]
		[DebuggerHidden]
		public _003CWaitForCongratulationsScreen_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x600574C")]
		[Address(RVA = "0x9DEE7C", Offset = "0x9DEE7C", VA = "0x9DEE7C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600574F")]
		[Address(RVA = "0x9DF028", Offset = "0x9DF028", VA = "0x9DF028", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005750")]
		[Address(RVA = "0x9DF03C", Offset = "0x9DF03C", VA = "0x9DF03C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001BA7")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	public Animator _flowAnimator;

	[Token(Token = "0x4001BA8")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	public Transform Content;

	[Token(Token = "0x4001BA9")]
	[FieldOffset(Offset = "0xD8")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83E868", Offset = "0x83E868")]
	public List<Text> PrizeTexts;

	[Token(Token = "0x4001BAA")]
	[FieldOffset(Offset = "0xE0")]
	public List<Transform> PrizeAnchors;

	[Token(Token = "0x4001BAB")]
	[FieldOffset(Offset = "0xE8")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83E8A0", Offset = "0x83E8A0")]
	[ReadOnly]
	public string WaitInputAnimState;

	[Token(Token = "0x4001BAC")]
	[FieldOffset(Offset = "0xF0")]
	[ReadOnly]
	public string EndState;

	[Token(Token = "0x4001BAD")]
	[FieldOffset(Offset = "0xF8")]
	[ReadOnly]
	public string SpinTriggerName;

	[Token(Token = "0x4001BAE")]
	[FieldOffset(Offset = "0x100")]
	private IdleSlotController _currentIdleSlot;

	[Token(Token = "0x6001C61")]
	[Address(RVA = "0x9DED10", Offset = "0x9DED10", VA = "0x9DED10")]
	public WheelOfRichesScreenPanel()
	{
	}

	[Token(Token = "0x6001C62")]
	[Address(RVA = "0x9DED88", Offset = "0x9DED88", VA = "0x9DED88", Slot = "8")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6001C63")]
	[Address(RVA = "0x9DEE5C", Offset = "0x9DEE5C", VA = "0x9DEE5C", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001C64")]
	[Address(RVA = "0x9DEB1C", Offset = "0x9DEB1C", VA = "0x9DEB1C")]
	[DebuggerHidden]
	public IEnumerator WaitForPlayerInput()
	{
		return null;
	}

	[Token(Token = "0x6001C65")]
	[Address(RVA = "0x9DEB88", Offset = "0x9DEB88", VA = "0x9DEB88")]
	[DebuggerHidden]
	public IEnumerator WaitForWheelAnimation(int wheelIndex)
	{
		return null;
	}

	[Token(Token = "0x6001C66")]
	[Address(RVA = "0x9DEC14", Offset = "0x9DEC14", VA = "0x9DEC14")]
	[DebuggerHidden]
	public IEnumerator WaitForCongratulationsScreen()
	{
		return null;
	}
}
