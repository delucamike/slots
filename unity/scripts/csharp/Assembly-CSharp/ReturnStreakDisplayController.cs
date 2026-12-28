using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20001DC")]
public class ReturnStreakDisplayController : MonoBehaviour
{
	[Token(Token = "0x4000A08")]
	[FieldOffset(Offset = "0x18")]
	private UserState _userInstance;

	[Token(Token = "0x4000A09")]
	[FieldOffset(Offset = "0x20")]
	public Text StreakText;

	[Token(Token = "0x4000A0A")]
	private const string _kStreakDescKey = "CollectBonus_desc";

	[Token(Token = "0x6000A6A")]
	[Address(RVA = "0xA2CF10", Offset = "0xA2CF10", VA = "0xA2CF10")]
	public ReturnStreakDisplayController()
	{
	}

	[Token(Token = "0x6000A6B")]
	[Address(RVA = "0xA2CF18", Offset = "0xA2CF18", VA = "0xA2CF18")]
	private void Start()
	{
	}

	[Token(Token = "0x6000A6C")]
	[Address(RVA = "0xA2CFE4", Offset = "0xA2CFE4", VA = "0xA2CFE4")]
	private void UpdateChildren(int streak)
	{
	}

	[Token(Token = "0x6000A6D")]
	[Address(RVA = "0xA2D28C", Offset = "0xA2D28C", VA = "0xA2D28C")]
	private void OnDestroy()
	{
	}
}
