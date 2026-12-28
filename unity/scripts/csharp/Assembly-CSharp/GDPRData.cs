using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20000BB")]
public class GDPRData : ScriptableObject
{
	[Serializable]
	[Token(Token = "0x20000BC")]
	public struct Country
	{
		[Token(Token = "0x40003F2")]
		[FieldOffset(Offset = "0x0")]
		public string Name;

		[Token(Token = "0x40003F3")]
		[FieldOffset(Offset = "0x8")]
		public string[] Codes;
	}

	[Token(Token = "0x40003EC")]
	[FieldOffset(Offset = "0x18")]
	public string TermsOfServicesPrivacyPolicyConsentId;

	[Token(Token = "0x40003ED")]
	[FieldOffset(Offset = "0x20")]
	public string EmailMarketingConsentId;

	[Token(Token = "0x40003EE")]
	[FieldOffset(Offset = "0x28")]
	public string OnDemandAdsConsentId;

	[Token(Token = "0x40003EF")]
	[FieldOffset(Offset = "0x30")]
	public string InGameSpecialOffersConsentId;

	[Token(Token = "0x40003F0")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "ListAttribute", RVA = "0x81D630", Offset = "0x81D630")]
	public List<Country> Countries;

	[Token(Token = "0x40003F1")]
	[FieldOffset(Offset = "0x0")]
	private static GDPRData _instance;

	[Token(Token = "0x17000083")]
	public static GDPRData Instance
	{
		[Token(Token = "0x6000505")]
		[Address(RVA = "0x9A78B4", Offset = "0x9A78B4", VA = "0x9A78B4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000506")]
		[Address(RVA = "0x9A7904", Offset = "0x9A7904", VA = "0x9A7904")]
		set
		{
		}
	}

	[Token(Token = "0x6000503")]
	[Address(RVA = "0x9A76E0", Offset = "0x9A76E0", VA = "0x9A76E0")]
	public GDPRData()
	{
	}

	[Token(Token = "0x6000504")]
	[Address(RVA = "0x9A76E8", Offset = "0x9A76E8", VA = "0x9A76E8")]
	public bool DoesCountryApplyGDPR(string countryCode)
	{
		return default;
	}
}
