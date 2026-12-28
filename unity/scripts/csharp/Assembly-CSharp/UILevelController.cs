using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004CB")]
[Attribute(Name = "RequireComponent", RVA = "0x841050", Offset = "0x841050")]
public class UILevelController : MonoBehaviour
{
	[Token(Token = "0x4001D41")]
	[FieldOffset(Offset = "0x18")]
	private Text _levelText;

	[Token(Token = "0x4001D42")]
	[FieldOffset(Offset = "0x20")]
	private int _maxLevel;

	[Token(Token = "0x4001D43")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private GameObject _maxLevelReachedIcon;

	[Token(Token = "0x6001DF6")]
	[Address(RVA = "0x8DB014", Offset = "0x8DB014", VA = "0x8DB014")]
	public UILevelController()
	{
	}

	[Token(Token = "0x6001DF7")]
	[Address(RVA = "0x8DB01C", Offset = "0x8DB01C", VA = "0x8DB01C")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001DF8")]
	[Address(RVA = "0x8DB3E0", Offset = "0x8DB3E0", VA = "0x8DB3E0")]
	private void OnLevelUp(int level)
	{
	}

	[Token(Token = "0x6001DF9")]
	[Address(RVA = "0x8DB4B8", Offset = "0x8DB4B8", VA = "0x8DB4B8")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001DFA")]
	[Address(RVA = "0x8DB460", Offset = "0x8DB460", VA = "0x8DB460")]
	private void CheckMaxLevelReached()
	{
	}
}
