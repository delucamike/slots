using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace IGT.Game.Core.Communication.Foundation;

[Serializable]
[Token(Token = "0x200084D")]
public class RandomValueRequest
{
	[Token(Token = "0x17000540")]
	[field: Token(Token = "0x4002A64")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F20C", Offset = "0x84F20C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84F20C", Offset = "0x84F20C")]
	public uint Count
	{
		[Token(Token = "0x600314A")]
		[Address(RVA = "0x9C8568", Offset = "0x9C8568", VA = "0x9C8568")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F374", Offset = "0x84F374")]
		get
		{
			return default;
		}
		[Token(Token = "0x600314B")]
		[Address(RVA = "0x9C8538", Offset = "0x9C8538", VA = "0x9C8538")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F384", Offset = "0x84F384")]
		private set
		{
		}
	}

	[Token(Token = "0x17000541")]
	[field: Token(Token = "0x4002A65")]
	[field: FieldOffset(Offset = "0x14")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F248", Offset = "0x84F248")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84F248", Offset = "0x84F248")]
	public int RangeMin
	{
		[Token(Token = "0x600314C")]
		[Address(RVA = "0x9C8570", Offset = "0x9C8570", VA = "0x9C8570")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F394", Offset = "0x84F394")]
		get
		{
			return default;
		}
		[Token(Token = "0x600314D")]
		[Address(RVA = "0x9C8540", Offset = "0x9C8540", VA = "0x9C8540")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F3A4", Offset = "0x84F3A4")]
		private set
		{
		}
	}

	[Token(Token = "0x17000542")]
	[field: Token(Token = "0x4002A66")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F284", Offset = "0x84F284")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84F284", Offset = "0x84F284")]
	public int RangeMax
	{
		[Token(Token = "0x600314E")]
		[Address(RVA = "0x9C8578", Offset = "0x9C8578", VA = "0x9C8578")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F3B4", Offset = "0x84F3B4")]
		get
		{
			return default;
		}
		[Token(Token = "0x600314F")]
		[Address(RVA = "0x9C8548", Offset = "0x9C8548", VA = "0x9C8548")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F3C4", Offset = "0x84F3C4")]
		private set
		{
		}
	}

	[Token(Token = "0x17000543")]
	[field: Token(Token = "0x4002A67")]
	[field: FieldOffset(Offset = "0x1C")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F2C0", Offset = "0x84F2C0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84F2C0", Offset = "0x84F2C0")]
	public uint MaxDuplicates
	{
		[Token(Token = "0x6003150")]
		[Address(RVA = "0x9C8580", Offset = "0x9C8580", VA = "0x9C8580")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F3D4", Offset = "0x84F3D4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003151")]
		[Address(RVA = "0x9C8550", Offset = "0x9C8550", VA = "0x9C8550")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F3E4", Offset = "0x84F3E4")]
		private set
		{
		}
	}

	[Token(Token = "0x17000544")]
	[field: Token(Token = "0x4002A68")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F2FC", Offset = "0x84F2FC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84F2FC", Offset = "0x84F2FC")]
	public string GeneratorName
	{
		[Token(Token = "0x6003152")]
		[Address(RVA = "0x9C8588", Offset = "0x9C8588", VA = "0x9C8588")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F3F4", Offset = "0x84F3F4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003153")]
		[Address(RVA = "0x9C8560", Offset = "0x9C8560", VA = "0x9C8560")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F404", Offset = "0x84F404")]
		private set
		{
		}
	}

	[Token(Token = "0x17000545")]
	[field: Token(Token = "0x4002A69")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F338", Offset = "0x84F338")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84F338", Offset = "0x84F338")]
	public ICollection<int> PrePickedNumbers
	{
		[Token(Token = "0x6003154")]
		[Address(RVA = "0x9C8590", Offset = "0x9C8590", VA = "0x9C8590")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F414", Offset = "0x84F414")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003155")]
		[Address(RVA = "0x9C8558", Offset = "0x9C8558", VA = "0x9C8558")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F424", Offset = "0x84F424")]
		private set
		{
		}
	}

	[Token(Token = "0x6003146")]
	[Address(RVA = "0x9C7ED4", Offset = "0x9C7ED4", VA = "0x9C7ED4")]
	public RandomValueRequest(uint count, int rangeMin, int rangeMax)
	{
	}

	[Token(Token = "0x6003147")]
	[Address(RVA = "0x9C8514", Offset = "0x9C8514", VA = "0x9C8514")]
	public RandomValueRequest(uint count, int rangeMin, int rangeMax, uint maxDuplicates)
	{
	}

	[Token(Token = "0x6003148")]
	[Address(RVA = "0x9C8520", Offset = "0x9C8520", VA = "0x9C8520")]
	public RandomValueRequest(uint count, int rangeMin, int rangeMax, uint maxDuplicates, ICollection<int> prePickedNumbers)
	{
	}

	[Token(Token = "0x6003149")]
	[Address(RVA = "0x9C7EE4", Offset = "0x9C7EE4", VA = "0x9C7EE4")]
	public RandomValueRequest(uint count, int rangeMin, int rangeMax, uint maxDuplicates, ICollection<int> prePickedNumbers, string generatorName)
	{
	}

	[Token(Token = "0x6003156")]
	[Address(RVA = "0x9C8598", Offset = "0x9C8598", VA = "0x9C8598", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
