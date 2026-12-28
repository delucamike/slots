using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000454")]
public class PrivacySettingsPopupPanel : BaseTemplatePanel
{
	[Token(Token = "0x2000D30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83C028", Offset = "0x83C028")]
	private sealed class _003CWaitForAnimAndDeletePanel_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40041E4")]
		[FieldOffset(Offset = "0x10")]
		internal Animator _003Canimator_003E__0;

		[Token(Token = "0x40041E5")]
		[FieldOffset(Offset = "0x18")]
		internal PrivacySettingsPopupPanel _0024this;

		[Token(Token = "0x40041E6")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40041E7")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40041E8")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000C85")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005608")]
			[Address(RVA = "0x98FB90", Offset = "0x98FB90", VA = "0x98FB90", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C86")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005609")]
			[Address(RVA = "0x98FB98", Offset = "0x98FB98", VA = "0x98FB98", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005606")]
		[Address(RVA = "0x98F9F4", Offset = "0x98F9F4", VA = "0x98F9F4")]
		[DebuggerHidden]
		public _003CWaitForAnimAndDeletePanel_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005607")]
		[Address(RVA = "0x98F9FC", Offset = "0x98F9FC", VA = "0x98F9FC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600560A")]
		[Address(RVA = "0x98FBA0", Offset = "0x98FBA0", VA = "0x98FBA0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600560B")]
		[Address(RVA = "0x98FBB4", Offset = "0x98FBB4", VA = "0x98FBB4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001A11")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private PrivacySetting[] _privacySettings;

	[Token(Token = "0x4001A12")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private string _outTrigger;

	[Token(Token = "0x4001A13")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private string _endState;

	[Token(Token = "0x4001A14")]
	[FieldOffset(Offset = "0xE0")]
	private SimpleRoutine _closeRoutine;

	[Token(Token = "0x6001AF8")]
	[Address(RVA = "0x98F800", Offset = "0x98F800", VA = "0x98F800")]
	public PrivacySettingsPopupPanel()
	{
	}

	[Token(Token = "0x6001AF9")]
	[Address(RVA = "0x98F868", Offset = "0x98F868", VA = "0x98F868", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001AFA")]
	[Address(RVA = "0x98F898", Offset = "0x98F898", VA = "0x98F898")]
	public void ConfirmAndClose()
	{
	}

	[Token(Token = "0x6001AFB")]
	[Address(RVA = "0x98F988", Offset = "0x98F988", VA = "0x98F988")]
	[DebuggerHidden]
	private IEnumerator WaitForAnimAndDeletePanel()
	{
		return null;
	}
}
