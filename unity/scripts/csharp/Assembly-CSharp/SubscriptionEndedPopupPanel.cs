using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200046F")]
public class SubscriptionEndedPopupPanel : BaseTemplatePanel
{
	[Token(Token = "0x4001ACA")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private LocalizeComponent _localizePrice;

	[Token(Token = "0x4001ACB")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private GameObject _payingButton;

	[Token(Token = "0x4001ACC")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private GameObject _activatedButton;

	[Token(Token = "0x4001ACD")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private List<GameObject> _freeTrialEndedGameObjects;

	[Token(Token = "0x4001ACE")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private List<GameObject> _subscriptionEndedGameObjects;

	[Token(Token = "0x4001ACF")]
	[FieldOffset(Offset = "0xF0")]
	private SubscriptionManager _subscriptionManager;

	[Token(Token = "0x6001BB8")]
	[Address(RVA = "0xA3F854", Offset = "0xA3F854", VA = "0xA3F854")]
	public SubscriptionEndedPopupPanel()
	{
	}

	[Token(Token = "0x6001BB9")]
	[Address(RVA = "0xA3F85C", Offset = "0xA3F85C", VA = "0xA3F85C", Slot = "8")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6001BBA")]
	[Address(RVA = "0xA3FDD0", Offset = "0xA3FDD0", VA = "0xA3FDD0")]
	public void Subscribe()
	{
	}

	[Token(Token = "0x6001BBB")]
	[Address(RVA = "0xA3FEC0", Offset = "0xA3FEC0", VA = "0xA3FEC0")]
	private void OnSubscriptionUpdated()
	{
	}

	[Token(Token = "0x6001BBC")]
	[Address(RVA = "0xA3FF10", Offset = "0xA3FF10", VA = "0xA3FF10", Slot = "11")]
	protected override void OnDeactivate()
	{
	}
}
