using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200013D")]
public class PaytableSwitcher : MonoBehaviour
{
	[Token(Token = "0x2000AA0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E4EC", Offset = "0x81E4EC")]
	private sealed class _003CStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40034C4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal PaytableSwitcher _0024this;

		[Token(Token = "0x40034C5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40034C6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40034C7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000925")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60049D3")]
			[Address(RVA = "0x186E630", Offset = "0x186E630", VA = "0x186E630", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000926")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60049D4")]
			[Address(RVA = "0x186E638", Offset = "0x186E638", VA = "0x186E638", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60049D1")]
		[Address(RVA = "0x186E038", Offset = "0x186E038", VA = "0x186E038")]
		[DebuggerHidden]
		public _003CStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60049D2")]
		[Address(RVA = "0x186E4C0", Offset = "0x186E4C0", VA = "0x186E4C0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60049D5")]
		[Address(RVA = "0x186E640", Offset = "0x186E640", VA = "0x186E640", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60049D6")]
		[Address(RVA = "0x186E654", Offset = "0x186E654", VA = "0x186E654", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000AA1")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E54C", Offset = "0x81E54C")]
	private sealed class _003CUpdatePaytableAsset_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40034C8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal PaytableSwitcher _0024this;

		[Token(Token = "0x40034C9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40034CA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40034CB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000927")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60049D9")]
			[Address(RVA = "0x186E828", Offset = "0x186E828", VA = "0x186E828", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000928")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60049DA")]
			[Address(RVA = "0x186E830", Offset = "0x186E830", VA = "0x186E830", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60049D7")]
		[Address(RVA = "0x186E200", Offset = "0x186E200", VA = "0x186E200")]
		[DebuggerHidden]
		public _003CUpdatePaytableAsset_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60049D8")]
		[Address(RVA = "0x186E6B8", Offset = "0x186E6B8", VA = "0x186E6B8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60049DB")]
		[Address(RVA = "0x186E838", Offset = "0x186E838", VA = "0x186E838", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60049DC")]
		[Address(RVA = "0x186E83C", Offset = "0x186E83C", VA = "0x186E83C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000573")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	public bool AutoPrepare;

	[Token(Token = "0x4000574")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private DynamicRTPProvider _paytableProvider;

	[Token(Token = "0x4000575")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private DynamicRTPInfos.Type _currentPaytableType;

	[Token(Token = "0x4000576")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private DynamicRTPProvider.SlotMachineParameters _slotMachineParameters;

	[Token(Token = "0x4000577")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private bool _parametersInitiated;

	[Token(Token = "0x4000578")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private string _sceneId;

	[Token(Token = "0x4000579")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	private string _metaFeatureType;

	[Token(Token = "0x400057A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x600061E")]
	[Address(RVA = "0x186DF5C", Offset = "0x186DF5C", VA = "0x186DF5C")]
	public PaytableSwitcher()
	{
	}

	[Token(Token = "0x600061F")]
	[Address(RVA = "0x186DF74", Offset = "0x186DF74", VA = "0x186DF74")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000620")]
	[Address(RVA = "0x186DFCC", Offset = "0x186DFCC", VA = "0x186DFCC")]
	[DebuggerHidden]
	private IEnumerator Start()
	{
		return null;
	}

	[Token(Token = "0x6000621")]
	[Address(RVA = "0x186E040", Offset = "0x186E040", VA = "0x186E040")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000622")]
	[Address(RVA = "0x186E194", Offset = "0x186E194", VA = "0x186E194")]
	[DebuggerHidden]
	private IEnumerator UpdatePaytableAsset([Optional] SpinSequenceOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000623")]
	[Address(RVA = "0x186E208", Offset = "0x186E208", VA = "0x186E208")]
	public DynamicRTPInfos.Type GetTypedPaytable([Optional] string metaFeatureType)
	{
		return default;
	}

	[Token(Token = "0x6000624")]
	[Address(RVA = "0x186E2FC", Offset = "0x186E2FC", VA = "0x186E2FC")]
	public void PrepareParameters([Optional] string sceneId)
	{
	}

	[Token(Token = "0x6000625")]
	[Address(RVA = "0x186E494", Offset = "0x186E494", VA = "0x186E494")]
	private void InitSlotMachineParameters(string sceneId)
	{
	}
}
