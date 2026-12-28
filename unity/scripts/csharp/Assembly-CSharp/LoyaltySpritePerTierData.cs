using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000402")]
public class LoyaltySpritePerTierData : ScriptableObject
{
	[Token(Token = "0x40017CE")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Sprite[] _imagePerTier;

	[Token(Token = "0x60018CE")]
	[Address(RVA = "0x1939F64", Offset = "0x1939F64", VA = "0x1939F64")]
	public LoyaltySpritePerTierData()
	{
	}

	[Token(Token = "0x60018CF")]
	[Address(RVA = "0x1939534", Offset = "0x1939534", VA = "0x1939534")]
	public Sprite GetImageForTier(int tierIndex)
	{
		return null;
	}
}
