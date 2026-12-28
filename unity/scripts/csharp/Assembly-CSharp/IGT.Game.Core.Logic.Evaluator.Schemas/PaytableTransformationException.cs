using System;
using System.Runtime.Serialization;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Serializable]
[Token(Token = "0x2000874")]
public class PaytableTransformationException : Exception
{
	[Token(Token = "0x4002B12")]
	private const string MessageFormat = "An error occurred while transforming the paytable from version {0} to version {1}.";

	[Token(Token = "0x4002B13")]
	private const string FromVersionKey = "FromVersion";

	[Token(Token = "0x4002B14")]
	private const string ToVersionKey = "ToVersion";

	[Token(Token = "0x17000565")]
	[field: Token(Token = "0x4002B15")]
	[field: FieldOffset(Offset = "0x60")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8509AC", Offset = "0x8509AC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8509AC", Offset = "0x8509AC")]
	public PaytableVersion FromVersion
	{
		[Token(Token = "0x600327F")]
		[Address(RVA = "0xCC56B4", Offset = "0xCC56B4", VA = "0xCC56B4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850A24", Offset = "0x850A24")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003280")]
		[Address(RVA = "0xCC54B4", Offset = "0xCC54B4", VA = "0xCC54B4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850A34", Offset = "0x850A34")]
		private set
		{
		}
	}

	[Token(Token = "0x17000566")]
	[field: Token(Token = "0x4002B16")]
	[field: FieldOffset(Offset = "0x64")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8509E8", Offset = "0x8509E8")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8509E8", Offset = "0x8509E8")]
	public PaytableVersion ToVersion
	{
		[Token(Token = "0x6003281")]
		[Address(RVA = "0xCC56BC", Offset = "0xCC56BC", VA = "0xCC56BC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850A44", Offset = "0x850A44")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003282")]
		[Address(RVA = "0xCC54BC", Offset = "0xCC54BC", VA = "0xCC54BC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850A54", Offset = "0x850A54")]
		private set
		{
		}
	}

	[Token(Token = "0x600327D")]
	[Address(RVA = "0xCC52E4", Offset = "0xCC52E4", VA = "0xCC52E4")]
	public PaytableTransformationException(PaytableVersion fromVersion, PaytableVersion toVersion, Exception innerException)
	{
	}

	[Token(Token = "0x600327E")]
	[Address(RVA = "0xCC54C4", Offset = "0xCC54C4", VA = "0xCC54C4")]
	protected PaytableTransformationException(SerializationInfo info, StreamingContext context)
	{
	}

	[Token(Token = "0x6003283")]
	[Address(RVA = "0xCC56C4", Offset = "0xCC56C4", VA = "0xCC56C4", Slot = "9")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}
