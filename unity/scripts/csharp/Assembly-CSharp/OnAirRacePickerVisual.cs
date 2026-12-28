using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x20002AD")]
public class OnAirRacePickerVisual : BaseRacePickerVisual
{
	[Serializable]
	[Token(Token = "0x20002AE")]
	private enum CurveType
	{
		[Token(Token = "0x4001018")]
		NoBack,
		[Token(Token = "0x4001019")]
		WithBack,
		[Token(Token = "0x400101A")]
		Limited
	}

	[Token(Token = "0x2000BE4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82D8D4", Offset = "0x82D8D4")]
	private sealed class _003CAnimateRace_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003B93")]
		[FieldOffset(Offset = "0x10")]
		internal List<long> results;

		[Token(Token = "0x4003B94")]
		[FieldOffset(Offset = "0x18")]
		internal long _003CmaxResult_003E__0;

		[Token(Token = "0x4003B95")]
		[FieldOffset(Offset = "0x20")]
		internal float _003Cprogress_003E__0;

		[Token(Token = "0x4003B96")]
		[FieldOffset(Offset = "0x24")]
		internal float _003CpreviousRatio_003E__0;

		[Token(Token = "0x4003B97")]
		[FieldOffset(Offset = "0x28")]
		internal float _003Cratio_003E__0;

		[Token(Token = "0x4003B98")]
		[FieldOffset(Offset = "0x30")]
		internal OnAirRacePickerVisual _0024this;

		[Token(Token = "0x4003B99")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003B9A")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003B9B")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000ADB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004FEA")]
			[Address(RVA = "0x185D9E8", Offset = "0x185D9E8", VA = "0x185D9E8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000ADC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004FEB")]
			[Address(RVA = "0x185D9F0", Offset = "0x185D9F0", VA = "0x185D9F0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004FE8")]
		[Address(RVA = "0x185CCB0", Offset = "0x185CCB0", VA = "0x185CCB0")]
		[DebuggerHidden]
		public _003CAnimateRace_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004FE9")]
		[Address(RVA = "0x185D768", Offset = "0x185D768", VA = "0x185D768", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004FEC")]
		[Address(RVA = "0x185D9F8", Offset = "0x185D9F8", VA = "0x185D9F8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004FED")]
		[Address(RVA = "0x185DA0C", Offset = "0x185DA0C", VA = "0x185DA0C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001008")]
	[FieldOffset(Offset = "0x18")]
	public UnityEvent OnRaceReset;

	[Token(Token = "0x4001009")]
	[FieldOffset(Offset = "0x20")]
	public UnityEvent OnRaceStart;

	[Token(Token = "0x400100A")]
	[FieldOffset(Offset = "0x28")]
	public List<RectTransform> MovingElements;

	[Token(Token = "0x400100B")]
	[FieldOffset(Offset = "0x30")]
	public List<Image> Fillers;

	[Token(Token = "0x400100C")]
	[FieldOffset(Offset = "0x38")]
	public List<RectTransform> Starts;

	[Token(Token = "0x400100D")]
	[FieldOffset(Offset = "0x40")]
	public List<RectTransform> Ends;

	[Token(Token = "0x400100E")]
	[FieldOffset(Offset = "0x48")]
	public List<Text> AmountDisplays;

	[Token(Token = "0x400100F")]
	[FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82D82C", Offset = "0x82D82C")]
	public float Duration;

	[Token(Token = "0x4001010")]
	[FieldOffset(Offset = "0x54")]
	[SerializeField]
	private int _minNumberOfKeys;

	[Token(Token = "0x4001011")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private int _maxNumberOfKeys;

	[Token(Token = "0x4001012")]
	[FieldOffset(Offset = "0x5C")]
	[SerializeField]
	private CurveType _curveType;

	[Token(Token = "0x4001013")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private bool _isLevelSpeed;

	[Token(Token = "0x4001014")]
	[FieldOffset(Offset = "0x61")]
	[SerializeField]
	private bool _allLevelsGoToTop;

	[Token(Token = "0x4001015")]
	[FieldOffset(Offset = "0x62")]
	[SerializeField]
	private bool _doesTravelingTimeDependOnValue;

	[Token(Token = "0x4001016")]
	[FieldOffset(Offset = "0x68")]
	private List<AnimationCurve> _progressCurves;

	[Token(Token = "0x60010B3")]
	[Address(RVA = "0x185C99C", Offset = "0x185C99C", VA = "0x185C99C")]
	public OnAirRacePickerVisual()
	{
	}

	[Token(Token = "0x60010B4")]
	[Address(RVA = "0x185CA20", Offset = "0x185CA20", VA = "0x185CA20", Slot = "5")]
	public override void ResetVisuals()
	{
	}

	[Token(Token = "0x60010B5")]
	[Address(RVA = "0x185CC24", Offset = "0x185CC24", VA = "0x185CC24", Slot = "4")]
	[DebuggerHidden]
	public override IEnumerator AnimateRace(List<long> results)
	{
		return null;
	}

	[Token(Token = "0x60010B6")]
	[Address(RVA = "0x185CCB8", Offset = "0x185CCB8", VA = "0x185CCB8")]
	private void SetRaceToRatio(float ratio, float previousRatio, List<long> results, long maxResult)
	{
	}

	[Token(Token = "0x60010B7")]
	[Address(RVA = "0x185D1DC", Offset = "0x185D1DC", VA = "0x185D1DC")]
	private void GenerateCurveWithGoingBack(List<long> results)
	{
	}

	[Token(Token = "0x60010B8")]
	[Address(RVA = "0x185D3CC", Offset = "0x185D3CC", VA = "0x185D3CC")]
	private void GenerateCurveWithoutGoingBack(List<long> results)
	{
	}

	[Token(Token = "0x60010B9")]
	[Address(RVA = "0x185D570", Offset = "0x185D570", VA = "0x185D570")]
	private void GenerateCurveWithLimitedMovement(List<long> results)
	{
	}
}
