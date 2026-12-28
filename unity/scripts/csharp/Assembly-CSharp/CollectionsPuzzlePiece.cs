using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000060")]
public class CollectionsPuzzlePiece : MonoBehaviour
{
	[Token(Token = "0x4000249")]
	[FieldOffset(Offset = "0x18")]
	public GameObject CoinsEffect;

	[Token(Token = "0x400024A")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Text _amountCoins;

	[Token(Token = "0x600036A")]
	[Address(RVA = "0x9423B4", Offset = "0x9423B4", VA = "0x9423B4")]
	public CollectionsPuzzlePiece()
	{
	}

	[Token(Token = "0x600036B")]
	[Address(RVA = "0x9423BC", Offset = "0x9423BC", VA = "0x9423BC")]
	public void SetCreditsReward(long rewardCredits)
	{
	}
}
