using System;
using System.Collections.Generic;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001A3")]
public class SkinsManager : ManagerSingleton<SkinsManager>
{
	[Token(Token = "0x20001A4")]
	public class FetchSkins : InfoFetcher
	{
		[Token(Token = "0x60008B7")]
		[Address(RVA = "0x1882730", Offset = "0x1882730", VA = "0x1882730")]
		public FetchSkins()
		{
		}

		[Token(Token = "0x60008B8")]
		[Address(RVA = "0x1882738", Offset = "0x1882738", VA = "0x1882738", Slot = "4")]
		public List<string> FetchInfo()
		{
			return null;
		}
	}

	[Token(Token = "0x40007CF")]
	public const string kDefaultSkin = "Default";

	[Token(Token = "0x40007D0")]
	[FieldOffset(Offset = "0x18")]
	public string[] AvailableSkins;

	[Token(Token = "0x40007D1")]
	[FieldOffset(Offset = "0x20")]
	[HideInInspector]
	[SerializeField]
	private string _currentSkin;

	[Token(Token = "0x40007D2")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821164", Offset = "0x821164")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x821164", Offset = "0x821164")]
	private Action m_OnSkinChanged;

	[Token(Token = "0x170000DC")]
	public string CurrentSkin
	{
		[Token(Token = "0x60008B3")]
		[Address(RVA = "0x18824D8", Offset = "0x18824D8", VA = "0x18824D8")]
		get
		{
			return null;
		}
		[Token(Token = "0x60008B4")]
		[Address(RVA = "0x18824E0", Offset = "0x18824E0", VA = "0x18824E0")]
		set
		{
		}
	}

	[Token(Token = "0x1400005E")]
	public event Action OnSkinChanged
	{
		[Token(Token = "0x60008B5")]
		[Address(RVA = "0x1882560", Offset = "0x1882560", VA = "0x1882560")]
		add
		{
		}
		[Token(Token = "0x60008B6")]
		[Address(RVA = "0x1882648", Offset = "0x1882648", VA = "0x1882648")]
		remove
		{
		}
	}

	[Token(Token = "0x60008B2")]
	[Address(RVA = "0x1882468", Offset = "0x1882468", VA = "0x1882468")]
	public SkinsManager()
	{
	}
}
