using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000524")]
public class RandomizePosition : MonoBehaviour
{
	[Token(Token = "0x4001E75")]
	[FieldOffset(Offset = "0x18")]
	public Transform transform1;

	[Token(Token = "0x4001E76")]
	[FieldOffset(Offset = "0x20")]
	public Transform transform2;

	[Token(Token = "0x4001E77")]
	[FieldOffset(Offset = "0x28")]
	[Attribute(Name = "AddButtonAttribute", RVA = "0x842CF4", Offset = "0x842CF4")]
	public string test;

	[Token(Token = "0x6001F83")]
	[Address(RVA = "0x99E3FC", Offset = "0x99E3FC", VA = "0x99E3FC")]
	public RandomizePosition()
	{
	}

	[Token(Token = "0x6001F84")]
	[Address(RVA = "0x99E404", Offset = "0x99E404", VA = "0x99E404")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x6001F85")]
	[Address(RVA = "0x99E5A8", Offset = "0x99E5A8", VA = "0x99E5A8")]
	public void Randomize()
	{
	}
}
