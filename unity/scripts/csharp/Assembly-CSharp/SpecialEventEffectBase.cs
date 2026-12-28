using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000378")]
public abstract class SpecialEventEffectBase
{
	[Token(Token = "0x2000379")]
	public struct Modification
	{
		[Token(Token = "0x4001525")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public string Target;

		[Token(Token = "0x4001526")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public string Value;
	}

	[Token(Token = "0x4001523")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	[SerializeField]
	protected Dictionary<string, Modification> _activeModifications;

	[Token(Token = "0x4001524")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835E60", Offset = "0x835E60")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x835E60", Offset = "0x835E60")]
	private static Action m_OnActivate;

	[Token(Token = "0x1400009F")]
	public static event Action OnActivate
	{
		[Token(Token = "0x600160D")]
		[Address(RVA = "0xA891A0", Offset = "0xA891A0", VA = "0xA891A0")]
		add
		{
		}
		[Token(Token = "0x600160E")]
		[Address(RVA = "0xA892A4", Offset = "0xA892A4", VA = "0xA892A4")]
		remove
		{
		}
	}

	[Token(Token = "0x600160A")]
	[Address(RVA = "0xA89130", Offset = "0xA89130", VA = "0xA89130")]
	protected SpecialEventEffectBase()
	{
	}

	[Token(Token = "0x600160B")]
	protected abstract void ActivateEffect(string effectId, string target, string value, DateTime startTime, Dictionary<string, string> customData);

	[Token(Token = "0x600160C")]
	protected abstract void DeactivateEffect(string effectId);

	[Token(Token = "0x600160F")]
	[Address(RVA = "0xA893A8", Offset = "0xA893A8", VA = "0xA893A8", Slot = "6")]
	public virtual void FillCustomValue(SpecialEvent specialEvent, Dictionary<string, string> customValue)
	{
	}

	[Token(Token = "0x6001610")]
	[Address(RVA = "0xA893AC", Offset = "0xA893AC", VA = "0xA893AC", Slot = "7")]
	public virtual string GetCustomValueStr(Dictionary<string, string> dictionary)
	{
		return null;
	}

	[Token(Token = "0x6001611")]
	[Address(RVA = "0xA89414", Offset = "0xA89414", VA = "0xA89414")]
	public void Activate(string effectId, string target, string value, [Optional] DateTime startTime, [Optional] Dictionary<string, string> customData)
	{
	}

	[Token(Token = "0x6001612")]
	[Address(RVA = "0xA895B0", Offset = "0xA895B0", VA = "0xA895B0", Slot = "8")]
	public virtual void Deactivate(string effectId)
	{
	}

	[Token(Token = "0x6001613")]
	[Address(RVA = "0xA89544", Offset = "0xA89544", VA = "0xA89544")]
	public bool EffectIsActive(string id)
	{
		return default;
	}

	[Token(Token = "0x6001614")]
	[Address(RVA = "0xA89650", Offset = "0xA89650", VA = "0xA89650")]
	public void ClearActiveModifications()
	{
	}
}
