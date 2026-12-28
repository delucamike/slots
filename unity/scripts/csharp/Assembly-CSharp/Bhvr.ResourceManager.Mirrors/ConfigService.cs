using System;
using Il2CppDummyDll;

namespace Bhvr.ResourceManager.Mirrors;

[Token(Token = "0x200074A")]
public static class ConfigService
{
	[Token(Token = "0x200074B")]
	public static class CDNVersionService
	{
		[Token(Token = "0x200074C")]
		private sealed class OnVersionEventReceiver
		{
			[Token(Token = "0x4002693")]
			[FieldOffset(Offset = "0x10")]
			private Action<bool, int> _onVersionReceived;

			[Token(Token = "0x6002923")]
			[Address(RVA = "0x192A648", Offset = "0x192A648", VA = "0x192A648")]
			public OnVersionEventReceiver(Action<bool, int> onVersionReceived)
			{
			}

			[Token(Token = "0x6002924")]
			[Address(RVA = "0x192A674", Offset = "0x192A674", VA = "0x192A674")]
			public void OnEnvironmentVersionConfigReceived(RequestResult result, ConfigRequest request)
			{
			}

			[Token(Token = "0x6002925")]
			[Address(RVA = "0x192A92C", Offset = "0x192A92C", VA = "0x192A92C")]
			private void OnVersionConfigReceived(RequestResult requestResult, ConfigRequest request)
			{
			}

			[Token(Token = "0x6002926")]
			[Address(RVA = "0x192A7BC", Offset = "0x192A7BC", VA = "0x192A7BC")]
			private void SendSuccess(ConfigRequest request)
			{
			}

			[Token(Token = "0x6002927")]
			[Address(RVA = "0x192A89C", Offset = "0x192A89C", VA = "0x192A89C")]
			private void SendFail()
			{
			}
		}

		[Token(Token = "0x4002692")]
		private const string _kKeyPrefix = "CDN_";

		[Token(Token = "0x170003E7")]
		private static string _sCDNVersionKey
		{
			[Token(Token = "0x6002920")]
			[Address(RVA = "0x192A288", Offset = "0x192A288", VA = "0x192A288")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170003E8")]
		private static string _sCDNEnvironmmentVersionKey
		{
			[Token(Token = "0x6002921")]
			[Address(RVA = "0x192A328", Offset = "0x192A328", VA = "0x192A328")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6002922")]
		[Address(RVA = "0x192A594", Offset = "0x192A594", VA = "0x192A594")]
		public static void GetCDNVersion(Action<bool, int> onVersionReceived)
		{
		}
	}

	[Token(Token = "0x170003E6")]
	public static string sPlatformKey
	{
		[Token(Token = "0x600291E")]
		[Address(RVA = "0x192A160", Offset = "0x192A160", VA = "0x192A160")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600291F")]
	[Address(RVA = "0x192A1F4", Offset = "0x192A1F4", VA = "0x192A1F4")]
	public static void GetMirrorsConfig(string configKey, BaseRequest<ConfigRequest>.OnCompletedHandler onConfigReceived)
	{
	}
}
