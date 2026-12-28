using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using DDI.Utility;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003F4")]
public class WorldQuickAccess : MonoBehaviour
{
	[Token(Token = "0x2000CE4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x838A38", Offset = "0x838A38")]
	private sealed class _003CSetupButton_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004065")]
		[FieldOffset(Offset = "0x10")]
		internal ChangeSceneTransition sceneTransition;

		[Token(Token = "0x4004066")]
		[FieldOffset(Offset = "0x18")]
		internal WorldQuickAccess _0024this;

		[Token(Token = "0x4004067")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4004068")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4004069")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000C1D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005494")]
			[Address(RVA = "0x1767DB8", Offset = "0x1767DB8", VA = "0x1767DB8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C1E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005495")]
			[Address(RVA = "0x1767DC0", Offset = "0x1767DC0", VA = "0x1767DC0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005492")]
		[Address(RVA = "0x1767B00", Offset = "0x1767B00", VA = "0x1767B00")]
		[DebuggerHidden]
		public _003CSetupButton_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005493")]
		[Address(RVA = "0x1767B08", Offset = "0x1767B08", VA = "0x1767B08", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005496")]
		[Address(RVA = "0x1767DC8", Offset = "0x1767DC8", VA = "0x1767DC8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005497")]
		[Address(RVA = "0x1767DDC", Offset = "0x1767DDC", VA = "0x1767DDC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001793")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObject _worldButton;

	[Token(Token = "0x600188F")]
	[Address(RVA = "0x17679A4", Offset = "0x17679A4", VA = "0x17679A4")]
	public WorldQuickAccess()
	{
	}

	[Token(Token = "0x6001890")]
	[Address(RVA = "0x17679AC", Offset = "0x17679AC", VA = "0x17679AC")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001891")]
	[Address(RVA = "0x1767A74", Offset = "0x1767A74", VA = "0x1767A74")]
	[DebuggerHidden]
	private IEnumerator SetupButton(ChangeSceneTransition sceneTransition)
	{
		return null;
	}
}
