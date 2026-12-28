using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200002A")]
[Attribute(Name = "RequireComponent", RVA = "0x818C5C", Offset = "0x818C5C")]
public class MoveToTargetReference : MonoBehaviour
{
	[Token(Token = "0x40000C3")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _referenceID;

	[Token(Token = "0x1700001E")]
	public string ReferenceID
	{
		[Token(Token = "0x60000E6")]
		[Address(RVA = "0xAD1604", Offset = "0xAD1604", VA = "0xAD1604")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60000E5")]
	[Address(RVA = "0xAD1D94", Offset = "0xAD1D94", VA = "0xAD1D94")]
	public MoveToTargetReference()
	{
	}
}
