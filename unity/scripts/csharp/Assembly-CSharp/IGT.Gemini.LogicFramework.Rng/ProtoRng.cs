using System;
using System.Collections.Generic;
using IGT.Game.Core.Communication.Foundation;
using IGT.Game.Core.Logic.Evaluator;
using Il2CppDummyDll;

namespace IGT.Gemini.LogicFramework.Rng;

[Token(Token = "0x20008AF")]
public class ProtoRng : IRandomNumbers
{
	[Token(Token = "0x4002BFC")]
	[FieldOffset(Offset = "0x10")]
	private readonly Random rng;

	[Token(Token = "0x60034B6")]
	[Address(RVA = "0x8F9888", Offset = "0x8F9888", VA = "0x8F9888")]
	public ProtoRng(int seed)
	{
	}

	[Token(Token = "0x60034B7")]
	[Address(RVA = "0x8F9904", Offset = "0x8F9904", VA = "0x8F9904")]
	public ProtoRng()
	{
	}

	[Token(Token = "0x60034B8")]
	[Address(RVA = "0x8F99CC", Offset = "0x8F99CC", VA = "0x8F99CC", Slot = "4")]
	public ICollection<int> GetRandomNumbers(RandomValueRequest request)
	{
		return null;
	}

	[Token(Token = "0x60034B9")]
	[Address(RVA = "0x8F9C64", Offset = "0x8F9C64", VA = "0x8F9C64", Slot = "5")]
	public ICollection<int> GetRandomNumbers(ICollection<RandomValueRequest> requestList)
	{
		return null;
	}
}
