using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200023E")]
public class RelatedSpinControllersHandler : MonoBehaviour, IEnterSectionHandler, IExitSectionHandler, ICellRefreshHandler, ISpinHandler
{
	[Token(Token = "0x4000CBA")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<SpinController> _relatedSpinControllers;

	[Token(Token = "0x6000E2E")]
	[Address(RVA = "0xA2065C", Offset = "0xA2065C", VA = "0xA2065C")]
	public RelatedSpinControllersHandler()
	{
	}

	[Token(Token = "0x6000E2F")]
	[Address(RVA = "0xA20664", Offset = "0xA20664", VA = "0xA20664", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6000E30")]
	[Address(RVA = "0xA20774", Offset = "0xA20774", VA = "0xA20774", Slot = "6")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6000E31")]
	[Address(RVA = "0xA20894", Offset = "0xA20894", VA = "0xA20894", Slot = "7")]
	public void HandleCellRefresh()
	{
	}

	[Token(Token = "0x6000E32")]
	[Address(RVA = "0xA209A8", Offset = "0xA209A8", VA = "0xA209A8", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
