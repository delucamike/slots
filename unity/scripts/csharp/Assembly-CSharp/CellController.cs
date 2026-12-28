using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000212")]
public class CellController : MonoBehaviour
{
	[Token(Token = "0x4000B96")]
	[FieldOffset(Offset = "0x18")]
	[ReadOnly]
	public int ReelStopIndex;

	[Token(Token = "0x4000B97")]
	[FieldOffset(Offset = "0x20")]
	[ReadOnly]
	public string SymbolName;

	[Token(Token = "0x4000B98")]
	[FieldOffset(Offset = "0x28")]
	[ReadOnly]
	public Symbol CurrentSymbol;

	[Token(Token = "0x4000B99")]
	[FieldOffset(Offset = "0x30")]
	[ReadOnly]
	public int ReelId;

	[Token(Token = "0x4000B9A")]
	[FieldOffset(Offset = "0x34")]
	[ReadOnly]
	public int CellRow;

	[Token(Token = "0x4000B9B")]
	[FieldOffset(Offset = "0x38")]
	private Action<string, GameObject> _poolSymbol;

	[Token(Token = "0x4000B9C")]
	[FieldOffset(Offset = "0x40")]
	private Func<string, GameObject> _unpoolSymbol;

	[Token(Token = "0x6000D3D")]
	[Address(RVA = "0xA636E0", Offset = "0xA636E0", VA = "0xA636E0")]
	public CellController()
	{
	}

	[Token(Token = "0x6000D3E")]
	[Address(RVA = "0xA636E8", Offset = "0xA636E8", VA = "0xA636E8")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000D3F")]
	[Address(RVA = "0xA636F0", Offset = "0xA636F0", VA = "0xA636F0")]
	public void Refresh()
	{
	}

	[Token(Token = "0x6000D40")]
	[Address(RVA = "0xA624C4", Offset = "0xA624C4", VA = "0xA624C4")]
	public void SetPoolingCallbacks(Action<string, GameObject> PoolSymbolCallback, Func<string, GameObject> UnpoolSymbolCallback)
	{
	}
}
