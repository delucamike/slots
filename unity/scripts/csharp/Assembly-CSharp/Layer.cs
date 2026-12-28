using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200051F")]
public class Layer
{
	[Token(Token = "0x4001E6E")]
	public const int kMinIndex = 0;

	[Token(Token = "0x4001E6F")]
	public const int kMaxIndex = 31;

	[Token(Token = "0x4001E70")]
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	private int _layerIndex;

	[Token(Token = "0x170002C6")]
	public int Index
	{
		[Token(Token = "0x6001F79")]
		[Address(RVA = "0x90D7A4", Offset = "0x90D7A4", VA = "0x90D7A4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001F7A")]
		[Address(RVA = "0x90D7AC", Offset = "0x90D7AC", VA = "0x90D7AC")]
		set
		{
		}
	}

	[Token(Token = "0x170002C7")]
	public string Name
	{
		[Token(Token = "0x6001F7B")]
		[Address(RVA = "0x90D83C", Offset = "0x90D83C", VA = "0x90D83C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001F7C")]
		[Address(RVA = "0x90D850", Offset = "0x90D850", VA = "0x90D850")]
		set
		{
		}
	}

	[Token(Token = "0x170002C8")]
	public int Mask
	{
		[Token(Token = "0x6001F7D")]
		[Address(RVA = "0x90D900", Offset = "0x90D900", VA = "0x90D900")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6001F78")]
	[Address(RVA = "0x90D79C", Offset = "0x90D79C", VA = "0x90D79C")]
	public Layer()
	{
	}
}
