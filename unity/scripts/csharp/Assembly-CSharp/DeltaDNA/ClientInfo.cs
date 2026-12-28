using System.Collections.Generic;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x2000806")]
internal static class ClientInfo
{
	[Token(Token = "0x4002919")]
	[FieldOffset(Offset = "0x0")]
	private static string platform;

	[Token(Token = "0x400291A")]
	[FieldOffset(Offset = "0x8")]
	private static string deviceName;

	[Token(Token = "0x400291B")]
	[FieldOffset(Offset = "0x10")]
	private static string deviceModel;

	[Token(Token = "0x400291C")]
	[FieldOffset(Offset = "0x18")]
	private static string deviceType;

	[Token(Token = "0x400291D")]
	[FieldOffset(Offset = "0x20")]
	private static string operatingSystem;

	[Token(Token = "0x400291E")]
	[FieldOffset(Offset = "0x28")]
	private static string operatingSystemVersion;

	[Token(Token = "0x400291F")]
	[FieldOffset(Offset = "0x30")]
	private static string manufacturer;

	[Token(Token = "0x4002920")]
	[FieldOffset(Offset = "0x38")]
	private static string timezoneOffset;

	[Token(Token = "0x4002921")]
	[FieldOffset(Offset = "0x40")]
	private static string countryCode;

	[Token(Token = "0x4002922")]
	[FieldOffset(Offset = "0x48")]
	private static string languageCode;

	[Token(Token = "0x4002923")]
	[FieldOffset(Offset = "0x50")]
	private static string locale;

	[Token(Token = "0x4002924")]
	[FieldOffset(Offset = "0x58")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D9F8", Offset = "0x84D9F8")]
	private static Dictionary<string, int> _003C_003Ef__switch_0024map5;

	[Token(Token = "0x170004F5")]
	public static string Platform
	{
		[Token(Token = "0x6002F05")]
		[Address(RVA = "0xC70FF4", Offset = "0xC70FF4", VA = "0xC70FF4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004F6")]
	public static string DeviceName
	{
		[Token(Token = "0x6002F06")]
		[Address(RVA = "0xC7181C", Offset = "0xC7181C", VA = "0xC7181C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004F7")]
	public static string DeviceModel
	{
		[Token(Token = "0x6002F07")]
		[Address(RVA = "0xC73428", Offset = "0xC73428", VA = "0xC73428")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004F8")]
	public static string DeviceType
	{
		[Token(Token = "0x6002F08")]
		[Address(RVA = "0xC73538", Offset = "0xC73538", VA = "0xC73538")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004F9")]
	public static string OperatingSystem
	{
		[Token(Token = "0x6002F09")]
		[Address(RVA = "0xC73784", Offset = "0xC73784", VA = "0xC73784")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004FA")]
	public static string OperatingSystemVersion
	{
		[Token(Token = "0x6002F0A")]
		[Address(RVA = "0xC73AA8", Offset = "0xC73AA8", VA = "0xC73AA8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004FB")]
	public static string Manufacturer
	{
		[Token(Token = "0x6002F0B")]
		[Address(RVA = "0xC73CC4", Offset = "0xC73CC4", VA = "0xC73CC4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004FC")]
	public static string TimezoneOffset
	{
		[Token(Token = "0x6002F0C")]
		[Address(RVA = "0xC73E4C", Offset = "0xC73E4C", VA = "0xC73E4C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004FD")]
	public static string CountryCode
	{
		[Token(Token = "0x6002F0D")]
		[Address(RVA = "0xC74288", Offset = "0xC74288", VA = "0xC74288")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004FE")]
	public static string LanguageCode
	{
		[Token(Token = "0x6002F0E")]
		[Address(RVA = "0xC74324", Offset = "0xC74324", VA = "0xC74324")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004FF")]
	public static string Locale
	{
		[Token(Token = "0x6002F0F")]
		[Address(RVA = "0xC7460C", Offset = "0xC7460C", VA = "0xC7460C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002F10")]
	[Address(RVA = "0xC747E4", Offset = "0xC747E4", VA = "0xC747E4")]
	private static bool RuntimePlatformIs(string platformName)
	{
		return default;
	}

	[Token(Token = "0x6002F11")]
	[Address(RVA = "0xC74954", Offset = "0xC74954", VA = "0xC74954")]
	private static float ScreenSizeInches()
	{
		return default;
	}

	[Token(Token = "0x6002F12")]
	[Address(RVA = "0xC749E8", Offset = "0xC749E8", VA = "0xC749E8")]
	private static bool IsTablet()
	{
		return default;
	}

	[Token(Token = "0x6002F13")]
	[Address(RVA = "0xC7108C", Offset = "0xC7108C", VA = "0xC7108C")]
	private static string GetPlatform()
	{
		return null;
	}

	[Token(Token = "0x6002F14")]
	[Address(RVA = "0xC718B4", Offset = "0xC718B4", VA = "0xC718B4")]
	private static string GetDeviceName()
	{
		return null;
	}

	[Token(Token = "0x6002F15")]
	[Address(RVA = "0xC734C0", Offset = "0xC734C0", VA = "0xC734C0")]
	private static string GetDeviceModel()
	{
		return null;
	}

	[Token(Token = "0x6002F16")]
	[Address(RVA = "0xC735D0", Offset = "0xC735D0", VA = "0xC735D0")]
	private static string GetDeviceType()
	{
		return null;
	}

	[Token(Token = "0x6002F17")]
	[Address(RVA = "0xC7381C", Offset = "0xC7381C", VA = "0xC7381C")]
	private static string GetOperatingSystem()
	{
		return null;
	}

	[Token(Token = "0x6002F18")]
	[Address(RVA = "0xC73B40", Offset = "0xC73B40", VA = "0xC73B40")]
	private static string GetOperatingSystemVersion()
	{
		return null;
	}

	[Token(Token = "0x6002F19")]
	[Address(RVA = "0xC73D5C", Offset = "0xC73D5C", VA = "0xC73D5C")]
	private static string GetManufacturer()
	{
		return null;
	}

	[Token(Token = "0x6002F1A")]
	[Address(RVA = "0xC73EE4", Offset = "0xC73EE4", VA = "0xC73EE4")]
	private static string GetCurrentTimezoneOffset()
	{
		return null;
	}

	[Token(Token = "0x6002F1B")]
	[Address(RVA = "0xC7431C", Offset = "0xC7431C", VA = "0xC7431C")]
	private static string GetCountryCode()
	{
		return null;
	}

	[Token(Token = "0x6002F1C")]
	[Address(RVA = "0xC743BC", Offset = "0xC743BC", VA = "0xC743BC")]
	private static string GetLanguageCode()
	{
		return null;
	}

	[Token(Token = "0x6002F1D")]
	[Address(RVA = "0xC746A4", Offset = "0xC746A4", VA = "0xC746A4")]
	private static string GetLocale()
	{
		return null;
	}

	[Token(Token = "0x6002F1E")]
	[Address(RVA = "0xC74A54", Offset = "0xC74A54", VA = "0xC74A54")]
	private static string Trim(string value, int length)
	{
		return null;
	}
}
