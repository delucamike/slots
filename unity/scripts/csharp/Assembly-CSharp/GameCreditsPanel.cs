using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000426")]
public class GameCreditsPanel : BasePanel<GameCreditsPanel>
{
	[Token(Token = "0x40018E9")]
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	private GameObject[] _objectsToActivateInWebGL;

	[Token(Token = "0x60019C6")]
	[Address(RVA = "0x18FDD34", Offset = "0x18FDD34", VA = "0x18FDD34")]
	public GameCreditsPanel()
	{
	}

	[Token(Token = "0x60019C7")]
	[Address(RVA = "0x18FDD84", Offset = "0x18FDD84", VA = "0x18FDD84", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x60019C8")]
	[Address(RVA = "0x18FDE74", Offset = "0x18FDE74", VA = "0x18FDE74", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x60019C9")]
	[Address(RVA = "0x18FDE8C", Offset = "0x18FDE8C", VA = "0x18FDE8C")]
	public void Close()
	{
	}
}
