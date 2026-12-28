using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using Bhvr;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000160")]
public sealed class BaseLocalizationManager
{
	[Serializable]
	[Token(Token = "0x2000161")]
	public class Language
	{
		[Token(Token = "0x400062E")]
		[FieldOffset(Offset = "0x10")]
		public string Name;

		[Token(Token = "0x400062F")]
		[FieldOffset(Offset = "0x18")]
		public string Code;

		[Token(Token = "0x4000630")]
		[FieldOffset(Offset = "0x20")]
		private string _formattedCode;

		[Token(Token = "0x4000631")]
		[FieldOffset(Offset = "0x28")]
		public TextAsset Asset;

		[Token(Token = "0x4000632")]
		[FieldOffset(Offset = "0x30")]
		public float FontSizeScale;

		[Token(Token = "0x4000633")]
		[FieldOffset(Offset = "0x38")]
		public Font OverrideFont;

		[Token(Token = "0x4000634")]
		[FieldOffset(Offset = "0x40")]
		[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x81EE9C", Offset = "0x81EE9C")]
		public SoftReference ExternalOverrideFont;

		[Token(Token = "0x4000635")]
		[FieldOffset(Offset = "0x48")]
		public bool OptimizeFont;

		[Token(Token = "0x170000B7")]
		public string FormattedCode
		{
			[Token(Token = "0x60006CA")]
			[Address(RVA = "0x1910580", Offset = "0x1910580", VA = "0x1910580")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60006C9")]
		[Address(RVA = "0x1910570", Offset = "0x1910570", VA = "0x1910570")]
		public Language()
		{
		}
	}

	[Token(Token = "0x60006C8")]
	[Address(RVA = "0x1910568", Offset = "0x1910568", VA = "0x1910568")]
	public BaseLocalizationManager()
	{
	}
}
[Token(Token = "0x2000162")]
public abstract class BaseLocalizationManager<T> : ManagerSingleton<T>, IBaseLocalizationManager, IManagerAsyncLoad where T : MonoBehaviour, new()
{
	[Token(Token = "0x2000AAD")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F070", Offset = "0x81F070")]
	private sealed class _003CLoadAsync_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40034EC")]
		[FieldOffset(Offset = "0x0")]
		internal BaseLocalizationManager<T> _0024this;

		[Token(Token = "0x40034ED")]
		[FieldOffset(Offset = "0x0")]
		internal object _0024current;

		[Token(Token = "0x40034EE")]
		[FieldOffset(Offset = "0x0")]
		internal bool _0024disposing;

		[Token(Token = "0x40034EF")]
		[FieldOffset(Offset = "0x0")]
		internal int _0024PC;

		[Token(Token = "0x17000933")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004A0B")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000934")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004A0C")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004A09")]
		[DebuggerHidden]
		public _003CLoadAsync_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004A0A")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004A0D")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004A0E")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000636")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	protected string _editorLanguage;

