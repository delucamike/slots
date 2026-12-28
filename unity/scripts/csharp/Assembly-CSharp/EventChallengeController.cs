using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Bhvr;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000075")]
public class EventChallengeController : ChallengeController
{
	[Token(Token = "0x2000A8D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C914", Offset = "0x81C914")]
	private sealed class _003CLoadResourcesAndPopulateList_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003496")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__1;

		[Token(Token = "0x4003497")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal EventChallengeController _0024this;

		[Token(Token = "0x4003498")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003499")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400349A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x1700091B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600499A")]
			[Address(RVA = "0x93A374", Offset = "0x93A374", VA = "0x93A374", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700091C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600499B")]
			[Address(RVA = "0x93A37C", Offset = "0x93A37C", VA = "0x93A37C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004998")]
		[Address(RVA = "0x93A01C", Offset = "0x93A01C", VA = "0x93A01C")]
		[DebuggerHidden]
		public _003CLoadResourcesAndPopulateList_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004999")]
		[Address(RVA = "0x93A0D8", Offset = "0x93A0D8", VA = "0x93A0D8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600499C")]
		[Address(RVA = "0x93A384", Offset = "0x93A384", VA = "0x93A384", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600499D")]
		[Address(RVA = "0x93A398", Offset = "0x93A398", VA = "0x93A398", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000309")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x81C8A0", Offset = "0x81C8A0")]
	public SoftReference EventLinePrefab;

	[Token(Token = "0x400030A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private SimpleRoutine _routine;

	[Token(Token = "0x400030B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private List<Challenge> _challenges;

	[Token(Token = "0x400030C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private GameObject _prefab;

	[Token(Token = "0x400030D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	public Action<ChallengeLine> OnLoadScene;

	[Token(Token = "0x6000442")]
	[Address(RVA = "0x939E80", Offset = "0x939E80", VA = "0x939E80")]
	public EventChallengeController()
	{
	}

	[Token(Token = "0x6000443")]
	[Address(RVA = "0x939EE8", Offset = "0x939EE8", VA = "0x939EE8")]
	public void Populate(List<Challenge> challenges)
	{
	}

	[Token(Token = "0x6000444")]
	[Address(RVA = "0x939FEC", Offset = "0x939FEC", VA = "0x939FEC")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000445")]
	[Address(RVA = "0x939F80", Offset = "0x939F80", VA = "0x939F80")]
	[DebuggerHidden]
	private IEnumerator LoadResourcesAndPopulateList()
	{
		return null;
	}

	[Token(Token = "0x6000446")]
	[Address(RVA = "0x93A024", Offset = "0x93A024", VA = "0x93A024")]
	private void PopulateChallengesList(IEnumerable<Challenge> challenges, GameObject challengePrefab, Transform parent, [Optional] Action<ChallengeLine> onChallengeAdded, [Optional] Action<ChallengeLine> onLoadScene)
	{
	}
}
