using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000148")]
public class KeyboardMapping : MonoBehaviour
{
	[Token(Token = "0x40005B4")]
	[FieldOffset(Offset = "0x18")]
	private List<KeyboardManager.Action> _actionsMapping;

	[Token(Token = "0x600066B")]
	[Address(RVA = "0x908FC8", Offset = "0x908FC8", VA = "0x908FC8")]
	public KeyboardMapping()
	{
	}

	[Token(Token = "0x600066C")]
	[Address(RVA = "0x908A90", Offset = "0x908A90", VA = "0x908A90")]
	public List<KeyboardManager.Action> GetActions()
	{
		return null;
	}

	[Token(Token = "0x600066D")]
	[Address(RVA = "0x8FBA84", Offset = "0x8FBA84", VA = "0x8FBA84")]
	public void RegisterAction(KeyboardManager.Action action)
	{
	}

	[Token(Token = "0x600066E")]
	[Address(RVA = "0x8FBC4C", Offset = "0x8FBC4C", VA = "0x8FBC4C")]
	public void UnregisterAction(KeyboardManager.Action action)
	{
	}

	[Token(Token = "0x600066F")]
	[Address(RVA = "0x909038", Offset = "0x909038", VA = "0x909038")]
	private void OnDestroy()
	{
	}
}
