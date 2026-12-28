using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003D9")]
[Attribute(Name = "RequireComponent", RVA = "0x837C28", Offset = "0x837C28")]
public class EventHUDButtonChild : MonoBehaviour
{
	[Token(Token = "0x40016E0")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x837C8C", Offset = "0x837C8C")]
	public Image EventIcon;

	[Token(Token = "0x40016E1")]
	[FieldOffset(Offset = "0x20")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x837CC4", Offset = "0x837CC4")]
	public Text EventTimer;

	[Token(Token = "0x40016E2")]
	[FieldOffset(Offset = "0x28")]
	private Button _button;

	[Token(Token = "0x40016E3")]
	[FieldOffset(Offset = "0x30")]
	private EventHUDButton _parentHUDButton;

	[Token(Token = "0x600181F")]
	[Address(RVA = "0x9F2004", Offset = "0x9F2004", VA = "0x9F2004")]
	public EventHUDButtonChild()
	{
	}

	[Token(Token = "0x6001820")]
	[Address(RVA = "0x9F200C", Offset = "0x9F200C", VA = "0x9F200C")]
	private void Start()
	{
	}

	[Token(Token = "0x6001821")]
	[Address(RVA = "0x9F21DC", Offset = "0x9F21DC", VA = "0x9F21DC")]
	private void OnDestroy()
	{
	}
}
