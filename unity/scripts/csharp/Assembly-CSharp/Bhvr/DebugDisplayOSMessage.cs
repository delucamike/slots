using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace Bhvr;

[Token(Token = "0x20005C0")]
public class DebugDisplayOSMessage : MonoBehaviour
{
	[Token(Token = "0x4002174")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Text _osMessageText;

	[Token(Token = "0x6002126")]
	[Address(RVA = "0x191AC88", Offset = "0x191AC88", VA = "0x191AC88")]
	public DebugDisplayOSMessage()
	{
	}

	[Token(Token = "0x6002127")]
	[Address(RVA = "0x191AC90", Offset = "0x191AC90", VA = "0x191AC90")]
	private void Awake()
	{
	}

	[Token(Token = "0x6002128")]
	[Address(RVA = "0x191ACE8", Offset = "0x191ACE8", VA = "0x191ACE8")]
	private void Update()
	{
	}
}
