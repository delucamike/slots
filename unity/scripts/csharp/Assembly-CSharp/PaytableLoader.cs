using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr.ResourceManager;
using Il2CppDummyDll;

[Token(Token = "0x2000196")]
public class PaytableLoader
{
	[Token(Token = "0x2000AE6")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8207B8", Offset = "0x8207B8")]
	private sealed class _003CWaitUntilPaytablesAreLoaded_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003605")]
		[FieldOffset(Offset = "0x10")]
		internal string sceneId;

		[Token(Token = "0x4003606")]
		[FieldOffset(Offset = "0x18")]
		internal SlotDatabase _003CslotDB_003E__0;

		[Token(Token = "0x4003607")]
		[FieldOffset(Offset = "0x20")]
		internal SoftReference _003CpaytablesRef_003E__0;

		[Token(Token = "0x4003608")]
		[FieldOffset(Offset = "0x28")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__0;

		[Token(Token = "0x4003609")]
		[FieldOffset(Offset = "0x30")]
		internal DynamicPaytablesAsset _003Cpaytables_003E__0;

		[Token(Token = "0x400360A")]
		[FieldOffset(Offset = "0x38")]
		internal int _003CmaxPaytables_003E__0;

		[Token(Token = "0x400360B")]
		[FieldOffset(Offset = "0x3C")]
		internal int _003Ci_003E__1;

		[Token(Token = "0x400360C")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x400360D")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x400360E")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000973")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B0B")]
			[Address(RVA = "0x186DED4", Offset = "0x186DED4", VA = "0x186DED4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000974")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B0C")]
			[Address(RVA = "0x186DEDC", Offset = "0x186DEDC", VA = "0x186DEDC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B09")]
		[Address(RVA = "0x186D924", Offset = "0x186D924", VA = "0x186D924")]
		[DebuggerHidden]
		public _003CWaitUntilPaytablesAreLoaded_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004B0A")]
		[Address(RVA = "0x186DA68", Offset = "0x186DA68", VA = "0x186DA68", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B0D")]
		[Address(RVA = "0x186DEE4", Offset = "0x186DEE4", VA = "0x186DEE4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B0E")]
		[Address(RVA = "0x186DEF8", Offset = "0x186DEF8", VA = "0x186DEF8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000769")]
	[FieldOffset(Offset = "0x0")]
	private static PaytableAsset[] _sPaytables;

	[Token(Token = "0x400076A")]
	[FieldOffset(Offset = "0x8")]
	private static string _sCurrentSceneId;

	[Token(Token = "0x170000D5")]
	public static int PaytableCount
	{
		[Token(Token = "0x600084D")]
		[Address(RVA = "0x186D9B8", Offset = "0x186D9B8", VA = "0x186D9B8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600084A")]
	[Address(RVA = "0x186D8B0", Offset = "0x186D8B0", VA = "0x186D8B0")]
	public PaytableLoader()
	{
	}

	[Token(Token = "0x600084B")]
	[Address(RVA = "0x186D8B8", Offset = "0x186D8B8", VA = "0x186D8B8")]
	[DebuggerHidden]
	public static IEnumerator WaitUntilPaytablesAreLoaded(string sceneId)
	{
		return null;
	}

	[Token(Token = "0x600084C")]
	[Address(RVA = "0x186D92C", Offset = "0x186D92C", VA = "0x186D92C")]
	public static PaytableAsset GetTypedPaytable(DynamicRTPInfos.Type type)
	{
		return null;
	}

	[Token(Token = "0x600084E")]
	[Address(RVA = "0x186DA18", Offset = "0x186DA18", VA = "0x186DA18")]
	public static void UnloadPaytables()
	{
	}
}
