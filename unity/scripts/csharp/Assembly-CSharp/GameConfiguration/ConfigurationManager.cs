using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using Bhvr;
using DeltaDNA;
using FullSerializer;
using Il2CppDummyDll;

namespace GameConfiguration;

[Token(Token = "0x2000011")]
public class ConfigurationManager : IDeltaDNAListener, IDisposable
{
	[Token(Token = "0x2000012")]
	private delegate void SaveMethod(string parameter, object value);

	[Token(Token = "0x2000A32")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x818424", Offset = "0x818424")]
	private sealed class _003CRegisterToDeltaDNAManager_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003358")]
		[FieldOffset(Offset = "0x10")]
		internal ConfigurationManager _0024this;

		[Token(Token = "0x4003359")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x400335A")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x400335B")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x170008CF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004837")]
			[Address(RVA = "0x18FDB9C", Offset = "0x18FDB9C", VA = "0x18FDB9C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170008D0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004838")]
			[Address(RVA = "0x18FDBA4", Offset = "0x18FDBA4", VA = "0x18FDBA4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004835")]
		[Address(RVA = "0x18FA3D8", Offset = "0x18FA3D8", VA = "0x18FA3D8")]
		[DebuggerHidden]
		public _003CRegisterToDeltaDNAManager_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004836")]
		[Address(RVA = "0x18FDA1C", Offset = "0x18FDA1C", VA = "0x18FDA1C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004839")]
		[Address(RVA = "0x18FDBAC", Offset = "0x18FDBAC", VA = "0x18FDBAC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600483A")]
		[Address(RVA = "0x18FDBC0", Offset = "0x18FDBC0", VA = "0x18FDBC0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400005C")]
	[FieldOffset(Offset = "0x0")]
	private static ConfigurationManager _sInstance;

	[Token(Token = "0x400005D")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81836C", Offset = "0x81836C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81836C", Offset = "0x81836C")]
	private Action m_OnConfigurationUpdated;

	[Token(Token = "0x400005F")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<string, object> _updatedConfiguration;

	[Token(Token = "0x4000060")]
	[FieldOffset(Offset = "0x28")]
	private Dictionary<string, object> _savedConfiguration;

	[Token(Token = "0x4000061")]
	[FieldOffset(Offset = "0x30")]
	private Dictionary<string, SaveMethod> _saveMethods;

	[Token(Token = "0x4000062")]
	[FieldOffset(Offset = "0x38")]
	private fsSerializer _serializer;

	[Token(Token = "0x4000063")]
	[FieldOffset(Offset = "0x40")]
	private SimpleRoutine _routineRegister;

	[Token(Token = "0x4000064")]
	[FieldOffset(Offset = "0x48")]
	private List<string> _keysToRemove;

	[Token(Token = "0x4000065")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8183E4", Offset = "0x8183E4")]
	private static Func<bool> _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x17000018")]
	public static ConfigurationManager Instance
	{
		[Token(Token = "0x600006F")]
		[Address(RVA = "0x18EA748", Offset = "0x18EA748", VA = "0x18EA748")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000019")]
	[field: Token(Token = "0x400005E")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8183A8", Offset = "0x8183A8")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8183A8", Offset = "0x8183A8")]
	public bool Initialized
	{
		[Token(Token = "0x6000072")]
		[Address(RVA = "0x18FA2F8", Offset = "0x18FA2F8", VA = "0x18FA2F8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8183F4", Offset = "0x8183F4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000073")]
		[Address(RVA = "0x18FA0B0", Offset = "0x18FA0B0", VA = "0x18FA0B0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x818404", Offset = "0x818404")]
		private set
		{
		}
	}

	[Token(Token = "0x14000001")]
	public event Action OnConfigurationUpdated
	{
		[Token(Token = "0x6000070")]
		[Address(RVA = "0x18FA128", Offset = "0x18FA128", VA = "0x18FA128")]
		add
		{
		}
		[Token(Token = "0x6000071")]
		[Address(RVA = "0x18FA210", Offset = "0x18FA210", VA = "0x18FA210")]
		remove
		{
		}
	}

	[Token(Token = "0x600006E")]
	[Address(RVA = "0x18F9FD0", Offset = "0x18F9FD0", VA = "0x18F9FD0")]
	public ConfigurationManager()
	{
	}

	[Token(Token = "0x6000074")]
	[Address(RVA = "0x18FA300", Offset = "0x18FA300", VA = "0x18FA300", Slot = "6")]
	public void Dispose()
	{
	}

	[Token(Token = "0x6000075")]
	[Address(RVA = "0x18FA0BC", Offset = "0x18FA0BC", VA = "0x18FA0BC")]
	[DebuggerHidden]
	private IEnumerator RegisterToDeltaDNAManager()
	{
		return null;
	}

	[Token(Token = "0x6000076")]
	[Address(RVA = "0x18FA3E0", Offset = "0x18FA3E0", VA = "0x18FA3E0")]
	public void Init()
	{
	}

	[Token(Token = "0x6000077")]
	[Address(RVA = "0x18FA87C", Offset = "0x18FA87C", VA = "0x18FA87C")]
	private void CreateDeserializationMethodsDictionary()
	{
	}

	[Token(Token = "0x6000078")]
	[Address(RVA = "0x18FA544", Offset = "0x18FA544", VA = "0x18FA544")]
	private void CreateDefaultConfig()
	{
	}

	[Token(Token = "0x6000079")]
	[Address(RVA = "0x18FAEF8", Offset = "0x18FAEF8", VA = "0x18FAEF8")]
	private void OverrideConfigurationWithSave()
	{
	}

	[Token(Token = "0x600007A")]
	[Address(RVA = "0x18FBA48", Offset = "0x18FBA48", VA = "0x18FBA48")]
	private Dictionary<string, object> GetInitialBetsValue()
	{
		return null;
	}

	[Token(Token = "0x600007B")]
	[Address(RVA = "0x18FBCB8", Offset = "0x18FBCB8", VA = "0x18FBCB8")]
	private Dictionary<string, object> GetQualifyingBetsValue()
	{
		return null;
	}

	[Token(Token = "0x600007C")]
	[Address(RVA = "0x18FB2A4", Offset = "0x18FB2A4", VA = "0x18FB2A4")]
	private Dictionary<string, object> GetIAPPricingConfiguration()
	{
		return null;
	}

	[Token(Token = "0x600007D")]
	[Address(RVA = "0x18FB4A0", Offset = "0x18FB4A0", VA = "0x18FB4A0")]
	private Dictionary<string, object> GetRewardsConfiguration()
	{
		return null;
	}

	[Token(Token = "0x600007E")]
	[Address(RVA = "0x18FB794", Offset = "0x18FB794", VA = "0x18FB794")]
	private Dictionary<string, object> GetFeatureConfiguration()
	{
		return null;
	}

	[Token(Token = "0x600007F")]
	[Address(RVA = "0x18FBECC", Offset = "0x18FBECC", VA = "0x18FBECC")]
	public bool IsFeatureUnlocked(GameConfig.LevelLockedFeature levelLockedFeature)
	{
		return default;
	}

	[Token(Token = "0x6000080")]
	[Address(RVA = "0x18FC0D8", Offset = "0x18FC0D8", VA = "0x18FC0D8")]
	public void SetFeatureUnlockValue(GameConfig.LevelLockedFeature levelLockedFeature, bool value)
	{
	}

	[Token(Token = "0x6000081")]
	[Address(RVA = "0x18FC2E4", Offset = "0x18FC2E4", VA = "0x18FC2E4")]
	public void SaveConfiguration()
	{
	}

	[Token(Token = "0x6000082")]
	private T GetPropertyValue<T>(ref PropertyInfo[] properties, object obj, string propertyName)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6000083")]
	private T GetFieldValue<T>(ref FieldInfo[] properties, object obj, string fieldName)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6000084")]
	public T GetDataValue<T>(string key)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6000085")]
	[Address(RVA = "0x18FC434", Offset = "0x18FC434", VA = "0x18FC434")]
	public int GetFeatureLevelUnlock(GameConfig.LevelLockedFeature levelLockedFeature, GameConfig.FeatureUnlockType unlockType)
	{
		return default;
	}

	[Token(Token = "0x6000086")]
	[Address(RVA = "0x18FC67C", Offset = "0x18FC67C", VA = "0x18FC67C", Slot = "4")]
	public void OnEngagementRequestSucceeded(Engagement response)
	{
	}

	[Token(Token = "0x6000087")]
	[Address(RVA = "0x18FCDC8", Offset = "0x18FCDC8", VA = "0x18FCDC8", Slot = "5")]
	public void OnEngagementRequestFailed(Exception e)
	{
	}

	[Token(Token = "0x6000088")]
	[Address(RVA = "0x18EA7C4", Offset = "0x18EA7C4", VA = "0x18EA7C4")]
	public void PrepareDestroy()
	{
	}

	[Token(Token = "0x6000089")]
	[Address(RVA = "0x18FCE6C", Offset = "0x18FCE6C", VA = "0x18FCE6C")]
	private void SaveScalarValue(string parameter, object value)
	{
	}

	[Token(Token = "0x600008A")]
	private void SaveJSONObject<T>(string parameter, object value)
	{
	}

	[Token(Token = "0x600008B")]
	[Address(RVA = "0x18FCF08", Offset = "0x18FCF08", VA = "0x18FCF08")]
	private void OverrideAllSlotsInitialBetIndexes(string parameter, object value)
	{
	}

	[Token(Token = "0x600008C")]
	[Address(RVA = "0x18FD1B4", Offset = "0x18FD1B4", VA = "0x18FD1B4")]
	private void OverrideAllSlotsQualifyingBets(string parameter, object value)
	{
	}

	[Token(Token = "0x600008D")]
	[Address(RVA = "0x18FD4A8", Offset = "0x18FD4A8", VA = "0x18FD4A8")]
	private bool CheckDefaultScalarValue(string parameter, object value, bool removeWhenDefault = true)
	{
		return default;
	}

	[Token(Token = "0x600008E")]
	[Address(RVA = "0x18FD5A4", Offset = "0x18FD5A4", VA = "0x18FD5A4")]
	private bool CheckDefaultJsonValue(string parameter, object value, bool removeWhenDefault = true)
	{
		return default;
	}

	[Token(Token = "0x600008F")]
	[Address(RVA = "0x18FAB9C", Offset = "0x18FAB9C", VA = "0x18FAB9C")]
	private void RemoveDefaultValuesFromSave()
	{
	}
}
