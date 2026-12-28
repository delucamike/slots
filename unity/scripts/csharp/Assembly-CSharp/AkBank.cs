using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20009F9")]
[Attribute(Name = "AddComponentMenu", RVA = "0x85AAE8", Offset = "0x85AAE8")]
[ExecuteInEditMode]
public class AkBank : AkUnityEventHandler
{
	[Token(Token = "0x400327B")]
	[FieldOffset(Offset = "0x30")]
	public string bankName;

	[Token(Token = "0x400327C")]
	[FieldOffset(Offset = "0x38")]
	public bool decodeBank;

	[Token(Token = "0x400327D")]
	[FieldOffset(Offset = "0x39")]
	public bool loadAsynchronous;

	[Token(Token = "0x400327E")]
	[FieldOffset(Offset = "0x3A")]
	public bool saveDecodedBank;

	[Token(Token = "0x400327F")]
	[FieldOffset(Offset = "0x40")]
	public List<int> unloadTriggerList;

	[Token(Token = "0x6004726")]
	[Address(RVA = "0x1980718", Offset = "0x1980718", VA = "0x1980718")]
	public AkBank()
	{
	}

	[Token(Token = "0x6004727")]
	[Address(RVA = "0x19807FC", Offset = "0x19807FC", VA = "0x19807FC", Slot = "5")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6004728")]
	[Address(RVA = "0x1980988", Offset = "0x1980988", VA = "0x1980988", Slot = "6")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6004729")]
	[Address(RVA = "0x1980A10", Offset = "0x1980A10", VA = "0x1980A10", Slot = "4")]
	public override void HandleEvent(GameObject in_gameObject)
	{
	}

	[Token(Token = "0x600472A")]
	[Address(RVA = "0x19808D8", Offset = "0x19808D8", VA = "0x19808D8")]
	public void UnloadBank(GameObject in_gameObject)
	{
	}

	[Token(Token = "0x600472B")]
	[Address(RVA = "0x1980B24", Offset = "0x1980B24", VA = "0x1980B24", Slot = "7")]
	protected override void OnDestroy()
	{
	}
}
