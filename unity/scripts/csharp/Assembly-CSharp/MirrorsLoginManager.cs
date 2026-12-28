using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Facebook.Unity;
using Il2CppDummyDll;
using MirrorsAccount;

[Token(Token = "0x200073A")]
public class MirrorsLoginManager
{
	[Token(Token = "0x2000DEA")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847960", Offset = "0x847960")]
	private sealed class _003CSetGameDataVersionCoroutine_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400455B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal MirrorsLoginManager _0024this;

		[Token(Token = "0x400455C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x400455D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x400455E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000D79")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005984")]
			[Address(RVA = "0xAA2CD4", Offset = "0xAA2CD4", VA = "0xAA2CD4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D7A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005985")]
			[Address(RVA = "0xAA2CDC", Offset = "0xAA2CDC", VA = "0xAA2CDC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005982")]
		[Address(RVA = "0xAA08A0", Offset = "0xAA08A0", VA = "0xAA08A0")]
		[DebuggerHidden]
		public _003CSetGameDataVersionCoroutine_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005983")]
		[Address(RVA = "0xAA2BB8", Offset = "0xAA2BB8", VA = "0xAA2BB8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005986")]
		[Address(RVA = "0xAA2CE4", Offset = "0xAA2CE4", VA = "0xAA2CE4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005987")]
		[Address(RVA = "0xAA2CF8", Offset = "0xAA2CF8", VA = "0xAA2CF8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005988")]
		[Address(RVA = "0xAA2D5C", Offset = "0xAA2D5C", VA = "0xAA2D5C")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000DEB")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8479C0", Offset = "0x8479C0")]
	private sealed class _003CSetDataAndLoginCoroutine_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000DEE")]
		private sealed class _003CSetDataAndLoginCoroutine_003Ec__AnonStorey3
		{
			[Token(Token = "0x400456E")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal Action<bool, RequestErrorCode> loginCallback;

			[Token(Token = "0x400456F")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal _003CSetDataAndLoginCoroutine_003Ec__Iterator1 _003C_003Ef__ref_00241;

			[Token(Token = "0x6005997")]
			[Address(RVA = "0xAA2A5C", Offset = "0xAA2A5C", VA = "0xAA2A5C")]
			public _003CSetDataAndLoginCoroutine_003Ec__AnonStorey3()
			{
			}

			[Token(Token = "0x6005998")]
			[Address(RVA = "0xAA2AEC", Offset = "0xAA2AEC", VA = "0xAA2AEC")]
			internal void _003C_003Em__0(bool success, RequestErrorCode code)
			{
			}
		}

		[Token(Token = "0x400455F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal bool _003CforceSocialLogin_003E__0;

		[Token(Token = "0x4004560")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal Action<bool, RequestErrorCode> loginCallback;

		[Token(Token = "0x4004561")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal MirrorsLoginManager _0024this;

		[Token(Token = "0x4004562")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4004563")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4004564")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x4004565")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		private _003CSetDataAndLoginCoroutine_003Ec__AnonStorey3 _0024locvar0;

		[Token(Token = "0x17000D7B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600598B")]
			[Address(RVA = "0xAA2A64", Offset = "0xAA2A64", VA = "0xAA2A64", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D7C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600598C")]
			[Address(RVA = "0xAA2A6C", Offset = "0xAA2A6C", VA = "0xAA2A6C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005989")]
		[Address(RVA = "0xAA17C0", Offset = "0xAA17C0", VA = "0xAA17C0")]
		[DebuggerHidden]
		public _003CSetDataAndLoginCoroutine_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x600598A")]
		[Address(RVA = "0xAA27C4", Offset = "0xAA27C4", VA = "0xAA27C4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600598D")]
		[Address(RVA = "0xAA2A74", Offset = "0xAA2A74", VA = "0xAA2A74", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600598E")]
		[Address(RVA = "0xAA2A88", Offset = "0xAA2A88", VA = "0xAA2A88", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000DEC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847A20", Offset = "0x847A20")]
	private sealed class _003CDelayedLoginRoutine_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004566")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal Action<bool, RequestErrorCode> loginCallback;

		[Token(Token = "0x4004567")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal MirrorsLoginManager _0024this;

		[Token(Token = "0x4004568")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4004569")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400456A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000D7D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005991")]
			[Address(RVA = "0xAA24F8", Offset = "0xAA24F8", VA = "0xAA24F8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D7E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005992")]
			[Address(RVA = "0xAA2500", Offset = "0xAA2500", VA = "0xAA2500", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600598F")]
		[Address(RVA = "0xAA2158", Offset = "0xAA2158", VA = "0xAA2158")]
		[DebuggerHidden]
		public _003CDelayedLoginRoutine_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6005990")]
		[Address(RVA = "0xAA2464", Offset = "0xAA2464", VA = "0xAA2464", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005993")]
		[Address(RVA = "0xAA2508", Offset = "0xAA2508", VA = "0xAA2508", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005994")]
		[Address(RVA = "0xAA251C", Offset = "0xAA251C", VA = "0xAA251C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400264C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private bool _isContentVersionSet;

	[Token(Token = "0x400264D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static MirrorsLoginManager _sInstance;

	[Token(Token = "0x400264E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private KeyChainData _keyChainData;

	[Token(Token = "0x400264F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private LoginMode _currentLoginMode;

	[Token(Token = "0x4002650")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
	private bool _isInLoginProcess;

	[Token(Token = "0x4002651")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private MirrorsBaseSocialLogin _currentSocialPlatform;

	[Token(Token = "0x4002652")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private ClientData _clientData;

	[Token(Token = "0x4002653")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private Uri _facebookShareUri;

	[Token(Token = "0x170003D6")]
	public static MirrorsLoginManager Instance
	{
		[Token(Token = "0x60028C1")]
		[Address(RVA = "0xAA1278", Offset = "0xAA1278", VA = "0xAA1278")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003D7")]
	public bool IsLoggedIn
	{
		[Token(Token = "0x60028C2")]
		[Address(RVA = "0xAA12F4", Offset = "0xAA12F4", VA = "0xAA12F4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170003D8")]
	public bool IsLoggedInSocial
	{
		[Token(Token = "0x60028C3")]
		[Address(RVA = "0xAA137C", Offset = "0xAA137C", VA = "0xAA137C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170003D9")]
	public bool IsInLoginProcess
	{
		[Token(Token = "0x60028C4")]
		[Address(RVA = "0xAA13D0", Offset = "0xAA13D0", VA = "0xAA13D0")]
		get
		{
			return default;
		}
		[Token(Token = "0x60028C5")]
		[Address(RVA = "0xAA13D8", Offset = "0xAA13D8", VA = "0xAA13D8")]
		set
		{
		}
	}

	[Token(Token = "0x170003DA")]
	public KeyChainData KeyChainData
	{
		[Token(Token = "0x60028C6")]
		[Address(RVA = "0xAA13E4", Offset = "0xAA13E4", VA = "0xAA13E4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003DB")]
	public ClientData ClientData
	{
		[Token(Token = "0x60028C8")]
		[Address(RVA = "0xAA082C", Offset = "0xAA082C", VA = "0xAA082C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003DC")]
	public MirrorsBaseSocialLogin SocialPlatform
	{
		[Token(Token = "0x60028C9")]
		[Address(RVA = "0xAA13C8", Offset = "0xAA13C8", VA = "0xAA13C8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003DD")]
	public LoginMode CurrentLoginMode
	{
		[Token(Token = "0x60028CA")]
		[Address(RVA = "0xAA13C0", Offset = "0xAA13C0", VA = "0xAA13C0")]
		get
		{
			return default;
		}
		[Token(Token = "0x60028CB")]
		[Address(RVA = "0xAA1464", Offset = "0xAA1464", VA = "0xAA1464")]
		set
		{
		}
	}

	[Token(Token = "0x170003DE")]
	public string LoggedInMirrorsId
	{
		[Token(Token = "0x60028CC")]
		[Address(RVA = "0xAA146C", Offset = "0xAA146C", VA = "0xAA146C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003DF")]
	public bool IsKeyChainEmpty
	{
		[Token(Token = "0x60028CD")]
		[Address(RVA = "0xAA14E8", Offset = "0xAA14E8", VA = "0xAA14E8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170003E0")]
	public LoginMode KeyChainLoginMode
	{
		[Token(Token = "0x60028CE")]
		[Address(RVA = "0xAA1558", Offset = "0xAA1558", VA = "0xAA1558")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60028BB")]
	[Address(RVA = "0xAA055C", Offset = "0xAA055C", VA = "0xAA055C")]
	private MirrorsLoginManager()
	{
	}

	[Token(Token = "0x60028BC")]
	[Address(RVA = "0xAA07B0", Offset = "0xAA07B0", VA = "0xAA07B0")]
	private MirrorsBaseSocialLogin CreateSocialPlatform()
	{
		return null;
	}

	[Token(Token = "0x60028BD")]
	[Address(RVA = "0xAA0834", Offset = "0xAA0834", VA = "0xAA0834")]
	[DebuggerHidden]
	private IEnumerator SetGameDataVersionCoroutine()
	{
		return null;
	}

	[Token(Token = "0x60028BE")]
	[Address(RVA = "0xAA08A8", Offset = "0xAA08A8", VA = "0xAA08A8")]
	private void SetGameDataVersion()
	{
	}

	[Token(Token = "0x60028BF")]
	[Address(RVA = "0xAA0CFC", Offset = "0xAA0CFC", VA = "0xAA0CFC")]
	private void OnDataVersionsReceived(RequestResult result, GetContentVersionRequest request)
	{
	}

	[Token(Token = "0x60028C0")]
	[Address(RVA = "0xAA0F3C", Offset = "0xAA0F3C", VA = "0xAA0F3C")]
	private string GetLastSupportedVersion(IEnumerable<string> versions)
	{
		return null;
	}

	[Token(Token = "0x60028C7")]
	[Address(RVA = "0xAA145C", Offset = "0xAA145C", VA = "0xAA145C")]
	public void ClearKeyChainDataCache()
	{
	}

	[Token(Token = "0x60028CF")]
	[Address(RVA = "0xAA1598", Offset = "0xAA1598", VA = "0xAA1598")]
	public void Login([Optional] Action<bool, RequestErrorCode> loginCallback)
	{
	}

	[Token(Token = "0x60028D0")]
	[Address(RVA = "0xAA1734", Offset = "0xAA1734", VA = "0xAA1734")]
	[DebuggerHidden]
	private IEnumerator SetDataAndLoginCoroutine(Action<bool, RequestErrorCode> loginCallback)
	{
		return null;
	}

	[Token(Token = "0x60028D1")]
	[Address(RVA = "0xAA17C8", Offset = "0xAA17C8", VA = "0xAA17C8")]
	public void SocialLogin([Optional] Action<bool, RequestErrorCode> loginCallback)
	{
	}

	[Token(Token = "0x60028D2")]
	[Address(RVA = "0xAA1AA4", Offset = "0xAA1AA4", VA = "0xAA1AA4")]
	public void FacebookSharing()
	{
	}

	[Token(Token = "0x60028D3")]
	[Address(RVA = "0xAA1BBC", Offset = "0xAA1BBC", VA = "0xAA1BBC")]
	private void ShareCallback(IShareResult result)
	{
	}

	[Token(Token = "0x60028D4")]
	[Address(RVA = "0xAA1DD0", Offset = "0xAA1DD0", VA = "0xAA1DD0")]
	public void SocialLogout([Optional] Action<bool, RequestErrorCode> socialLogoutCallback)
	{
	}

	[Token(Token = "0x60028D5")]
	[Address(RVA = "0xAA1F14", Offset = "0xAA1F14", VA = "0xAA1F14")]
	public void SocialLink([Optional] Action<bool, RequestErrorCode> linkCallback)
	{
	}

	[Token(Token = "0x60028D6")]
	[Address(RVA = "0xAA1FFC", Offset = "0xAA1FFC", VA = "0xAA1FFC")]
	public void GuestLogout([Optional] Action<bool, RequestErrorCode> guestLogoutCallback)
	{
	}

	[Token(Token = "0x60028D7")]
	[Address(RVA = "0xAA169C", Offset = "0xAA169C", VA = "0xAA169C")]
	private void DelayedLogin([Optional] Action<bool, RequestErrorCode> loginCallback)
	{
	}

	[Token(Token = "0x60028D8")]
	[Address(RVA = "0xAA20CC", Offset = "0xAA20CC", VA = "0xAA20CC")]
	[DebuggerHidden]
	private IEnumerator DelayedLoginRoutine([Optional] Action<bool, RequestErrorCode> loginCallback)
	{
		return null;
	}

	[Token(Token = "0x60028D9")]
	[Address(RVA = "0xAA2160", Offset = "0xAA2160", VA = "0xAA2160")]
	public void LoginGuest([Optional] Action<bool, RequestErrorCode> loginCallback)
	{
	}

	[Token(Token = "0x60028DA")]
	[Address(RVA = "0xAA18F0", Offset = "0xAA18F0", VA = "0xAA18F0")]
	public void Logout()
	{
	}
}
