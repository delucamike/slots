using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Token(Token = "0x20005B0")]
public class SlotCheatsPanel : MonoBehaviour
{
	[Token(Token = "0x4002154")]
	[FieldOffset(Offset = "0x18")]
	public Transform Content;

	[Token(Token = "0x4002155")]
	[FieldOffset(Offset = "0x20")]
	public Button ButtonPrefab;

	[Token(Token = "0x4002156")]
	[FieldOffset(Offset = "0x28")]
	private List<Button> _buttons;

	[Token(Token = "0x60020FA")]
	[Address(RVA = "0x1884BA4", Offset = "0x1884BA4", VA = "0x1884BA4")]
	public SlotCheatsPanel()
	{
	}

	[Token(Token = "0x60020FB")]
	[Address(RVA = "0x1884BAC", Offset = "0x1884BAC", VA = "0x1884BAC")]
	private void Awake()
	{
	}

	[Token(Token = "0x60020FC")]
	[Address(RVA = "0x1884C60", Offset = "0x1884C60", VA = "0x1884C60")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60020FD")]
	[Address(RVA = "0x1884FBC", Offset = "0x1884FBC", VA = "0x1884FBC")]
	private void OnClickCheat(Cheat.CheatValue cheatValue)
	{
	}

	[Token(Token = "0x60020FE")]
	[Address(RVA = "0x1885010", Offset = "0x1885010", VA = "0x1885010")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60020FF")]
	[Address(RVA = "0x1885178", Offset = "0x1885178", VA = "0x1885178")]
	private void SceneChanged(Scene scn1, Scene scn2)
	{
	}

	[Token(Token = "0x6002100")]
	[Address(RVA = "0x1885308", Offset = "0x1885308", VA = "0x1885308")]
	private void OnDestroy()
	{
	}
}
