using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000661")]
public class UnityMirrorsConfig : ScriptableObject
{
	[Token(Token = "0x40024AE")]
	[FieldOffset(Offset = "0x18")]
	public string PersistentVersion;

	[Token(Token = "0x40024AF")]
	[FieldOffset(Offset = "0x20")]
	public bool EncryptPersistentData;

	[Token(Token = "0x40024B0")]
	[FieldOffset(Offset = "0x24")]
	public ConnectionMode Connection;

	[Token(Token = "0x40024B1")]
	[FieldOffset(Offset = "0x28")]
	public LoginExpiredMode LoginExpired;

	[Token(Token = "0x40024B2")]
	[FieldOffset(Offset = "0x30")]
	public StringValueCollection ServerUrl;

	[Token(Token = "0x40024B3")]
	[FieldOffset(Offset = "0x38")]
	public StringValueCollection AdminUrl;

	[Token(Token = "0x40024B4")]
	[FieldOffset(Offset = "0x40")]
	public StringValueCollection ClientDataUrl;

	[Token(Token = "0x40024B5")]
	[FieldOffset(Offset = "0x48")]
	public StringValueCollection UpgradeAppUrl;

	[Token(Token = "0x40024B6")]
	[FieldOffset(Offset = "0x50")]
	public StringValueCollection BundleCDN_Url;

	[Token(Token = "0x40024B7")]
	[FieldOffset(Offset = "0x58")]
	public PlatformValueCollection AppIds;

	[Token(Token = "0x40024B8")]
	[FieldOffset(Offset = "0x60")]
	public string GameId;

	[Token(Token = "0x40024B9")]
	[FieldOffset(Offset = "0x68")]
	public StringValueCollection LeaderboardIds;

	[Token(Token = "0x40024BA")]
	[FieldOffset(Offset = "0x70")]
	public StringValueCollection AchievementIds;

	[Token(Token = "0x40024BB")]
	[FieldOffset(Offset = "0x78")]
	public List<string> WalletNames;

	[Token(Token = "0x40024BC")]
	[FieldOffset(Offset = "0x80")]
	public List<string> ProfileNames;

	[Token(Token = "0x40024BD")]
	[FieldOffset(Offset = "0x88")]
	public bool AutoCreateDefaultPlayer;

	[Token(Token = "0x40024BE")]
	[FieldOffset(Offset = "0x8C")]
	public float PingFrequency;

	[Token(Token = "0x40024BF")]
	[FieldOffset(Offset = "0x90")]
	public float PingTimeOut;

	[Token(Token = "0x40024C0")]
	[FieldOffset(Offset = "0x94")]
	public float RequestTimeOut;

	[Token(Token = "0x40024C1")]
	[FieldOffset(Offset = "0x98")]
	public int MaximumRetries;

	[Token(Token = "0x40024C2")]
	[FieldOffset(Offset = "0x9C")]
	public float RetryInitialDelay;

	[Token(Token = "0x40024C3")]
	[FieldOffset(Offset = "0xA0")]
	public bool PlayerDebugLogs;

	[Token(Token = "0x40024C4")]
	[FieldOffset(Offset = "0xA1")]
	public bool JsonDebugLogs;

	[Token(Token = "0x40024C5")]
	[FieldOffset(Offset = "0xA4")]
	public float CheckConnectivityDelay;

	[Token(Token = "0x60024C9")]
	[Address(RVA = "0x8E9950", Offset = "0x8E9950", VA = "0x8E9950")]
	public UnityMirrorsConfig()
	{
	}
}
