using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000281")]
public class MultiSpinControllerPartHandler : MonoBehaviour, IEnterSectionHandler, IExitSectionHandler, ISpinHandler
{
	[Token(Token = "0x4000E41")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82AC70", Offset = "0x82AC70")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82AC70", Offset = "0x82AC70")]
	private Action<bool> m_OnEnterPartSection;

	[Token(Token = "0x4000E42")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82ACAC", Offset = "0x82ACAC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82ACAC", Offset = "0x82ACAC")]
	private Action m_OnExitPartSection;

	[Token(Token = "0x14000087")]
	public event Action<bool> OnEnterPartSection
	{
		[Token(Token = "0x6000FA4")]
		[Address(RVA = "0xADED44", Offset = "0xADED44", VA = "0xADED44")]
		add
		{
		}
		[Token(Token = "0x6000FA5")]
		[Address(RVA = "0xADF22C", Offset = "0xADF22C", VA = "0xADF22C")]
		remove
		{
		}
	}

	[Token(Token = "0x14000088")]
	public event Action OnExitPartSection
	{
		[Token(Token = "0x6000FA6")]
		[Address(RVA = "0xADEE2C", Offset = "0xADEE2C", VA = "0xADEE2C")]
		add
		{
		}
		[Token(Token = "0x6000FA7")]
		[Address(RVA = "0xADF314", Offset = "0xADF314", VA = "0xADF314")]
		remove
		{
		}
	}

	[Token(Token = "0x6000FA3")]
	[Address(RVA = "0xAE20FC", Offset = "0xAE20FC", VA = "0xAE20FC")]
	public MultiSpinControllerPartHandler()
	{
	}

	[Token(Token = "0x6000FA8")]
	[Address(RVA = "0xAE2104", Offset = "0xAE2104", VA = "0xAE2104", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6000FA9")]
	[Address(RVA = "0xAE21B4", Offset = "0xAE21B4", VA = "0xAE21B4", Slot = "6")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6000FAA")]
	[Address(RVA = "0xAE2224", Offset = "0xAE2224", VA = "0xAE2224", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
