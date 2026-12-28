using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200027C")]
public class MultiplierDisplay : MonoBehaviour
{
	[Token(Token = "0x4000E29")]
	[FieldOffset(Offset = "0x18")]
	public TextMesh ValueDisplay;

	[Token(Token = "0x4000E2A")]
	[FieldOffset(Offset = "0x20")]
	private int _multiplierValue;

	[Token(Token = "0x6000F83")]
	[Address(RVA = "0xADBFEC", Offset = "0xADBFEC", VA = "0xADBFEC")]
	public MultiplierDisplay()
	{
	}

	[Token(Token = "0x6000F84")]
	[Address(RVA = "0xADBFF4", Offset = "0xADBFF4", VA = "0xADBFF4")]
	public void SetMultiplier(int multiplierValue)
	{
	}

	[Token(Token = "0x6000F85")]
	[Address(RVA = "0xADC16C", Offset = "0xADC16C", VA = "0xADC16C")]
	public void RemoveTextOnMultiplier()
	{
	}

	[Token(Token = "0x6000F86")]
	[Address(RVA = "0xADC23C", Offset = "0xADC23C", VA = "0xADC23C")]
	public int GetMultiplierValue()
	{
		return default;
	}
}
