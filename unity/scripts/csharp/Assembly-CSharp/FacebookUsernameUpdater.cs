using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003DC")]
public class FacebookUsernameUpdater : MonoBehaviour
{
	[Token(Token = "0x40016EB")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Text _usernameText;

	[Token(Token = "0x6001826")]
	[Address(RVA = "0xA085A4", Offset = "0xA085A4", VA = "0xA085A4")]
	public FacebookUsernameUpdater()
	{
	}

	[Token(Token = "0x6001827")]
	[Address(RVA = "0xA085AC", Offset = "0xA085AC", VA = "0xA085AC")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001828")]
	[Address(RVA = "0xA087C4", Offset = "0xA087C4", VA = "0xA087C4")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001829")]
	[Address(RVA = "0xA08690", Offset = "0xA08690", VA = "0xA08690")]
	public void UpdateUsername()
	{
	}
}
