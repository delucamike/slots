using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20009FE")]
[Attribute(Name = "AddComponentMenu", RVA = "0x85AC54", Offset = "0x85AC54")]
[Attribute(Name = "RequireComponent", RVA = "0x85AC54", Offset = "0x85AC54")]
[ExecuteInEditMode]
public class AkEnvironmentPortal : MonoBehaviour
{
	[Token(Token = "0x4003289")]
	public const int MAX_ENVIRONMENTS_PER_PORTAL = 2;

	[Token(Token = "0x400328A")]
	[FieldOffset(Offset = "0x18")]
	public Vector3 axis;

	[Token(Token = "0x400328B")]
	[FieldOffset(Offset = "0x28")]
	public AkEnvironment[] environments;

	[Token(Token = "0x600473B")]
	[Address(RVA = "0x1989EB4", Offset = "0x1989EB4", VA = "0x1989EB4")]
	public AkEnvironmentPortal()
	{
	}

	[Token(Token = "0x600473C")]
	[Address(RVA = "0x1989F5C", Offset = "0x1989F5C", VA = "0x1989F5C")]
	public float GetAuxSendValueForPosition(Vector3 in_position, int index)
	{
		return default;
	}
}
