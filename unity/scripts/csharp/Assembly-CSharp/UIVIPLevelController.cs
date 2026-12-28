using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004CF")]
[Attribute(Name = "RequireComponent", RVA = "0x8411F0", Offset = "0x8411F0")]
public class UIVIPLevelController : MonoBehaviour
{
	[Token(Token = "0x4001D4E")]
	[FieldOffset(Offset = "0x18")]
	private Text _levelText;

	[Token(Token = "0x4001D4F")]
	private const string _kLevelTextKey = "World_Navigation_Loyalty";

	[Token(Token = "0x6001E0E")]
	[Address(RVA = "0x8E6B30", Offset = "0x8E6B30", VA = "0x8E6B30")]
	public UIVIPLevelController()
	{
	}

	[Token(Token = "0x6001E0F")]
	[Address(RVA = "0x8E6B38", Offset = "0x8E6B38", VA = "0x8E6B38")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001E10")]
	[Address(RVA = "0x8E6C00", Offset = "0x8E6C00", VA = "0x8E6C00")]
	private void OnVIPLevelUp(int level)
	{
	}

	[Token(Token = "0x6001E11")]
	[Address(RVA = "0x8E6D74", Offset = "0x8E6D74", VA = "0x8E6D74")]
	private void OnDestroy()
	{
	}
}
