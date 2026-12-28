using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[Token(Token = "0x200040D")]
public class AdsFullScreenPopupPanel : InformationPopupPanel<AdsFullScreenPopupPanel>
{
	[Token(Token = "0x200040E")]
	private class AdsPointerDownTrigger : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
	{
		[Token(Token = "0x4001821")]
		[FieldOffset(Offset = "0x18")]
		private AdsFullScreenPopupPanel _target;

		[Token(Token = "0x6001914")]
		[Address(RVA = "0x1978A54", Offset = "0x1978A54", VA = "0x1978A54")]
		public AdsPointerDownTrigger()
		{
		}

		[Token(Token = "0x6001915")]
		[Address(RVA = "0x1978A5C", Offset = "0x1978A5C", VA = "0x1978A5C")]
		public void SetTarget(AdsFullScreenPopupPanel target)
		{
		}

		[Token(Token = "0x6001916")]
		[Address(RVA = "0x1978A64", Offset = "0x1978A64", VA = "0x1978A64", Slot = "4")]
		public void OnPointerDown(PointerEventData eventData)
		{
		}
	}

	[Token(Token = "0x2000CF6")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8397D4", Offset = "0x8397D4")]
	private sealed class _003CDelayAdClick_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40040B1")]
		[FieldOffset(Offset = "0x10")]
		internal AdsFullScreenPopupPanel _0024this;

		[Token(Token = "0x40040B2")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40040B3")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40040B4")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000C31")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60054E2")]
			[Address(RVA = "0x19782A4", Offset = "0x19782A4", VA = "0x19782A4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C32")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60054E3")]
			[Address(RVA = "0x19782AC", Offset = "0x19782AC", VA = "0x19782AC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60054E0")]
		[Address(RVA = "0x1977E58", Offset = "0x1977E58", VA = "0x1977E58")]
		[DebuggerHidden]
		public _003CDelayAdClick_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60054E1")]
		[Address(RVA = "0x1978148", Offset = "0x1978148", VA = "0x1978148", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60054E4")]
		[Address(RVA = "0x19782B4", Offset = "0x19782B4", VA = "0x19782B4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60054E5")]
		[Address(RVA = "0x19782C8", Offset = "0x19782C8", VA = "0x19782C8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CF7")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x839834", Offset = "0x839834")]
	private sealed class _003CWaitForURLFormattingAndRedirectUser_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40040B5")]
		[FieldOffset(Offset = "0x10")]
		internal AdsFullScreenPopupPanel _0024this;

		[Token(Token = "0x40040B6")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40040B7")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40040B8")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000C33")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60054E8")]
			[Address(RVA = "0x19789CC", Offset = "0x19789CC", VA = "0x19789CC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C34")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60054E9")]
			[Address(RVA = "0x19789D4", Offset = "0x19789D4", VA = "0x19789D4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60054E6")]
		[Address(RVA = "0x19780D0", Offset = "0x19780D0", VA = "0x19780D0")]
		[DebuggerHidden]
		public _003CWaitForURLFormattingAndRedirectUser_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60054E7")]
		[Address(RVA = "0x197887C", Offset = "0x197887C", VA = "0x197887C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60054EA")]
		[Address(RVA = "0x19789DC", Offset = "0x19789DC", VA = "0x19789DC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60054EB")]
		[Address(RVA = "0x19789F0", Offset = "0x19789F0", VA = "0x19789F0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CF8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x839894", Offset = "0x839894")]
	private sealed class _003CFormatURL_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000CF9")]
		private sealed class _003CFormatURL_003Ec__AnonStorey3
		{
			[Token(Token = "0x40040C1")]
			[FieldOffset(Offset = "0x10")]
			internal bool retrievedAdvertisingIdentifier;

			[Token(Token = "0x40040C2")]
			[FieldOffset(Offset = "0x18")]
			internal _003CFormatURL_003Ec__Iterator2 _003C_003Ef__ref_00242;

			[Token(Token = "0x60054F2")]
			[Address(RVA = "0x197870C", Offset = "0x197870C", VA = "0x197870C")]
			public _003CFormatURL_003Ec__AnonStorey3()
			{
			}

			[Token(Token = "0x60054F3")]
			[Address(RVA = "0x197879C", Offset = "0x197879C", VA = "0x197879C")]
			internal void _003C_003Em__0(string advertisingId, bool trackingEnabled, string error)
			{
			}
		}

		[Token(Token = "0x40040B9")]
		[FieldOffset(Offset = "0x10")]
		internal string _003Cplatform_003E__0;

		[Token(Token = "0x40040BA")]
		[FieldOffset(Offset = "0x18")]
		internal bool _003CplatformSupportsAdvertisingIdentifier_003E__0;

		[Token(Token = "0x40040BB")]
		[FieldOffset(Offset = "0x1C")]
		internal float _003Ctimer_003E__0;

		[Token(Token = "0x40040BC")]
		[FieldOffset(Offset = "0x20")]
		internal AdsFullScreenPopupPanel _0024this;

		[Token(Token = "0x40040BD")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40040BE")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40040BF")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x40040C0")]
		[FieldOffset(Offset = "0x38")]
		private _003CFormatURL_003Ec__AnonStorey3 _0024locvar0;

		[Token(Token = "0x17000C35")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60054EE")]
			[Address(RVA = "0x1978714", Offset = "0x1978714", VA = "0x1978714", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C36")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60054EF")]
			[Address(RVA = "0x197871C", Offset = "0x197871C", VA = "0x197871C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60054EC")]
		[Address(RVA = "0x19780D8", Offset = "0x19780D8", VA = "0x19780D8")]
		[DebuggerHidden]
		public _003CFormatURL_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x60054ED")]
		[Address(RVA = "0x197832C", Offset = "0x197832C", VA = "0x197832C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60054F0")]
		[Address(RVA = "0x1978724", Offset = "0x1978724", VA = "0x1978724", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60054F1")]
		[Address(RVA = "0x1978738", Offset = "0x1978738", VA = "0x1978738", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001815")]
	[FieldOffset(Offset = "0x150")]
	[SerializeField]
	private GoToURLDelegate _goToURLDelegate;

	[Token(Token = "0x4001816")]
	[FieldOffset(Offset = "0x158")]
	[SerializeField]
	private Button _button;

	[Token(Token = "0x4001817")]
	[FieldOffset(Offset = "0x160")]
	private bool _hasClosed;

	[Token(Token = "0x4001818")]
	[FieldOffset(Offset = "0x161")]
	private bool _urlWasFormatted;

	[Token(Token = "0x4001819")]
	[FieldOffset(Offset = "0x168")]
	private string _formattedURL;

	[Token(Token = "0x400181A")]
	[FieldOffset(Offset = "0x170")]
	private SimpleRoutine _clickRoutine;

	[Token(Token = "0x400181B")]
	[FieldOffset(Offset = "0x178")]
	private SimpleRoutine _formatURLRoutine;

	[Token(Token = "0x400181C")]
	[FieldOffset(Offset = "0x180")]
	private SimpleRoutine _delayAdClickRoutine;

	[Token(Token = "0x400181D")]
	private const float _kTimeOutRetrieveAdvertisingIdentifier = 2f;

	[Token(Token = "0x400181E")]
	private const string _kOutTrigger = "Out";

	[Token(Token = "0x400181F")]
	private const string _kEndState = "EndState";

	[Token(Token = "0x4001820")]
	[FieldOffset(Offset = "0x188")]
	private float _clickDelaySeconds;

	[Token(Token = "0x600190A")]
	[Address(RVA = "0x1977BD4", Offset = "0x1977BD4", VA = "0x1977BD4")]
	public AdsFullScreenPopupPanel()
	{
	}

	[Token(Token = "0x600190B")]
	[Address(RVA = "0x1977C2C", Offset = "0x1977C2C", VA = "0x1977C2C", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x600190C")]
	[Address(RVA = "0x1977D30", Offset = "0x1977D30", VA = "0x1977D30", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x600190D")]
	[Address(RVA = "0x1977DA0", Offset = "0x1977DA0", VA = "0x1977DA0", Slot = "11")]
	protected override void OnDeactivate()
	{
	}

	[Token(Token = "0x600190E")]
	[Address(RVA = "0x1977CC4", Offset = "0x1977CC4", VA = "0x1977CC4")]
	[DebuggerHidden]
	private IEnumerator DelayAdClick()
	{
		return null;
	}

	[Token(Token = "0x600190F")]
	[Address(RVA = "0x1977E60", Offset = "0x1977E60", VA = "0x1977E60", Slot = "27")]
	public override void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition populationInfo)
	{
	}

	[Token(Token = "0x6001910")]
	[Address(RVA = "0x1977FCC", Offset = "0x1977FCC", VA = "0x1977FCC")]
	public void OnClick()
	{
	}

	[Token(Token = "0x6001911")]
	[Address(RVA = "0x1978064", Offset = "0x1978064", VA = "0x1978064")]
	[DebuggerHidden]
	private IEnumerator WaitForURLFormattingAndRedirectUser()
	{
		return null;
	}

	[Token(Token = "0x6001912")]
	[Address(RVA = "0x1977F60", Offset = "0x1977F60", VA = "0x1977F60")]
	[DebuggerHidden]
	private IEnumerator FormatURL()
	{
		return null;
	}

	[Token(Token = "0x6001913")]
	[Address(RVA = "0x19780E0", Offset = "0x19780E0", VA = "0x19780E0", Slot = "29")]
	public override void Close(string actionId = "")
	{
	}
}
