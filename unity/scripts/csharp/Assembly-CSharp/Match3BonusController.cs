using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000294")]
public class Match3BonusController : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000295")]
	public struct Prize
	{
		[Token(Token = "0x4000EF3")]
		[FieldOffset(Offset = "0x0")]
		public string SymbolPick;

		[Token(Token = "0x4000EF4")]
		[FieldOffset(Offset = "0x8")]
		public Text Amount;

		[Token(Token = "0x4000EF5")]
		[FieldOffset(Offset = "0x10")]
		public Color VFXColor;

		[Token(Token = "0x4000EF6")]
		[FieldOffset(Offset = "0x20")]
		public GameObject HighlightVFX;

		[Token(Token = "0x4000EF7")]
		[FieldOffset(Offset = "0x28")]
		public string VoiceOverEvent;
	}

	[Token(Token = "0x2000BBA")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82BFF8", Offset = "0x82BFF8")]
	private sealed class _003CLaunchSequence_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000BBE")]
		private sealed class _003CLaunchSequence_003Ec__AnonStorey3
		{
			[Token(Token = "0x4003ABD")]
			[FieldOffset(Offset = "0x10")]
			internal Pick winningPick;

			[Token(Token = "0x4003ABE")]
			[FieldOffset(Offset = "0x18")]
			internal _003CLaunchSequence_003Ec__Iterator0 _003C_003Ef__ref_00240;

			[Token(Token = "0x6004F46")]
			[Address(RVA = "0x1948DBC", Offset = "0x1948DBC", VA = "0x1948DBC")]
			public _003CLaunchSequence_003Ec__AnonStorey3()
			{
			}

			[Token(Token = "0x6004F47")]
			[Address(RVA = "0x1948E4C", Offset = "0x1948E4C", VA = "0x1948E4C")]
			internal bool _003C_003Em__0(Prize p)
			{
				return default;
			}
		}

		[Token(Token = "0x4003A9A")]
		[FieldOffset(Offset = "0x10")]
		internal Prize[] _0024locvar0;

		[Token(Token = "0x4003A9B")]
		[FieldOffset(Offset = "0x18")]
		internal int _0024locvar1;

		[Token(Token = "0x4003A9C")]
		[FieldOffset(Offset = "0x20")]
		internal List<Prize> _003CsequencePicks_003E__0;

		[Token(Token = "0x4003A9D")]
		[FieldOffset(Offset = "0x28")]
		internal Pick winningPick;

		[Token(Token = "0x4003A9E")]
		[FieldOffset(Offset = "0x30")]
		internal IEnumerator[] _003CpickerSequenceRoutines_003E__0;

		[Token(Token = "0x4003A9F")]
		[FieldOffset(Offset = "0x38")]
		internal long winCredits;

		[Token(Token = "0x4003AA0")]
		[FieldOffset(Offset = "0x40")]
		internal Match3BonusController _0024this;

		[Token(Token = "0x4003AA1")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x4003AA2")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x4003AA3")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x4003AA4")]
		[FieldOffset(Offset = "0x58")]
		private _003CLaunchSequence_003Ec__AnonStorey3 _0024locvar2;

		[Token(Token = "0x17000AAB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F34")]
			[Address(RVA = "0x1948DC4", Offset = "0x1948DC4", VA = "0x1948DC4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AAC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F35")]
			[Address(RVA = "0x1948DCC", Offset = "0x1948DCC", VA = "0x1948DCC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F32")]
		[Address(RVA = "0x19472CC", Offset = "0x19472CC", VA = "0x19472CC")]
		[DebuggerHidden]
		public _003CLaunchSequence_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004F33")]
		[Address(RVA = "0x1948488", Offset = "0x1948488", VA = "0x1948488", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F36")]
		[Address(RVA = "0x1948DD4", Offset = "0x1948DD4", VA = "0x1948DD4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F37")]
		[Address(RVA = "0x1948DE8", Offset = "0x1948DE8", VA = "0x1948DE8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BBB")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82C058", Offset = "0x82C058")]
	private sealed class _003CLaunchPickerVFXSequence_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003AA5")]
		[FieldOffset(Offset = "0x10")]
		internal List<Prize> sequencePicks;

		[Token(Token = "0x4003AA6")]
		[FieldOffset(Offset = "0x18")]
		internal ParticleSystem vfx;

		[Token(Token = "0x4003AA7")]
		[FieldOffset(Offset = "0x20")]
		internal ParticleSystem.MainModule _003CvfxMain_003E__0;

		[Token(Token = "0x4003AA8")]
		[FieldOffset(Offset = "0x28")]
		internal Color _003CoriginalColor_003E__0;

		[Token(Token = "0x4003AA9")]
		[FieldOffset(Offset = "0x38")]
		internal int _003Ci_003E__1;

		[Token(Token = "0x4003AAA")]
		[FieldOffset(Offset = "0x3C")]
		internal float _003CelapsedTime_003E__2;

		[Token(Token = "0x4003AAB")]
		[FieldOffset(Offset = "0x40")]
		internal bool _003ChighlightSwitchDone_003E__2;

		[Token(Token = "0x4003AAC")]
		[FieldOffset(Offset = "0x44")]
		internal Color _003CnewColor_003E__2;

		[Token(Token = "0x4003AAD")]
		[FieldOffset(Offset = "0x58")]
		internal Match3BonusController _0024this;

		[Token(Token = "0x4003AAE")]
		[FieldOffset(Offset = "0x60")]
		internal object _0024current;

		[Token(Token = "0x4003AAF")]
		[FieldOffset(Offset = "0x68")]
		internal bool _0024disposing;

		[Token(Token = "0x4003AB0")]
		[FieldOffset(Offset = "0x6C")]
		internal int _0024PC;

		[Token(Token = "0x17000AAD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F3A")]
			[Address(RVA = "0x1948400", Offset = "0x1948400", VA = "0x1948400", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AAE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F3B")]
			[Address(RVA = "0x1948408", Offset = "0x1948408", VA = "0x1948408", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F38")]
		[Address(RVA = "0x19475A8", Offset = "0x19475A8", VA = "0x19475A8")]
		[DebuggerHidden]
		public _003CLaunchPickerVFXSequence_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004F39")]
		[Address(RVA = "0x1947F4C", Offset = "0x1947F4C", VA = "0x1947F4C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F3C")]
		[Address(RVA = "0x1948410", Offset = "0x1948410", VA = "0x1948410", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F3D")]
		[Address(RVA = "0x1948424", Offset = "0x1948424", VA = "0x1948424", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BBC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82C0B8", Offset = "0x82C0B8")]
	private sealed class _003CLaunchPickerTextureSequence_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003AB1")]
		[FieldOffset(Offset = "0x10")]
		internal List<Prize> sequencePicks;

		[Token(Token = "0x4003AB2")]
		[FieldOffset(Offset = "0x18")]
		internal float _003CdurationPickSequence_003E__1;

		[Token(Token = "0x4003AB3")]
		[FieldOffset(Offset = "0x1C")]
		internal float _003Cmultiplier_003E__1;

		[Token(Token = "0x4003AB4")]
		[FieldOffset(Offset = "0x20")]
		internal Color _003CoriginalColor_003E__2;

		[Token(Token = "0x4003AB5")]
		[FieldOffset(Offset = "0x30")]
		internal int _003Ci_003E__3;

		[Token(Token = "0x4003AB6")]
		[FieldOffset(Offset = "0x34")]
		internal float _003CelapsedTime_003E__4;

		[Token(Token = "0x4003AB7")]
		[FieldOffset(Offset = "0x38")]
		internal Color _003CnewColor_003E__4;

		[Token(Token = "0x4003AB8")]
		[FieldOffset(Offset = "0x48")]
		internal Match3BonusController _0024this;

		[Token(Token = "0x4003AB9")]
		[FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x4003ABA")]
		[FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x4003ABB")]
		[FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x17000AAF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F40")]
			[Address(RVA = "0x1947EC4", Offset = "0x1947EC4", VA = "0x1947EC4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AB0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F41")]
			[Address(RVA = "0x1947ECC", Offset = "0x1947ECC", VA = "0x1947ECC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F3E")]
		[Address(RVA = "0x19476EC", Offset = "0x19476EC", VA = "0x19476EC")]
		[DebuggerHidden]
		public _003CLaunchPickerTextureSequence_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004F3F")]
		[Address(RVA = "0x1947918", Offset = "0x1947918", VA = "0x1947918", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F42")]
		[Address(RVA = "0x1947ED4", Offset = "0x1947ED4", VA = "0x1947ED4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F43")]
		[Address(RVA = "0x1947EE8", Offset = "0x1947EE8", VA = "0x1947EE8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000EE1")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Prize[] _prizes;

	[Token(Token = "0x4000EE2")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Animator _pickerAnimator;

	[Token(Token = "0x4000EE3")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Animator _pickEffectAnimator;

	[Token(Token = "0x4000EE4")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private ParticleSystem[] _pickerVFX;

	[Token(Token = "0x4000EE5")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Image _pickEffectTexture;

	[Token(Token = "0x4000EE6")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private ParticleSystem[] _resultVFX;

	[Token(Token = "0x4000EE7")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private Text _winAmount;

	[Token(Token = "0x4000EE8")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private int _picksCount;

	[Token(Token = "0x4000EE9")]
	[FieldOffset(Offset = "0x54")]
	[SerializeField]
	private float _durationOnePick;

	[Token(Token = "0x4000EEA")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private float _delayBeforePickEffectTextureAnim;

	[Token(Token = "0x4000EEB")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private string _introTrigger;

	[Token(Token = "0x4000EEC")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private string _idleStateName;

	[Token(Token = "0x4000EED")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private string _showWinAmountStateName;

	[Token(Token = "0x4000EEE")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private string _beginSequenceTrigger;

	[Token(Token = "0x4000EEF")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private string _endSequenceTrigger;

	[Token(Token = "0x4000EF0")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	private string _endStatePicker;

	[Token(Token = "0x4000EF1")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	private string _speedMultiplierParameter;

	[Token(Token = "0x4000EF2")]
	[FieldOffset(Offset = "0x98")]
	private bool _waitingForUserInput;

	[Token(Token = "0x600101A")]
	[Address(RVA = "0x1947200", Offset = "0x1947200", VA = "0x1947200")]
	public Match3BonusController()
	{
	}

	[Token(Token = "0x600101B")]
	[Address(RVA = "0x19466F8", Offset = "0x19466F8", VA = "0x19466F8")]
	public void SetJackpotPrizes(List<long> prizes)
	{
	}

	[Token(Token = "0x600101C")]
	[Address(RVA = "0x1946E44", Offset = "0x1946E44", VA = "0x1946E44")]
	[DebuggerHidden]
	public IEnumerator LaunchSequence(Pick winningPick, long winCredits)
	{
		return null;
	}

	[Token(Token = "0x600101D")]
	[Address(RVA = "0x19472D4", Offset = "0x19472D4", VA = "0x19472D4")]
	private List<Prize> GetRandomPrizesToShowBeforeWin()
	{
		return null;
	}

	[Token(Token = "0x600101E")]
	[Address(RVA = "0x19462D8", Offset = "0x19462D8", VA = "0x19462D8")]
	public void PlayEndSequence()
	{
	}

	[Token(Token = "0x600101F")]
	[Address(RVA = "0x1947504", Offset = "0x1947504", VA = "0x1947504")]
	public void OnBeginClicked()
	{
	}

	[Token(Token = "0x6001020")]
	[Address(RVA = "0x194750C", Offset = "0x194750C", VA = "0x194750C")]
	[DebuggerHidden]
	private IEnumerator LaunchPickerVFXSequence(ParticleSystem vfx, List<Prize> sequencePicks)
	{
		return null;
	}

	[Token(Token = "0x6001021")]
	[Address(RVA = "0x19475B0", Offset = "0x19475B0", VA = "0x19475B0")]
	private void HighlightPrize(Prize prize, bool highlight)
	{
	}

	[Token(Token = "0x6001022")]
	[Address(RVA = "0x1947660", Offset = "0x1947660", VA = "0x1947660")]
	[DebuggerHidden]
	private IEnumerator LaunchPickerTextureSequence(List<Prize> sequencePicks)
	{
		return null;
	}

	[Token(Token = "0x6001023")]
	[Address(RVA = "0x19476F4", Offset = "0x19476F4", VA = "0x19476F4")]
	private void SetResultVFXAndText(Pick resultPick, long winCredits)
	{
	}
}
