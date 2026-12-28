using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000028")]
public class LobbyPathLightsController : MonoBehaviour
{
	[Token(Token = "0x40000B0")]
	[FieldOffset(Offset = "0x18")]
	private Animator _lightSwitchAnimator;

	[Token(Token = "0x40000B1")]
	[FieldOffset(Offset = "0x20")]
	private SlotDatabase _slotDataBase;

	[Token(Token = "0x60000D6")]
	[Address(RVA = "0x917A1C", Offset = "0x917A1C", VA = "0x917A1C")]
	public LobbyPathLightsController()
	{
	}

	[Token(Token = "0x60000D7")]
	[Address(RVA = "0x917A24", Offset = "0x917A24", VA = "0x917A24")]
	private void Awake()
	{
	}

	[Token(Token = "0x60000D8")]
	[Address(RVA = "0x917AE4", Offset = "0x917AE4", VA = "0x917AE4")]
	public void RefreshLight(string slotId)
	{
	}
}
