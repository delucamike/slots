using Il2CppDummyDll;
using UnityEngine;

namespace DDI.UI;

[Token(Token = "0x20004CE")]
public class UIPrefabManager : MonoBehaviour
{
	[Token(Token = "0x4001D4C")]
	[FieldOffset(Offset = "0x18")]
	public GameObject Source;

	[Token(Token = "0x4001D4D")]
	[FieldOffset(Offset = "0x20")]
	protected GameObject _active;

	[Token(Token = "0x6001E0A")]
	[Address(RVA = "0x9593C8", Offset = "0x9593C8", VA = "0x9593C8")]
	public UIPrefabManager()
	{
	}

	[Token(Token = "0x6001E0B")]
	[Address(RVA = "0x9593D0", Offset = "0x9593D0", VA = "0x9593D0")]
	public void Show()
	{
	}

	[Token(Token = "0x6001E0C")]
	[Address(RVA = "0x9595A4", Offset = "0x9595A4", VA = "0x9595A4")]
	public void Hide()
	{
	}

	[Token(Token = "0x6001E0D")]
	[Address(RVA = "0x959408", Offset = "0x959408", VA = "0x959408")]
	protected void Init()
	{
	}
}
