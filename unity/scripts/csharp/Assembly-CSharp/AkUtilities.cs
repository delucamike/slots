using Il2CppDummyDll;

[Token(Token = "0x20009E6")]
public class AkUtilities
{
	[Token(Token = "0x20009E7")]
	public class ShortIDGenerator
	{
		[Token(Token = "0x4003260")]
		private const uint s_prime32 = 16777619u;

		[Token(Token = "0x4003261")]
		private const uint s_offsetBasis32 = 2166136261u;

		[Token(Token = "0x4003262")]
		[FieldOffset(Offset = "0x0")]
		private static byte s_hashSize;

		[Token(Token = "0x4003263")]
		[FieldOffset(Offset = "0x4")]
		private static uint s_mask;

		[Token(Token = "0x170008BA")]
		public static byte HashSize
		{
			[Token(Token = "0x60046DF")]
			[Address(RVA = "0x18C9678", Offset = "0x18C9678", VA = "0x18C9678")]
			get
			{
				return default;
			}
			[Token(Token = "0x60046E0")]
			[Address(RVA = "0x18C95E4", Offset = "0x18C95E4", VA = "0x18C95E4")]
			set
			{
			}
		}

		[Token(Token = "0x60046DD")]
		[Address(RVA = "0x18C95DC", Offset = "0x18C95DC", VA = "0x18C95DC")]
		static ShortIDGenerator()
		{
		}

		[Token(Token = "0x60046DE")]
		[Address(RVA = "0x18C9670", Offset = "0x18C9670", VA = "0x18C9670")]
		public ShortIDGenerator()
		{
		}

		[Token(Token = "0x60046E1")]
		[Address(RVA = "0x18C7DC8", Offset = "0x18C7DC8", VA = "0x18C7DC8")]
		public static uint Compute(string in_name)
		{
			return default;
		}
	}

	[Token(Token = "0x60046DC")]
	[Address(RVA = "0x18C95D4", Offset = "0x18C95D4", VA = "0x18C95D4")]
	public AkUtilities()
	{
	}
}
