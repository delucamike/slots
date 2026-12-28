using System;
using System.Diagnostics;
using Il2CppDummyDll;

namespace IGT.Game.Core.Timing;

[Token(Token = "0x20008AA")]
public static class TimeSpanWatch
{
	[Token(Token = "0x4002BF1")]
	[FieldOffset(Offset = "0x0")]
	private static readonly Stopwatch Watch;

	[Token(Token = "0x17000611")]
	public static TimeSpan Now
	{
		[Token(Token = "0x6003492")]
		[Address(RVA = "0x8F8104", Offset = "0x8F8104", VA = "0x8F8104")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6003491")]
	[Address(RVA = "0x8F807C", Offset = "0x8F807C", VA = "0x8F807C")]
	static TimeSpanWatch()
	{
	}
}
