using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20007A0")]
public class UIBackgroundManager : ManagerSingleton<UIBackgroundManager>
{
	[Token(Token = "0x2000E1B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A9BC", Offset = "0x84A9BC")]
	private sealed class _003CDeactivateElements_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40046BA")]
		[FieldOffset(Offset = "0x10")]
		internal UIBackgroundManager _0024this;

		[Token(Token = "0x40046BB")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40046BC")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40046BD")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000DCB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005A8D")]
			[Address(RVA = "0x8DA034", Offset = "0x8DA034", VA = "0x8DA034", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DCC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005A8E")]
			[Address(RVA = "0x8DA03C", Offset = "0x8DA03C", VA = "0x8DA03C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005A8B")]
		[Address(RVA = "0x8D9B94", Offset = "0x8D9B94", VA = "0x8D9B94")]
		[DebuggerHidden]
		public _003CDeactivateElements_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005A8C")]
		[Address(RVA = "0x8D9D3C", Offset = "0x8D9D3C", VA = "0x8D9D3C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005A8F")]
		[Address(RVA = "0x8DA044", Offset = "0x8DA044", VA = "0x8DA044", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005A90")]
		[Address(RVA = "0x8DA058", Offset = "0x8DA058", VA = "0x8DA058", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40027F6")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Animator _animator;

	[Token(Token = "0x40027F7")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Camera _camera;

	[Token(Token = "0x40027F8")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private ParticleSystem[] _particleSystems;

	[Token(Token = "0x40027F9")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private GameObject[] _toActivate;

	[Token(Token = "0x40027FA")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float _deactivateElementsDelay;

	[Token(Token = "0x17000473")]
	[field: Token(Token = "0x40027FB")]
	[field: FieldOffset(Offset = "0x3C")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A950", Offset = "0x84A950")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84A950", Offset = "0x84A950")]
	public bool IsActive
	{
		[Token(Token = "0x6002B8A")]
		[Address(RVA = "0x8D974C", Offset = "0x8D974C", VA = "0x8D974C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A98C", Offset = "0x84A98C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002B8B")]
		[Address(RVA = "0x8D9754", Offset = "0x8D9754", VA = "0x8D9754")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A99C", Offset = "0x84A99C")]
		private set
		{
		}
	}

	[Token(Token = "0x6002B89")]
	[Address(RVA = "0x8D96D4", Offset = "0x8D96D4", VA = "0x8D96D4")]
	public UIBackgroundManager()
	{
	}

	[Token(Token = "0x6002B8C")]
	[Address(RVA = "0x8D9760", Offset = "0x8D9760", VA = "0x8D9760", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6002B8D")]
	[Address(RVA = "0x8D97F4", Offset = "0x8D97F4", VA = "0x8D97F4")]
	private void Update()
	{
	}

	[Token(Token = "0x6002B8E")]
	[Address(RVA = "0x8D98CC", Offset = "0x8D98CC", VA = "0x8D98CC")]
	public void ShowBackground()
	{
	}

	[Token(Token = "0x6002B8F")]
	[Address(RVA = "0x8D9AE0", Offset = "0x8D9AE0", VA = "0x8D9AE0")]
	public void HideBackground()
	{
	}

	[Token(Token = "0x6002B90")]
	[Address(RVA = "0x8D97C8", Offset = "0x8D97C8", VA = "0x8D97C8")]
	private void DeactivateBackground()
	{
	}

	[Token(Token = "0x6002B91")]
	[Address(RVA = "0x8D9B28", Offset = "0x8D9B28", VA = "0x8D9B28")]
	[DebuggerHidden]
	private IEnumerator DeactivateElements()
	{
		return null;
	}

	[Token(Token = "0x6002B92")]
	[Address(RVA = "0x8D9B9C", Offset = "0x8D9B9C", VA = "0x8D9B9C")]
	public void ClearToGrey()
	{
	}

	[Token(Token = "0x6002B93")]
	[Address(RVA = "0x8D9C54", Offset = "0x8D9C54", VA = "0x8D9C54")]
	public void ClearToBlack()
	{
	}

	[Token(Token = "0x6002B94")]
	[Address(RVA = "0x8D9D0C", Offset = "0x8D9D0C", VA = "0x8D9D0C")]
	public void ClearDepthOnly()
	{
	}
}
