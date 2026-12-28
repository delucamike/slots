using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002BD")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x82E324", Offset = "0x82E324")]
public class RandomFeatureHandler : MonoBehaviour, IStartSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000BF3")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E3D0", Offset = "0x82E3D0")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003BF8")]
		[FieldOffset(Offset = "0x10")]
		internal SpinController _003CspinController_003E__0;

		[Token(Token = "0x4003BF9")]
		[FieldOffset(Offset = "0x18")]
		internal SlotMachine _003CslotMachine_003E__0;

		[Token(Token = "0x4003BFA")]
		[FieldOffset(Offset = "0x20")]
		internal Pick _003CfeatureActivationTriggerResult_003E__0;

		[Token(Token = "0x4003BFB")]
		[FieldOffset(Offset = "0x28")]
		internal string _003CfeatureActivationValue_003E__0;

		[Token(Token = "0x4003BFC")]
		[FieldOffset(Offset = "0x30")]
		internal RandomFeatureHandler _0024this;

		[Token(Token = "0x4003BFD")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003BFE")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003BFF")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000AF3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600503B")]
			[Address(RVA = "0x99E2C4", Offset = "0x99E2C4", VA = "0x99E2C4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AF4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600503C")]
			[Address(RVA = "0x99E2CC", Offset = "0x99E2CC", VA = "0x99E2CC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005039")]
		[Address(RVA = "0x99E06C", Offset = "0x99E06C", VA = "0x99E06C")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600503A")]
		[Address(RVA = "0x99E07C", Offset = "0x99E07C", VA = "0x99E07C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600503D")]
		[Address(RVA = "0x99E2D4", Offset = "0x99E2D4", VA = "0x99E2D4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600503E")]
		[Address(RVA = "0x99E2E8", Offset = "0x99E2E8", VA = "0x99E2E8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001075")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82E388", Offset = "0x82E388")]
	public string FeaturePaytableTriggerName;

	[Token(Token = "0x4001076")]
	[FieldOffset(Offset = "0x20")]
	public MonoBehaviour FeatureComponentToActivate;

	[Token(Token = "0x4001077")]
	[FieldOffset(Offset = "0x28")]
	public string ValidPickValueName;

	[Token(Token = "0x60010F2")]
	[Address(RVA = "0x99DFA8", Offset = "0x99DFA8", VA = "0x99DFA8")]
	public RandomFeatureHandler()
	{
	}

	[Token(Token = "0x60010F3")]
	[Address(RVA = "0x99E000", Offset = "0x99E000", VA = "0x99E000", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x60010F4")]
	[Address(RVA = "0x99E074", Offset = "0x99E074", VA = "0x99E074", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
