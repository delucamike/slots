using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Bhvr;
using FullSerializer;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001DE")]
public class SaveGameManager : ManagerSingleton<SaveGameManager>
{
	[Token(Token = "0x2000B10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x822A9C", Offset = "0x822A9C")]
	private sealed class _003CAddListener_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40036E2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal SaveGameManager _0024this;

		[Token(Token = "0x40036E3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40036E4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40036E5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x40036E6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x170009AB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004BD3")]
			[Address(RVA = "0x9629A8", Offset = "0x9629A8", VA = "0x9629A8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009AC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004BD4")]
			[Address(RVA = "0x9629B0", Offset = "0x9629B0", VA = "0x9629B0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004BD1")]
		[Address(RVA = "0x962864", Offset = "0x962864", VA = "0x962864")]
		[DebuggerHidden]
		public _003CAddListener_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004BD2")]
		[Address(RVA = "0x96286C", Offset = "0x96286C", VA = "0x96286C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004BD5")]
		[Address(RVA = "0x9629B8", Offset = "0x9629B8", VA = "0x9629B8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004BD6")]
		[Address(RVA = "0x9629CC", Offset = "0x9629CC", VA = "0x9629CC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004BD7")]
		[Address(RVA = "0x962A30", Offset = "0x962A30", VA = "0x962A30")]
		private static bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000B12")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x822B0C", Offset = "0x822B0C")]
	private sealed class _003CBackToWorldOnSaveLoaded_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40036E8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal object _0024current;

		[Token(Token = "0x40036E9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal bool _0024disposing;

		[Token(Token = "0x40036EA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
		internal int _0024PC;

		[Token(Token = "0x170009AD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004BDC")]
			[Address(RVA = "0x962CAC", Offset = "0x962CAC", VA = "0x962CAC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009AE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004BDD")]
			[Address(RVA = "0x962CB4", Offset = "0x962CB4", VA = "0x962CB4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004BDA")]
		[Address(RVA = "0x962AA8", Offset = "0x962AA8", VA = "0x962AA8")]
		[DebuggerHidden]
		public _003CBackToWorldOnSaveLoaded_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004BDB")]
		[Address(RVA = "0x962AB0", Offset = "0x962AB0", VA = "0x962AB0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004BDE")]
		[Address(RVA = "0x962CBC", Offset = "0x962CBC", VA = "0x962CBC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004BDF")]
		[Address(RVA = "0x962CD0", Offset = "0x962CD0", VA = "0x962CD0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000A0E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static bool sGzipCompression;

	[Token(Token = "0x4000A0F")]
	private const string mkJsonExtension = ".json";

	[Token(Token = "0x4000A10")]
	private const string _kGuestPathPart = "Guest";

	[Token(Token = "0x4000A11")]
	private const string _kSocialPathPart = "Social";

	[Token(Token = "0x4000A12")]
	private const float _kMinimumTimeBetweenSaves = 1f;

	[Token(Token = "0x4000A13")]
	private const float _kMinimumTimeSecondsBetweenCloudSaves = 60f;

	[Token(Token = "0x4000A14")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private Coroutine _waitCoroutine;

	[Token(Token = "0x4000A15")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private float _timeToSave;

	[Token(Token = "0x4000A16")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
	private float _timeSecondsToSaveCloud;

	[Token(Token = "0x4000A17")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private List<Func<SerializedParent>> _allSerializedParentsCreator;

	[Token(Token = "0x4000A18")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private string _serializedGuestDataPath;

	[Token(Token = "0x4000A19")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private string _serializedSocialDataPath;

	[Token(Token = "0x4000A1A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private Dictionary<Type, string> _serializedEndDataPath;

	[Token(Token = "0x4000A1B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private Dictionary<Type, Func<SerializedParent>> _serializedDataCreator;

	[Token(Token = "0x4000A1C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	public Dictionary<Type, SerializedParent> SerializedData;

	[Token(Token = "0x4000A1D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	private fsSerializer _serializer;

	[Token(Token = "0x4000A1E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	private CompactProcessor _compactProcessor;

	[Token(Token = "0x4000A1F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	public bool IsBeingDestroyedBeforeLastSave;

	[Token(Token = "0x4000A20")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x822814", Offset = "0x822814")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x822814", Offset = "0x822814")]
	private Action m_OnLoadedStateChange;

	[Token(Token = "0x4000A21")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
	private bool _loaded;

	[Token(Token = "0x4000A23")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x7A")]
	public bool SaveOnExit;

	[Token(Token = "0x4000A24")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82288C", Offset = "0x82288C")]
	private static Func<bool> _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x4000A25")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82289C", Offset = "0x82289C")]
	private static Action<bool, RequestErrorCode> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4000A26")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8228AC", Offset = "0x8228AC")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cache1;

	[Token(Token = "0x4000A27")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8228BC", Offset = "0x8228BC")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cache2;

	[Token(Token = "0x4000A28")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8228CC", Offset = "0x8228CC")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cache3;

	[Token(Token = "0x4000A29")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8228DC", Offset = "0x8228DC")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cache4;

	[Token(Token = "0x4000A2A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8228EC", Offset = "0x8228EC")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cache5;

	[Token(Token = "0x4000A2B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8228FC", Offset = "0x8228FC")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cache6;

	[Token(Token = "0x4000A2C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82290C", Offset = "0x82290C")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cache7;

	[Token(Token = "0x4000A2D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82291C", Offset = "0x82291C")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cache8;

	[Token(Token = "0x4000A2E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82292C", Offset = "0x82292C")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cache9;

	[Token(Token = "0x4000A2F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82293C", Offset = "0x82293C")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cacheA;

	[Token(Token = "0x4000A30")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82294C", Offset = "0x82294C")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cacheB;

	[Token(Token = "0x4000A31")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82295C", Offset = "0x82295C")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cacheC;

	[Token(Token = "0x4000A32")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82296C", Offset = "0x82296C")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cacheD;

	[Token(Token = "0x4000A33")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82297C", Offset = "0x82297C")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cacheE;

	[Token(Token = "0x4000A34")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82298C", Offset = "0x82298C")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cacheF;

	[Token(Token = "0x4000A35")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x90")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82299C", Offset = "0x82299C")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cache10;

	[Token(Token = "0x4000A36")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x98")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8229AC", Offset = "0x8229AC")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cache11;

	[Token(Token = "0x4000A37")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8229BC", Offset = "0x8229BC")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cache12;

	[Token(Token = "0x4000A38")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8229CC", Offset = "0x8229CC")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cache13;

	[Token(Token = "0x4000A39")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8229DC", Offset = "0x8229DC")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cache14;

	[Token(Token = "0x4000A3A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8229EC", Offset = "0x8229EC")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cache15;

	[Token(Token = "0x4000A3B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8229FC", Offset = "0x8229FC")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cache16;

	[Token(Token = "0x4000A3C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x822A0C", Offset = "0x822A0C")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cache17;

	[Token(Token = "0x4000A3D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x822A1C", Offset = "0x822A1C")]
	private static Func<SerializedParent> _003C_003Ef__mg_0024cache18;

	[Token(Token = "0x170000F7")]
	public bool Loaded
	{
		[Token(Token = "0x6000A74")]
		[Address(RVA = "0xA376D0", Offset = "0xA376D0", VA = "0xA376D0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000A75")]
		[Address(RVA = "0xA376D8", Offset = "0xA376D8", VA = "0xA376D8")]
		set
		{
		}
	}

	[Token(Token = "0x170000F8")]
	[field: Token(Token = "0x4000A22")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x79")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x822850", Offset = "0x822850")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x822850", Offset = "0x822850")]
	public bool PauseSaveActive
	{
		[Token(Token = "0x6000A76")]
		[Address(RVA = "0xA3775C", Offset = "0xA3775C", VA = "0xA3775C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x822A2C", Offset = "0x822A2C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000A77")]
		[Address(RVA = "0xA37764", Offset = "0xA37764", VA = "0xA37764")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x822A3C", Offset = "0x822A3C")]
		set
		{
		}
	}

	[Token(Token = "0x14000065")]
	public event Action OnLoadedStateChange
	{
		[Token(Token = "0x6000A72")]
		[Address(RVA = "0xA37500", Offset = "0xA37500", VA = "0xA37500")]
		add
		{
		}
		[Token(Token = "0x6000A73")]
		[Address(RVA = "0xA375E8", Offset = "0xA375E8", VA = "0xA375E8")]
		remove
		{
		}
	}

	[Token(Token = "0x6000A71")]
	[Address(RVA = "0xA3639C", Offset = "0xA3639C", VA = "0xA3639C")]
	public SaveGameManager()
	{
	}

	[Token(Token = "0x6000A78")]
	[Address(RVA = "0xA37770", Offset = "0xA37770", VA = "0xA37770")]
	public bool IsSerializationReady()
	{
		return default;
	}

	[Token(Token = "0x6000A79")]
	[Address(RVA = "0xA377D8", Offset = "0xA377D8", VA = "0xA377D8", Slot = "5")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6000A7A")]
	[Address(RVA = "0xA37ADC", Offset = "0xA37ADC", VA = "0xA37ADC", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6000A7B")]
	[Address(RVA = "0xA37C20", Offset = "0xA37C20", VA = "0xA37C20", Slot = "7")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6000A7C")]
	[Address(RVA = "0xA37C70", Offset = "0xA37C70", VA = "0xA37C70")]
	private string GetSerializedDataPath(Type serializedType)
	{
		return null;
	}

	[Token(Token = "0x6000A7D")]
	[Address(RVA = "0xA37CF8", Offset = "0xA37CF8", VA = "0xA37CF8")]
	private string GetSerializedSocialDataPath(Type serializedType)
	{
		return null;
	}

	[Token(Token = "0x6000A7E")]
	[Address(RVA = "0xA37DA0", Offset = "0xA37DA0", VA = "0xA37DA0")]
	private string GetSerializedGuestDataPath(Type serializedType)
	{
		return null;
	}

	[Token(Token = "0x6000A7F")]
	[Address(RVA = "0xA37E4C", Offset = "0xA37E4C", VA = "0xA37E4C")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000A80")]
	[Address(RVA = "0xA37E80", Offset = "0xA37E80", VA = "0xA37E80")]
	[DebuggerHidden]
	private IEnumerator AddListener()
	{
		return null;
	}

	[Token(Token = "0x6000A81")]
	[Address(RVA = "0xA37EEC", Offset = "0xA37EEC", VA = "0xA37EEC")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000A82")]
	[Address(RVA = "0xA37EF0", Offset = "0xA37EF0", VA = "0xA37EF0")]
	public void DeleteGuestSave()
	{
	}

	[Token(Token = "0x6000A83")]
	[Address(RVA = "0xA38048", Offset = "0xA38048", VA = "0xA38048")]
	public void DeleteSave()
	{
	}

	[Token(Token = "0x6000A84")]
	[Address(RVA = "0xA384D4", Offset = "0xA384D4", VA = "0xA384D4")]
	public bool SaveExists(Type serializedType)
	{
		return default;
	}

	[Token(Token = "0x6000A85")]
	[Address(RVA = "0xA384F4", Offset = "0xA384F4", VA = "0xA384F4")]
	public bool SaveExists()
	{
		return default;
	}

	[Token(Token = "0x6000A86")]
	[Address(RVA = "0xA38648", Offset = "0xA38648", VA = "0xA38648")]
	public void SaveGame([Optional] Action<bool, RequestErrorCode> onCloudSaveComplete, bool shouldSaveLocally = true)
	{
	}

	[Token(Token = "0x6000A87")]
	[Address(RVA = "0xA38738", Offset = "0xA38738", VA = "0xA38738")]
	public void SaveGameLocally(bool force = false)
	{
	}

	[Token(Token = "0x6000A88")]
	[Address(RVA = "0xA3879C", Offset = "0xA3879C", VA = "0xA3879C")]
	private void SaveGameLocallyNow()
	{
	}

	[Token(Token = "0x6000A89")]
	[Address(RVA = "0xA389CC", Offset = "0xA389CC", VA = "0xA389CC")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6000A8A")]
	[Address(RVA = "0xA38790", Offset = "0xA38790", VA = "0xA38790")]
	private void DisableAutoCloudSave()
	{
	}

	[Token(Token = "0x6000A8B")]
	[Address(RVA = "0xA38AE8", Offset = "0xA38AE8", VA = "0xA38AE8")]
	private void SetNextCloudSaveTime()
	{
	}

	[Token(Token = "0x6000A8C")]
	[Address(RVA = "0xA38B20", Offset = "0xA38B20", VA = "0xA38B20")]
	public void TriggerCloudSaveNextLateUpdate()
	{
	}

	[Token(Token = "0x6000A8D")]
	[Address(RVA = "0xA38B28", Offset = "0xA38B28", VA = "0xA38B28")]
	private SerializedParent SaveData(Type type)
	{
		return null;
	}

	[Token(Token = "0x6000A8E")]
	[Address(RVA = "0xA38BB4", Offset = "0xA38BB4", VA = "0xA38BB4")]
	public string SaveToJson(SerializedParent dataToSave, Type t)
	{
		return null;
	}

	[Token(Token = "0x6000A8F")]
	[Address(RVA = "0xA388C8", Offset = "0xA388C8", VA = "0xA388C8")]
	public bool SaveToFile(Type t, bool isCloudDirty = true)
	{
		return default;
	}

	[Token(Token = "0x6000A90")]
	[Address(RVA = "0xA38C8C", Offset = "0xA38C8C", VA = "0xA38C8C")]
	private void SaveObjectToFile(string path, SerializedParent serializedObject, bool isCloudDirty)
	{
	}

	[Token(Token = "0x6000A91")]
	[Address(RVA = "0xA38264", Offset = "0xA38264", VA = "0xA38264")]
	public void LoadGame()
	{
	}

	[Token(Token = "0x6000A92")]
	[Address(RVA = "0xA39210", Offset = "0xA39210", VA = "0xA39210")]
	[DebuggerHidden]
	private IEnumerator BackToWorldOnSaveLoaded()
	{
		return null;
	}

	[Token(Token = "0x6000A93")]
	[Address(RVA = "0xA3926C", Offset = "0xA3926C", VA = "0xA3926C")]
	public void LoadFromJsonToSerializeData(string jsonData, Type t)
	{
	}

	[Token(Token = "0x6000A94")]
	[Address(RVA = "0xA39304", Offset = "0xA39304", VA = "0xA39304")]
	public SerializedParent LoadFromJson(string jsonData, ref SerializedParent objectToLoad, Type t)
	{
		return null;
	}

	[Token(Token = "0x6000A95")]
	[Address(RVA = "0xA390D4", Offset = "0xA390D4", VA = "0xA390D4")]
	private SerializedParent LoadFromFile(Type t)
	{
		return null;
	}

	[Token(Token = "0x6000A96")]
	[Address(RVA = "0xA394AC", Offset = "0xA394AC", VA = "0xA394AC")]
	public static string GZipDecompress(string jsonData)
	{
		return null;
	}

	[Token(Token = "0x6000A97")]
	[Address(RVA = "0xA38DE8", Offset = "0xA38DE8", VA = "0xA38DE8")]
	public static string GZipCompress(string jsonData)
	{
		return null;
	}

	[Token(Token = "0x6000A98")]
	[Address(RVA = "0xA398CC", Offset = "0xA398CC", VA = "0xA398CC")]
	private void OnApplicationPause(bool paused)
	{
	}

	[Token(Token = "0x6000A99")]
	[Address(RVA = "0xA39A78", Offset = "0xA39A78", VA = "0xA39A78")]
	private void SaveOnReboot(bool success, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x6000A9A")]
	[Address(RVA = "0xA39AE8", Offset = "0xA39AE8", VA = "0xA39AE8")]
	public void PrepareDestroy()
	{
	}

	[Token(Token = "0x6000A9B")]
	[Address(RVA = "0xA39C74", Offset = "0xA39C74", VA = "0xA39C74", Slot = "6")]
	[GameObjectUtils.IgnoreWebGLWarning]
	protected override void OnApplicationQuit()
	{
	}

	[Token(Token = "0x6000A9D")]
	[Address(RVA = "0xA39E28", Offset = "0xA39E28", VA = "0xA39E28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x822A7C", Offset = "0x822A7C")]
	private static void _003COnApplicationPause_003Em__0(bool success, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x6000A9E")]
	[Address(RVA = "0xA39E40", Offset = "0xA39E40", VA = "0xA39E40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x822A8C", Offset = "0x822A8C")]
	private void _003CPrepareDestroy_003Em__1(bool success, RequestErrorCode errorCode)
	{
	}
}
