using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200031F")]
public class SymbolVisualSwitcherHandler : MonoBehaviour, IEnterSectionHandler, IExitSectionHandler, ISpinHandler
{
	[Token(Token = "0x600134D")]
	[Address(RVA = "0xA54588", Offset = "0xA54588", VA = "0xA54588")]
	public SymbolVisualSwitcherHandler()
	{
	}

	[Token(Token = "0x600134E")]
	[Address(RVA = "0xA54590", Offset = "0xA54590", VA = "0xA54590", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x600134F")]
	[Address(RVA = "0xA545FC", Offset = "0xA545FC", VA = "0xA545FC", Slot = "6")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6001350")]
	[Address(RVA = "0xA54664", Offset = "0xA54664", VA = "0xA54664", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
