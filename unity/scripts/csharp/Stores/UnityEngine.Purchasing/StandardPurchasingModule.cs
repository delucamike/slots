using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Uniject;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x200006C")]
public class StandardPurchasingModule : AbstractPurchasingModule, IAndroidStoreSelection, IStoreConfiguration
{
	[Token(Token = "0x200006D")]
	internal class StoreInstance
	{
		[Token(Token = "0x17000022")]
		[field: Token(Token = "0x4000150")]
		[field: FieldOffset(Offset = "0x10")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8112B0", Offset = "0x8112B0")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8112B0", Offset = "0x8112B0")]
		internal string storeName
		{
			[Token(Token = "0x600018E")]
			[Address(RVA = "0x19AAD50", Offset = "0x19AAD50", VA = "0x19AAD50")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x811328", Offset = "0x811328")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000023")]
		[field: Token(Token = "0x4000151")]
		[field: FieldOffset(Offset = "0x18")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8112EC", Offset = "0x8112EC")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8112EC", Offset = "0x8112EC")]
		internal IStore instance
		{
			[Token(Token = "0x600018F")]
			[Address(RVA = "0x19AAD58", Offset = "0x19AAD58", VA = "0x19AAD58")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x811338", Offset = "0x811338")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000190")]
		[Address(RVA = "0x19AADF4", Offset = "0x19AADF4", VA = "0x19AADF4")]
		internal StoreInstance(string name, IStore instance)
		{
		}
	}

	[Token(Token = "0x200006E")]
	private class MicrosoftConfiguration : IMicrosoftConfiguration, IStoreConfiguration
	{
		[Token(Token = "0x4000152")]
		[FieldOffset(Offset = "0x10")]
		private bool useMock;

		[Token(Token = "0x4000153")]
		[FieldOffset(Offset = "0x18")]
		private StandardPurchasingModule module;

		[Token(Token = "0x17000024")]
		public bool useMockBillingSystem
		{
			[Token(Token = "0x6000192")]
			[Address(RVA = "0x19ABBC4", Offset = "0x19ABBC4", VA = "0x19ABBC4", Slot = "4")]
			set
			{
			}
		}

		[Token(Token = "0x6000191")]
		[Address(RVA = "0x19AAA20", Offset = "0x19AAA20", VA = "0x19AAA20")]
		public MicrosoftConfiguration(StandardPurchasingModule module)
		{
		}
	}

	[Token(Token = "0x4000143")]
	[FieldOffset(Offset = "0x18")]
	private AppStore m_AppStorePlatform;

	[Token(Token = "0x4000144")]
	[FieldOffset(Offset = "0x20")]
	private INativeStoreProvider m_NativeStoreProvider;

	[Token(Token = "0x4000145")]
	[FieldOffset(Offset = "0x28")]
	private RuntimePlatform m_RuntimePlatform;

	[Token(Token = "0x4000146")]
	[FieldOffset(Offset = "0x30")]
	private IUtil m_Util;

	[Token(Token = "0x4000147")]
	[FieldOffset(Offset = "0x38")]
	private ILogger m_Logger;

	[Token(Token = "0x4000148")]
	[FieldOffset(Offset = "0x40")]
	private bool m_UseCloudCatalog;

	[Token(Token = "0x4000149")]
	[FieldOffset(Offset = "0x0")]
	private static StandardPurchasingModule ModuleInstance;

	[Token(Token = "0x400014A")]
	[FieldOffset(Offset = "0x48")]
	private StoreInstance m_StoreInstance;

	[Token(Token = "0x400014B")]
	[FieldOffset(Offset = "0x8")]
	private static Dictionary<AppStore, string> AndroidStoreNameMap;

	[Token(Token = "0x400014C")]
	[FieldOffset(Offset = "0x50")]
	private CloudCatalogImpl m_CloudCatalog;

	[Token(Token = "0x400014F")]
	[FieldOffset(Offset = "0x60")]
	private WinRTStore windowsStore;

	[Token(Token = "0x1700001F")]
	public AppStore appStore
	{
		[Token(Token = "0x6000178")]
		[Address(RVA = "0x19A9E7C", Offset = "0x19A9E7C", VA = "0x19A9E7C", Slot = "6")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000020")]
	[field: Token(Token = "0x400014D")]
	[field: FieldOffset(Offset = "0x58")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8111E8", Offset = "0x8111E8")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8111E8", Offset = "0x8111E8")]
	public FakeStoreUIMode useFakeStoreUIMode
	{
		[Token(Token = "0x6000179")]
		[Address(RVA = "0x19A9E84", Offset = "0x19A9E84", VA = "0x19A9E84")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x811260", Offset = "0x811260")]
		get
		{
			return default;
		}
		[Token(Token = "0x600017A")]
		[Address(RVA = "0x19A9E68", Offset = "0x19A9E68", VA = "0x19A9E68")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x811270", Offset = "0x811270")]
		set
		{
		}
	}

	[Token(Token = "0x17000021")]
	[field: Token(Token = "0x400014E")]
	[field: FieldOffset(Offset = "0x5C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x811224", Offset = "0x811224")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x811224", Offset = "0x811224")]
	public bool useFakeStoreAlways
	{
		[Token(Token = "0x600017B")]
		[Address(RVA = "0x19A9E8C", Offset = "0x19A9E8C", VA = "0x19A9E8C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x811280", Offset = "0x811280")]
		get
		{
			return default;
		}
		[Token(Token = "0x600017C")]
		[Address(RVA = "0x19A9E70", Offset = "0x19A9E70", VA = "0x19A9E70")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x811290", Offset = "0x811290")]
		set
		{
		}
	}

	[Token(Token = "0x6000177")]
	[Address(RVA = "0x19A9DF4", Offset = "0x19A9DF4", VA = "0x19A9DF4")]
	internal StandardPurchasingModule(IUtil util, ILogger logger, INativeStoreProvider nativeStoreProvider, RuntimePlatform platform, AppStore android, bool useCloudCatalog)
	{
	}

	[Token(Token = "0x600017D")]
	[Address(RVA = "0x19A9E94", Offset = "0x19A9E94", VA = "0x19A9E94")]
	public static StandardPurchasingModule Instance()
	{
		return null;
	}

	[Token(Token = "0x600017E")]
	[Address(RVA = "0x19A9EF4", Offset = "0x19A9EF4", VA = "0x19A9EF4")]
	public static StandardPurchasingModule Instance(AppStore androidStore)
	{
		return null;
	}

	[Token(Token = "0x600017F")]
	[Address(RVA = "0x19AA580", Offset = "0x19AA580", VA = "0x19AA580", Slot = "5")]
	public override void Configure()
	{
	}

	[Token(Token = "0x6000180")]
	[Address(RVA = "0x19AAA4C", Offset = "0x19AAA4C", VA = "0x19AAA4C")]
	private StoreInstance InstantiateStore()
	{
		return null;
	}

	[Token(Token = "0x6000181")]
	[Address(RVA = "0x19AB100", Offset = "0x19AB100", VA = "0x19AB100")]
	private IStore InstantiateAndroid()
	{
		return null;
	}

	[Token(Token = "0x6000182")]
	[Address(RVA = "0x19AAFF4", Offset = "0x19AAFF4", VA = "0x19AAFF4")]
	private IStore InstantiateUnityChannel()
	{
		return null;
	}

	[Token(Token = "0x6000183")]
	[Address(RVA = "0x19AB560", Offset = "0x19AB560", VA = "0x19AB560")]
	private IStore InstantiateAndroidHelper(JSONStore store)
	{
		return null;
	}

	[Token(Token = "0x6000184")]
	[Address(RVA = "0x19AB594", Offset = "0x19AB594", VA = "0x19AB594")]
	private UnityEngine.Purchasing.INativeStore GetAndroidNativeStore(JSONStore store)
	{
		return null;
	}

	[Token(Token = "0x6000185")]
	[Address(RVA = "0x19AAF44", Offset = "0x19AAF44", VA = "0x19AAF44")]
	private IStore InstantiateCloudMoolah()
	{
		return null;
	}

	[Token(Token = "0x6000186")]
	[Address(RVA = "0x19AAE2C", Offset = "0x19AAE2C", VA = "0x19AAE2C")]
	private IStore InstantiateApple()
	{
		return null;
	}

	[Token(Token = "0x6000187")]
	[Address(RVA = "0x19AB674", Offset = "0x19AB674", VA = "0x19AB674")]
	private void UseMockWindowsStore(bool value)
	{
	}

	[Token(Token = "0x6000188")]
	[Address(RVA = "0x19AB180", Offset = "0x19AB180", VA = "0x19AB180")]
	private IStore instantiateWindowsStore()
	{
		return null;
	}

	[Token(Token = "0x6000189")]
	[Address(RVA = "0x19AB2D0", Offset = "0x19AB2D0", VA = "0x19AB2D0")]
	private IStore InstantiateTizen()
	{
		return null;
	}

	[Token(Token = "0x600018A")]
	[Address(RVA = "0x19AB3E8", Offset = "0x19AB3E8", VA = "0x19AB3E8")]
	private IStore InstantiateFacebook()
	{
		return null;
	}

	[Token(Token = "0x600018B")]
	[Address(RVA = "0x19AAD60", Offset = "0x19AAD60", VA = "0x19AAD60")]
	private IStore InstantiateFakeStore()
	{
		return null;
	}

	[Token(Token = "0x600018D")]
	[Address(RVA = "0x19ABA44", Offset = "0x19ABA44", VA = "0x19ABA44")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8112A0", Offset = "0x8112A0")]
	private void _003CConfigure_003Eb__32_0(Action<HashSet<ProductDefinition>> callback)
	{
	}
}
