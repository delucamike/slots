using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Facebook.Unity.Example;

[Token(Token = "0x2000833")]
internal class ConsoleBase : MonoBehaviour
{
	[Token(Token = "0x40029F3")]
	private const int DpiScalingFactor = 160;

	[Token(Token = "0x40029F4")]
	[FieldOffset(Offset = "0x0")]
	private static Stack<string> menuStack;

	[Token(Token = "0x40029F5")]
	[FieldOffset(Offset = "0x18")]
	private string status;

	[Token(Token = "0x40029F6")]
	[FieldOffset(Offset = "0x20")]
	private string lastResponse;

	[Token(Token = "0x40029F7")]
	[FieldOffset(Offset = "0x28")]
	private Vector2 scrollPosition;

	[Token(Token = "0x40029F8")]
	[FieldOffset(Offset = "0x30")]
	private float? scaleFactor;

	[Token(Token = "0x40029F9")]
	[FieldOffset(Offset = "0x38")]
	private GUIStyle textStyle;

	[Token(Token = "0x40029FA")]
	[FieldOffset(Offset = "0x40")]
	private GUIStyle buttonStyle;

	[Token(Token = "0x40029FB")]
	[FieldOffset(Offset = "0x48")]
	private GUIStyle textInputStyle;

	[Token(Token = "0x40029FC")]
	[FieldOffset(Offset = "0x50")]
	private GUIStyle labelStyle;

	[Token(Token = "0x1700052C")]
	protected static int ButtonHeight
	{
		[Token(Token = "0x600307A")]
		[Address(RVA = "0x9FE228", Offset = "0x9FE228", VA = "0x9FE228")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700052D")]
	protected static int MainWindowWidth
	{
		[Token(Token = "0x600307B")]
		[Address(RVA = "0x9FE254", Offset = "0x9FE254", VA = "0x9FE254")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700052E")]
	protected static int MainWindowFullWidth
	{
		[Token(Token = "0x600307C")]
		[Address(RVA = "0x9FE5AC", Offset = "0x9FE5AC", VA = "0x9FE5AC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700052F")]
	protected static int MarginFix
	{
		[Token(Token = "0x600307D")]
		[Address(RVA = "0x9FE5E0", Offset = "0x9FE5E0", VA = "0x9FE5E0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000530")]
	protected static Stack<string> MenuStack
	{
		[Token(Token = "0x600307E")]
		[Address(RVA = "0x9FE608", Offset = "0x9FE608", VA = "0x9FE608")]
		get
		{
			return null;
		}
		[Token(Token = "0x600307F")]
		[Address(RVA = "0x9FE670", Offset = "0x9FE670", VA = "0x9FE670")]
		set
		{
		}
	}

	[Token(Token = "0x17000531")]
	protected string Status
	{
		[Token(Token = "0x6003080")]
		[Address(RVA = "0x9FE6DC", Offset = "0x9FE6DC", VA = "0x9FE6DC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003081")]
		[Address(RVA = "0x9FCBA4", Offset = "0x9FCBA4", VA = "0x9FCBA4")]
		set
		{
		}
	}

	[Token(Token = "0x17000532")]
	[field: Token(Token = "0x40029FD")]
	[field: FieldOffset(Offset = "0x58")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F090", Offset = "0x84F090")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84F090", Offset = "0x84F090")]
	protected Texture2D LastResponseTexture
	{
		[Token(Token = "0x6003082")]
		[Address(RVA = "0x9FE6E4", Offset = "0x9FE6E4", VA = "0x9FE6E4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F0CC", Offset = "0x84F0CC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003083")]
		[Address(RVA = "0x9FE6EC", Offset = "0x9FE6EC", VA = "0x9FE6EC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F0DC", Offset = "0x84F0DC")]
		set
		{
		}
	}

	[Token(Token = "0x17000533")]
	protected string LastResponse
	{
		[Token(Token = "0x6003084")]
		[Address(RVA = "0x9FE6F4", Offset = "0x9FE6F4", VA = "0x9FE6F4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003085")]
		[Address(RVA = "0x9FE6FC", Offset = "0x9FE6FC", VA = "0x9FE6FC")]
		set
		{
		}
	}

	[Token(Token = "0x17000534")]
	protected Vector2 ScrollPosition
	{
		[Token(Token = "0x6003086")]
		[Address(RVA = "0x9FE704", Offset = "0x9FE704", VA = "0x9FE704")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003087")]
		[Address(RVA = "0x9FE70C", Offset = "0x9FE70C", VA = "0x9FE70C")]
		set
		{
		}
	}

	[Token(Token = "0x17000535")]
	protected float ScaleFactor
	{
		[Token(Token = "0x6003088")]
		[Address(RVA = "0x9FE08C", Offset = "0x9FE08C", VA = "0x9FE08C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000536")]
	protected int FontSize
	{
		[Token(Token = "0x6003089")]
		[Address(RVA = "0x9FE714", Offset = "0x9FE714", VA = "0x9FE714")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000537")]
	protected GUIStyle TextStyle
	{
		[Token(Token = "0x600308A")]
		[Address(RVA = "0x9FE7B0", Offset = "0x9FE7B0", VA = "0x9FE7B0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000538")]
	protected GUIStyle ButtonStyle
	{
		[Token(Token = "0x600308B")]
		[Address(RVA = "0x9FE140", Offset = "0x9FE140", VA = "0x9FE140")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000539")]
	protected GUIStyle TextInputStyle
	{
		[Token(Token = "0x600308C")]
		[Address(RVA = "0x9FE950", Offset = "0x9FE950", VA = "0x9FE950")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700053A")]
	protected GUIStyle LabelStyle
	{
		[Token(Token = "0x600308D")]
		[Address(RVA = "0x9FDFA4", Offset = "0x9FDFA4", VA = "0x9FDFA4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6003079")]
	[Address(RVA = "0x9FE4F4", Offset = "0x9FE4F4", VA = "0x9FE4F4")]
	public ConsoleBase()
	{
	}

	[Token(Token = "0x600308E")]
	[Address(RVA = "0x9FEA38", Offset = "0x9FEA38", VA = "0x9FEA38", Slot = "4")]
	protected virtual void Awake()
	{
	}

	[Token(Token = "0x600308F")]
	[Address(RVA = "0x9FC880", Offset = "0x9FC880", VA = "0x9FC880")]
	protected bool Button(string label)
	{
		return default;
	}

	[Token(Token = "0x6003090")]
	[Address(RVA = "0x9FDD98", Offset = "0x9FDD98", VA = "0x9FDD98")]
	protected void LabelAndTextField(string label, ref string text)
	{
	}

	[Token(Token = "0x6003091")]
	[Address(RVA = "0x9FEA48", Offset = "0x9FEA48", VA = "0x9FEA48")]
	protected bool IsHorizontalLayout()
	{
		return default;
	}

	[Token(Token = "0x6003092")]
	[Address(RVA = "0x9FEA6C", Offset = "0x9FEA6C", VA = "0x9FEA6C")]
	protected void SwitchMenu(Type menuClass)
	{
	}

	[Token(Token = "0x6003093")]
	[Address(RVA = "0x9FEB54", Offset = "0x9FEB54", VA = "0x9FEB54")]
	protected void GoBack()
	{
	}
}
