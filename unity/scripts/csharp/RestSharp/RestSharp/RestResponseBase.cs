using System;
using System.Collections.Generic;
using System.Net;
using Il2CppDummyDll;

namespace RestSharp;

[Token(Token = "0x2000018")]
[AttributeAttribute(Name = "DebuggerDisplayAttribute", RVA = "0x8137AC", Offset = "0x8137AC")]
public abstract class RestResponseBase
{
	[Token(Token = "0x400006D")]
	[FieldOffset(Offset = "0x10")]
	private string content;

	[Token(Token = "0x17000073")]
	[field: Token(Token = "0x400006E")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8137E4", Offset = "0x8137E4")]
	public IRestRequest Request
	{
		[Token(Token = "0x6000102")]
		[Address(RVA = "0x174E0E4", Offset = "0x174E0E4", VA = "0x174E0E4", Slot = "4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8138D4", Offset = "0x8138D4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000103")]
		[Address(RVA = "0x174C798", Offset = "0x174C798", VA = "0x174C798", Slot = "5")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8138E4", Offset = "0x8138E4")]
		set
		{
		}
	}

	[Token(Token = "0x17000074")]
	[field: Token(Token = "0x400006F")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8137F4", Offset = "0x8137F4")]
	public string ContentType
	{
		[Token(Token = "0x6000104")]
		[Address(RVA = "0x174C748", Offset = "0x174C748", VA = "0x174C748", Slot = "6")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8138F4", Offset = "0x8138F4")]
		set
		{
		}
	}

	[Token(Token = "0x17000075")]
	[field: Token(Token = "0x4000070")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813804", Offset = "0x813804")]
	public long ContentLength
	{
		[Token(Token = "0x6000105")]
		[Address(RVA = "0x174C740", Offset = "0x174C740", VA = "0x174C740", Slot = "7")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813904", Offset = "0x813904")]
		set
		{
		}
	}

	[Token(Token = "0x17000076")]
	[field: Token(Token = "0x4000071")]
	[field: FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813814", Offset = "0x813814")]
	public string ContentEncoding
	{
		[Token(Token = "0x6000106")]
		[Address(RVA = "0x174C738", Offset = "0x174C738", VA = "0x174C738", Slot = "8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813914", Offset = "0x813914")]
		set
		{
		}
	}

	[Token(Token = "0x17000077")]
	public string Content
	{
		[Token(Token = "0x6000107")]
		[Address(RVA = "0x174E0EC", Offset = "0x174E0EC", VA = "0x174E0EC", Slot = "9")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000108")]
		[Address(RVA = "0x174C730", Offset = "0x174C730", VA = "0x174C730", Slot = "10")]
		set
		{
		}
	}

	[Token(Token = "0x17000078")]
	[field: Token(Token = "0x4000072")]
	[field: FieldOffset(Offset = "0x38")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813824", Offset = "0x813824")]
	public HttpStatusCode StatusCode
	{
		[Token(Token = "0x6000109")]
		[Address(RVA = "0x174E124", Offset = "0x174E124", VA = "0x174E124", Slot = "11")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813924", Offset = "0x813924")]
		get
		{
			return default;
		}
		[Token(Token = "0x600010A")]
		[Address(RVA = "0x174C788", Offset = "0x174C788", VA = "0x174C788", Slot = "12")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813934", Offset = "0x813934")]
		set
		{
		}
	}

	[Token(Token = "0x17000079")]
	[field: Token(Token = "0x4000073")]
	[field: FieldOffset(Offset = "0x40")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813834", Offset = "0x813834")]
	public string StatusDescription
	{
		[Token(Token = "0x600010B")]
		[Address(RVA = "0x174C790", Offset = "0x174C790", VA = "0x174C790", Slot = "13")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813944", Offset = "0x813944")]
		set
		{
		}
	}

	[Token(Token = "0x1700007A")]
	[field: Token(Token = "0x4000074")]
	[field: FieldOffset(Offset = "0x48")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813844", Offset = "0x813844")]
	public byte[] RawBytes
	{
		[Token(Token = "0x600010C")]
		[Address(RVA = "0x174E11C", Offset = "0x174E11C", VA = "0x174E11C", Slot = "14")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813954", Offset = "0x813954")]
		get
		{
			return null;
		}
		[Token(Token = "0x600010D")]
		[Address(RVA = "0x174C760", Offset = "0x174C760", VA = "0x174C760", Slot = "15")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813964", Offset = "0x813964")]
		set
		{
		}
	}

	[Token(Token = "0x1700007B")]
	[field: Token(Token = "0x4000075")]
	[field: FieldOffset(Offset = "0x50")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813854", Offset = "0x813854")]
	public Uri ResponseUri
	{
		[Token(Token = "0x600010E")]
		[Address(RVA = "0x174C770", Offset = "0x174C770", VA = "0x174C770", Slot = "16")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813974", Offset = "0x813974")]
		set
		{
		}
	}

	[Token(Token = "0x1700007C")]
	[field: Token(Token = "0x4000076")]
	[field: FieldOffset(Offset = "0x58")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813864", Offset = "0x813864")]
	public string Server
	{
		[Token(Token = "0x600010F")]
		[Address(RVA = "0x174C780", Offset = "0x174C780", VA = "0x174C780", Slot = "17")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813984", Offset = "0x813984")]
		set
		{
		}
	}

	[Token(Token = "0x1700007D")]
	[field: Token(Token = "0x4000077")]
	[field: FieldOffset(Offset = "0x60")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813874", Offset = "0x813874")]
	public IList<RestResponseCookie> Cookies
	{
		[Token(Token = "0x6000110")]
		[Address(RVA = "0x174C7A8", Offset = "0x174C7A8", VA = "0x174C7A8", Slot = "18")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813994", Offset = "0x813994")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000111")]
		[Address(RVA = "0x174E0DC", Offset = "0x174E0DC", VA = "0x174E0DC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8139A4", Offset = "0x8139A4")]
		protected internal set
		{
		}
	}

	[Token(Token = "0x1700007E")]
	[field: Token(Token = "0x4000078")]
	[field: FieldOffset(Offset = "0x68")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813884", Offset = "0x813884")]
	public IList<Parameter> Headers
	{
		[Token(Token = "0x6000112")]
		[Address(RVA = "0x174C7A0", Offset = "0x174C7A0", VA = "0x174C7A0", Slot = "19")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8139B4", Offset = "0x8139B4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000113")]
		[Address(RVA = "0x174E0D4", Offset = "0x174E0D4", VA = "0x174E0D4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8139C4", Offset = "0x8139C4")]
		protected internal set
		{
		}
	}

	[Token(Token = "0x1700007F")]
	[field: Token(Token = "0x4000079")]
	[field: FieldOffset(Offset = "0x70")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813894", Offset = "0x813894")]
	public ResponseStatus ResponseStatus
	{
		[Token(Token = "0x6000114")]
		[Address(RVA = "0x174C768", Offset = "0x174C768", VA = "0x174C768", Slot = "20")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8139D4", Offset = "0x8139D4")]
		set
		{
		}
	}

	[Token(Token = "0x17000080")]
	[field: Token(Token = "0x400007A")]
	[field: FieldOffset(Offset = "0x78")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8138A4", Offset = "0x8138A4")]
	public string ErrorMessage
	{
		[Token(Token = "0x6000115")]
		[Address(RVA = "0x174E12C", Offset = "0x174E12C", VA = "0x174E12C", Slot = "21")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8139E4", Offset = "0x8139E4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000116")]
		[Address(RVA = "0x174C758", Offset = "0x174C758", VA = "0x174C758", Slot = "22")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8139F4", Offset = "0x8139F4")]
		set
		{
		}
	}

	[Token(Token = "0x17000081")]
	[field: Token(Token = "0x400007B")]
	[field: FieldOffset(Offset = "0x80")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8138B4", Offset = "0x8138B4")]
	public Exception ErrorException
	{
		[Token(Token = "0x6000117")]
		[Address(RVA = "0x174C750", Offset = "0x174C750", VA = "0x174C750", Slot = "23")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813A04", Offset = "0x813A04")]
		set
		{
		}
	}

	[Token(Token = "0x17000082")]
	[field: Token(Token = "0x400007C")]
	[field: FieldOffset(Offset = "0x88")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8138C4", Offset = "0x8138C4")]
	public Version ProtocolVersion
	{
		[Token(Token = "0x6000118")]
		[Address(RVA = "0x174C778", Offset = "0x174C778", VA = "0x174C778", Slot = "24")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813A14", Offset = "0x813A14")]
		set
		{
		}
	}

	[Token(Token = "0x6000101")]
	[Address(RVA = "0x174E034", Offset = "0x174E034", VA = "0x174E034")]
	protected RestResponseBase()
	{
	}
}
