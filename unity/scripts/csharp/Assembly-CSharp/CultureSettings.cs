using System.Collections.Generic;
using System.Globalization;
using Il2CppDummyDll;

[Token(Token = "0x20004FC")]
public static class CultureSettings
{
	[Token(Token = "0x20004FD")]
	private static class FormatInfoFactory
	{
		[Token(Token = "0x4001E27")]
		[FieldOffset(Offset = "0x0")]
		private static NumberFormatInfo _formatInfo;

		[Token(Token = "0x170002BD")]
		public static NumberFormatInfo FormatInfo
		{
			[Token(Token = "0x6001F04")]
			[Address(RVA = "0x952540", Offset = "0x952540", VA = "0x952540")]
			get
			{
				return null;
			}
		}
	}

	[Token(Token = "0x4001E18")]
	private const string _kFirstPlaceLocalizationKey = "Tournament_Pos1_title";

	[Token(Token = "0x4001E19")]
	private const string _kSecondPlaceLocalizationKey = "Tournament_Pos2_title";

	[Token(Token = "0x4001E1A")]
	private const string _kThirdPlaceLocalizationKey = "Tournament_Pos3_title";

	[Token(Token = "0x4001E1B")]
	private const string _kFourthPlaceLocalizationKey = "Tournament_Pos4_title";

	[Token(Token = "0x4001E1C")]
	private const string _kFifthPlaceLocalizationKey = "Tournament_Pos5_title";

	[Token(Token = "0x4001E1D")]
	private const string _kSixthPlaceLocalizationKey = "Tournament_Pos6_title";

	[Token(Token = "0x4001E1E")]
	private const string _kSeventhPlaceLocalizationKey = "Tournament_Pos7_title";

	[Token(Token = "0x4001E1F")]
	private const string _kEighthPlaceLocalizationKey = "Tournament_Pos8_title";

	[Token(Token = "0x4001E20")]
	private const string _kNinthPlaceLocalizationKey = "Tournament_Pos9_title";

	[Token(Token = "0x4001E21")]
	private const string _kThousandsLocalizationKey = "GenericValue_Thousands";

	[Token(Token = "0x4001E22")]
	private const string _kMillionsLocalizationKey = "GenericValue_Millions";

	[Token(Token = "0x4001E23")]
	private const string _kBillionsLocalizationKey = "GenericValue_Billions";

	[Token(Token = "0x4001E24")]
	private const double _kOneThousand = 1000.0;

	[Token(Token = "0x4001E25")]
	private const double _kOneMillion = 1000000.0;

	[Token(Token = "0x4001E26")]
	private const double _kOneBillion = 1000000000.0;

	[Token(Token = "0x170002BC")]
	private static NumberFormatInfo FormatInfo
	{
		[Token(Token = "0x6001EFD")]
		[Address(RVA = "0x95253C", Offset = "0x95253C", VA = "0x95253C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001EFE")]
	[Address(RVA = "0x9423FC", Offset = "0x9423FC", VA = "0x9423FC")]
	public static string FormatCredits(long credits)
	{
		return null;
	}

	[Token(Token = "0x6001EFF")]
	[Address(RVA = "0x952614", Offset = "0x952614", VA = "0x952614")]
	public static string FormatPrice(double price, int numberDecimalDigits = 2)
	{
		return null;
	}

	[Token(Token = "0x6001F00")]
	[Address(RVA = "0x9526F0", Offset = "0x9526F0", VA = "0x9526F0")]
	public static string FormatLargeNumberOfCredits(double number)
	{
		return null;
	}

	[Token(Token = "0x6001F01")]
	[Address(RVA = "0x9528B0", Offset = "0x9528B0", VA = "0x9528B0")]
	public static string FormatLargeNumberOfCreditsCompact(double number)
	{
		return null;
	}

	[Token(Token = "0x6001F02")]
	[Address(RVA = "0x952AF4", Offset = "0x952AF4", VA = "0x952AF4")]
	public static string FormatCreditsRelativeToOtherPrizes(List<long> prizes, long credits)
	{
		return null;
	}

	[Token(Token = "0x6001F03")]
	[Address(RVA = "0x952D84", Offset = "0x952D84", VA = "0x952D84")]
	public static string FormatPlayerLeaderboardPosition(int position)
	{
		return null;
	}
}
