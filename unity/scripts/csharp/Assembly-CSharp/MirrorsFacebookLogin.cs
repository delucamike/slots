using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Facebook.Unity;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000735")]
public class MirrorsFacebookLogin : MirrorsBaseSocialLogin
{
	[Token(Token = "0x2000DE0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8476CC", Offset = "0x8476CC")]
	private sealed class _003CfetchProfilePicAndLoadInTexture_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400452E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal WWW _003Cwww_003E__1;

		[Token(Token = "0x400452F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal string url;

		[Token(Token = "0x4004530")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal int width;

		[Token(Token = "0x4004531")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		internal int height;

		[Token(Token = "0x4004532")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal Texture2D _003Ctex_003E__2;

		[Token(Token = "0x4004533")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal Action<Texture2D> callback;

		[Token(Token = "0x4004534")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4004535")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4004536")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000D73")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600595E")]
			[Address(RVA = "0x18BC908", Offset = "0x18BC908", VA = "0x18BC908", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D74")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600595F")]
			[Address(RVA = "0x18BC910", Offset = "0x18BC910", VA = "0x18BC910", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600595C")]
		[Address(RVA = "0x18BA128", Offset = "0x18BA128", VA = "0x18BA128")]
		[DebuggerHidden]
		public _003CfetchProfilePicAndLoadInTexture_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600595D")]
		[Address(RVA = "0x18BC6D4", Offset = "0x18BC6D4", VA = "0x18BC6D4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005960")]
		[Address(RVA = "0x18BC918", Offset = "0x18BC918", VA = "0x18BC918", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005961")]
		[Address(RVA = "0x18BC93C", Offset = "0x18BC93C", VA = "0x18BC93C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005962")]
		[Address(RVA = "0x18BC850", Offset = "0x18BC850", VA = "0x18BC850")]
		private void _003C_003E__Finally0()
		{
		}
	}

	[Token(Token = "0x2000DE3")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84774C", Offset = "0x84774C")]
	private sealed class _003CWaitOnFacebookOrConnection_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400453E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal float _003Ctimestep_003E__0;

		[Token(Token = "0x400453F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
		internal bool _003CconnectionStatusKnown_003E__0;

		[Token(Token = "0x4004540")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x15")]
		internal bool _003CconnectionAvailable_003E__0;

		[Token(Token = "0x4004541")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal Action<bool, RequestErrorCode> onWaitDone;

		[Token(Token = "0x4004542")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal MirrorsFacebookLogin _0024this;

		[Token(Token = "0x4004543")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4004544")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4004545")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000D75")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005969")]
			[Address(RVA = "0x18BE4AC", Offset = "0x18BE4AC", VA = "0x18BE4AC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D76")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600596A")]
			[Address(RVA = "0x18BE4B4", Offset = "0x18BE4B4", VA = "0x18BE4B4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005967")]
		[Address(RVA = "0x18BAFBC", Offset = "0x18BAFBC", VA = "0x18BAFBC")]
		[DebuggerHidden]
		public _003CWaitOnFacebookOrConnection_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005968")]
		[Address(RVA = "0x18BE244", Offset = "0x18BE244", VA = "0x18BE244", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600596B")]
		[Address(RVA = "0x18BE4BC", Offset = "0x18BE4BC", VA = "0x18BE4BC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600596C")]
		[Address(RVA = "0x18BE4D0", Offset = "0x18BE4D0", VA = "0x18BE4D0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4002615")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private bool _isDoneCheckingFacebook;

	[Token(Token = "0x4002616")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private Dictionary<string, Texture2D> _cachedProfilesTextures;

	[Token(Token = "0x4002617")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private Dictionary<string, string> _cachedNames;

	[Token(Token = "0x4002618")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private string _cachedFacebookID;

	[Token(Token = "0x4002619")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private string _cachedPlayerEmail;

	[Token(Token = "0x400261A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private string _cachedPlayerFirstName;

	[Token(Token = "0x400261B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private string _cachedPlayerLastName;

	[Token(Token = "0x400261C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private bool _cachedEmailPermission;

	[Token(Token = "0x400261D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x51")]
	private bool _cachedFriendsPermission;

	[Token(Token = "0x6002864")]
	[Address(RVA = "0x18B9B08", Offset = "0x18B9B08", VA = "0x18B9B08")]
	public MirrorsFacebookLogin()
	{
	}

	[Token(Token = "0x6002865")]
	[Address(RVA = "0x18B9BA0", Offset = "0x18B9BA0", VA = "0x18B9BA0", Slot = "4")]
	public override void LoginToSocial([Optional] Action<bool, RequestErrorCode> loginCallback)
	{
	}

	[Token(Token = "0x6002866")]
	[Address(RVA = "0x18B9F64", Offset = "0x18B9F64", VA = "0x18B9F64", Slot = "5")]
	public override void LinkToSocial([Optional] Action<bool, RequestErrorCode> linkCallback)
	{
	}

	[Token(Token = "0x6002867")]
	[Address(RVA = "0x18BA074", Offset = "0x18BA074", VA = "0x18BA074")]
	[DebuggerHidden]
	private IEnumerator fetchProfilePicAndLoadInTexture(string url, int width, int height, Action<Texture2D> callback)
	{
		return null;
	}

	[Token(Token = "0x6002868")]
	[Address(RVA = "0x18BA130", Offset = "0x18BA130", VA = "0x18BA130")]
	private void InitFriendsInfo()
	{
	}

	[Token(Token = "0x6002869")]
	[Address(RVA = "0x18BA288", Offset = "0x18BA288", VA = "0x18BA288", Slot = "6")]
	public override void FetchPlayerName([Optional] Action<string> onFetchPlayerDone, string userId = "me")
	{
	}

	[Token(Token = "0x600286A")]
	[Address(RVA = "0x18BA4E4", Offset = "0x18BA4E4", VA = "0x18BA4E4", Slot = "7")]
	public override void LoadProfilePicture(Image image, string userId = "me")
	{
	}

	[Token(Token = "0x600286B")]
	[Address(RVA = "0x18BAAE0", Offset = "0x18BAAE0", VA = "0x18BAAE0")]
	private void CacheProfilePicture(string userID, Texture2D targetTex)
	{
	}

	[Token(Token = "0x600286C")]
	[Address(RVA = "0x18B9CB0", Offset = "0x18B9CB0", VA = "0x18B9CB0")]
	private void ClearCacheProfilePicture()
	{
	}

	[Token(Token = "0x600286D")]
	[Address(RVA = "0x18BA958", Offset = "0x18BA958", VA = "0x18BA958")]
	private bool AssignSpriteFromTexture(Texture2D texture, Image image)
	{
		return default;
	}

	[Token(Token = "0x600286E")]
	[Address(RVA = "0x18BAC30", Offset = "0x18BAC30", VA = "0x18BAC30")]
	private void InitFacebook([Optional] Action<bool, RequestErrorCode> initFacebookCallback)
	{
	}

	[Token(Token = "0x600286F")]
	[Address(RVA = "0x18BAF30", Offset = "0x18BAF30", VA = "0x18BAF30")]
	[DebuggerHidden]
	private IEnumerator WaitOnFacebookOrConnection([Optional] Action<bool, RequestErrorCode> onWaitDone)
	{
		return null;
	}

	[Token(Token = "0x6002870")]
	[Address(RVA = "0x18B9D44", Offset = "0x18B9D44", VA = "0x18B9D44")]
	private void LoginToFacebook(Action<bool, RequestErrorCode> onLoginDone)
	{
	}

	[Token(Token = "0x6002871")]
	[Address(RVA = "0x18BAFCC", Offset = "0x18BAFCC", VA = "0x18BAFCC")]
	private void FetchFacebookId([Optional] Action<bool, string> onFetchComplete)
	{
	}

	[Token(Token = "0x6002872")]
	[Address(RVA = "0x18BB22C", Offset = "0x18BB22C", VA = "0x18BB22C")]
	private void FetchMarketingInfoParameters(string userId = "me")
	{
	}

	[Token(Token = "0x6002873")]
	[Address(RVA = "0x18BB434", Offset = "0x18BB434", VA = "0x18BB434")]
	private void FetchFacebookPermissions(string userId = "me")
	{
	}

	[Token(Token = "0x6002874")]
	[Address(RVA = "0x18BB390", Offset = "0x18BB390", VA = "0x18BB390")]
	private void SendMarketingInfoEvent()
	{
	}

	[Token(Token = "0x6002875")]
	[Address(RVA = "0x18BB56C", Offset = "0x18BB56C", VA = "0x18BB56C")]
	private void SendFacebookPermissionEvent()
	{
	}

	[Token(Token = "0x6002876")]
	[Address(RVA = "0x18BB618", Offset = "0x18BB618", VA = "0x18BB618")]
	private void SendMarketingInfoEventOnLogout()
	{
	}

	[Token(Token = "0x6002877")]
	[Address(RVA = "0x18BB6C4", Offset = "0x18BB6C4", VA = "0x18BB6C4")]
	private void SendFacebookPermissionOnLogout()
	{
	}

	[Token(Token = "0x6002878")]
	[Address(RVA = "0x18BB770", Offset = "0x18BB770", VA = "0x18BB770")]
	private void LoginToMirrorsWithFacebook(Action<bool, RequestErrorCode> onLoginDone)
	{
	}

	[Token(Token = "0x6002879")]
	[Address(RVA = "0x18BB8F8", Offset = "0x18BB8F8", VA = "0x18BB8F8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84765C", Offset = "0x84765C")]
	private void _003CInitFriendsInfo_003Em__0(IGraphResult result)
	{
	}

	[Token(Token = "0x600287A")]
	[Address(RVA = "0x18BBF48", Offset = "0x18BBF48", VA = "0x18BBF48")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84766C", Offset = "0x84766C")]
	private void _003CInitFacebook_003Em__1()
	{
	}

	[Token(Token = "0x600287B")]
	[Address(RVA = "0x18BBF54", Offset = "0x18BBF54", VA = "0x18BBF54")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84767C", Offset = "0x84767C")]
	private void _003CInitFacebook_003Em__2()
	{
	}

	[Token(Token = "0x600287C")]
	[Address(RVA = "0x18BBF60", Offset = "0x18BBF60", VA = "0x18BBF60")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84768C", Offset = "0x84768C")]
	private void _003CFetchMarketingInfoParameters_003Em__3(IGraphResult result)
	{
	}

	[Token(Token = "0x600287D")]
	[Address(RVA = "0x18BC1B8", Offset = "0x18BC1B8", VA = "0x18BC1B8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84769C", Offset = "0x84769C")]
	private void _003CFetchFacebookPermissions_003Em__4(IGraphResult result)
	{
	}
}
