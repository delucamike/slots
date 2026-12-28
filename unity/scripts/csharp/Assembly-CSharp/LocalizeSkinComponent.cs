using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200016D")]
public class LocalizeSkinComponent : LocalizeComponent
{
	[Serializable]
	[Token(Token = "0x200016E")]
	public class KeyForSkin
	{
		[Token(Token = "0x4000666")]
		[FieldOffset(Offset = "0x10")]
		public string Skin;

		[Token(Token = "0x4000667")]
		[FieldOffset(Offset = "0x18")]
		public string LocalizationKey;

		[Token(Token = "0x600070B")]
		[Address(RVA = "0x192FE80", Offset = "0x192FE80", VA = "0x192FE80")]
		public KeyForSkin()
		{
		}
	}

	[Token(Token = "0x4000663")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private KeyForSkin[] _keys;

	[Token(Token = "0x4000664")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F254", Offset = "0x81F254")]
	private static Predicate<KeyForSkin> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4000665")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F264", Offset = "0x81F264")]
	private static Predicate<KeyForSkin> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x6000707")]
	[Address(RVA = "0x192FBC4", Offset = "0x192FBC4", VA = "0x192FBC4")]
	public LocalizeSkinComponent()
	{
	}

	[Token(Token = "0x6000708")]
	[Address(RVA = "0x192FBCC", Offset = "0x192FBCC", VA = "0x192FBCC", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6000709")]
	[Address(RVA = "0x192FD2C", Offset = "0x192FD2C", VA = "0x192FD2C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F274", Offset = "0x81F274")]
	private static bool _003CAwake_003Em__0(KeyForSkin k)
	{
		return default;
	}

	[Token(Token = "0x600070A")]
	[Address(RVA = "0x192FDFC", Offset = "0x192FDFC", VA = "0x192FDFC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F284", Offset = "0x81F284")]
	private static bool _003CAwake_003Em__1(KeyForSkin k)
	{
		return default;
	}
}
