using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200031C")]
public class SymbolPool : MonoBehaviour
{
	[Token(Token = "0x4001237")]
	[FieldOffset(Offset = "0x18")]
	public int InitialCapacity;

	[Token(Token = "0x4001238")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<GameObject, Stack<GameObject>> _symbolPool;

	[Token(Token = "0x600133A")]
	[Address(RVA = "0xA4DEE4", Offset = "0xA4DEE4", VA = "0xA4DEE4")]
	public SymbolPool()
	{
	}

	[Token(Token = "0x600133B")]
	[Address(RVA = "0xA4DF5C", Offset = "0xA4DF5C", VA = "0xA4DF5C")]
	private void Awake()
	{
	}

	[Token(Token = "0x600133C")]
	[Address(RVA = "0xA4DF9C", Offset = "0xA4DF9C", VA = "0xA4DF9C")]
	public void PoolSymbol(GameObject prefab, GameObject symbol)
	{
	}

	[Token(Token = "0x600133D")]
	[Address(RVA = "0xA4E154", Offset = "0xA4E154", VA = "0xA4E154")]
	public GameObject UnpoolSymbol(GameObject prefab)
	{
		return null;
	}

	[Token(Token = "0x600133E")]
	[Address(RVA = "0xA4E3A8", Offset = "0xA4E3A8", VA = "0xA4E3A8")]
	public void ClearSymbolPools()
	{
	}
}
