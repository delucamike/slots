using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003DB")]
public class FacebookIncentiveBtn : MonoBehaviour
{
	[Token(Token = "0x40016E9")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Text _buttonText;

	[Token(Token = "0x40016EA")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Text _creditText;

	[Token(Token = "0x6001823")]
	[Address(RVA = "0xA02944", Offset = "0xA02944", VA = "0xA02944")]
	public FacebookIncentiveBtn()
	{
	}

	[Token(Token = "0x6001824")]
	[Address(RVA = "0xA0294C", Offset = "0xA0294C", VA = "0xA0294C")]
	private void Start()
	{
	}

	[Token(Token = "0x6001825")]
	[Address(RVA = "0xA02950", Offset = "0xA02950", VA = "0xA02950")]
	private void DisplayCreditIncentive()
	{
	}
}
