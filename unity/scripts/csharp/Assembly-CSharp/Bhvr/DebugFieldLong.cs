using Il2CppDummyDll;
using UnityEngine.UI;

namespace Bhvr;

[Token(Token = "0x20005C9")]
public class DebugFieldLong : DebugField
{
	[Token(Token = "0x4002186")]
	[FieldOffset(Offset = "0x40")]
	public InputField FieldInput;

	[Token(Token = "0x4002187")]
	[FieldOffset(Offset = "0x48")]
	public Text LabelField;

	[Token(Token = "0x170002EF")]
	[field: Token(Token = "0x4002188")]
	[field: FieldOffset(Offset = "0x50")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84420C", Offset = "0x84420C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84420C", Offset = "0x84420C")]
	public long MinValue
	{
		[Token(Token = "0x600214B")]
		[Address(RVA = "0x191C220", Offset = "0x191C220", VA = "0x191C220")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x844284", Offset = "0x844284")]
		get
		{
			return default;
		}
		[Token(Token = "0x600214C")]
		[Address(RVA = "0x191C228", Offset = "0x191C228", VA = "0x191C228")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x844294", Offset = "0x844294")]
		set
		{
		}
	}

	[Token(Token = "0x170002F0")]
	[field: Token(Token = "0x4002189")]
	[field: FieldOffset(Offset = "0x58")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x844248", Offset = "0x844248")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x844248", Offset = "0x844248")]
	public long MaxValue
	{
		[Token(Token = "0x600214D")]
		[Address(RVA = "0x191C230", Offset = "0x191C230", VA = "0x191C230")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8442A4", Offset = "0x8442A4")]
		get
		{
			return default;
		}
		[Token(Token = "0x600214E")]
		[Address(RVA = "0x191C238", Offset = "0x191C238", VA = "0x191C238")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8442B4", Offset = "0x8442B4")]
		set
		{
		}
	}

	[Token(Token = "0x600214A")]
	[Address(RVA = "0x191C218", Offset = "0x191C218", VA = "0x191C218")]
	public DebugFieldLong()
	{
	}

	[Token(Token = "0x600214F")]
	[Address(RVA = "0x191C240", Offset = "0x191C240", VA = "0x191C240")]
	protected void Awake()
	{
	}

	[Token(Token = "0x6002150")]
	[Address(RVA = "0x191C24C", Offset = "0x191C24C", VA = "0x191C24C")]
	protected void Start()
	{
	}

	[Token(Token = "0x6002151")]
	[Address(RVA = "0x191C39C", Offset = "0x191C39C", VA = "0x191C39C")]
	public void UpdateInput(long value)
	{
	}

	[Token(Token = "0x6002152")]
	[Address(RVA = "0x191C408", Offset = "0x191C408", VA = "0x191C408")]
	private void InputChanged(string input)
	{
	}
}
