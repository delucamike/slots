using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x20007F1")]
public abstract class Ad
{
	[Token(Token = "0x400288D")]
	[FieldOffset(Offset = "0x10")]
	protected Engagement engagement;

	[Token(Token = "0x170004B8")]
	public string DecisionPoint
	{
		[Token(Token = "0x6002D35")]
		[Address(RVA = "0x95E52C", Offset = "0x95E52C", VA = "0x95E52C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004B9")]
	public Engagement Engagement
	{
		[Token(Token = "0x6002D36")]
		[Address(RVA = "0x95E590", Offset = "0x95E590", VA = "0x95E590")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004BA")]
	public Dictionary<string, object> EngageParams
	{
		[Token(Token = "0x6002D37")]
		[Address(RVA = "0x95E598", Offset = "0x95E598", VA = "0x95E598")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004BB")]
	public DateTime? LastShown
	{
		[Token(Token = "0x6002D38")]
		[Address(RVA = "0x95E678", Offset = "0x95E678", VA = "0x95E678")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004BC")]
	public long AdShowWaitSecs
	{
		[Token(Token = "0x6002D39")]
		[Address(RVA = "0x95E75C", Offset = "0x95E75C", VA = "0x95E75C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170004BD")]
	public long SessionCount
	{
		[Token(Token = "0x6002D3A")]
		[Address(RVA = "0x95E7C8", Offset = "0x95E7C8", VA = "0x95E7C8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170004BE")]
	public long SessionLimit
	{
		[Token(Token = "0x6002D3B")]
		[Address(RVA = "0x95E87C", Offset = "0x95E87C", VA = "0x95E87C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170004BF")]
	public long DailyCount
	{
		[Token(Token = "0x6002D3C")]
		[Address(RVA = "0x95E8E8", Offset = "0x95E8E8", VA = "0x95E8E8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170004C0")]
	public long DailyLimit
	{
		[Token(Token = "0x6002D3D")]
		[Address(RVA = "0x95E99C", Offset = "0x95E99C", VA = "0x95E99C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6002D32")]
	[Address(RVA = "0x95E500", Offset = "0x95E500", VA = "0x95E500")]
	protected Ad(Engagement engagement)
	{
	}

	[Token(Token = "0x6002D33")]
	public abstract bool IsReady();

	[Token(Token = "0x6002D34")]
	public abstract void Show();
}
