using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200009D")]
public class FreeTrialDelegate : DelegateObject
{
	[Token(Token = "0x2000A93")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81D0EC", Offset = "0x81D0EC")]
	private sealed class _003CCollectPiggyAndDeletePanel_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40034AE")]
		[FieldOffset(Offset = "0x10")]
		internal PiggyButtonController _003C_piggyController_003E__0;

		[Token(Token = "0x40034AF")]
		[FieldOffset(Offset = "0x18")]
		internal Animator _003C_piggyAnimator_003E__1;

		[Token(Token = "0x40034B0")]
		[FieldOffset(Offset = "0x20")]
		internal FreeTrialDelegate _0024this;

		[Token(Token = "0x40034B1")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40034B2")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40034B3")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000923")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60049B6")]
			[Address(RVA = "0x18E5B10", Offset = "0x18E5B10", VA = "0x18E5B10", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000924")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60049B7")]
			[Address(RVA = "0x18E5B18", Offset = "0x18E5B18", VA = "0x18E5B18", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60049B4")]
		[Address(RVA = "0x18E5880", Offset = "0x18E5880", VA = "0x18E5880")]
		[DebuggerHidden]
		public _003CCollectPiggyAndDeletePanel_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60049B5")]
		[Address(RVA = "0x18E5888", Offset = "0x18E5888", VA = "0x18E5888", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60049B8")]
		[Address(RVA = "0x18E5B20", Offset = "0x18E5B20", VA = "0x18E5B20", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60049B9")]
		[Address(RVA = "0x18E5B34", Offset = "0x18E5B34", VA = "0x18E5B34", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400038A")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _collectAnimEndState;

	[Token(Token = "0x600049F")]
	[Address(RVA = "0x18E5574", Offset = "0x18E5574", VA = "0x18E5574")]
	public FreeTrialDelegate()
	{
	}

	[Token(Token = "0x60004A0")]
	[Address(RVA = "0x18E55CC", Offset = "0x18E55CC", VA = "0x18E55CC", Slot = "4")]
	public override void PerformAction(string parameter)
	{
	}

	[Token(Token = "0x60004A1")]
	[Address(RVA = "0x18E5814", Offset = "0x18E5814", VA = "0x18E5814")]
	[DebuggerHidden]
	private IEnumerator CollectPiggyAndDeletePanel()
	{
		return null;
	}

	[Token(Token = "0x60004A2")]
	[Address(RVA = "0x18E5700", Offset = "0x18E5700", VA = "0x18E5700")]
	private void HidePanel(BasePanel panel)
	{
	}
}
