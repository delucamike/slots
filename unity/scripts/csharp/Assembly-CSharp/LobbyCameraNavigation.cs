using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003EA")]
public class LobbyCameraNavigation : MonoBehaviour
{
	[Token(Token = "0x20003EB")]
	private struct ActiveButtonPosition
	{
		[Token(Token = "0x4001743")]
		[FieldOffset(Offset = "0x0")]
		public string SlotId;

		[Token(Token = "0x4001744")]
		[FieldOffset(Offset = "0x8")]
		public float NormalizePosition;
	}

	[Token(Token = "0x400172F")]
	[FieldOffset(Offset = "0x18")]
	public float moveTime;

	[Token(Token = "0x4001730")]
	[FieldOffset(Offset = "0x20")]
	public GameObject ButtonMoveLeft;

	[Token(Token = "0x4001731")]
	[FieldOffset(Offset = "0x28")]
	public GameObject ButtonMoveRight;

	[Token(Token = "0x4001732")]
	[FieldOffset(Offset = "0x30")]
	public float MinViewPortValue;

	[Token(Token = "0x4001733")]
	[FieldOffset(Offset = "0x34")]
	public float MaxViewPortValue;

	[Token(Token = "0x4001734")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private KeyboardMapping _keyboardReference;

	[Token(Token = "0x4001735")]
	[FieldOffset(Offset = "0x40")]
	private Button _buttonLeft;

	[Token(Token = "0x4001736")]
	[FieldOffset(Offset = "0x48")]
	private Button _buttonRight;

	[Token(Token = "0x4001737")]
	[FieldOffset(Offset = "0x50")]
	private int _sceneCount;

	[Token(Token = "0x4001738")]
	[FieldOffset(Offset = "0x54")]
	private int _activeButtonsCount;

	[Token(Token = "0x4001739")]
	[FieldOffset(Offset = "0x58")]
	private int _currentPositionIterator;

	[Token(Token = "0x400173A")]
	[FieldOffset(Offset = "0x5C")]
	private float _lastNormalizeHorizontalPosition;

	[Token(Token = "0x400173B")]
	private const float _kPositionPlaceholder = 2f;

	[Token(Token = "0x400173C")]
	[FieldOffset(Offset = "0x60")]
	private ActiveButtonPosition[] _activeButtons;

	[Token(Token = "0x400173D")]
	[FieldOffset(Offset = "0x68")]
	private Transform _slotButtons;

	[Token(Token = "0x400173E")]
	[FieldOffset(Offset = "0x70")]
	private CenteringSystem _centeringSystem;

	[Token(Token = "0x400173F")]
	[FieldOffset(Offset = "0x78")]
	private GameObject _rateUsButton;

	[Token(Token = "0x4001740")]
	[FieldOffset(Offset = "0x80")]
	private GameObject _likeUsButton;

	[Token(Token = "0x4001741")]
	[FieldOffset(Offset = "0x88")]
	private KeyboardManager.Action _moveLeftAction;

	[Token(Token = "0x4001742")]
	[FieldOffset(Offset = "0x90")]
	private KeyboardManager.Action _moveRightAction;

	[Token(Token = "0x6001852")]
	[Address(RVA = "0x916480", Offset = "0x916480", VA = "0x916480")]
	public LobbyCameraNavigation()
	{
	}
}
