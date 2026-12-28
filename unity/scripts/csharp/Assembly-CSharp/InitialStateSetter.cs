using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000512")]
public class InitialStateSetter : MonoBehaviour
{
	[Token(Token = "0x4001E41")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Attribute(Name = "TooltipAttribute", RVA = "0x842AD4", Offset = "0x842AD4")]
	private bool _isEnabledOnAwake;

	[Token(Token = "0x6001F4D")]
	[Address(RVA = "0x8FD898", Offset = "0x8FD898", VA = "0x8FD898")]
	public InitialStateSetter()
	{
	}

	[Token(Token = "0x6001F4E")]
	[Address(RVA = "0x8FD8A0", Offset = "0x8FD8A0", VA = "0x8FD8A0")]
	private void Awake()
	{
	}
}
