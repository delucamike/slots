using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using Bhvr;
using Facebook.Unity;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000328")]
public class TournamentsDisplayController : ManagerSingleton<TournamentsDisplayController>
{
	[Token(Token = "0x2000C65")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8324FC", Offset = "0x8324FC")]
	private sealed class _003CShowHUDThenCompute_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003DFA")]
		[FieldOffset(Offset = "0x10")]
		internal TournamentsDisplayController _0024this;

		[Token(Token = "0x4003DFB")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003DFC")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003DFD")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B7D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600523F")]
			[Address(RVA = "0xB09308", Offset = "0xB09308", VA = "0xB09308", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B7E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005240")]
			[Address(RVA = "0xB09310", Offset = "0xB09310", VA = "0xB09310", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600523D")]
		[Address(RVA = "0xB08724", Offset = "0xB08724", VA = "0xB08724")]
		[DebuggerHidden]
		public _003CShowHUDThenCompute_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600523E")]
		[Address(RVA = "0xB09060", Offset = "0xB09060", VA = "0xB09060", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005241")]
		[Address(RVA = "0xB09318", Offset = "0xB09318", VA = "0xB09318", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005242")]
		[Address(RVA = "0xB0932C", Offset = "0xB0932C", VA = "0xB0932C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005243")]
		[Address(RVA = "0xB09390", Offset = "0xB09390", VA = "0xB09390")]
		internal bool _003C_003Em__0()
		{
			return default;
		}

		[Token(Token = "0x6005244")]
		[Address(RVA = "0xB09420", Offset = "0xB09420", VA = "0xB09420")]
		internal bool _003C_003Em__1()
		{
			return default;
		}
	}

	[Token(Token = "0x2000C66")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83255C", Offset = "0x83255C")]
	private sealed class _003CLoadProfilePicture_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000C67")]
		private sealed class _003CLoadProfilePicture_003Ec__AnonStorey2
		{
			[Token(Token = "0x4003E06")]
			[FieldOffset(Offset = "0x10")]
			internal Sprite sprite;

			[Token(Token = "0x4003E07")]
			[FieldOffset(Offset = "0x18")]
			internal string userId;

			[Token(Token = "0x4003E08")]
			[FieldOffset(Offset = "0x20")]
			internal _003CLoadProfilePicture_003Ec__Iterator1 _003C_003Ef__ref_00241;

			[Token(Token = "0x600524B")]
			[Address(RVA = "0xB08C5C", Offset = "0xB08C5C", VA = "0xB08C5C")]
			public _003CLoadProfilePicture_003Ec__AnonStorey2()
			{
			}
		}

		[Token(Token = "0x2000C68")]
		private sealed class _003CLoadProfilePicture_003Ec__AnonStorey3
		{
			[Token(Token = "0x4003E09")]
			[FieldOffset(Offset = "0x10")]
			internal bool pictureLoaded;

			[Token(Token = "0x4003E0A")]
			[FieldOffset(Offset = "0x18")]
			internal _003CLoadProfilePicture_003Ec__Iterator1 _003C_003Ef__ref_00241;

			[Token(Token = "0x4003E0B")]
			[FieldOffset(Offset = "0x20")]
			internal _003CLoadProfilePicture_003Ec__AnonStorey2 _003C_003Ef__ref_00242;

			[Token(Token = "0x600524C")]
			[Address(RVA = "0xB08C64", Offset = "0xB08C64", VA = "0xB08C64")]
			public _003CLoadProfilePicture_003Ec__AnonStorey3()
			{
			}

			[Token(Token = "0x600524D")]
			[Address(RVA = "0xB08CF4", Offset = "0xB08CF4", VA = "0xB08CF4")]
			internal void _003C_003Em__0(IGraphResult result)
			{
			}

			[Token(Token = "0x600524E")]
			[Address(RVA = "0xB09058", Offset = "0xB09058", VA = "0xB09058")]
			internal bool _003C_003Em__1()
			{
				return default;
			}
		}

		[Token(Token = "0x4003DFE")]
		[FieldOffset(Offset = "0x10")]
		internal string userId;

		[Token(Token = "0x4003DFF")]
		[FieldOffset(Offset = "0x18")]
		internal Image facebookImageContainer;

		[Token(Token = "0x4003E00")]
		[FieldOffset(Offset = "0x20")]
		internal TournamentsDisplayController _0024this;

		[Token(Token = "0x4003E01")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003E02")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003E03")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x4003E04")]
		[FieldOffset(Offset = "0x38")]
		private _003CLoadProfilePicture_003Ec__AnonStorey2 _0024locvar0;

		[Token(Token = "0x4003E05")]
		[FieldOffset(Offset = "0x40")]
		private _003CLoadProfilePicture_003Ec__AnonStorey3 _0024locvar1;

		[Token(Token = "0x17000B7F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005247")]
			[Address(RVA = "0xB08C6C", Offset = "0xB08C6C", VA = "0xB08C6C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B80")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005248")]
			[Address(RVA = "0xB08C74", Offset = "0xB08C74", VA = "0xB08C74", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005245")]
		[Address(RVA = "0xB0872C", Offset = "0xB0872C", VA = "0xB0872C")]
		[DebuggerHidden]
		public _003CLoadProfilePicture_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005246")]
		[Address(RVA = "0xB087B0", Offset = "0xB087B0", VA = "0xB087B0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005249")]
		[Address(RVA = "0xB08C7C", Offset = "0xB08C7C", VA = "0xB08C7C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600524A")]
		[Address(RVA = "0xB08C90", Offset = "0xB08C90", VA = "0xB08C90", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40012AC")]
	[FieldOffset(Offset = "0x0")]
	private static int _kMaximumLoadedProfilePictures;

	[Token(Token = "0x40012AD")]
	private const string _kSlotHUDAnimatorHiddenState = "SlotHud_Hidden";

	[Token(Token = "0x40012AE")]
	[FieldOffset(Offset = "0x18")]
	private TournamentHUDPanel _tournamentHUDPanel;

	[Token(Token = "0x40012AF")]
	[FieldOffset(Offset = "0x20")]
	private bool _isLoadingProfilePicture;

	[Token(Token = "0x40012B0")]
	[FieldOffset(Offset = "0x8")]
	private static OrderedDictionary _kLoadedProfilePictures;

	[Token(Token = "0x17000220")]
	private TournamentHUDPanel tournamentHUDPanel
	{
		[Token(Token = "0x60013A1")]
		[Address(RVA = "0xB07EE4", Offset = "0xB07EE4", VA = "0xB07EE4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60013A0")]
	[Address(RVA = "0xB07E74", Offset = "0xB07E74", VA = "0xB07E74")]
	public TournamentsDisplayController()
	{
	}

	[Token(Token = "0x60013A2")]
	[Address(RVA = "0xB07F84", Offset = "0xB07F84", VA = "0xB07F84")]
	public void ShowTournamentHUDPanel()
	{
	}

	[Token(Token = "0x60013A3")]
	[Address(RVA = "0xB071C4", Offset = "0xB071C4", VA = "0xB071C4")]
	public void HideTournamentHUDPanel()
	{
	}

	[Token(Token = "0x60013A4")]
	[Address(RVA = "0xB0804C", Offset = "0xB0804C", VA = "0xB0804C")]
	public void OnSlotHUDAppeared()
	{
	}

	[Token(Token = "0x60013A5")]
	[Address(RVA = "0xB06EB8", Offset = "0xB06EB8", VA = "0xB06EB8")]
	public bool TryShowTournamentHUDIfConnectionIssues(bool hasSlotHUDBecameVisible = false)
	{
		return default;
	}

	[Token(Token = "0x60013A6")]
	[Address(RVA = "0xB06E4C", Offset = "0xB06E4C", VA = "0xB06E4C")]
	[DebuggerHidden]
	public IEnumerator ShowHUDThenCompute()
	{
		return null;
	}

	[Token(Token = "0x60013A7")]
	[Address(RVA = "0xAFC94C", Offset = "0xAFC94C", VA = "0xAFC94C")]
	[DebuggerHidden]
	public IEnumerator LoadProfilePicture(Image facebookImageContainer, string userId = "me")
	{
		return null;
	}

	[Token(Token = "0x60013A8")]
	[Address(RVA = "0xAF3DC8", Offset = "0xAF3DC8", VA = "0xAF3DC8")]
	public static void ClearLoadedProfilePictures()
	{
	}
}
