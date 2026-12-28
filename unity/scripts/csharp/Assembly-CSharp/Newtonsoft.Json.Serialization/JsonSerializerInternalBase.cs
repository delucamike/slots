using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x200093B")]
internal abstract class JsonSerializerInternalBase
{
	[Token(Token = "0x200093C")]
	private class ReferenceEqualsEqualityComparer : IEqualityComparer<object>
	{
		[Token(Token = "0x6003B46")]
		[Address(RVA = "0xBAB4F8", Offset = "0xBAB4F8", VA = "0xBAB4F8")]
		public ReferenceEqualsEqualityComparer()
		{
		}

		[Token(Token = "0x6003B47")]
		[Address(RVA = "0xBAB788", Offset = "0xBAB788", VA = "0xBAB788", Slot = "4")]
		private bool System_002ECollections_002EGeneric_002EIEqualityComparer_003Cobject_003E_002EEquals(object x, object y)
		{
			return default;
		}

		[Token(Token = "0x6003B48")]
		[Address(RVA = "0xBAB794", Offset = "0xBAB794", VA = "0xBAB794", Slot = "5")]
		private int System_002ECollections_002EGeneric_002EIEqualityComparer_003Cobject_003E_002EGetHashCode(object obj)
		{
			return default;
		}
	}

	[Token(Token = "0x4002E4F")]
	[FieldOffset(Offset = "0x10")]
	private ErrorContext _currentErrorContext;

	[Token(Token = "0x4002E50")]
	[FieldOffset(Offset = "0x18")]
	private BidirectionalDictionary<string, object> _mappings;

	[Token(Token = "0x1700076C")]
	[field: Token(Token = "0x4002E51")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859E78", Offset = "0x859E78")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x859E78", Offset = "0x859E78")]
	internal JsonSerializer Serializer
	{
		[Token(Token = "0x6003B40")]
		[Address(RVA = "0xBAB4F0", Offset = "0xBAB4F0", VA = "0xBAB4F0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859EB4", Offset = "0x859EB4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003B41")]
		[Address(RVA = "0xBAB4E8", Offset = "0xBAB4E8", VA = "0xBAB4E8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859EC4", Offset = "0x859EC4")]
		private set
		{
		}
	}

	[Token(Token = "0x1700076D")]
	internal BidirectionalDictionary<string, object> DefaultReferenceMappings
	{
		[Token(Token = "0x6003B42")]
		[Address(RVA = "0xBA70DC", Offset = "0xBA70DC", VA = "0xBA70DC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6003B3F")]
	[Address(RVA = "0xBAB478", Offset = "0xBAB478", VA = "0xBAB478")]
	protected JsonSerializerInternalBase(JsonSerializer serializer)
	{
	}

	[Token(Token = "0x6003B43")]
	[Address(RVA = "0xBAB500", Offset = "0xBAB500", VA = "0xBAB500")]
	protected ErrorContext GetErrorContext(object currentObject, object member, Exception error)
	{
		return null;
	}

	[Token(Token = "0x6003B44")]
	[Address(RVA = "0xBAB5E4", Offset = "0xBAB5E4", VA = "0xBAB5E4")]
	protected void ClearErrorContext()
	{
	}

	[Token(Token = "0x6003B45")]
	[Address(RVA = "0xBAB670", Offset = "0xBAB670", VA = "0xBAB670")]
	protected bool IsErrorHandled(object currentObject, JsonContract contract, object keyValue, Exception ex)
	{
		return default;
	}
}
