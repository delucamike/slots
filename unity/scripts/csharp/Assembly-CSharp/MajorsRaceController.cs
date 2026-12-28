using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x2000403")]
public class MajorsRaceController : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000404")]
	public class Contestant
	{
		[Token(Token = "0x2000CE6")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x839174", Offset = "0x839174")]
		private sealed class _003CWon_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x4004073")]
			[FieldOffset(Offset = "0x10")]
			internal string winningTriggerName;

			[Token(Token = "0x4004074")]
			[FieldOffset(Offset = "0x18")]
			internal Contestant _0024this;

			[Token(Token = "0x4004075")]
			[FieldOffset(Offset = "0x20")]
			internal object _0024current;

			[Token(Token = "0x4004076")]
			[FieldOffset(Offset = "0x28")]
			internal bool _0024disposing;

			[Token(Token = "0x4004077")]
			[FieldOffset(Offset = "0x2C")]
			internal int _0024PC;

			[Token(Token = "0x17000C21")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x60054A1")]
				[Address(RVA = "0x193F9B4", Offset = "0x193F9B4", VA = "0x193F9B4", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000C22")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60054A2")]
				[Address(RVA = "0x193F9BC", Offset = "0x193F9BC", VA = "0x193F9BC", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x600549F")]
			[Address(RVA = "0x193F664", Offset = "0x193F664", VA = "0x193F664")]
			[DebuggerHidden]
			public _003CWon_003Ec__Iterator0()
			{
			}

			[Token(Token = "0x60054A0")]
			[Address(RVA = "0x193F858", Offset = "0x193F858", VA = "0x193F858", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60054A3")]
			[Address(RVA = "0x193F9C4", Offset = "0x193F9C4", VA = "0x193F9C4", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x60054A4")]
			[Address(RVA = "0x193F9D8", Offset = "0x193F9D8", VA = "0x193F9D8", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x2000CE7")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8391D4", Offset = "0x8391D4")]
		private sealed class _003CMove_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x4004078")]
			[FieldOffset(Offset = "0x10")]
			internal string movingUpTriggerName;

			[Token(Token = "0x4004079")]
			[FieldOffset(Offset = "0x18")]
			internal Contestant _0024this;

			[Token(Token = "0x400407A")]
			[FieldOffset(Offset = "0x20")]
			internal object _0024current;

			[Token(Token = "0x400407B")]
			[FieldOffset(Offset = "0x28")]
			internal bool _0024disposing;

			[Token(Token = "0x400407C")]
			[FieldOffset(Offset = "0x2C")]
			internal int _0024PC;

			[Token(Token = "0x17000C23")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x60054A7")]
				[Address(RVA = "0x193F7D0", Offset = "0x193F7D0", VA = "0x193F7D0", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000C24")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60054A8")]
				[Address(RVA = "0x193F7D8", Offset = "0x193F7D8", VA = "0x193F7D8", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x60054A5")]
			[Address(RVA = "0x193F66C", Offset = "0x193F66C", VA = "0x193F66C")]
			[DebuggerHidden]
			public _003CMove_003Ec__Iterator1()
			{
			}

			[Token(Token = "0x60054A6")]
			[Address(RVA = "0x193F674", Offset = "0x193F674", VA = "0x193F674", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60054A9")]
			[Address(RVA = "0x193F7E0", Offset = "0x193F7E0", VA = "0x193F7E0", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x60054AA")]
			[Address(RVA = "0x193F7F4", Offset = "0x193F7F4", VA = "0x193F7F4", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x40017E7")]
		[FieldOffset(Offset = "0x10")]
		public string Major;

		[Token(Token = "0x40017E8")]
		[FieldOffset(Offset = "0x18")]
		public Slider RaceSlider;

		[Token(Token = "0x40017E9")]
		[FieldOffset(Offset = "0x20")]
		public GameObject GlowEffect;

		[Token(Token = "0x40017EA")]
		[FieldOffset(Offset = "0x28")]
		public GameObject VfxPicker;

		[Token(Token = "0x40017EB")]
		[FieldOffset(Offset = "0x30")]
		public GameObject MaskUnchosenContestant;

		[Token(Token = "0x40017EC")]
		[FieldOffset(Offset = "0x38")]
		[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x8390C8", Offset = "0x8390C8")]
		[SerializeField]
		private Animator _animator;

		[Token(Token = "0x40017ED")]
		[FieldOffset(Offset = "0x40")]
		[SerializeField]
		private string _moveContestantSound;

		[Token(Token = "0x40017EE")]
		[FieldOffset(Offset = "0x48")]
		[SerializeField]
		private string _moveContestantSoundStop;

		[Token(Token = "0x40017EF")]
		[FieldOffset(Offset = "0x50")]
		[SerializeField]
		private string _contestantWinningStateName;

		[Token(Token = "0x40017F0")]
		[FieldOffset(Offset = "0x58")]
		[SerializeField]
		private string _contestantMovingUpStateName;

		[Token(Token = "0x40017F1")]
		[FieldOffset(Offset = "0x60")]
		private float _sliderFrom;

		[Token(Token = "0x40017F2")]
		[FieldOffset(Offset = "0x64")]
		private float _sliderTo;

		[Token(Token = "0x40017F3")]
		[FieldOffset(Offset = "0x68")]
		private float _elapsedTime;

		[Token(Token = "0x40017F4")]
		[FieldOffset(Offset = "0x6C")]
		private bool _isDirty;

		[Token(Token = "0x60018EA")]
		[Address(RVA = "0x193F5DC", Offset = "0x193F5DC", VA = "0x193F5DC")]
		public Contestant()
		{
		}

		[Token(Token = "0x60018EB")]
		[Address(RVA = "0x193CBCC", Offset = "0x193CBCC", VA = "0x193CBCC")]
		public void Update()
		{
		}

		[Token(Token = "0x60018EC")]
		[Address(RVA = "0x193DA08", Offset = "0x193DA08", VA = "0x193DA08")]
		public bool SetDirty(float newValue)
		{
			return default;
		}

		[Token(Token = "0x60018ED")]
		[Address(RVA = "0x193D480", Offset = "0x193D480", VA = "0x193D480")]
		public void Place(float newValue)
		{
		}

		[Token(Token = "0x60018EE")]
		[Address(RVA = "0x193E554", Offset = "0x193E554", VA = "0x193E554")]
		[DebuggerHidden]
		public IEnumerator Won(string winningTriggerName)
		{
			return null;
		}

		[Token(Token = "0x60018EF")]
		[Address(RVA = "0x193E9A4", Offset = "0x193E9A4", VA = "0x193E9A4")]
		[DebuggerHidden]
		public IEnumerator Move(string movingUpTriggerName)
		{
			return null;
		}
	}

	[Token(Token = "0x2000CE8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x839234", Offset = "0x839234")]
	private sealed class _003CMoveContestant_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000CF0")]
		private sealed class _003CMoveContestant_003Ec__AnonStorey5
		{
			[Token(Token = "0x40040A0")]
			[FieldOffset(Offset = "0x10")]
			internal string major;

			[Token(Token = "0x40040A1")]
			[FieldOffset(Offset = "0x18")]
			internal _003CMoveContestant_003Ec__Iterator0 _003C_003Ef__ref_00240;

			[Token(Token = "0x60054CF")]
			[Address(RVA = "0x193E99C", Offset = "0x193E99C", VA = "0x193E99C")]
			public _003CMoveContestant_003Ec__AnonStorey5()
			{
			}

			[Token(Token = "0x60054D0")]
			[Address(RVA = "0x193EAB8", Offset = "0x193EAB8", VA = "0x193EAB8")]
			internal bool _003C_003Em__0(Contestant c)
			{
				return default;
			}
		}

		[Token(Token = "0x400407D")]
		[FieldOffset(Offset = "0x10")]
		internal string major;

		[Token(Token = "0x400407E")]
		[FieldOffset(Offset = "0x18")]
		internal Contestant _003Ccontestant_003E__0;

		[Token(Token = "0x400407F")]
		[FieldOffset(Offset = "0x20")]
		internal int score;

		[Token(Token = "0x4004080")]
		[FieldOffset(Offset = "0x28")]
		internal MajorsRaceController _0024this;

		[Token(Token = "0x4004081")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4004082")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4004083")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x4004084")]
		[FieldOffset(Offset = "0x40")]
		private _003CMoveContestant_003Ec__AnonStorey5 _0024locvar0;

		[Token(Token = "0x17000C25")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60054AD")]
			[Address(RVA = "0x193EA30", Offset = "0x193EA30", VA = "0x193EA30", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C26")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60054AE")]
			[Address(RVA = "0x193EA38", Offset = "0x193EA38", VA = "0x193EA38", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60054AB")]
		[Address(RVA = "0x193D344", Offset = "0x193D344", VA = "0x193D344")]
		[DebuggerHidden]
		public _003CMoveContestant_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60054AC")]
		[Address(RVA = "0x193E6F4", Offset = "0x193E6F4", VA = "0x193E6F4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60054AF")]
		[Address(RVA = "0x193EA40", Offset = "0x193EA40", VA = "0x193EA40", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60054B0")]
		[Address(RVA = "0x193EA54", Offset = "0x193EA54", VA = "0x193EA54", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CEB")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8392B4", Offset = "0x8392B4")]
	private sealed class _003CPlayPickVFXAndOutroAnim_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004087")]
		[FieldOffset(Offset = "0x10")]
		internal Contestant contestant;

		[Token(Token = "0x4004088")]
		[FieldOffset(Offset = "0x18")]
		internal string majorSymbol;

		[Token(Token = "0x4004089")]
		[FieldOffset(Offset = "0x20")]
		internal MajorsRaceController _0024this;

		[Token(Token = "0x400408A")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x400408B")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x400408C")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000C27")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60054B7")]
			[Address(RVA = "0x193EF08", Offset = "0x193EF08", VA = "0x193EF08", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C28")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60054B8")]
			[Address(RVA = "0x193EF10", Offset = "0x193EF10", VA = "0x193EF10", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60054B5")]
		[Address(RVA = "0x193D884", Offset = "0x193D884", VA = "0x193D884")]
		[DebuggerHidden]
		public _003CPlayPickVFXAndOutroAnim_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60054B6")]
		[Address(RVA = "0x193EC5C", Offset = "0x193EC5C", VA = "0x193EC5C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60054B9")]
		[Address(RVA = "0x193EF18", Offset = "0x193EF18", VA = "0x193EF18", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60054BA")]
		[Address(RVA = "0x193EF2C", Offset = "0x193EF2C", VA = "0x193EF2C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CED")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x839324", Offset = "0x839324")]
	private sealed class _003CShowChoicePickerRoutine_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400408E")]
		[FieldOffset(Offset = "0x10")]
		internal GameObject _003Cgo_003E__0;

		[Token(Token = "0x400408F")]
		[FieldOffset(Offset = "0x18")]
		internal MajorsRaceController _0024this;

		[Token(Token = "0x4004090")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4004091")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4004092")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000C29")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60054BF")]
			[Address(RVA = "0x193F2BC", Offset = "0x193F2BC", VA = "0x193F2BC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C2A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60054C0")]
			[Address(RVA = "0x193F2C4", Offset = "0x193F2C4", VA = "0x193F2C4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60054BD")]
		[Address(RVA = "0x193E184", Offset = "0x193E184", VA = "0x193E184")]
		[DebuggerHidden]
		public _003CShowChoicePickerRoutine_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x60054BE")]
		[Address(RVA = "0x193F01C", Offset = "0x193F01C", VA = "0x193F01C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60054C1")]
		[Address(RVA = "0x193F2CC", Offset = "0x193F2CC", VA = "0x193F2CC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60054C2")]
		[Address(RVA = "0x193F2E0", Offset = "0x193F2E0", VA = "0x193F2E0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CEE")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x839384", Offset = "0x839384")]
	private sealed class _003CAnimateWinner_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000CF1")]
		private sealed class _003CAnimateWinner_003Ec__AnonStorey9
		{
			[Token(Token = "0x40040A2")]
			[FieldOffset(Offset = "0x10")]
			internal string symbolWinner;

			[Token(Token = "0x40040A3")]
			[FieldOffset(Offset = "0x18")]
			internal _003CAnimateWinner_003Ec__Iterator3 _003C_003Ef__ref_00243;

			[Token(Token = "0x60054D1")]
			[Address(RVA = "0x193E54C", Offset = "0x193E54C", VA = "0x193E54C")]
			public _003CAnimateWinner_003Ec__AnonStorey9()
			{
			}

			[Token(Token = "0x60054D2")]
			[Address(RVA = "0x193E668", Offset = "0x193E668", VA = "0x193E668")]
			internal bool _003C_003Em__0(Contestant c)
			{
				return default;
			}
		}

		[Token(Token = "0x4004093")]
		[FieldOffset(Offset = "0x10")]
		internal string symbolWinner;

		[Token(Token = "0x4004094")]
		[FieldOffset(Offset = "0x18")]
		internal Contestant _003Cwinner_003E__0;

		[Token(Token = "0x4004095")]
		[FieldOffset(Offset = "0x20")]
		internal MajorsRaceController _0024this;

		[Token(Token = "0x4004096")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4004097")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4004098")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x4004099")]
		[FieldOffset(Offset = "0x38")]
		private _003CAnimateWinner_003Ec__AnonStorey9 _0024locvar0;

		[Token(Token = "0x17000C2B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60054C5")]
			[Address(RVA = "0x193E5E0", Offset = "0x193E5E0", VA = "0x193E5E0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C2C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60054C6")]
			[Address(RVA = "0x193E5E8", Offset = "0x193E5E8", VA = "0x193E5E8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60054C3")]
		[Address(RVA = "0x193E320", Offset = "0x193E320", VA = "0x193E320")]
		[DebuggerHidden]
		public _003CAnimateWinner_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x60054C4")]
		[Address(RVA = "0x193E3D0", Offset = "0x193E3D0", VA = "0x193E3D0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60054C7")]
		[Address(RVA = "0x193E5F0", Offset = "0x193E5F0", VA = "0x193E5F0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60054C8")]
		[Address(RVA = "0x193E604", Offset = "0x193E604", VA = "0x193E604", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CEF")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8393E4", Offset = "0x8393E4")]
	private sealed class _003CShowTallyScreen_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400409A")]
		[FieldOffset(Offset = "0x10")]
		internal int rankPlayer;

		[Token(Token = "0x400409B")]
		[FieldOffset(Offset = "0x18")]
		internal long winCredits;

		[Token(Token = "0x400409C")]
		[FieldOffset(Offset = "0x20")]
		internal MajorsRaceController _0024this;

		[Token(Token = "0x400409D")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x400409E")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x400409F")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000C2D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60054CB")]
			[Address(RVA = "0x193F554", Offset = "0x193F554", VA = "0x193F554", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C2E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60054CC")]
			[Address(RVA = "0x193F55C", Offset = "0x193F55C", VA = "0x193F55C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60054C9")]
		[Address(RVA = "0x193E3C8", Offset = "0x193E3C8", VA = "0x193E3C8")]
		[DebuggerHidden]
		public _003CShowTallyScreen_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x60054CA")]
		[Address(RVA = "0x193F344", Offset = "0x193F344", VA = "0x193F344", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60054CD")]
		[Address(RVA = "0x193F564", Offset = "0x193F564", VA = "0x193F564", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60054CE")]
		[Address(RVA = "0x193F578", Offset = "0x193F578", VA = "0x193F578", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40017CF")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _layer;

	[Token(Token = "0x40017D0")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Contestant[] _contestants;

	[Token(Token = "0x40017D1")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _onChoicePickerStartAnimName;

	[Token(Token = "0x40017D2")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private string _catAdvanceSound;

	[Token(Token = "0x40017D3")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private string _onChoicePickerEndAnimName;

	[Token(Token = "0x40017D4")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private MajorsRaceHUDPanel _panel;

	[Token(Token = "0x40017D5")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private Animator _kittensAnimator;

	[Token(Token = "0x40017D6")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[ReadOnly]
	private string _contestantMovingUpTrigger;

	[Token(Token = "0x40017D7")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[ReadOnly]
	private string _contestantWinningTrigger;

	[Token(Token = "0x40017D8")]
	[FieldOffset(Offset = "0x60")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x839000", Offset = "0x839000")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x839000", Offset = "0x839000")]
	private Action<string> m_OnContestantChoiceDone;

	[Token(Token = "0x40017D9")]
	[FieldOffset(Offset = "0x68")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83903C", Offset = "0x83903C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83903C", Offset = "0x83903C")]
	private Action m_OnAskToChangeChoice;

	[Token(Token = "0x40017DA")]
	[FieldOffset(Offset = "0x70")]
	public UnityEvent OnPlayersCatAdvance;

	[Token(Token = "0x40017DB")]
	[FieldOffset(Offset = "0x78")]
	public UnityEvent OnOtherCatAdvance;

	[Token(Token = "0x40017DC")]
	private const string _kEndRaceSFX = "Play_W4S2_Bumper_CatRace_Result";

	[Token(Token = "0x40017DD")]
	[FieldOffset(Offset = "0x80")]
	private float _kDelayAfterKittenSelection;

	[Token(Token = "0x40017DE")]
	[FieldOffset(Offset = "0x84")]
	private bool _canChooseContestant;

	[Token(Token = "0x40017DF")]
	[FieldOffset(Offset = "0x85")]
	private bool _choosingContestant;

	[Token(Token = "0x40017E0")]
	[FieldOffset(Offset = "0x86")]
	private bool _isInteractionDisabled;

	[Token(Token = "0x40017E1")]
	[FieldOffset(Offset = "0x88")]
	private int _trackLength;

	[Token(Token = "0x40017E2")]
	[FieldOffset(Offset = "0x90")]
	private UIManager _uiManager;

	[Token(Token = "0x40017E3")]
	[FieldOffset(Offset = "0x98")]
	private Contestant _currentContestant;

	[Token(Token = "0x40017E4")]
	[FieldOffset(Offset = "0xA0")]
	private SimpleRoutine _chooseContestantRoutine;

	[Token(Token = "0x40017E5")]
	private const string _kAllowKittenHighlightAnimation = "AllowHighlight";

	[Token(Token = "0x40017E6")]
	[FieldOffset(Offset = "0xA8")]
	private KeyboardMapping _mapping;

	[Token(Token = "0x140000B0")]
	public event Action<string> OnContestantChoiceDone
	{
		[Token(Token = "0x60018D1")]
		[Address(RVA = "0x193C378", Offset = "0x193C378", VA = "0x193C378")]
		add
		{
		}
		[Token(Token = "0x60018D2")]
		[Address(RVA = "0x193C460", Offset = "0x193C460", VA = "0x193C460")]
		remove
		{
		}
	}

	[Token(Token = "0x140000B1")]
	public event Action OnAskToChangeChoice
	{
		[Token(Token = "0x60018D3")]
		[Address(RVA = "0x193C548", Offset = "0x193C548", VA = "0x193C548")]
		add
		{
		}
		[Token(Token = "0x60018D4")]
		[Address(RVA = "0x193C630", Offset = "0x193C630", VA = "0x193C630")]
		remove
		{
		}
	}

	[Token(Token = "0x60018D0")]
	[Address(RVA = "0x193C2E8", Offset = "0x193C2E8", VA = "0x193C2E8")]
	public MajorsRaceController()
	{
	}

	[Token(Token = "0x60018D5")]
	[Address(RVA = "0x193C718", Offset = "0x193C718", VA = "0x193C718")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60018D6")]
	[Address(RVA = "0x193CB54", Offset = "0x193CB54", VA = "0x193CB54")]
	private void Update()
	{
	}

	[Token(Token = "0x60018D7")]
	[Address(RVA = "0x193CD3C", Offset = "0x193CD3C", VA = "0x193CD3C")]
	public void Initialize(int trackLength)
	{
	}

	[Token(Token = "0x60018D8")]
	[Address(RVA = "0x193D150", Offset = "0x193D150", VA = "0x193D150")]
	public void EnableInteraction()
	{
	}

	[Token(Token = "0x60018D9")]
	[Address(RVA = "0x193D1F8", Offset = "0x193D1F8", VA = "0x193D1F8")]
	public void DisableInteraction()
	{
	}

	[Token(Token = "0x60018DA")]
	[Address(RVA = "0x193D2A4", Offset = "0x193D2A4", VA = "0x193D2A4")]
	[DebuggerHidden]
	public IEnumerator MoveContestant(string major, int score)
	{
		return null;
	}

	[Token(Token = "0x60018DB")]
	[Address(RVA = "0x193D34C", Offset = "0x193D34C", VA = "0x193D34C")]
	public void PlaceContestant(string major, int score)
	{
	}

	[Token(Token = "0x60018DC")]
	[Address(RVA = "0x193D4C4", Offset = "0x193D4C4", VA = "0x193D4C4")]
	public void OnChangeChoiceAsked()
	{
	}

	[Token(Token = "0x60018DD")]
	[Address(RVA = "0x193D534", Offset = "0x193D534", VA = "0x193D534")]
	public void OnContestantChosen(string majorSymbol)
	{
	}

	[Token(Token = "0x60018DE")]
	[Address(RVA = "0x193D7E8", Offset = "0x193D7E8", VA = "0x193D7E8")]
	[DebuggerHidden]
	private IEnumerator PlayPickVFXAndOutroAnim(Contestant contestant, string majorSymbol)
	{
		return null;
	}

	[Token(Token = "0x60018DF")]
	[Address(RVA = "0x193D88C", Offset = "0x193D88C", VA = "0x193D88C")]
	public void SetChosenContestant(string majorSymbol)
	{
	}

	[Token(Token = "0x60018E0")]
	[Address(RVA = "0x193D980", Offset = "0x193D980", VA = "0x193D980")]
	public void ResetRace()
	{
	}

	[Token(Token = "0x60018E1")]
	[Address(RVA = "0x193DB80", Offset = "0x193DB80", VA = "0x193DB80")]
	public void ShowConfirmationPopup()
	{
	}

	[Token(Token = "0x60018E2")]
	[Address(RVA = "0x193DFF0", Offset = "0x193DFF0", VA = "0x193DFF0")]
	public void ShowChoicePicker()
	{
	}

	[Token(Token = "0x60018E3")]
	[Address(RVA = "0x193E0F4", Offset = "0x193E0F4", VA = "0x193E0F4")]
	public void PlayCatVOAdvance()
	{
	}

	[Token(Token = "0x60018E4")]
	[Address(RVA = "0x193E088", Offset = "0x193E088", VA = "0x193E088")]
	[DebuggerHidden]
	public IEnumerator ShowChoicePickerRoutine()
	{
		return null;
	}

	[Token(Token = "0x60018E5")]
	[Address(RVA = "0x193E18C", Offset = "0x193E18C", VA = "0x193E18C")]
	public void ActivateHUD(bool activate)
	{
	}

	[Token(Token = "0x60018E6")]
	[Address(RVA = "0x193E294", Offset = "0x193E294", VA = "0x193E294")]
	[DebuggerHidden]
	public IEnumerator AnimateWinner(string symbolWinner)
	{
		return null;
	}

	[Token(Token = "0x60018E7")]
	[Address(RVA = "0x193E328", Offset = "0x193E328", VA = "0x193E328")]
	[DebuggerHidden]
	public IEnumerator ShowTallyScreen(int rankPlayer, long winCredits)
	{
		return null;
	}

	[Token(Token = "0x60018E8")]
	[Address(RVA = "0x193D6D8", Offset = "0x193D6D8", VA = "0x193D6D8")]
	private void HighlightChosenContestant(Contestant contestant)
	{
	}

	[Token(Token = "0x60018E9")]
	[Address(RVA = "0x193D74C", Offset = "0x193D74C", VA = "0x193D74C")]
	private void ShadowUnchosenContestants(Contestant chosenContestant)
	{
	}
}
