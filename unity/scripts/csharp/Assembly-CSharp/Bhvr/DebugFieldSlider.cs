using Il2CppDummyDll;
using UnityEngine.UI;

namespace Bhvr;

[Token(Token = "0x20005CB")]
public class DebugFieldSlider : DebugField
{
	[Token(Token = "0x400218D")]
	[FieldOffset(Offset = "0x40")]
	public Text ValueLabel;

	[Token(Token = "0x400218E")]
	[FieldOffset(Offset = "0x48")]
	public Slider FieldSlider;

	[Token(Token = "0x170002F1")]
	[field: Token(Token = "0x400218F")]
	[field: FieldOffset(Offset = "0x50")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8442C4", Offset = "0x8442C4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8442C4", Offset = "0x8442C4")]
	public float MinValue
	{
		[Token(Token = "0x6002157")]
		[Address(RVA = "0x191C7E8", Offset = "0x191C7E8", VA = "0x191C7E8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x844378", Offset = "0x844378")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002158")]
		[Address(RVA = "0x191C7F0", Offset = "0x191C7F0", VA = "0x191C7F0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x844388", Offset = "0x844388")]
		set
		{
		}
	}

	[Token(Token = "0x170002F2")]
	[field: Token(Token = "0x4002190")]
	[field: FieldOffset(Offset = "0x54")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x844300", Offset = "0x844300")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x844300", Offset = "0x844300")]
	public float MaxValue
	{
		[Token(Token = "0x6002159")]
		[Address(RVA = "0x191C7F8", Offset = "0x191C7F8", VA = "0x191C7F8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x844398", Offset = "0x844398")]
		get
		{
			return default;
		}
		[Token(Token = "0x600215A")]
		[Address(RVA = "0x191C800", Offset = "0x191C800", VA = "0x191C800")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8443A8", Offset = "0x8443A8")]
		set
		{
		}
	}

	[Token(Token = "0x170002F3")]
	[field: Token(Token = "0x4002191")]
	[field: FieldOffset(Offset = "0x58")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84433C", Offset = "0x84433C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84433C", Offset = "0x84433C")]
	public bool RoundValueToInt
	{
		[Token(Token = "0x600215B")]
		[Address(RVA = "0x191C808", Offset = "0x191C808", VA = "0x191C808")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8443B8", Offset = "0x8443B8")]
		get
		{
			return default;
		}
		[Token(Token = "0x600215C")]
		[Address(RVA = "0x191C810", Offset = "0x191C810", VA = "0x191C810")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8443C8", Offset = "0x8443C8")]
		set
		{
		}
	}

	[Token(Token = "0x6002156")]
	[Address(RVA = "0x191C7E0", Offset = "0x191C7E0", VA = "0x191C7E0")]
	public DebugFieldSlider()
	{
	}

	[Token(Token = "0x600215D")]
	[Address(RVA = "0x191C81C", Offset = "0x191C81C", VA = "0x191C81C")]
	public void SliderChanged()
	{
	}

	[Token(Token = "0x600215E")]
	[Address(RVA = "0x191C960", Offset = "0x191C960", VA = "0x191C960")]
	public void SetFieldValue(float value)
	{
	}
}
