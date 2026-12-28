using System;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000D4")]
public class MilestoneEventSkinsData : ScriptableObject
{
	[Serializable]
	[Token(Token = "0x20000D5")]
	public class AudioSkin
	{
		[Token(Token = "0x4000444")]
		[FieldOffset(Offset = "0x10")]
		[AttributeAttribute(Name = "ListToDropDownAttribute", RVA = "0x81D9F4", Offset = "0x81D9F4")]
		public string Skin;

		[Token(Token = "0x4000445")]
		[FieldOffset(Offset = "0x18")]
		public SoundBank SoundBankInfos;

		[Token(Token = "0x4000446")]
		[FieldOffset(Offset = "0x20")]
		public string Switch;

		[Token(Token = "0x6000538")]
		[Address(RVA = "0x18B1DB4", Offset = "0x18B1DB4", VA = "0x18B1DB4")]
		public AudioSkin()
		{
		}
	}

	[Token(Token = "0x4000439")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x81D858", Offset = "0x81D858")]
	[SerializeField]
	private AudioSkin[] _soundbanks;

	[Token(Token = "0x400043A")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "SpaceAttribute", RVA = "0x81D8A4", Offset = "0x81D8A4")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x81D8A4", Offset = "0x81D8A4")]
	[SerializeField]
	private SkinnableElement.Skin[] _challengeLineSkins;

	[Token(Token = "0x400043B")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private SkinnableElement.Skin[] _groupSkins;

	[Token(Token = "0x400043C")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private SkinnableElement.Skin[] _cycleSkins;

	[Token(Token = "0x400043D")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private SkinnableElement.Skin[] _cycleBreakSkins;

	[Token(Token = "0x400043E")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81D934", Offset = "0x81D934")]
	private static Predicate<SkinnableElement.Skin> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x400043F")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81D944", Offset = "0x81D944")]
	private static Predicate<SkinnableElement.Skin> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x4000440")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81D954", Offset = "0x81D954")]
	private static Predicate<AudioSkin> _003C_003Ef__am_0024cache2;

	[Token(Token = "0x4000441")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81D964", Offset = "0x81D964")]
	private static Predicate<AudioSkin> _003C_003Ef__am_0024cache3;

	[Token(Token = "0x4000442")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81D974", Offset = "0x81D974")]
	private static Predicate<AudioSkin> _003C_003Ef__am_0024cache4;

	[Token(Token = "0x4000443")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81D984", Offset = "0x81D984")]
	private static Predicate<AudioSkin> _003C_003Ef__am_0024cache5;

	[Token(Token = "0x600052A")]
	[Address(RVA = "0x18B1840", Offset = "0x18B1840", VA = "0x18B1840")]
	public MilestoneEventSkinsData()
	{
	}

	[Token(Token = "0x600052B")]
	[Address(RVA = "0x18B1848", Offset = "0x18B1848", VA = "0x18B1848")]
	public SoftReference GetChallengeLineSoftReference()
	{
		return null;
	}

	[Token(Token = "0x600052C")]
	[Address(RVA = "0x18B19A8", Offset = "0x18B19A8", VA = "0x18B19A8")]
	public SoftReference GetGroupSoftReference()
	{
		return null;
	}

	[Token(Token = "0x600052D")]
	[Address(RVA = "0x18A9268", Offset = "0x18A9268", VA = "0x18A9268")]
	public SoftReference GetCycleSoftReference()
	{
		return null;
	}

	[Token(Token = "0x600052E")]
	[Address(RVA = "0x18B19B0", Offset = "0x18B19B0", VA = "0x18B19B0")]
	public SoftReference GetCycleBreakSoftReference()
	{
		return null;
	}

	[Token(Token = "0x600052F")]
	[Address(RVA = "0x18B1850", Offset = "0x18B1850", VA = "0x18B1850")]
	private SoftReference GetPrefabSoftReference(ref SkinnableElement.Skin[] skins)
	{
		return null;
	}

	[Token(Token = "0x6000530")]
	[Address(RVA = "0x18AE9E8", Offset = "0x18AE9E8", VA = "0x18AE9E8")]
	public SoundBank GetSoundBankForCurrentSkin()
	{
		return null;
	}

	[Token(Token = "0x6000531")]
	[Address(RVA = "0x18AEB40", Offset = "0x18AEB40", VA = "0x18AEB40")]
	public string GetSwitchForCurrentSkin()
	{
		return null;
	}

	[Token(Token = "0x6000532")]
	[Address(RVA = "0x18B19B8", Offset = "0x18B19B8", VA = "0x18B19B8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81D994", Offset = "0x81D994")]
	private static bool _003CGetPrefabSoftReference_003Em__0(SkinnableElement.Skin c)
	{
		return default;
	}

	[Token(Token = "0x6000533")]
	[Address(RVA = "0x18B1A88", Offset = "0x18B1A88", VA = "0x18B1A88")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81D9A4", Offset = "0x81D9A4")]
	private static bool _003CGetPrefabSoftReference_003Em__1(SkinnableElement.Skin c)
	{
		return default;
	}

	[Token(Token = "0x6000534")]
	[Address(RVA = "0x18B1B0C", Offset = "0x18B1B0C", VA = "0x18B1B0C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81D9B4", Offset = "0x81D9B4")]
	private static bool _003CGetSoundBankForCurrentSkin_003Em__2(AudioSkin c)
	{
		return default;
	}

	[Token(Token = "0x6000535")]
	[Address(RVA = "0x18B1BDC", Offset = "0x18B1BDC", VA = "0x18B1BDC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81D9C4", Offset = "0x81D9C4")]
	private static bool _003CGetSoundBankForCurrentSkin_003Em__3(AudioSkin c)
	{
		return default;
	}

	[Token(Token = "0x6000536")]
	[Address(RVA = "0x18B1C60", Offset = "0x18B1C60", VA = "0x18B1C60")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81D9D4", Offset = "0x81D9D4")]
	private static bool _003CGetSwitchForCurrentSkin_003Em__4(AudioSkin c)
	{
		return default;
	}

	[Token(Token = "0x6000537")]
	[Address(RVA = "0x18B1D30", Offset = "0x18B1D30", VA = "0x18B1D30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81D9E4", Offset = "0x81D9E4")]
	private static bool _003CGetSwitchForCurrentSkin_003Em__5(AudioSkin c)
	{
		return default;
	}
}
