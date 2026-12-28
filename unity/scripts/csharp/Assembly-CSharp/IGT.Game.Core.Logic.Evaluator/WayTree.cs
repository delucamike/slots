using System;
using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator;

[Token(Token = "0x20008A4")]
public class WayTree
{
	[Token(Token = "0x20008A5")]
	private class Node
	{
		[Token(Token = "0x1700060D")]
		[field: Token(Token = "0x4002BE9")]
		[field: FieldOffset(Offset = "0x10")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855198", Offset = "0x855198")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x855198", Offset = "0x855198")]
		public Node[] Next
		{
			[Token(Token = "0x6003474")]
			[Address(RVA = "0x8F4C24", Offset = "0x8F4C24", VA = "0x8F4C24")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8551D4", Offset = "0x8551D4")]
			get
			{
				return null;
			}
			[Token(Token = "0x6003475")]
			[Address(RVA = "0x8F4C1C", Offset = "0x8F4C1C", VA = "0x8F4C1C")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8551E4", Offset = "0x8551E4")]
			private set
			{
			}
		}

		[Token(Token = "0x6003473")]
		[Address(RVA = "0x8F4B94", Offset = "0x8F4B94", VA = "0x8F4B94")]
		public Node(WayTree tree)
		{
		}
	}

	[Token(Token = "0x4002BE5")]
	[FieldOffset(Offset = "0x10")]
	private readonly int columnCount;

	[Token(Token = "0x4002BE6")]
	[FieldOffset(Offset = "0x14")]
	private readonly int radix;

	[Token(Token = "0x4002BE7")]
	[FieldOffset(Offset = "0x18")]
	private Node root;

	[Token(Token = "0x4002BE8")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855178", Offset = "0x855178")]
	private static Func<Node, bool> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x6003469")]
	[Address(RVA = "0xCCD058", Offset = "0xCCD058", VA = "0xCCD058")]
	public WayTree(int rowCount, int columnCount)
	{
	}

	[Token(Token = "0x600346A")]
	[Address(RVA = "0xCCD094", Offset = "0xCCD094", VA = "0xCCD094")]
	public bool Add(Way way)
	{
		return default;
	}

	[Token(Token = "0x600346B")]
	[Address(RVA = "0xCCDBD0", Offset = "0xCCDBD0", VA = "0xCCDBD0")]
	public bool Remove(Way way)
	{
		return default;
	}

	[Token(Token = "0x600346C")]
	[Address(RVA = "0xCCD134", Offset = "0xCCD134", VA = "0xCCD134")]
	private IList<int> GetPath(Way way)
	{
		return null;
	}

	[Token(Token = "0x600346D")]
	[Address(RVA = "0xCCD984", Offset = "0xCCD984", VA = "0xCCD984")]
	private Node Add(Node current, IList<int> path, int pathIndex)
	{
		return null;
	}

	[Token(Token = "0x600346E")]
	[Address(RVA = "0xCCDC18", Offset = "0xCCDC18", VA = "0xCCDC18")]
	private static Node Remove(Node current, IList<int> path, int pathIndex, ref bool removed)
	{
		return null;
	}

	[Token(Token = "0x600346F")]
	[Address(RVA = "0xCCD2DC", Offset = "0xCCD2DC", VA = "0xCCD2DC")]
	private static bool WayExists(Node current, IList<int> path, int pathIndex)
	{
		return default;
	}

	[Token(Token = "0x6003470")]
	[Address(RVA = "0xCCD48C", Offset = "0xCCD48C", VA = "0xCCD48C")]
	private static bool SubsetExists(Node current, IList<int> path, int pathIndex)
	{
		return default;
	}

	[Token(Token = "0x6003471")]
	[Address(RVA = "0xCCD704", Offset = "0xCCD704", VA = "0xCCD704")]
	private static bool SupersetExists(Node current, IList<int> path, int pathIndex)
	{
		return default;
	}

	[Token(Token = "0x6003472")]
	[Address(RVA = "0xCCDECC", Offset = "0xCCDECC", VA = "0xCCDECC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855188", Offset = "0x855188")]
	private static bool _003CRemove_003Em__0(Node t)
	{
		return default;
	}
}
