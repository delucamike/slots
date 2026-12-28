using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004DE")]
public class WorldNavigationButtonsAnimator : MonoBehaviour
{
	[Token(Token = "0x4001DBB")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Animator _animator;

	[Token(Token = "0x4001DBC")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Button _button;

	[Token(Token = "0x4001DBD")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _worldId;

	[Token(Token = "0x4001DBE")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private string _normalTriggerAnimationName;

	[Token(Token = "0x4001DBF")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private string _disabledTriggerAnimationName;

	[Token(Token = "0x6001E6A")]
	[Address(RVA = "0x1764DF0", Offset = "0x1764DF0", VA = "0x1764DF0")]
	public WorldNavigationButtonsAnimator()
	{
	}

	[Token(Token = "0x6001E6B")]
	[Address(RVA = "0x1764E58", Offset = "0x1764E58", VA = "0x1764E58")]
	private void OnEnable()
	{
	}
}
