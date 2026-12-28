using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200044B")]
public class MultiJackpotPanel : MetaFeaturePanel
{
	[Token(Token = "0x40019D5")]
	[FieldOffset(Offset = "0x128")]
	[SerializeField]
	private Text[] _jackpotTiers;

	[Token(Token = "0x6001ABA")]
	[Address(RVA = "0xADB3C0", Offset = "0xADB3C0", VA = "0xADB3C0")]
	public MultiJackpotPanel()
	{
	}

	[Token(Token = "0x6001ABB")]
	[Address(RVA = "0xAD948C", Offset = "0xAD948C", VA = "0xAD948C")]
	public void UpdateJackpotTier(int tierIdx, long totalCredits)
	{
	}
}
