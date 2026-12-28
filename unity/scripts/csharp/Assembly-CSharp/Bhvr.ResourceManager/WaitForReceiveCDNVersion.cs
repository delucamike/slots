using System;
using System.Collections;
using Il2CppDummyDll;

namespace Bhvr.ResourceManager;

[Token(Token = "0x2000751")]
public sealed class WaitForReceiveCDNVersion : IEnumerator
{
	[Token(Token = "0x17000404")]
	[field: Token(Token = "0x40026B8")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847CCC", Offset = "0x847CCC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x847CCC", Offset = "0x847CCC")]
	public bool Success
	{
		[Token(Token = "0x6002965")]
		[Address(RVA = "0x19584D8", Offset = "0x19584D8", VA = "0x19584D8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847D80", Offset = "0x847D80")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002966")]
		[Address(RVA = "0x195D638", Offset = "0x195D638", VA = "0x195D638")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847D90", Offset = "0x847D90")]
		private set
		{
		}
	}

	[Token(Token = "0x17000405")]
	[field: Token(Token = "0x40026B9")]
	[field: FieldOffset(Offset = "0x14")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847D08", Offset = "0x847D08")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x847D08", Offset = "0x847D08")]
	public int Version
	{
		[Token(Token = "0x6002967")]
		[Address(RVA = "0x19584E8", Offset = "0x19584E8", VA = "0x19584E8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847DA0", Offset = "0x847DA0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002968")]
		[Address(RVA = "0x195D644", Offset = "0x195D644", VA = "0x195D644")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847DB0", Offset = "0x847DB0")]
		private set
		{
		}
	}

	[Token(Token = "0x17000406")]
	[field: Token(Token = "0x40026BA")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847D44", Offset = "0x847D44")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x847D44", Offset = "0x847D44")]
	public bool IsDone
	{
		[Token(Token = "0x6002969")]
		[Address(RVA = "0x195D64C", Offset = "0x195D64C", VA = "0x195D64C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847DC0", Offset = "0x847DC0")]
		get
		{
			return default;
		}
		[Token(Token = "0x600296A")]
		[Address(RVA = "0x195D654", Offset = "0x195D654", VA = "0x195D654")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847DD0", Offset = "0x847DD0")]
		private set
		{
		}
	}

	[Token(Token = "0x17000407")]
	public object Current
	{
		[Token(Token = "0x600296B")]
		[Address(RVA = "0x195D660", Offset = "0x195D660", VA = "0x195D660", Slot = "4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002963")]
	[Address(RVA = "0x1958440", Offset = "0x1958440", VA = "0x1958440")]
	public WaitForReceiveCDNVersion()
	{
	}

	[Token(Token = "0x6002964")]
	[Address(RVA = "0x195D62C", Offset = "0x195D62C", VA = "0x195D62C")]
	private void GetCDNVersion(Action<bool, int> onVersionReceived)
	{
	}

	[Token(Token = "0x600296C")]
	[Address(RVA = "0x195D668", Offset = "0x195D668", VA = "0x195D668")]
	public void OnAsyncVersionReceived(bool success, int version)
	{
	}

	[Token(Token = "0x600296D")]
	[Address(RVA = "0x195D680", Offset = "0x195D680", VA = "0x195D680", Slot = "5")]
	public bool MoveNext()
	{
		return default;
	}

	[Token(Token = "0x600296E")]
	[Address(RVA = "0x195D690", Offset = "0x195D690", VA = "0x195D690", Slot = "6")]
	public void Reset()
	{
	}
}