	[Token(Token = "0x4000637")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	protected BaseLocalizationManager.Language _defaultLanguage;

	[Token(Token = "0x4000638")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[AttributeAttribute(Name = "ListAttribute", RVA = "0x81EF20", Offset = "0x81EF20")]
	protected List<BaseLocalizationManager.Language> _languages;

	[Token(Token = "0x4000639")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[AttributeAttribute(Name = "ListAttribute", RVA = "0x81EF5C", Offset = "0x81EF5C")]
	protected List<BaseLocalizationManager.Language> _iOSOnlyLanguages;

	[Token(Token = "0x400063A")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[AttributeAttribute(Name = "ListAttribute", RVA = "0x81EF98", Offset = "0x81EF98")]
	protected List<BaseLocalizationManager.Language> _androidOnlyLanguages;

	[Token(Token = "0x400063B")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[AttributeAttribute(Name = "ListAttribute", RVA = "0x81EFD4", Offset = "0x81EFD4")]
	protected List<BaseLocalizationManager.Language> _chineseOnlyLanguages;

	[NonSerialized]
	[Token(Token = "0x400063C")]
	[FieldOffset(Offset = "0x0")]
	private bool _isInitialized;

	[Token(Token = "0x400063D")]
	[FieldOffset(Offset = "0x0")]
	private Dictionary<string, BaseLocalizationManager.Language> _languageDictionary;

	[Token(Token = "0x400063E")]
	[FieldOffset(Offset = "0x0")]
	private Dictionary<string, LocalizationEntry> _localizationDictionary;

	[Token(Token = "0x400063F")]
	[FieldOffset(Offset = "0x0")]
	private Dictionary<string, LocalizationEntry> _defaultLocalizationMap;

	[NonSerialized]
	[Token(Token = "0x4000640")]
	[FieldOffset(Offset = "0x0")]
	private BaseLocalizationManager.Language _currentLanguage;

	[Token(Token = "0x4000641")]
	[FieldOffset(Offset = "0x0")]
	private NumberFormatInfo _numberFormatInfo;

	[Token(Token = "0x4000642")]
	[FieldOffset(Offset = "0x0")]
	private DateTimeFormatInfo _dateTimeFormatInfo;

	[Token(Token = "0x4000643")]
	private const string kColorDebugText = "</color>";

	[Token(Token = "0x4000644")]
	[FieldOffset(Offset = "0x0")]
	private List<BaseLocalizationManager.Language> _supportedLanguages;

	[Token(Token = "0x4000645")]
	[FieldOffset(Offset = "0x0")]
	private List<ILocalize> _localizeComponents;

	[Token(Token = "0x4000646")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F010", Offset = "0x81F010")]
	private static Func<BaseLocalizationManager.Language, string> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x170000B8")]
	public string CurrentLanguageCode
	{
		[Token(Token = "0x60006CC")]
		get
		{
			return null;
		}
		[Token(Token = "0x60006CD")]
		set
		{
		}
	}

	[Token(Token = "0x170000B9")]
	public string CurrentLanguagePackCode
	{
		[Token(Token = "0x60006CF")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000BA")]
	public string CurrentLanguageName
	{
		[Token(Token = "0x60006D0")]
		get
		{
			return null;
		}
		[Token(Token = "0x60006D1")]
		private set
		{
		}
	}

	[Token(Token = "0x170000BB")]
	public object LocaleCountry
	{
		[Token(Token = "0x60006D2")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000BC")]
	public float CurrentLanguageFontSizeScale
	{
		[Token(Token = "0x60006D3")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000BD")]
	public Font CurrentLanguageOverrideFont
	{
		[Token(Token = "0x60006D4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000BE")]
	public string[] LanguagesName
	{
		[Token(Token = "0x60006D5")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000BF")]
	public BaseLocalizationManager.Language CurrentLanguage
	{
		[Token(Token = "0x60006D6")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000C0")]
	public List<BaseLocalizationManager.Language> Languages
	{
		[Token(Token = "0x60006D7")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60006CB")]
	protected BaseLocalizationManager()
	{
	}

	[Token(Token = "0x60006CE")]
	private void SetToClosestLanguage(string language)
	{
	}

	[Token(Token = "0x60006D8")]
	public void Register(ILocalize loc)
	{
	}

	[Token(Token = "0x60006D9")]
	public void Unregister(ILocalize loc)
	{
	}

	[Token(Token = "0x60006DA")]
	protected void UpdateAllNow()
	{
	}

	[Token(Token = "0x60006DB")]
	public string Get(string key)
	{
		return null;
	}

	[Token(Token = "0x60006DC")]
	public bool TryGet(string key, out string message)
	{
		return default;
	}

	[Token(Token = "0x60006DD")]
	public string Format(string key, params object[] parameters)
	{
		return null;
	}

	[Token(Token = "0x60006DE")]
	public string NoDebugFormat(string key, params object[] parameters)
	{
		return null;
	}

	[Token(Token = "0x60006DF")]
	public string NoDebugGet(string key)
	{
		return null;
	}

	[Token(Token = "0x60006E0")]
	private string ClearDebugInfo(string text)
	{
		return null;
	}

	[Token(Token = "0x60006E1")]
	public string GetFormattedInt(int val)
	{
		return null;
	}

	[Token(Token = "0x60006E2")]
	public string GetFormattedLong(long val)
	{
		return null;
	}

	[Token(Token = "0x60006E3")]
	public string GetFormattedFloat(float val)
	{
		return null;
	}

	[Token(Token = "0x60006E4")]
	public string GetFormattedDateTime(DateTime dateTime, string format)
	{
		return null;
	}

	[Token(Token = "0x60006E5")]
	public static string GetRomanStringForInt(int number)
	{
		return null;
	}

	[Token(Token = "0x60006E6")]
	public static string BuildChallengeLine(string challengeLocalizationKey, List<string> args)
	{
		return null;
	}

	[Token(Token = "0x60006E7")]
	public bool IsInChineseRegion()
	{
		return default;
	}

	[Token(Token = "0x60006E8")]
	private string GetDeviceLocaleCode()
	{
		return null;
	}

	[Token(Token = "0x60006E9")]
	private void InitializeCultureInfo()
	{
	}

	[Token(Token = "0x60006EA")]
	private void Load(BaseLocalizationManager.Language language)
	{
	}

	[Token(Token = "0x60006EB")]
	public static Dictionary<string, LocalizationEntry> ReadDictionary(TextAsset asset)
	{
		return null;
	}

	[Token(Token = "0x60006EC")]
	public static List<string> GetEncodedIndices(string text)
	{
		return null;
	}

	[Token(Token = "0x60006ED")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x60006EE")]
	public void Initialize()
	{
	}

	[Token(Token = "0x60006EF")]
	public BaseLocalizationManager.Language[] GetAllLanguages()
	{
		return null;
	}

	[Token(Token = "0x60006F0")]
	[DebuggerHidden]
	public IEnumerator LoadAsync()
	{
		return null;
	}

	[Token(Token = "0x60006F1")]
	public void EditorLoad()
	{
	}

	[Token(Token = "0x60006F2")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F050", Offset = "0x81F050")]
	private static string _003Cget_LanguagesName_003Em__0(BaseLocalizationManager.Language x)
	{
		return null;
	}
}
