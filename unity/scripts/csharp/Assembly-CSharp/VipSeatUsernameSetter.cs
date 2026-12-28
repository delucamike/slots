using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004D3")]
public class VipSeatUsernameSetter : MonoBehaviour
{
	[Token(Token = "0x4001D78")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Text UsernameText;

	[Token(Token = "0x4001D79")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string InitialString;

	[Token(Token = "0x4001D7A")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private int UsernameMaxLength;

	[Token(Token = "0x6001E31")]
	[Address(RVA = "0x9D76D8", Offset = "0x9D76D8", VA = "0x9D76D8")]
	public VipSeatUsernameSetter()
	{
	}

	[Token(Token = "0x6001E32")]
	[Address(RVA = "0x9D76E0", Offset = "0x9D76E0", VA = "0x9D76E0")]
	private void Start()
	{
	}

	[Token(Token = "0x6001E33")]
	[Address(RVA = "0x9D7720", Offset = "0x9D7720", VA = "0x9D7720")]
	private string AdjustUsernameText()
	{
		return null;
	}
}
