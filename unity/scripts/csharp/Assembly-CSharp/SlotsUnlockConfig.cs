using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200015A")]
public class SlotsUnlockConfig : ScriptableObject
{
	[Token(Token = "0x200015B")]
	public enum UnlockMethods
	{
		[Token(Token = "0x4000621")]
		AlwaysUnlocked,
		[Token(Token = "0x4000622")]
		Level,
		[Token(Token = "0x4000623")]
		VIPLevel,
		[Token(Token = "0x4000624")]
		CreditsBalance,
		[Token(Token = "0x4000625")]
		Collection,
		[Token(Token = "0x4000626")]
		SpecialEvent
	}

	[Serializable]
	[Token(Token = "0x200015C")]
	public struct SlotUnlockInformation
	{
		[Token(Token = "0x4000627")]
		[FieldOffset(Offset = "0x0")]
		public PrefabReference SlotButton;

		[Token(Token = "0x4000628")]
		[FieldOffset(Offset = "0x8")]
		public UnlockMethods UnlockMethod;

		[Token(Token = "0x4000629")]
		[FieldOffset(Offset = "0xC")]
		[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x81EE64", Offset = "0x81EE64")]
		public uint RequiredUnlockAmount;
	}

	[Token(Token = "0x400061F")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x81EDBC", Offset = "0x81EDBC")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x81EDBC", Offset = "0x81EDBC")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x81EDBC", Offset = "0x81EDBC")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x81EDBC", Offset = "0x81EDBC")]
	public List<SlotUnlockInformation> SlotUnlockInformationDefinitions;

	[Token(Token = "0x60006BA")]
	[Address(RVA = "0xA7F1D8", Offset = "0xA7F1D8", VA = "0xA7F1D8")]
	public SlotsUnlockConfig()
	{
	}
}
