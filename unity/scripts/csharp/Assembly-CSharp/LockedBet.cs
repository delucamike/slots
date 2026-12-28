using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003C2")]
public class LockedBet : MonoBehaviour
{
	[Token(Token = "0x400164C")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private float _durationShowLevel;

	[Token(Token = "0x400164D")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[ReadOnly]
	private string _nextLevelLocalizationKey;

	[Token(Token = "0x400164E")]
	[FieldOffset(Offset = "0x28")]
	private string _oldText;

	[Token(Token = "0x400164F")]
	[FieldOffset(Offset = "0x30")]
	private bool _isShowingThreshold;

	[Token(Token = "0x4001650")]
	[FieldOffset(Offset = "0x34")]
	private float _elapsedTime;

	[Token(Token = "0x4001651")]
	[FieldOffset(Offset = "0x38")]
	private Text _text;

	[Token(Token = "0x60017B9")]
	[Address(RVA = "0x1932860", Offset = "0x1932860", VA = "0x1932860")]
	public LockedBet()
	{
	}

	[Token(Token = "0x60017BA")]
	[Address(RVA = "0x19328C0", Offset = "0x19328C0", VA = "0x19328C0")]
	private void Awake()
	{
	}

	[Token(Token = "0x60017BB")]
	[Address(RVA = "0x1932918", Offset = "0x1932918", VA = "0x1932918")]
	private void Update()
	{
	}

	[Token(Token = "0x60017BC")]
	[Address(RVA = "0x19329C4", Offset = "0x19329C4", VA = "0x19329C4")]
	public void ShowThresholdLevel(int levelUnlock)
	{
	}

	[Token(Token = "0x60017BD")]
	[Address(RVA = "0x1932984", Offset = "0x1932984", VA = "0x1932984")]
	private void Reset()
	{
	}
}
