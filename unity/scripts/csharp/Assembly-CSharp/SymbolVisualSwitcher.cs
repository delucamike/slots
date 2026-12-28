using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200031E")]
public class SymbolVisualSwitcher : MonoBehaviour
{
	[Token(Token = "0x400124B")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObject[] _visualsToDeactivate;

	[Token(Token = "0x400124C")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject[] _visualsToActivate;

	[Token(Token = "0x400124D")]
	[FieldOffset(Offset = "0x0")]
	public static bool sShouldSwitchVisuals;

	[Token(Token = "0x600134A")]
	[Address(RVA = "0xA54414", Offset = "0xA54414", VA = "0xA54414")]
	public SymbolVisualSwitcher()
	{
	}

	[Token(Token = "0x600134B")]
	[Address(RVA = "0xA5441C", Offset = "0xA5441C", VA = "0xA5441C")]
	private void OnEnable()
	{
	}
}
