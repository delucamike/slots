using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200004D")]
public class SoundBankLoader : MonoBehaviour
{
	[Token(Token = "0x2000A46")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81958C", Offset = "0x81958C")]
	private sealed class _003CLoadingPhase_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40033AB")]
		[FieldOffset(Offset = "0x10")]
		internal float _003Ccounter_003E__1;

		[Token(Token = "0x40033AC")]
		[FieldOffset(Offset = "0x18")]
		internal SoundBankLoader _0024this;

		[Token(Token = "0x40033AD")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40033AE")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40033AF")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170008E5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600488A")]
			[Address(RVA = "0xA85D30", Offset = "0xA85D30", VA = "0xA85D30", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170008E6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600488B")]
			[Address(RVA = "0xA85D38", Offset = "0xA85D38", VA = "0xA85D38", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004888")]
		[Address(RVA = "0xA85AF4", Offset = "0xA85AF4", VA = "0xA85AF4")]
		[DebuggerHidden]
		public _003CLoadingPhase_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004889")]
		[Address(RVA = "0xA85B60", Offset = "0xA85B60", VA = "0xA85B60", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600488C")]
		[Address(RVA = "0xA85D40", Offset = "0xA85D40", VA = "0xA85D40", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600488D")]
		[Address(RVA = "0xA85D54", Offset = "0xA85D54", VA = "0xA85D54", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000A47")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8195EC", Offset = "0x8195EC")]
	private sealed class _003CWaitUntilAllSoundBanksAreLoaded_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000A48")]
		private sealed class _003CWaitUntilAllSoundBanksAreLoaded_003Ec__AnonStorey2
		{
			[Token(Token = "0x40033B9")]
			[FieldOffset(Offset = "0x10")]
			internal SoundBankLoader soundBankLoader;

			[Token(Token = "0x6004894")]
			[Address(RVA = "0xA85FF8", Offset = "0xA85FF8", VA = "0xA85FF8")]
			public _003CWaitUntilAllSoundBanksAreLoaded_003Ec__AnonStorey2()
			{
			}

			[Token(Token = "0x6004895")]
			[Address(RVA = "0xA86088", Offset = "0xA86088", VA = "0xA86088")]
			internal bool _003C_003Em__0()
			{
				return default;
			}
		}

		[Token(Token = "0x40033B0")]
		[FieldOffset(Offset = "0x10")]
		internal SoundBankLoader[] _003CsoundBankLoaders_003E__0;

		[Token(Token = "0x40033B1")]
		[FieldOffset(Offset = "0x18")]
		internal SoundBankLoader[] _0024locvar0;

		[Token(Token = "0x40033B2")]
		[FieldOffset(Offset = "0x20")]
		internal int _0024locvar1;

		[Token(Token = "0x40033B3")]
		[FieldOffset(Offset = "0x28")]
		internal SoundBankLoader[] _0024locvar2;

		[Token(Token = "0x40033B4")]
		[FieldOffset(Offset = "0x30")]
		internal int _0024locvar3;

		[Token(Token = "0x40033B5")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x40033B6")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x40033B7")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x40033B8")]
		[FieldOffset(Offset = "0x48")]
		private _003CWaitUntilAllSoundBanksAreLoaded_003Ec__AnonStorey2 _0024locvar4;

		[Token(Token = "0x170008E7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004890")]
			[Address(RVA = "0xA86000", Offset = "0xA86000", VA = "0xA86000", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170008E8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004891")]
			[Address(RVA = "0xA86008", Offset = "0xA86008", VA = "0xA86008", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600488E")]
		[Address(RVA = "0xA85B58", Offset = "0xA85B58", VA = "0xA85B58")]
		[DebuggerHidden]
		public _003CWaitUntilAllSoundBanksAreLoaded_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x600488F")]
		[Address(RVA = "0xA85DB8", Offset = "0xA85DB8", VA = "0xA85DB8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004892")]
		[Address(RVA = "0xA86010", Offset = "0xA86010", VA = "0xA86010", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004893")]
		[Address(RVA = "0xA86024", Offset = "0xA86024", VA = "0xA86024", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400014D")]
	[FieldOffset(Offset = "0x18")]
	public bool UseSceneSoundBank;

	[Token(Token = "0x400014E")]
	[FieldOffset(Offset = "0x20")]
	public SoundBank SoundBank;

	[Token(Token = "0x400014F")]
	[FieldOffset(Offset = "0x28")]
	private bool _isLoading;

	[Token(Token = "0x4000150")]
	[FieldOffset(Offset = "0x0")]
	private static bool _isInitBankLoaded;

	[Token(Token = "0x4000151")]
	[FieldOffset(Offset = "0x30")]
	private SoundBank _soundBank;

	[Token(Token = "0x17000021")]
	public static bool IsInitBankLoaded
	{
		[Token(Token = "0x6000160")]
		[Address(RVA = "0xA8568C", Offset = "0xA8568C", VA = "0xA8568C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600015F")]
	[Address(RVA = "0xA85684", Offset = "0xA85684", VA = "0xA85684")]
	public SoundBankLoader()
	{
	}

	[Token(Token = "0x6000161")]
	[Address(RVA = "0xA856DC", Offset = "0xA856DC", VA = "0xA856DC")]
	private void Start()
	{
	}

	[Token(Token = "0x6000162")]
	[Address(RVA = "0xA856E4", Offset = "0xA856E4", VA = "0xA856E4")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000163")]
	[Address(RVA = "0xA857A4", Offset = "0xA857A4", VA = "0xA857A4")]
	private void Load()
	{
	}

	[Token(Token = "0x6000164")]
	[Address(RVA = "0xA856E8", Offset = "0xA856E8", VA = "0xA856E8")]
	private void Unload()
	{
	}

	[Token(Token = "0x6000165")]
	[Address(RVA = "0xA85A88", Offset = "0xA85A88", VA = "0xA85A88")]
	[DebuggerHidden]
	private IEnumerator LoadingPhase()
	{
		return null;
	}

	[Token(Token = "0x6000166")]
	[Address(RVA = "0xA858B8", Offset = "0xA858B8", VA = "0xA858B8")]
	private static SoundBank GetSceneSoundBank()
	{
		return null;
	}

	[Token(Token = "0x6000167")]
	[Address(RVA = "0xA85AFC", Offset = "0xA85AFC", VA = "0xA85AFC")]
	[DebuggerHidden]
	public static IEnumerator WaitUntilAllSoundBanksAreLoaded()
	{
		return null;
	}
}
