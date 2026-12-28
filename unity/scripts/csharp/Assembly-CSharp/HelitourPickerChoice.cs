using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000292")]
[Attribute(Name = "RequireComponent", RVA = "0x82BCC8", Offset = "0x82BCC8")]
public class HelitourPickerChoice : MonoBehaviour
{
	[Token(Token = "0x4000ECE")]
	[FieldOffset(Offset = "0x18")]
	public string PickerSectionName;

	[Token(Token = "0x4000ECF")]
	[FieldOffset(Offset = "0x20")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x82BD2C", Offset = "0x82BD2C")]
	[SerializeField]
	private string _descriptionLocalizationKey;

	[Token(Token = "0x4000ED0")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _instructionLocalizationKey;

	[Token(Token = "0x4000ED1")]
	[FieldOffset(Offset = "0x30")]
	private BonusGateway _bonusGateway;

	[Token(Token = "0x4000ED2")]
	[FieldOffset(Offset = "0x38")]
	private GateawayPickerUIHandler _uiHandler;

	[Token(Token = "0x600100B")]
	[Address(RVA = "0x9B28B4", Offset = "0x9B28B4", VA = "0x9B28B4")]
	public HelitourPickerChoice()
	{
	}

	[Token(Token = "0x600100C")]
	[Address(RVA = "0x9B291C", Offset = "0x9B291C", VA = "0x9B291C")]
	private void Start()
	{
	}

	[Token(Token = "0x600100D")]
	[Address(RVA = "0x9B2A6C", Offset = "0x9B2A6C", VA = "0x9B2A6C")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600100E")]
	[Address(RVA = "0x9B2BE8", Offset = "0x9B2BE8", VA = "0x9B2BE8")]
	private void OnGatewayStart(BonusGame bonus)
	{
	}

	[Token(Token = "0x600100F")]
	[Address(RVA = "0x9B2E2C", Offset = "0x9B2E2C", VA = "0x9B2E2C")]
	private void OnGatewayEnd(BonusGame bonus)
	{
	}

	[Token(Token = "0x6001010")]
	[Address(RVA = "0x9B2EC8", Offset = "0x9B2EC8", VA = "0x9B2EC8")]
	private void OnChoice(BonusGateway.Choice pickedChoice, BonusGameParameters bonusGameParameters, BonusGameOutcome bonusGameOutcome)
	{
	}
}
