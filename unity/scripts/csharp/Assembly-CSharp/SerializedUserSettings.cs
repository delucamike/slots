using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000200")]
public class SerializedUserSettings : SerializedParent<SerializedUserSettings>
{
	[Token(Token = "0x4000AEE")]
	[FieldOffset(Offset = "0x21")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x82505C", Offset = "0x82505C")]
	[SerializeField]
	private bool _musicStatus;

	[Token(Token = "0x4000AEF")]
	[FieldOffset(Offset = "0x22")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x8250A8", Offset = "0x8250A8")]
	[SerializeField]
	private bool _sfxStatus;

	[Token(Token = "0x4000AF0")]
	[FieldOffset(Offset = "0x28")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x8250F4", Offset = "0x8250F4")]
	[SerializeField]
	private Dictionary<string, int> _qualityLevel;

	[Token(Token = "0x17000166")]
	public bool MusicStatus
	{
		[Token(Token = "0x6000C31")]
		[Address(RVA = "0x97BAC4", Offset = "0x97BAC4", VA = "0x97BAC4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C32")]
		[Address(RVA = "0x97BACC", Offset = "0x97BACC", VA = "0x97BACC")]
		set
		{
		}
	}

	[Token(Token = "0x17000167")]
	public bool SfxStatus
	{
		[Token(Token = "0x6000C33")]
		[Address(RVA = "0x97BAF4", Offset = "0x97BAF4", VA = "0x97BAF4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C34")]
		[Address(RVA = "0x97BAFC", Offset = "0x97BAFC", VA = "0x97BAFC")]
		set
		{
		}
	}

	[Token(Token = "0x6000C2E")]
	[Address(RVA = "0x97B9F0", Offset = "0x97B9F0", VA = "0x97B9F0")]
	public SerializedUserSettings()
	{
	}

	[Token(Token = "0x6000C2F")]
	[Address(RVA = "0x97BA74", Offset = "0x97BA74", VA = "0x97BA74")]
	private string GetBrowserName()
	{
		return null;
	}

	[Token(Token = "0x6000C30")]
	[Address(RVA = "0x97BABC", Offset = "0x97BABC", VA = "0x97BABC")]
	public int GetDefaultQualitySetting()
	{
		return default;
	}

	[Token(Token = "0x6000C35")]
	[Address(RVA = "0x97BB24", Offset = "0x97BB24", VA = "0x97BB24")]
	public int GetQualityLevel()
	{
		return default;
	}

	[Token(Token = "0x6000C36")]
	[Address(RVA = "0x97BB2C", Offset = "0x97BB2C", VA = "0x97BB2C")]
	public void SetQualityLevel(int value)
	{
	}

	[Token(Token = "0x6000C37")]
	[Address(RVA = "0x97BB30", Offset = "0x97BB30", VA = "0x97BB30", Slot = "9")]
	protected override void CreateDefault()
	{
	}

	[Token(Token = "0x6000C38")]
	[Address(RVA = "0x97BBFC", Offset = "0x97BBFC", VA = "0x97BBFC")]
	private void ImportSettingsFromLocal()
	{
	}

	[Token(Token = "0x6000C39")]
	[Address(RVA = "0x97BCAC", Offset = "0x97BCAC", VA = "0x97BCAC", Slot = "8")]
	protected override void PostLoad()
	{
	}
}
