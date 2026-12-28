using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002B4")]
[Attribute(Name = "RequireComponent", RVA = "0x82DC3C", Offset = "0x82DC3C")]
public class RandomSymbolChoice : MonoBehaviour
{
	[Token(Token = "0x400103A")]
	[FieldOffset(Offset = "0x18")]
	public DynamicSymbolsHandler RandomSymbolHandler;

	[Token(Token = "0x400103B")]
	[FieldOffset(Offset = "0x20")]
	private BonusGateway _picker;

	[Token(Token = "0x400103C")]
	[FieldOffset(Offset = "0x28")]
	private string _selectedRandom;

	[Token(Token = "0x400103D")]
	[FieldOffset(Offset = "0x30")]
	private bool _autoPlay;

	[Token(Token = "0x60010CF")]
	[Address(RVA = "0x99F4B4", Offset = "0x99F4B4", VA = "0x99F4B4")]
	public RandomSymbolChoice()
	{
	}

	[Token(Token = "0x60010D0")]
	[Address(RVA = "0x99F4BC", Offset = "0x99F4BC", VA = "0x99F4BC")]
	private void Start()
	{
	}

	[Token(Token = "0x60010D1")]
	[Address(RVA = "0x99F5C0", Offset = "0x99F5C0", VA = "0x99F5C0")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60010D2")]
	[Address(RVA = "0x99F658", Offset = "0x99F658", VA = "0x99F658")]
	private void OnParameterize(BonusGameParameters bonusParams)
	{
	}

	[Token(Token = "0x60010D3")]
	[Address(RVA = "0x99F6B8", Offset = "0x99F6B8", VA = "0x99F6B8")]
	private void OnChoice(BonusGateway.Choice choice, BonusGameParameters bonusGameParameters, BonusGameOutcome bonusGameOutcome)
	{
	}
}
