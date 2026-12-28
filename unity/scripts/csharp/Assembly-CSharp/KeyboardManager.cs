using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x200018E")]
public class KeyboardManager : ManagerSingleton<KeyboardManager>
{
	[Token(Token = "0x200018F")]
	public class Action
	{
		[Token(Token = "0x2000190")]
		public delegate bool CanCallCallback();

		[Token(Token = "0x2000191")]
		public enum KeyPressType
		{
			[Token(Token = "0x400074D")]
			Down,
			[Token(Token = "0x400074E")]
			Up,
			[Token(Token = "0x400074F")]
			Hold
		}

		[Token(Token = "0x4000747")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private KeyCode _keyToPress;

		[Token(Token = "0x4000748")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private UnityAction _callback;

		[Token(Token = "0x4000749")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		private KeyPressType _keyPressType;

		[Token(Token = "0x400074A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		private CanCallCallback _canTriggerKey;

		[Token(Token = "0x400074B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820434", Offset = "0x820434")]
		private static CanCallCallback _003C_003Ef__am_0024cache0;

		[Token(Token = "0x170000D1")]
		public KeyCode KeyToPress
		{
			[Token(Token = "0x6000826")]
			[Address(RVA = "0x908D20", Offset = "0x908D20", VA = "0x908D20")]
			get
			{
				return default;
			}
			[Token(Token = "0x6000827")]
			[Address(RVA = "0x908D28", Offset = "0x908D28", VA = "0x908D28")]
			set
			{
			}
		}

		[Token(Token = "0x6000824")]
		[Address(RVA = "0x8FB9A4", Offset = "0x8FB9A4", VA = "0x8FB9A4")]
		public Action(KeyCode key, UnityAction callback, [Optional] CanCallCallback predicate, KeyPressType keyPressType = KeyPressType.Up)
		{
		}

		[Token(Token = "0x6000825")]
		[Address(RVA = "0x908C9C", Offset = "0x908C9C", VA = "0x908C9C")]
		public Action(Action actionToCopy)
		{
		}

		[Token(Token = "0x6000828")]
		[Address(RVA = "0x908AC0", Offset = "0x908AC0", VA = "0x908AC0")]
		public void Execute()
		{
		}

		[Token(Token = "0x6000829")]
		[Address(RVA = "0x908F28", Offset = "0x908F28", VA = "0x908F28")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820444", Offset = "0x820444")]
		private static bool _003CAction_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x4000744")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	public bool ShouldIgnoreKeyboardInput;

	[Token(Token = "0x4000745")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private Dictionary<string, List<KeyboardMapping>> _keyDictionnary;

	[Token(Token = "0x4000746")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820414", Offset = "0x820414")]
	private static Action<Action> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x600081F")]
	[Address(RVA = "0x908270", Offset = "0x908270", VA = "0x908270")]
	public KeyboardManager()
	{
	}

	[Token(Token = "0x6000820")]
	[Address(RVA = "0x908308", Offset = "0x908308", VA = "0x908308")]
	public void SetFocus(KeyboardMapping mapping, string layer = "")
	{
	}

	[Token(Token = "0x6000821")]
	[Address(RVA = "0x9085CC", Offset = "0x9085CC", VA = "0x9085CC")]
	public void ReleaseFocus(KeyboardMapping mapping)
	{
	}

	[Token(Token = "0x6000822")]
	[Address(RVA = "0x908870", Offset = "0x908870", VA = "0x908870")]
	private void Update()
	{
	}

	[Token(Token = "0x6000823")]
	[Address(RVA = "0x908A98", Offset = "0x908A98", VA = "0x908A98")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820424", Offset = "0x820424")]
	private static void _003CUpdate_003Em__0(Action action)
	{
	}
}
