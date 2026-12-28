using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200035B")]
public class MilestoneEventPickerInstructionsUI : MonoBehaviour
{
	[Token(Token = "0x4001493")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Text _upperText;

	[Token(Token = "0x4001494")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Text _lowText;

	[Token(Token = "0x4001495")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x835600", Offset = "0x835600")]
	[SerializeField]
	private LocalizeSkinComponent.KeyForSkin[] _pickerInstructionsWeekEndLineOne;

	[Token(Token = "0x4001496")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private LocalizeSkinComponent.KeyForSkin[] _pickerInstructionsWeekEndLineTwo;

	[Token(Token = "0x4001497")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private LocalizeSkinComponent.KeyForSkin[] _pickerInstructionsWeekEndFailedLineOne;

	[Token(Token = "0x4001498")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private LocalizeSkinComponent.KeyForSkin[] _pickerInstructionsWeekEndFailedLineTwo;

	[Token(Token = "0x4001499")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private LocalizeSkinComponent.KeyForSkin[] _endEventLineOne;

	[Token(Token = "0x400149A")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private LocalizeSkinComponent.KeyForSkin[] _endEventLineTwo;

	[Token(Token = "0x400149B")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83569C", Offset = "0x83569C")]
	private static Predicate<LocalizeSkinComponent.KeyForSkin> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x400149C")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8356AC", Offset = "0x8356AC")]
	private static Predicate<LocalizeSkinComponent.KeyForSkin> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x600156B")]
	[Address(RVA = "0x18B03C0", Offset = "0x18B03C0", VA = "0x18B03C0")]
	public MilestoneEventPickerInstructionsUI()
	{
	}

	[Token(Token = "0x600156C")]
	[Address(RVA = "0x18B03C8", Offset = "0x18B03C8", VA = "0x18B03C8")]
	public void SetInstructionsForPicker(bool success)
	{
	}

	[Token(Token = "0x600156D")]
	[Address(RVA = "0x18B0730", Offset = "0x18B0730", VA = "0x18B0730")]
	public void SetEndEventText()
	{
	}

	[Token(Token = "0x600156E")]
	[Address(RVA = "0x18B05E4", Offset = "0x18B05E4", VA = "0x18B05E4")]
	private LocalizeSkinComponent.KeyForSkin GetKeyForAvailableSkin(ref LocalizeSkinComponent.KeyForSkin[] availableSkins)
	{
		return null;
	}

	[Token(Token = "0x600156F")]
	[Address(RVA = "0x18B0938", Offset = "0x18B0938", VA = "0x18B0938")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8356BC", Offset = "0x8356BC")]
	private static bool _003CGetKeyForAvailableSkin_003Em__0(LocalizeSkinComponent.KeyForSkin x)
	{
		return default;
	}

	[Token(Token = "0x6001570")]
	[Address(RVA = "0x18B0A08", Offset = "0x18B0A08", VA = "0x18B0A08")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8356CC", Offset = "0x8356CC")]
	private static bool _003CGetKeyForAvailableSkin_003Em__1(LocalizeSkinComponent.KeyForSkin x)
	{
		return default;
	}
}
