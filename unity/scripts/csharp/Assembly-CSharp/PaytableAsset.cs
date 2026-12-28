using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000286")]
public class PaytableAsset : ScriptableObject
{
	[Token(Token = "0x4000E5C")]
	[FieldOffset(Offset = "0x18")]
	public string text;

	[Token(Token = "0x4000E5D")]
	[FieldOffset(Offset = "0x20")]
	private string _decodedText;

	[Token(Token = "0x4000E5E")]
	[FieldOffset(Offset = "0x28")]
	private Paytable _paytable;

	[Token(Token = "0x4000E5F")]
	[FieldOffset(Offset = "0x30")]
	private List<List<List<string>>> _stripBackup;

	[Token(Token = "0x170001B8")]
	public string DecodedText
	{
		[Token(Token = "0x6000FD2")]
		[Address(RVA = "0x186CBC0", Offset = "0x186CBC0", VA = "0x186CBC0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170001B9")]
	public Paytable Paytable
	{
		[Token(Token = "0x6000FD3")]
		[Address(RVA = "0x186CF24", Offset = "0x186CF24", VA = "0x186CF24")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000FD1")]
	[Address(RVA = "0x186CBB8", Offset = "0x186CBB8", VA = "0x186CBB8")]
	public PaytableAsset()
	{
	}

	[Token(Token = "0x6000FD4")]
	[Address(RVA = "0x186D3D4", Offset = "0x186D3D4", VA = "0x186D3D4")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000FD5")]
	[Address(RVA = "0x186CFBC", Offset = "0x186CFBC", VA = "0x186CFBC")]
	private void BackupStrips()
	{
	}

	[Token(Token = "0x6000FD6")]
	[Address(RVA = "0x186D3DC", Offset = "0x186D3DC", VA = "0x186D3DC")]
	public void ResetStrips()
	{
	}
}
