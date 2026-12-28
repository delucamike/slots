using System;
using System.Collections.Generic;
using System.Globalization;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000727")]
public class BhvrLocalization : MonoBehaviour
{
	[Token(Token = "0x40025D7")]
	private const string kLocalizationResourcePath = "Services/BhvrLocalization";

	[Token(Token = "0x40025D8")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _editorLanguage;

	[Token(Token = "0x40025D9")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private TextAsset[] _languages;

	[Token(Token = "0x40025DA")]
	[FieldOffset(Offset = "0x28")]
	public List<string> mediaNotSupportedLanguages;

	[Token(Token = "0x40025DB")]
	[FieldOffset(Offset = "0x30")]
	public string chineseSimpleFontPath;

	[Token(Token = "0x40025DC")]
	[FieldOffset(Offset = "0x38")]
	public string chineseTradFontPath;

	[Token(Token = "0x40025DD")]
	[FieldOffset(Offset = "0x40")]
	public string japaneseFontPath;

	[Token(Token = "0x40025DE")]
	[FieldOffset(Offset = "0x48")]
	public string koreanFontPath;

	[Token(Token = "0x40025DF")]
	[FieldOffset(Offset = "0x50")]
	private Dictionary<string, string> _dictionary;

	[Token(Token = "0x40025E0")]
	[FieldOffset(Offset = "0x58")]
	private List<BhvrLocalize> _localizeComponents;

	[Token(Token = "0x40025E1")]
	[FieldOffset(Offset = "0x60")]
	private string _currentLanguage;

	[Token(Token = "0x40025E2")]
	[FieldOffset(Offset = "0x68")]
	private NumberFormatInfo _numberFormatInfo;

	[Token(Token = "0x40025E3")]
	[FieldOffset(Offset = "0x70")]
	private DateTimeFormatInfo _dateTimeFormatInfo;

	[Token(Token = "0x40025E4")]
	[FieldOffset(Offset = "0x78")]
	private string _localeCountry;

	[Token(Token = "0x40025E5")]
	[FieldOffset(Offset = "0x80")]
	private string _currencyCode;

	[Token(Token = "0x40025E6")]
	[FieldOffset(Offset = "0x0")]
	protected static BhvrLocalization _instance;

	[Token(Token = "0x40025E7")]
	[FieldOffset(Offset = "0x8")]
	public static AndroidJavaClass LocaleClass;

	[Token(Token = "0x40025E8")]
	[FieldOffset(Offset = "0x10")]
	public static AndroidJavaObject DefaultLocaleObject;

	[Token(Token = "0x40025E9")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847508", Offset = "0x847508")]
	private static Dictionary<string, int> _003C_003Ef__switch_0024map0;

	[Token(Token = "0x40025EA")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847518", Offset = "0x847518")]
	private static Dictionary<string, int> _003C_003Ef__switch_0024map1;

	[Token(Token = "0x40025EB")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847528", Offset = "0x847528")]
	private static Dictionary<string, int> _003C_003Ef__switch_0024map2;

	[Token(Token = "0x40025EC")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847538", Offset = "0x847538")]
	private static Dictionary<string, int> _003C_003Ef__switch_0024map3;

	[Token(Token = "0x40025ED")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847548", Offset = "0x847548")]
	private static Dictionary<string, int> _003C_003Ef__switch_0024map4;

	[Token(Token = "0x170003BC")]
	public string CurrentLanguage
	{
		[Token(Token = "0x60027F9")]
		[Address(RVA = "0x1967AB8", Offset = "0x1967AB8", VA = "0x1967AB8")]
		get
		{
			return null;
		}
		[Token(Token = "0x60027FA")]
		[Address(RVA = "0x1967AC0", Offset = "0x1967AC0", VA = "0x1967AC0")]
		set
		{
		}
	}

	[Token(Token = "0x170003BD")]
	public TextAsset[] Languages
	{
		[Token(Token = "0x60027FF")]
		[Address(RVA = "0x1968130", Offset = "0x1968130", VA = "0x1968130")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003BE")]
	private NumberFormatInfo CurrentNumberFormatInfo
	{
		[Token(Token = "0x6002802")]
		[Address(RVA = "0x1968088", Offset = "0x1968088", VA = "0x1968088")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003BF")]
	private DateTimeFormatInfo CurrentDateTimeFormatInfo
	{
		[Token(Token = "0x6002803")]
		[Address(RVA = "0x1968128", Offset = "0x1968128", VA = "0x1968128")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003C0")]
	public static BhvrLocalization Instance
	{
		[Token(Token = "0x600280C")]
		[Address(RVA = "0x196A2A4", Offset = "0x196A2A4", VA = "0x196A2A4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60027F8")]
	[Address(RVA = "0x19679D0", Offset = "0x19679D0", VA = "0x19679D0")]
	public BhvrLocalization()
	{
	}

	[Token(Token = "0x60027FB")]
	[Address(RVA = "0x1968018", Offset = "0x1968018", VA = "0x1968018")]
	public string GetFormattedInt(float val)
	{
		return null;
	}

	[Token(Token = "0x60027FC")]
	[Address(RVA = "0x1968020", Offset = "0x1968020", VA = "0x1968020")]
	public string GetFormattedInt(int val)
	{
		return null;
	}

	[Token(Token = "0x60027FD")]
	[Address(RVA = "0x1968090", Offset = "0x1968090", VA = "0x1968090")]
	public string GetFormattedFloat(float val)
	{
		return null;
	}

	[Token(Token = "0x60027FE")]
	[Address(RVA = "0x19680F8", Offset = "0x19680F8", VA = "0x19680F8")]
	public string GetFormattedDateTime(DateTime dateTime, string format)
	{
		return null;
	}

	[Token(Token = "0x6002800")]
	[Address(RVA = "0x1968138", Offset = "0x1968138", VA = "0x1968138")]
	public bool IsCurrentLanguageMediaSupported()
	{
		return default;
	}

	[Token(Token = "0x6002801")]
	[Address(RVA = "0x19681A8", Offset = "0x19681A8", VA = "0x19681A8")]
	public bool IsCurrentLanguageOriental()
	{
		return default;
	}

	[Token(Token = "0x6002804")]
	[Address(RVA = "0x1968300", Offset = "0x1968300", VA = "0x1968300")]
	public string GetISO1LanguageCode()
	{
		return null;
	}

	[Token(Token = "0x6002805")]
	[Address(RVA = "0x1968804", Offset = "0x1968804", VA = "0x1968804")]
	public string GetCurrentLanguageCode()
	{
		return null;
	}

	[Token(Token = "0x6002806")]
	[Address(RVA = "0x1968CFC", Offset = "0x1968CFC", VA = "0x1968CFC")]
	public string GetCurrentLanguagePackCode()
	{
		return null;
	}

	[Token(Token = "0x6002807")]
	[Address(RVA = "0x1969164", Offset = "0x1969164", VA = "0x1969164")]
	public void Register(BhvrLocalize loc)
	{
	}

	[Token(Token = "0x6002808")]
	[Address(RVA = "0x19691D0", Offset = "0x19691D0", VA = "0x19691D0")]
	public void Unregister(BhvrLocalize loc)
	{
	}

	[Token(Token = "0x6002809")]
	[Address(RVA = "0x196923C", Offset = "0x196923C", VA = "0x196923C")]
	private void Awake()
	{
	}

	[Token(Token = "0x600280A")]
	[Address(RVA = "0x1967D94", Offset = "0x1967D94", VA = "0x1967D94")]
	private void Load(TextAsset asset)
	{
	}

	[Token(Token = "0x600280B")]
	[Address(RVA = "0x196A130", Offset = "0x196A130", VA = "0x196A130")]
	private string GetFontPathByLanguageName(string languageName)
	{
		return null;
	}

	[Token(Token = "0x600280D")]
	[Address(RVA = "0x196A464", Offset = "0x196A464", VA = "0x196A464")]
	public static bool IsValid()
	{
		return default;
	}

	[Token(Token = "0x600280E")]
	[Address(RVA = "0x196A020", Offset = "0x196A020", VA = "0x196A020")]
	public void UpdateAllNow()
	{
	}

	[Token(Token = "0x600280F")]
	[Address(RVA = "0x196A4FC", Offset = "0x196A4FC", VA = "0x196A4FC")]
	public string GetValue(string key)
	{
		return null;
	}

	[Token(Token = "0x6002810")]
	[Address(RVA = "0x196A594", Offset = "0x196A594", VA = "0x196A594")]
	public string GetValue(string key, out bool hasFailed)
	{
		return null;
	}

	[Token(Token = "0x6002811")]
	[Address(RVA = "0x196A670", Offset = "0x196A670", VA = "0x196A670")]
	public static string IntToRomanString(int number)
	{
		return null;
	}

	[Token(Token = "0x6002812")]
	[Address(RVA = "0x196932C", Offset = "0x196932C", VA = "0x196932C")]
	public void InitLocale()
	{
	}

	[Token(Token = "0x6002813")]
	[Address(RVA = "0x196A788", Offset = "0x196A788", VA = "0x196A788")]
	public string GetLocaleCountry()
	{
		return null;
	}

	[Token(Token = "0x6002814")]
	[Address(RVA = "0x196A790", Offset = "0x196A790", VA = "0x196A790")]
	public string GetCurrencyCode()
	{
		return null;
	}

	[Token(Token = "0x6002815")]
	[Address(RVA = "0x196989C", Offset = "0x196989C", VA = "0x196989C")]
	private void InitializeCultureInfo()
	{
	}

	[Token(Token = "0x6002816")]
	[Address(RVA = "0x196A798", Offset = "0x196A798", VA = "0x196A798")]
	public bool InitializeJavaObject()
	{
		return default;
	}

	[Token(Token = "0x6002817")]
	[Address(RVA = "0x196A924", Offset = "0x196A924", VA = "0x196A924")]
	public string GetAndroidLanguage()
	{
		return null;
	}

	[Token(Token = "0x6002818")]
	[Address(RVA = "0x1969898", Offset = "0x1969898", VA = "0x1969898")]
	public string GetLangBySystem()
	{
		return null;
	}

	[Token(Token = "0x6002819")]
	[Address(RVA = "0x196AF88", Offset = "0x196AF88", VA = "0x196AF88")]
	public string GetLocaleCode()
	{
		return null;
	}
}
