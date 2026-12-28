using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20005B1")]
public class VideoTestPanel : MonoBehaviour
{
	[Token(Token = "0x4002157")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "ListAttribute", RVA = "0x844110", Offset = "0x844110")]
	public GameObject[] Tests;

	[Token(Token = "0x4002158")]
	[FieldOffset(Offset = "0x20")]
	public Text TestNumberDisplay;

	[Token(Token = "0x4002159")]
	[FieldOffset(Offset = "0x28")]
	private int _testIndex;

	[Token(Token = "0x6002101")]
	[Address(RVA = "0x9D5264", Offset = "0x9D5264", VA = "0x9D5264")]
	public VideoTestPanel()
	{
	}

	[Token(Token = "0x6002102")]
	[Address(RVA = "0x9D5274", Offset = "0x9D5274", VA = "0x9D5274")]
	private void Start()
	{
	}

	[Token(Token = "0x6002103")]
	[Address(RVA = "0x9D5278", Offset = "0x9D5278", VA = "0x9D5278")]
	public void OnSwitchVideoTest()
	{
	}

	[Token(Token = "0x6002104")]
	[Address(RVA = "0x9D52E8", Offset = "0x9D52E8", VA = "0x9D52E8")]
	private void SetCurrentTestActive(bool value)
	{
	}
}
