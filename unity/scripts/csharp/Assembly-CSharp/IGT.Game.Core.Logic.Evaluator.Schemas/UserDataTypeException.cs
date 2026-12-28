using System;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x2000876")]
public class UserDataTypeException : Exception
{
	[Token(Token = "0x4002B1F")]
	private const string MessageFormat = "The requested user data: {0} could not be read as the requested type: {1}";

	[Token(Token = "0x17000569")]
	[field: Token(Token = "0x4002B1D")]
	[field: FieldOffset(Offset = "0x60")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850B1C", Offset = "0x850B1C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850B1C", Offset = "0x850B1C")]
	public string RequestedType
	{
		[Token(Token = "0x6003290")]
		[Address(RVA = "0xCCA3FC", Offset = "0xCCA3FC", VA = "0xCCA3FC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850BA4", Offset = "0x850BA4")]
		get
		{
			return null;
		}
		[Token(Token = "0x600328F")]
		[Address(RVA = "0xCCA260", Offset = "0xCCA260", VA = "0xCCA260")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850B94", Offset = "0x850B94")]
		private set
		{
		}
	}

	[Token(Token = "0x1700056A")]
	[field: Token(Token = "0x4002B1E")]
	[field: FieldOffset(Offset = "0x68")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850B58", Offset = "0x850B58")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850B58", Offset = "0x850B58")]
	public string UserDataName
	{
		[Token(Token = "0x6003292")]
		[Address(RVA = "0xCCA404", Offset = "0xCCA404", VA = "0xCCA404")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850BC4", Offset = "0x850BC4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003291")]
		[Address(RVA = "0xCCA268", Offset = "0xCCA268", VA = "0xCCA268")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850BB4", Offset = "0x850BB4")]
		private set
		{
		}
	}

	[Token(Token = "0x600328D")]
	[Address(RVA = "0xCCA0DC", Offset = "0xCCA0DC", VA = "0xCCA0DC")]
	public UserDataTypeException(string userDataName, string requestedType)
	{
	}

	[Token(Token = "0x600328E")]
	[Address(RVA = "0xCCA270", Offset = "0xCCA270", VA = "0xCCA270")]
	public UserDataTypeException(string userDataName, string requestedType, Exception innerException)
	{
	}
}
