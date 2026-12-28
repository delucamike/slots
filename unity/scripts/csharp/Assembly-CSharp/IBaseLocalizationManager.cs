using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200015D")]
public interface IBaseLocalizationManager
{
	[Token(Token = "0x170000B2")]
	string CurrentLanguageCode
	{
		[Token(Token = "0x60006BB")]
		get;
	}

	[Token(Token = "0x170000B3")]
	float CurrentLanguageFontSizeScale
	{
		[Token(Token = "0x60006BC")]
		get;
	}

	[Token(Token = "0x170000B4")]
	Font CurrentLanguageOverrideFont
	{
		[Token(Token = "0x60006BD")]
		get;
	}

	[Token(Token = "0x60006BE")]
	string Get(string key);

	[Token(Token = "0x60006BF")]
	bool TryGet(string key, out string message);

	[Token(Token = "0x60006C0")]
	void Register(ILocalize localize);

	[Token(Token = "0x60006C1")]
	void Unregister(ILocalize localize);

	[Token(Token = "0x60006C2")]
	BaseLocalizationManager.Language[] GetAllLanguages();
}
