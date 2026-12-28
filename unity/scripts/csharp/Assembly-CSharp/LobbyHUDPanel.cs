using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200043D")]
public class LobbyHUDPanel : BasePanel<LobbyHUDPanel>
{
	[Token(Token = "0x4001963")]
	[FieldOffset(Offset = "0xA8")]
	private List<LobbySlotButton> _slotBtnList;

	[Token(Token = "0x4001964")]
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	private GameObject _streakContent;

	[Token(Token = "0x4001965")]
	[FieldOffset(Offset = "0xB8")]
	private SpecialEventsData _specialEventsDB;

	[Token(Token = "0x4001966")]
	private const string _kQuitConfirmationTitle = "Popup_CloseApp_title";

	[Token(Token = "0x4001967")]
	private const string _kQuitConfirmationDesc = "Popup_CloseApp_desc";

	[Token(Token = "0x4001968")]
	private const string _kQuitConfirmationOk = "btn_yes";

	[Token(Token = "0x4001969")]
	private const string _kQuitConfirmationCancel = "btn_no";

	[Token(Token = "0x6001A49")]
	[Address(RVA = "0x916518", Offset = "0x916518", VA = "0x916518")]
	public LobbyHUDPanel()
	{
	}

	[Token(Token = "0x6001A4A")]
	[Address(RVA = "0x916568", Offset = "0x916568", VA = "0x916568", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001A4B")]
	[Address(RVA = "0x916AB8", Offset = "0x916AB8", VA = "0x916AB8", Slot = "11")]
	protected override void OnDeactivate()
	{
	}

	[Token(Token = "0x6001A4C")]
	[Address(RVA = "0x916F74", Offset = "0x916F74", VA = "0x916F74")]
	private void OnLevelUpdateHandler(int levelGain)
	{
	}

	[Token(Token = "0x6001A4D")]
	[Address(RVA = "0x917008", Offset = "0x917008", VA = "0x917008")]
	private void UpdateUIAfterEventExpiration(SpecialEvent specialEvent)
	{
	}

	[Token(Token = "0x6001A4E")]
	[Address(RVA = "0x91700C", Offset = "0x91700C", VA = "0x91700C")]
	public void RefreshSlotButtonStates()
	{
	}

	[Token(Token = "0x6001A4F")]
	[Address(RVA = "0x91747C", Offset = "0x91747C", VA = "0x91747C")]
	private void OnShopOpenedHandler()
	{
	}

	[Token(Token = "0x6001A50")]
	[Address(RVA = "0x917590", Offset = "0x917590", VA = "0x917590")]
	private void OnShopClosedHandler()
	{
	}

	[Token(Token = "0x6001A51")]
	[Address(RVA = "0x9176A4", Offset = "0x9176A4", VA = "0x9176A4", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001A52")]
	[Address(RVA = "0x917A10", Offset = "0x917A10", VA = "0x917A10")]
	private void OnConfirmQuit()
	{
	}
}
