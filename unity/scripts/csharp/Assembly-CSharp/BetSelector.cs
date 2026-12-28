using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003C1")]
public class BetSelector : MonoBehaviour
{
	[Token(Token = "0x4001646")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObject _qualifyingBetSelector;

	[Token(Token = "0x4001647")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject _nonQualifyingBetSelector;

	[Token(Token = "0x4001648")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Text _textQualifyingBet;

	[Token(Token = "0x4001649")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Text _textNonQualifyingBet;

	[Token(Token = "0x400164A")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[ReadOnly]
	private string _onPressTrigger;

	[Token(Token = "0x400164B")]
	[FieldOffset(Offset = "0x40")]
	private Animator _animator;

	[Token(Token = "0x60017B6")]
	[Address(RVA = "0x19151BC", Offset = "0x19151BC", VA = "0x19151BC")]
	public BetSelector()
	{
	}

	[Token(Token = "0x60017B7")]
	[Address(RVA = "0x1915214", Offset = "0x1915214", VA = "0x1915214")]
	private void Awake()
	{
	}

	[Token(Token = "0x60017B8")]
	[Address(RVA = "0x191526C", Offset = "0x191526C", VA = "0x191526C")]
	public void Setup(Vector3 position, bool qualifying, long bet)
	{
	}
}
