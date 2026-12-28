using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004BD")]
[Attribute(Name = "RequireComponent", RVA = "0x840CA0", Offset = "0x840CA0")]
public class TimerRunner : MonoBehaviour
{
	[Token(Token = "0x4001D0F")]
	[FieldOffset(Offset = "0x18")]
	public string Format;

	[Token(Token = "0x4001D10")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private float _updateFrequency;

	[Token(Token = "0x4001D11")]
	[FieldOffset(Offset = "0x28")]
	private Text _text;

	[Token(Token = "0x4001D12")]
	[FieldOffset(Offset = "0x30")]
	private int[] _args;

	[Token(Token = "0x4001D13")]
	[FieldOffset(Offset = "0x38")]
	private float _timer;

	[Token(Token = "0x4001D14")]
	[FieldOffset(Offset = "0x3C")]
	private float _updateTimer;

	[Token(Token = "0x6001DB2")]
	[Address(RVA = "0xAE95DC", Offset = "0xAE95DC", VA = "0xAE95DC")]
	public TimerRunner()
	{
	}

	[Token(Token = "0x6001DB3")]
	[Address(RVA = "0xAE9640", Offset = "0xAE9640", VA = "0xAE9640")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001DB4")]
	[Address(RVA = "0xAE96BC", Offset = "0xAE96BC", VA = "0xAE96BC")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001DB5")]
	[Address(RVA = "0xAE96C4", Offset = "0xAE96C4", VA = "0xAE96C4")]
	private void Update()
	{
	}
}
