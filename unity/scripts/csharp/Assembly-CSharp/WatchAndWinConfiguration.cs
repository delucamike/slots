using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004D4")]
public class WatchAndWinConfiguration : MonoBehaviour
{
	[Token(Token = "0x2000D9A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8416D4", Offset = "0x8416D4")]
	private sealed class _003CPlayAnimation_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004431")]
		[FieldOffset(Offset = "0x10")]
		internal bool correctAnswer;

		[Token(Token = "0x4004432")]
		[FieldOffset(Offset = "0x18")]
		internal WatchAndWinConfiguration _0024this;

		[Token(Token = "0x4004433")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4004434")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4004435")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000D2D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005841")]
			[Address(RVA = "0x9D826C", Offset = "0x9D826C", VA = "0x9D826C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D2E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005842")]
			[Address(RVA = "0x9D8274", Offset = "0x9D8274", VA = "0x9D8274", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600583F")]
		[Address(RVA = "0x9D8040", Offset = "0x9D8040", VA = "0x9D8040")]
		[DebuggerHidden]
		public _003CPlayAnimation_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005840")]
		[Address(RVA = "0x9D8048", Offset = "0x9D8048", VA = "0x9D8048", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005843")]
		[Address(RVA = "0x9D827C", Offset = "0x9D827C", VA = "0x9D827C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005844")]
		[Address(RVA = "0x9D8290", Offset = "0x9D8290", VA = "0x9D8290", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001D7B")]
	[FieldOffset(Offset = "0x18")]
	public TextMeshProUGUI[] Symbols;

	[Token(Token = "0x4001D7C")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _pickedBool;

	[Token(Token = "0x4001D7D")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _endState;

	[Token(Token = "0x4001D7E")]
	[FieldOffset(Offset = "0x30")]
	[HideInInspector]
	public string ConfigurationId;

	[Token(Token = "0x4001D7F")]
	[FieldOffset(Offset = "0x38")]
	private Button _button;

	[Token(Token = "0x4001D80")]
	[FieldOffset(Offset = "0x40")]
	private Animator _animator;

	[Token(Token = "0x6001E34")]
	[Address(RVA = "0x9D7E74", Offset = "0x9D7E74", VA = "0x9D7E74")]
	public WatchAndWinConfiguration()
	{
	}

	[Token(Token = "0x6001E35")]
	[Address(RVA = "0x9D7EDC", Offset = "0x9D7EDC", VA = "0x9D7EDC")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001E36")]
	[Address(RVA = "0x9D7FAC", Offset = "0x9D7FAC", VA = "0x9D7FAC")]
	[DebuggerHidden]
	public IEnumerator PlayAnimation(bool correctAnswer)
	{
		return null;
	}
}
