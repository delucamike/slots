using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000081")]
public class DatabaseManager : ManagerSingleton<DatabaseManager>, IManagerAsyncLoad
{
	[Token(Token = "0x2000A8F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81CCFC", Offset = "0x81CCFC")]
	private sealed class _003CLoadAsync_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400349F")]
		[FieldOffset(Offset = "0x10")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__1;

		[Token(Token = "0x40034A0")]
		[FieldOffset(Offset = "0x18")]
		internal IEnumerator[] _003CloadAllDatabases_003E__0;

		[Token(Token = "0x40034A1")]
		[FieldOffset(Offset = "0x20")]
		internal DatabaseManager _0024this;

		[Token(Token = "0x40034A2")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40034A3")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40034A4")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x1700091F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60049A6")]
			[Address(RVA = "0x9574C0", Offset = "0x9574C0", VA = "0x9574C0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000920")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60049A7")]
			[Address(RVA = "0x9574C8", Offset = "0x9574C8", VA = "0x9574C8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60049A4")]
		[Address(RVA = "0x956F24", Offset = "0x956F24", VA = "0x956F24")]
		[DebuggerHidden]
		public _003CLoadAsync_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60049A5")]
		[Address(RVA = "0x9571E0", Offset = "0x9571E0", VA = "0x9571E0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60049A8")]
		[Address(RVA = "0x9574D0", Offset = "0x9574D0", VA = "0x9574D0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60049A9")]
		[Address(RVA = "0x9574E4", Offset = "0x9574E4", VA = "0x9574E4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000A90")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81CD5C", Offset = "0x81CD5C")]
	private sealed class _003CLoadDatabaseReference_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40034A5")]
		[FieldOffset(Offset = "0x10")]
		internal SoftReference referenceId;

		[Token(Token = "0x40034A6")]
		[FieldOffset(Offset = "0x18")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__0;

		[Token(Token = "0x40034A7")]
		[FieldOffset(Offset = "0x20")]
		internal BaseDatabase _003Cdatabase_003E__0;

		[Token(Token = "0x40034A8")]
		[FieldOffset(Offset = "0x28")]
		internal DatabaseManager _0024this;

		[Token(Token = "0x40034A9")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x40034AA")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x40034AB")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000921")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60049AC")]
			[Address(RVA = "0x957698", Offset = "0x957698", VA = "0x957698", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000922")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60049AD")]
			[Address(RVA = "0x9576A0", Offset = "0x9576A0", VA = "0x9576A0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60049AA")]
		[Address(RVA = "0x957134", Offset = "0x957134", VA = "0x957134")]
		[DebuggerHidden]
		public _003CLoadDatabaseReference_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60049AB")]
		[Address(RVA = "0x957548", Offset = "0x957548", VA = "0x957548", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60049AE")]
		[Address(RVA = "0x9576A8", Offset = "0x9576A8", VA = "0x9576A8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60049AF")]
		[Address(RVA = "0x9576BC", Offset = "0x9576BC", VA = "0x9576BC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000329")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x81CC04", Offset = "0x81CC04")]
	private SoftReference _slotDatabaseRef;

	[Token(Token = "0x400032A")]
	[FieldOffset(Offset = "0x20")]
	private SlotDatabase _slotDatabase;

	[Token(Token = "0x400032B")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x81CC78", Offset = "0x81CC78")]
	public List<SoftReference> DatabasesReferences;

	[Token(Token = "0x400032C")]
	[FieldOffset(Offset = "0x30")]
	private List<BaseDatabase> _databases;

	[Token(Token = "0x400032D")]
	[FieldOffset(Offset = "0x38")]
	private Dictionary<Type, BaseDatabase> _databasesByType;

	[Token(Token = "0x400032E")]
	[FieldOffset(Offset = "0x40")]
	private bool _isLoaded;

	[Token(Token = "0x17000057")]
	public SlotDatabase SlotDatabase
	{
		[Token(Token = "0x6000458")]
		[Address(RVA = "0x93F118", Offset = "0x93F118", VA = "0x93F118")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000058")]
	public bool isLoaded
	{
		[Token(Token = "0x6000459")]
		[Address(RVA = "0x956D38", Offset = "0x956D38", VA = "0x956D38")]
		get
		{
			return default;
		}
		[Token(Token = "0x600045A")]
		[Address(RVA = "0x956D40", Offset = "0x956D40", VA = "0x956D40")]
		private set
		{
		}
	}

	[Token(Token = "0x6000457")]
	[Address(RVA = "0x956C50", Offset = "0x956C50", VA = "0x956C50")]
	public DatabaseManager()
	{
	}

	[Token(Token = "0x600045B")]
	[Address(RVA = "0x956D4C", Offset = "0x956D4C", VA = "0x956D4C")]
	public void Load()
	{
	}

	[Token(Token = "0x600045C")]
	[Address(RVA = "0x956E04", Offset = "0x956E04", VA = "0x956E04")]
	public HashSet<ResourcesDefinition> GetResourcesDefinitions()
	{
		return null;
	}

	[Token(Token = "0x600045D")]
	[Address(RVA = "0x956D98", Offset = "0x956D98", VA = "0x956D98", Slot = "8")]
	[DebuggerHidden]
	public IEnumerator LoadAsync()
	{
		return null;
	}

	[Token(Token = "0x600045E")]
	[Address(RVA = "0x956F2C", Offset = "0x956F2C", VA = "0x956F2C")]
	private void InitStructures()
	{
	}

	[Token(Token = "0x600045F")]
	[Address(RVA = "0x9570A8", Offset = "0x9570A8", VA = "0x9570A8")]
	[DebuggerHidden]
	private IEnumerator LoadDatabaseReference(SoftReference referenceId)
	{
		return null;
	}

	[Token(Token = "0x6000460")]
	[Address(RVA = "0x95713C", Offset = "0x95713C", VA = "0x95713C", Slot = "9")]
	public void EditorLoad()
	{
	}

	[Token(Token = "0x6000461")]
	[Address(RVA = "0x957140", Offset = "0x957140", VA = "0x957140")]
	public ScriptableObject GetDatabase(Type type)
	{
		return null;
	}

	[Token(Token = "0x6000462")]
	public T GetDatabase<T>() where T : BaseDatabase
	{
		return null;
	}
}
