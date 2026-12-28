using Il2CppDummyDll;
using UnityEngine.UI;

namespace Bhvr;

[Token(Token = "0x20005CC")]
public class DebugFieldTextInput : DebugField
{
	[Token(Token = "0x4002192")]
	[FieldOffset(Offset = "0x40")]
	public InputField InputArea;

	[Token(Token = "0x170002F4")]
	public InputField.ContentType InputType
	{
		[Token(Token = "0x6002160")]
		[Address(RVA = "0x191CC18", Offset = "0x191CC18", VA = "0x191CC18")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002161")]
		[Address(RVA = "0x191CC44", Offset = "0x191CC44", VA = "0x191CC44")]
		set
		{
		}
	}

	[Token(Token = "0x600215F")]
	[Address(RVA = "0x191CC10", Offset = "0x191CC10", VA = "0x191CC10")]
	public DebugFieldTextInput()
	{
	}

	[Token(Token = "0x6002162")]
	[Address(RVA = "0x191CC78", Offset = "0x191CC78", VA = "0x191CC78")]
	public void InputChanged()
	{
	}

	[Token(Token = "0x6002163")]
	[Address(RVA = "0x191CCB0", Offset = "0x191CCB0", VA = "0x191CCB0")]
	public void SetFieldValue(string value)
	{
	}
}
