using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;

[Token(Token = "0x20001A7")]
public class UIReferencesLoader
{
	[Token(Token = "0x2000AF5")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8213D4", Offset = "0x8213D4")]
	private sealed class _003CWaitUntilUIReferencesAreLoaded_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400365D")]
		[FieldOffset(Offset = "0x10")]
		internal string sceneId;

		[Token(Token = "0x400365E")]
		[FieldOffset(Offset = "0x18")]
		internal bool isSlot;

		[Token(Token = "0x400365F")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003660")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003661")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000987")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B51")]
			[Address(RVA = "0x8E3C68", Offset = "0x8E3C68", VA = "0x8E3C68", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000988")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B52")]
			[Address(RVA = "0x8E3C70", Offset = "0x8E3C70", VA = "0x8E3C70", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B4F")]
		[Address(RVA = "0x8E2C84", Offset = "0x8E2C84", VA = "0x8E2C84")]
		[DebuggerHidden]
		public _003CWaitUntilUIReferencesAreLoaded_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004B50")]
		[Address(RVA = "0x8E3A64", Offset = "0x8E3A64", VA = "0x8E3A64", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B53")]
		[Address(RVA = "0x8E3C78", Offset = "0x8E3C78", VA = "0x8E3C78", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B54")]
		[Address(RVA = "0x8E3C8C", Offset = "0x8E3C8C", VA = "0x8E3C8C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000AF6")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821434", Offset = "0x821434")]
	private sealed class _003CWaitUntilOptionalUIReferencesAreLoaded_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003662")]
		[FieldOffset(Offset = "0x10")]
		internal string sceneId;

		[Token(Token = "0x4003663")]
		[FieldOffset(Offset = "0x18")]
		internal bool isSlot;

		[Token(Token = "0x4003664")]
		[FieldOffset(Offset = "0x20")]
		internal SoftPanelInfos _003CsoftPanelInfos_003E__0;

		[Token(Token = "0x4003665")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003666")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003667")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000989")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B57")]
			[Address(RVA = "0x8E39DC", Offset = "0x8E39DC", VA = "0x8E39DC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700098A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B58")]
			[Address(RVA = "0x8E39E4", Offset = "0x8E39E4", VA = "0x8E39E4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B55")]
		[Address(RVA = "0x8E2D1C", Offset = "0x8E2D1C", VA = "0x8E2D1C")]
		[DebuggerHidden]
		public _003CWaitUntilOptionalUIReferencesAreLoaded_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004B56")]
		[Address(RVA = "0x8E3770", Offset = "0x8E3770", VA = "0x8E3770", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B59")]
		[Address(RVA = "0x8E39EC", Offset = "0x8E39EC", VA = "0x8E39EC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B5A")]
		[Address(RVA = "0x8E3A00", Offset = "0x8E3A00", VA = "0x8E3A00", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000AF7")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821494", Offset = "0x821494")]
	private sealed class _003CLoadUIReferences_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003668")]
		[FieldOffset(Offset = "0x10")]
		internal string sceneId;

		[Token(Token = "0x4003669")]
		[FieldOffset(Offset = "0x18")]
		internal bool isSlot;

		[Token(Token = "0x400366A")]
		[FieldOffset(Offset = "0x20")]
		internal List<SoftPanelInfos> _003CsoftPanelInfos_003E__0;

		[Token(Token = "0x400366B")]
		[FieldOffset(Offset = "0x28")]
		internal List<SoftPanelInfos>.Enumerator _0024locvar0;

		[Token(Token = "0x400366C")]
		[FieldOffset(Offset = "0x40")]
		internal SoftPanelInfos _003Creference_003E__1;

		[Token(Token = "0x400366D")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x400366E")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x400366F")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x1700098B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B5D")]
			[Address(RVA = "0x8E3684", Offset = "0x8E3684", VA = "0x8E3684", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700098C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B5E")]
			[Address(RVA = "0x8E368C", Offset = "0x8E368C", VA = "0x8E368C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B5B")]
		[Address(RVA = "0x8E2DB4", Offset = "0x8E2DB4", VA = "0x8E2DB4")]
		[DebuggerHidden]
		public _003CLoadUIReferences_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004B5C")]
		[Address(RVA = "0x8E33FC", Offset = "0x8E33FC", VA = "0x8E33FC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B5F")]
		[Address(RVA = "0x8E3694", Offset = "0x8E3694", VA = "0x8E3694", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B60")]
		[Address(RVA = "0x8E370C", Offset = "0x8E370C", VA = "0x8E370C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40007E9")]
	[FieldOffset(Offset = "0x0")]
	public static Debug.ToggleLogStyle UIReferencesLoaderLog;

	[Token(Token = "0x40007EA")]
	[FieldOffset(Offset = "0x8")]
	private static Dictionary<string, List<SoftPanelInfos>> _sCachedSoftPanelInfos;

	[Token(Token = "0x40007EB")]
	[FieldOffset(Offset = "0x10")]
	private static SlotDatabase _slotDB;

	[Token(Token = "0x60008DE")]
	[Address(RVA = "0x8E2BEC", Offset = "0x8E2BEC", VA = "0x8E2BEC")]
	public UIReferencesLoader()
	{
	}

	[Token(Token = "0x60008DF")]
	[Address(RVA = "0x8E2BF4", Offset = "0x8E2BF4", VA = "0x8E2BF4")]
	[DebuggerHidden]
	public static IEnumerator WaitUntilUIReferencesAreLoaded(string sceneId, bool isSlot)
	{
		return null;
	}

	[Token(Token = "0x60008E0")]
	[Address(RVA = "0x8E2C8C", Offset = "0x8E2C8C", VA = "0x8E2C8C")]
	[DebuggerHidden]
	public static IEnumerator WaitUntilOptionalUIReferencesAreLoaded(string sceneId, bool isSlot)
	{
		return null;
	}

	[Token(Token = "0x60008E1")]
	[Address(RVA = "0x8E2D24", Offset = "0x8E2D24", VA = "0x8E2D24")]
	[DebuggerHidden]
	private static IEnumerator LoadUIReferences(string sceneId, bool isSlot)
	{
		return null;
	}

	[Token(Token = "0x60008E2")]
	[Address(RVA = "0x8E2DBC", Offset = "0x8E2DBC", VA = "0x8E2DBC")]
	public static void UnloadUIReferences(string sceneId)
	{
	}

	[Token(Token = "0x60008E3")]
	[Address(RVA = "0x8E2FE8", Offset = "0x8E2FE8", VA = "0x8E2FE8")]
	private static List<SoftPanelInfos> GetSoftPanelInfos(string sceneId, bool isSlot)
	{
		return null;
	}

	[Token(Token = "0x60008E4")]
	[Address(RVA = "0x8E321C", Offset = "0x8E321C", VA = "0x8E321C")]
	private static SoftPanelInfos GetOptionalSoftPanelInfos(string sceneId, bool isSlot)
	{
		return null;
	}
}
