using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000381")]
public class PurchasePopupState : MonoBehaviour
{
	[Token(Token = "0x2000382")]
	public enum State
	{
		[Token(Token = "0x400158C")]
		Default,
		[Token(Token = "0x400158D")]
		LevelThreshold,
		[Token(Token = "0x400158E")]
		PayingUser,
		[Token(Token = "0x400158F")]
		NonSubscriber,
		[Token(Token = "0x4001590")]
		Offline
	}

	[Token(Token = "0x4001585")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Text _text;

	[Token(Token = "0x4001586")]
	[FieldOffset(Offset = "0x20")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x83641C", Offset = "0x83641C")]
	[SerializeField]
	[ReadOnly]
	private string _defaultStateLocalizationKey;

	[Token(Token = "0x4001587")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[ReadOnly]
	private string _subscriptionStateLocalizationKey;

	[Token(Token = "0x4001588")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[ReadOnly]
	private string _levelThresholdStateLocalizationKey;

	[Token(Token = "0x4001589")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[ReadOnly]
	private string _offlineStateLocalizationKey;

	[Token(Token = "0x400158A")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private string _payingUserStateLocalizationKey;

	[Token(Token = "0x600166C")]
	[Address(RVA = "0x9949B4", Offset = "0x9949B4", VA = "0x9949B4")]
	public PurchasePopupState()
	{
	}

	[Token(Token = "0x600166D")]
	[Address(RVA = "0x994A4C", Offset = "0x994A4C", VA = "0x994A4C")]
	public void SetState(State state)
	{
	}

	[Token(Token = "0x600166E")]
	[Address(RVA = "0x994C18", Offset = "0x994C18", VA = "0x994C18")]
	private void SetLevelThreshold()
	{
	}
}
