using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x200088A")]
public static class PickListExtensions
{
	[Token(Token = "0x4002B7C")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8522E4", Offset = "0x8522E4")]
	private static Func<Pick, Pick> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4002B7D")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8522F4", Offset = "0x8522F4")]
	private static Func<Pick, PickAdapter> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x4002B7E")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x852304", Offset = "0x852304")]
	private static Func<Pick, PickAdapter> _003C_003Ef__am_0024cache2;

	[Token(Token = "0x4002B7F")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x852314", Offset = "0x852314")]
	private static Func<Pick, PickAdapter> _003C_003Ef__am_0024cache3;

	[Token(Token = "0x4002B80")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x852324", Offset = "0x852324")]
	private static Func<Pick, PickAdapter> _003C_003Ef__am_0024cache4;

	[Token(Token = "0x6003354")]
	[Address(RVA = "0xCC78FC", Offset = "0xCC78FC", VA = "0xCC78FC")]
	public static void AddRangeCopy(this List<Pick> picks, IEnumerable<Pick> picksToAdd)
	{
	}

	[Token(Token = "0x6003355")]
	[Address(RVA = "0xCC79F0", Offset = "0xCC79F0", VA = "0xCC79F0")]
	public static Pick GetPickByWeight(this IList<Pick> picks, uint weight)
	{
		return null;
	}

	[Token(Token = "0x6003356")]
	public static T GetPickByWeight<T>(this IEnumerable<T> picks, uint weight) where T : IPick
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6003357")]
	[Address(RVA = "0xCC7AF0", Offset = "0xCC7AF0", VA = "0xCC7AF0")]
	public static int? GetIndexForWeight(this IEnumerable<Pick> picks, uint weight)
	{
		return null;
	}

	[Token(Token = "0x6003358")]
	public static int? GetIndexForWeight<T>(this IEnumerable<T> picks, uint weight) where T : IPick
	{
		return null;
	}

	[Token(Token = "0x6003359")]
	[Address(RVA = "0xCC7BDC", Offset = "0xCC7BDC", VA = "0xCC7BDC")]
	public static uint GetTotalWeight(this IEnumerable<Pick> picks)
	{
		return default;
	}

	[Token(Token = "0x600335A")]
	public static uint GetTotalWeight<T>(this IEnumerable<T> picks) where T : IPick
	{
		return default;
	}

	[Token(Token = "0x600335B")]
	public static T GetPickByName<T>(this IEnumerable<T> picks, string requestedName) where T : Pick
	{
		return null;
	}

	[Token(Token = "0x600335C")]
	[Address(RVA = "0xCC7CB8", Offset = "0xCC7CB8", VA = "0xCC7CB8")]
	public static uint GetWeightForPick(this IEnumerable<Pick> picks, string pickName)
	{
		return default;
	}

	[Token(Token = "0x600335D")]
	public static uint GetWeightForPick<T>(this IEnumerable<T> picks, string pickName) where T : IPick
	{
		return default;
	}

	[Token(Token = "0x600335E")]
	[Address(RVA = "0xCC7DA4", Offset = "0xCC7DA4", VA = "0xCC7DA4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8523D4", Offset = "0x8523D4")]
	private static Pick _003CAddRangeCopy_003Em__0(Pick pick)
	{
		return null;
	}

	[Token(Token = "0x600335F")]
	[Address(RVA = "0xCC7E10", Offset = "0xCC7E10", VA = "0xCC7E10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8523E4", Offset = "0x8523E4")]
	private static PickAdapter _003CGetPickByWeight_003Em__1(Pick pick)
	{
		return null;
	}

	[Token(Token = "0x6003360")]
	[Address(RVA = "0xCC7E70", Offset = "0xCC7E70", VA = "0xCC7E70")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8523F4", Offset = "0x8523F4")]
	private static PickAdapter _003CGetIndexForWeight_003Em__2(Pick pick)
	{
		return null;
	}

	[Token(Token = "0x6003361")]
	[Address(RVA = "0xCC7ED0", Offset = "0xCC7ED0", VA = "0xCC7ED0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x852404", Offset = "0x852404")]
	private static PickAdapter _003CGetTotalWeight_003Em__3(Pick pick)
	{
		return null;
	}

	[Token(Token = "0x6003362")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x852414", Offset = "0x852414")]
	private static uint _003CGetTotalWeight_00601_003Em__4<T>(uint current, T pick) where T : IPick
	{
		return default;
	}

	[Token(Token = "0x6003363")]
	[Address(RVA = "0xCC7F30", Offset = "0xCC7F30", VA = "0xCC7F30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x852424", Offset = "0x852424")]
	private static PickAdapter _003CGetWeightForPick_003Em__5(Pick pick)
	{
		return null;
	}
}
