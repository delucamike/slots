using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x2000458")]
public class ReturnBonusPanel : BaseTemplatePanel, IPointerClickHandler, IPlayerFeedbackPanel, IEventSystemHandler
{
	[Token(Token = "0x2000459")]
	public class ReturnBonusPopupDefinition : PlayerFeedbackManager.PlayerFeedbackDefinition
	{
		[Token(Token = "0x4001A52")]
		[FieldOffset(Offset = "0x10")]
		public Action OnReturnBonusCollectPressed;

		[Token(Token = "0x4001A53")]
		[FieldOffset(Offset = "0x18")]
		public UnityAction OnHidePressed;

		[Token(Token = "0x6001B2C")]
		[Address(RVA = "0xA289B8", Offset = "0xA289B8", VA = "0xA289B8")]
		public ReturnBonusPopupDefinition()
		{
		}
	}

	[Token(Token = "0x2000D33")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83C3A0", Offset = "0x83C3A0")]
	private sealed class _003CSetAnimationBooleans_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40041EB")]
		[FieldOffset(Offset = "0x10")]
		internal int _003CfriendCount_003E__0;

		[Token(Token = "0x40041EC")]
		[FieldOffset(Offset = "0x18")]
		internal ReturnBonusPanel _0024this;

		[Token(Token = "0x40041ED")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40041EE")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40041EF")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000C87")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005612")]
			[Address(RVA = "0xA2BF30", Offset = "0xA2BF30", VA = "0xA2BF30", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C88")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005613")]
			[Address(RVA = "0xA2BF38", Offset = "0xA2BF38", VA = "0xA2BF38", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005610")]
		[Address(RVA = "0xA2A700", Offset = "0xA2A700", VA = "0xA2A700")]
		[DebuggerHidden]
		public _003CSetAnimationBooleans_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005611")]
		[Address(RVA = "0xA2BCE4", Offset = "0xA2BCE4", VA = "0xA2BCE4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005614")]
		[Address(RVA = "0xA2BF40", Offset = "0xA2BF40", VA = "0xA2BF40", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005615")]
		[Address(RVA = "0xA2BF54", Offset = "0xA2BF54", VA = "0xA2BF54", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005616")]
		[Address(RVA = "0xA2BFB8", Offset = "0xA2BFB8", VA = "0xA2BFB8")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000D34")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83C400", Offset = "0x83C400")]
	private sealed class _003CWaitForStreakAnimationReady_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40041F0")]
		[FieldOffset(Offset = "0x10")]
		internal GameObject currentCell;

		[Token(Token = "0x40041F1")]
		[FieldOffset(Offset = "0x18")]
		internal float ratio;

		[Token(Token = "0x40041F2")]
		[FieldOffset(Offset = "0x1C")]
		internal int dayNumber;

		[Token(Token = "0x40041F3")]
		[FieldOffset(Offset = "0x20")]
		internal ReturnBonusPanel _0024this;

		[Token(Token = "0x40041F4")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40041F5")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40041F6")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000C89")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005619")]
			[Address(RVA = "0xA2CE88", Offset = "0xA2CE88", VA = "0xA2CE88", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C8A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600561A")]
			[Address(RVA = "0xA2CE90", Offset = "0xA2CE90", VA = "0xA2CE90", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005617")]
		[Address(RVA = "0xA2A7C0", Offset = "0xA2A7C0", VA = "0xA2A7C0")]
		[DebuggerHidden]
		public _003CWaitForStreakAnimationReady_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005618")]
		[Address(RVA = "0xA2CC98", Offset = "0xA2CC98", VA = "0xA2CC98", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600561B")]
		[Address(RVA = "0xA2CE98", Offset = "0xA2CE98", VA = "0xA2CE98", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600561C")]
		[Address(RVA = "0xA2CEAC", Offset = "0xA2CEAC", VA = "0xA2CEAC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D35")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83C460", Offset = "0x83C460")]
	private sealed class _003CStartAnimationSequence_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40041F7")]
		[FieldOffset(Offset = "0x10")]
		internal long _003CcurrentBonus_003E__0;

		[Token(Token = "0x40041F8")]
		[FieldOffset(Offset = "0x18")]
		internal float _003CcurrentDailyBonusRatio_003E__0;

		[Token(Token = "0x40041F9")]
		[FieldOffset(Offset = "0x20")]
		internal long _003CcurrentRatioMultiplied_003E__0;

		[Token(Token = "0x40041FA")]
		[FieldOffset(Offset = "0x28")]
		internal long _003CloyaltyBonus_003E__0;

		[Token(Token = "0x40041FB")]
		[FieldOffset(Offset = "0x30")]
		internal long _003CdailyBonus_003E__0;

		[Token(Token = "0x40041FC")]
		[FieldOffset(Offset = "0x38")]
		internal int _003CfriendCount_003E__1;

		[Token(Token = "0x40041FD")]
		[FieldOffset(Offset = "0x40")]
		internal long _003CfriendBonus_003E__1;

		[Token(Token = "0x40041FE")]
		[FieldOffset(Offset = "0x48")]
		internal ReturnBonusPanel _0024this;

		[Token(Token = "0x40041FF")]
		[FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x4004200")]
		[FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x4004201")]
		[FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x17000C8B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600561F")]
			[Address(RVA = "0xA2C880", Offset = "0xA2C880", VA = "0xA2C880", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C8C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005620")]
			[Address(RVA = "0xA2C888", Offset = "0xA2C888", VA = "0xA2C888", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600561D")]
		[Address(RVA = "0xA2A7F0", Offset = "0xA2A7F0", VA = "0xA2A7F0")]
		[DebuggerHidden]
		public _003CStartAnimationSequence_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x600561E")]
		[Address(RVA = "0xA2C06C", Offset = "0xA2C06C", VA = "0xA2C06C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005621")]
		[Address(RVA = "0xA2C890", Offset = "0xA2C890", VA = "0xA2C890", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005622")]
		[Address(RVA = "0xA2C8A4", Offset = "0xA2C8A4", VA = "0xA2C8A4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005623")]
		[Address(RVA = "0xA2C908", Offset = "0xA2C908", VA = "0xA2C908")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000D36")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83C4C0", Offset = "0x83C4C0")]
	private sealed class _003CRollupText_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004202")]
		[FieldOffset(Offset = "0x10")]
		internal Text textField;

		[Token(Token = "0x4004203")]
		[FieldOffset(Offset = "0x18")]
		internal long endAmount;

		[Token(Token = "0x4004204")]
		[FieldOffset(Offset = "0x20")]
		internal long startAmount;

		[Token(Token = "0x4004205")]
		[FieldOffset(Offset = "0x28")]
		internal long _003CcurrentAmount_003E__0;

		[Token(Token = "0x4004206")]
		[FieldOffset(Offset = "0x30")]
		internal float _003CdeltaAmount_003E__0;

		[Token(Token = "0x4004207")]
		[FieldOffset(Offset = "0x34")]
		internal float _003Ctimer_003E__0;

		[Token(Token = "0x4004208")]
		[FieldOffset(Offset = "0x38")]
		internal string animationTriggerAfterRollup;

		[Token(Token = "0x4004209")]
		[FieldOffset(Offset = "0x40")]
		internal string textTriggerName;

		[Token(Token = "0x400420A")]
		[FieldOffset(Offset = "0x48")]
		internal ReturnBonusPanel _0024this;

		[Token(Token = "0x400420B")]
		[FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x400420C")]
		[FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x400420D")]
		[FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x17000C8D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005626")]
			[Address(RVA = "0xA2BB60", Offset = "0xA2BB60", VA = "0xA2BB60", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C8E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005627")]
			[Address(RVA = "0xA2BB68", Offset = "0xA2BB68", VA = "0xA2BB68", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005624")]
		[Address(RVA = "0xA2A8DC", Offset = "0xA2A8DC", VA = "0xA2A8DC")]
		[DebuggerHidden]
		public _003CRollupText_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6005625")]
		[Address(RVA = "0xA2B6D8", Offset = "0xA2B6D8", VA = "0xA2B6D8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005628")]
		[Address(RVA = "0xA2BB70", Offset = "0xA2BB70", VA = "0xA2BB70", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005629")]
		[Address(RVA = "0xA2BB84", Offset = "0xA2BB84", VA = "0xA2BB84", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x600562A")]
		[Address(RVA = "0xA2BBE8", Offset = "0xA2BBE8", VA = "0xA2BBE8")]
		internal bool _003C_003Em__0()
		{
			return default;
		}

		[Token(Token = "0x600562B")]
		[Address(RVA = "0xA2BC30", Offset = "0xA2BC30", VA = "0xA2BC30")]
		internal bool _003C_003Em__1()
		{
			return default;
		}
	}

	[Token(Token = "0x2000D37")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83C520", Offset = "0x83C520")]
	private sealed class _003CDelayBeforeClosingPanel_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400420E")]
		[FieldOffset(Offset = "0x10")]
		internal ReturnBonusPanel _0024this;

		[Token(Token = "0x400420F")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4004210")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4004211")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000C8F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600562E")]
			[Address(RVA = "0xA2B650", Offset = "0xA2B650", VA = "0xA2B650", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C90")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600562F")]
			[Address(RVA = "0xA2B658", Offset = "0xA2B658", VA = "0xA2B658", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600562C")]
		[Address(RVA = "0xA2A950", Offset = "0xA2A950", VA = "0xA2A950")]
		[DebuggerHidden]
		public _003CDelayBeforeClosingPanel_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x600562D")]
		[Address(RVA = "0xA2B52C", Offset = "0xA2B52C", VA = "0xA2B52C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005630")]
		[Address(RVA = "0xA2B660", Offset = "0xA2B660", VA = "0xA2B660", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005631")]
		[Address(RVA = "0xA2B674", Offset = "0xA2B674", VA = "0xA2B674", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83C580", Offset = "0x83C580")]
	private sealed class _003CWaitForAnimAndCollect_003Ec__Iterator5 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004212")]
		[FieldOffset(Offset = "0x10")]
		internal ReturnBonusPanel _0024this;

		[Token(Token = "0x4004213")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4004214")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4004215")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000C91")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005634")]
			[Address(RVA = "0xA2CB5C", Offset = "0xA2CB5C", VA = "0xA2CB5C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C92")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005635")]
			[Address(RVA = "0xA2CB64", Offset = "0xA2CB64", VA = "0xA2CB64", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005632")]
		[Address(RVA = "0xA2AE7C", Offset = "0xA2AE7C", VA = "0xA2AE7C")]
		[DebuggerHidden]
		public _003CWaitForAnimAndCollect_003Ec__Iterator5()
		{
		}

		[Token(Token = "0x6005633")]
		[Address(RVA = "0xA2C9BC", Offset = "0xA2C9BC", VA = "0xA2C9BC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005636")]
		[Address(RVA = "0xA2CB6C", Offset = "0xA2CB6C", VA = "0xA2CB6C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005637")]
		[Address(RVA = "0xA2CB80", Offset = "0xA2CB80", VA = "0xA2CB80", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005638")]
		[Address(RVA = "0xA2CBE4", Offset = "0xA2CBE4", VA = "0xA2CBE4")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000D39")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83C5E0", Offset = "0x83C5E0")]
	private sealed class _003CCollectBonusThenDeletePanel_003Ec__Iterator6 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004216")]
		[FieldOffset(Offset = "0x10")]
		internal RewardsData.RewardDefinition _003Creward_003E__0;

		[Token(Token = "0x4004217")]
		[FieldOffset(Offset = "0x18")]
		internal ReturnBonusPanel _0024this;

		[Token(Token = "0x4004218")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4004219")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400421A")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000C93")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600563B")]
			[Address(RVA = "0xA2B4A4", Offset = "0xA2B4A4", VA = "0xA2B4A4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C94")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600563C")]
			[Address(RVA = "0xA2B4AC", Offset = "0xA2B4AC", VA = "0xA2B4AC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005639")]
		[Address(RVA = "0xA2AE84", Offset = "0xA2AE84", VA = "0xA2AE84")]
		[DebuggerHidden]
		public _003CCollectBonusThenDeletePanel_003Ec__Iterator6()
		{
		}

		[Token(Token = "0x600563A")]
		[Address(RVA = "0xA2AF50", Offset = "0xA2AF50", VA = "0xA2AF50", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600563D")]
		[Address(RVA = "0xA2B4B4", Offset = "0xA2B4B4", VA = "0xA2B4B4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600563E")]
		[Address(RVA = "0xA2B4C8", Offset = "0xA2B4C8", VA = "0xA2B4C8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001A25")]
	[FieldOffset(Offset = "0xC8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83C0B8", Offset = "0x83C0B8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83C0B8", Offset = "0x83C0B8")]
	private Action m_ReturnBonusCollectPressed;

	[Token(Token = "0x4001A26")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private GameObject _dailyLoginCellPrefab;

	[Token(Token = "0x4001A27")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private Transform _dailyLoginCellsParent;

	[Token(Token = "0x4001A28")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private GameObject _partyXPStreakPrefab;

	[Token(Token = "0x4001A29")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private Transform _partyXPStreakParent;

	[Token(Token = "0x4001A2A")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private CreditsUpdateVfxData _collectVfxData;

	[Token(Token = "0x4001A2B")]
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	private float _delayBeforeShowingReward;

	[Token(Token = "0x4001A2C")]
	[FieldOffset(Offset = "0x118")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83C154", Offset = "0x83C154")]
	[SerializeField]
	private string _skipTrigger;

	[Token(Token = "0x4001A2D")]
	[FieldOffset(Offset = "0x120")]
	[SerializeField]
	private string _outTrigger;

	[Token(Token = "0x4001A2E")]
	[FieldOffset(Offset = "0x128")]
	[SerializeField]
	private string _endStateAnimName;

	[Token(Token = "0x4001A2F")]
	[FieldOffset(Offset = "0x130")]
	[SerializeField]
	private string _facebookAnimationBool;

	[Token(Token = "0x4001A30")]
	[FieldOffset(Offset = "0x138")]
	[SerializeField]
	private string _loyaltyTierAnimationBool;

	[Token(Token = "0x4001A31")]
	[FieldOffset(Offset = "0x140")]
	[SerializeField]
	private string _levelBonusInStateName;

	[Token(Token = "0x4001A32")]
	[FieldOffset(Offset = "0x148")]
	[SerializeField]
	private string _levelBonusOutTriggerName;

	[Token(Token = "0x4001A33")]
	[FieldOffset(Offset = "0x150")]
	[SerializeField]
	private string _facebookBonusInStateName;

	[Token(Token = "0x4001A34")]
	[FieldOffset(Offset = "0x158")]
	[SerializeField]
	private string _facebookBonusOutTriggerName;

	[Token(Token = "0x4001A35")]
	[FieldOffset(Offset = "0x160")]
	[SerializeField]
	private string _loyaltyBonusInStateName;

	[Token(Token = "0x4001A36")]
	[FieldOffset(Offset = "0x168")]
	[SerializeField]
	private string _loyaltyBonusOutTriggerName;

	[Token(Token = "0x4001A37")]
	[FieldOffset(Offset = "0x170")]
	[SerializeField]
	private float _delayBeforeStreakAnimation;

	[Token(Token = "0x4001A38")]
	[FieldOffset(Offset = "0x178")]
	[SerializeField]
	private Animator _totalBonusAmountAnimator;

	[Token(Token = "0x4001A39")]
	[FieldOffset(Offset = "0x180")]
	[SerializeField]
	private string _firstSizeTriggerName;

	[Token(Token = "0x4001A3A")]
	[FieldOffset(Offset = "0x188")]
	[SerializeField]
	private string _secondSizeTriggerName;

	[Token(Token = "0x4001A3B")]
	[FieldOffset(Offset = "0x190")]
	[SerializeField]
	private string _thirdSizeTriggerName;

	[Token(Token = "0x4001A3C")]
	[FieldOffset(Offset = "0x198")]
	[SerializeField]
	private string _rollupSoundEventName;

	[Token(Token = "0x4001A3D")]
	[FieldOffset(Offset = "0x1A0")]
	[SerializeField]
	private string _rollupStopSoundEventName;

	[Token(Token = "0x4001A3E")]
	[FieldOffset(Offset = "0x1A8")]
	[SerializeField]
	private Text _totalBonusAmount;

	[Token(Token = "0x4001A3F")]
	[FieldOffset(Offset = "0x1B0")]
	[SerializeField]
	private Text _numberOfFacebookFriends;

	[Token(Token = "0x4001A40")]
	[FieldOffset(Offset = "0x1B8")]
	[SerializeField]
	private Text _facebookFriendsBonusAmount;

	[Token(Token = "0x4001A41")]
	[FieldOffset(Offset = "0x1C0")]
	[SerializeField]
	private Text _loyaltyTierBonusAmount;

	[Token(Token = "0x4001A42")]
	[FieldOffset(Offset = "0x1C8")]
	[SerializeField]
	private Text _levelNumber;

	[Token(Token = "0x4001A43")]
	[FieldOffset(Offset = "0x1D0")]
	[SerializeField]
	private Text _levelBonusAmount;

	[Token(Token = "0x4001A44")]
	[FieldOffset(Offset = "0x1D8")]
	[SerializeField]
	private Text _collectPartyXPText;

	[Token(Token = "0x4001A45")]
	[FieldOffset(Offset = "0x1E0")]
	[SerializeField]
	private float _rollupDuration;

	[Token(Token = "0x4001A46")]
	private const string _kPartyXPNotFullLocalizationKey = "CollectBonus_desc";

	[Token(Token = "0x4001A47")]
	private const string _kPartyXPFullLocalizationKey = "CollectBonus_PartyXP_Full_desc";

	[Token(Token = "0x4001A48")]
	private const string _kCreditsToAddLocalizationKey = "CollectBonus_Additional_value";

	[Token(Token = "0x4001A49")]
	private const string _kNotificationPopup = "Popup_Notifications_OptIn";

	[Token(Token = "0x4001A4A")]
	[FieldOffset(Offset = "0x1E8")]
	private Animator _animator;

	[Token(Token = "0x4001A4B")]
	[FieldOffset(Offset = "0x1F0")]
	private bool _hasSkippedAnim;

	[Token(Token = "0x4001A4C")]
	[FieldOffset(Offset = "0x1F1")]
	private bool _hasStartedCollection;

	[Token(Token = "0x4001A4D")]
	[FieldOffset(Offset = "0x1F2")]
	private bool _isShowingSummary;

	[Token(Token = "0x4001A4E")]
	[FieldOffset(Offset = "0x1F8")]
	private UserState _userState;

	[Token(Token = "0x4001A4F")]
	[FieldOffset(Offset = "0x200")]
	private SimpleRoutine _animBoolsRoutine;

	[Token(Token = "0x4001A50")]
	[FieldOffset(Offset = "0x208")]
	private SimpleRoutine _animSequenceRoutine;

	[Token(Token = "0x4001A51")]
	[FieldOffset(Offset = "0x210")]
	private SimpleRoutine _collectSequenceRoutine;

	[Token(Token = "0x140000C0")]
	public event Action ReturnBonusCollectPressed
	{
		[Token(Token = "0x6001B16")]
		[Address(RVA = "0xA2957C", Offset = "0xA2957C", VA = "0xA2957C")]
		add
		{
		}
		[Token(Token = "0x6001B17")]
		[Address(RVA = "0xA29664", Offset = "0xA29664", VA = "0xA29664")]
		remove
		{
		}
	}

	[Token(Token = "0x6001B15")]
	[Address(RVA = "0xA29418", Offset = "0xA29418", VA = "0xA29418")]
	public ReturnBonusPanel()
	{
	}

	[Token(Token = "0x6001B18")]
	[Address(RVA = "0xA2974C", Offset = "0xA2974C", VA = "0xA2974C", Slot = "8")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6001B19")]
	[Address(RVA = "0xA2A52C", Offset = "0xA2A52C", VA = "0xA2A52C", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001B1A")]
	[Address(RVA = "0xA2990C", Offset = "0xA2990C", VA = "0xA2990C")]
	[DebuggerHidden]
	private IEnumerator SetAnimationBooleans()
	{
		return null;
	}

	[Token(Token = "0x6001B1B")]
	[Address(RVA = "0xA29978", Offset = "0xA29978", VA = "0xA29978")]
	private void CreateDailyStreakCells()
	{
	}

	[Token(Token = "0x6001B1C")]
	[Address(RVA = "0xA2A708", Offset = "0xA2A708", VA = "0xA2A708")]
	[DebuggerHidden]
	private IEnumerator WaitForStreakAnimationReady(GameObject currentCell, float ratio, int dayNumber)
	{
		return null;
	}

	[Token(Token = "0x6001B1D")]
	[Address(RVA = "0xA29B7C", Offset = "0xA29B7C", VA = "0xA29B7C")]
	private void SetBonusTexts()
	{
	}

	[Token(Token = "0x6001B1E")]
	[Address(RVA = "0xA2A34C", Offset = "0xA2A34C", VA = "0xA2A34C")]
	private void CreatePartyXPStreakCells()
	{
	}

	[Token(Token = "0x6001B1F")]
	[Address(RVA = "0xA2A7C8", Offset = "0xA2A7C8", VA = "0xA2A7C8", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001B20")]
	[Address(RVA = "0xA2A4C0", Offset = "0xA2A4C0", VA = "0xA2A4C0")]
	[DebuggerHidden]
	private IEnumerator StartAnimationSequence()
	{
		return null;
	}

	[Token(Token = "0x6001B21")]
	[Address(RVA = "0xA2A7F8", Offset = "0xA2A7F8", VA = "0xA2A7F8")]
	[DebuggerHidden]
	private IEnumerator RollupText(Text textField, long startAmount, long endAmount, string animationTriggerAfterRollup, string textTriggerName)
	{
		return null;
	}

	[Token(Token = "0x6001B22")]
	[Address(RVA = "0xA2A8E4", Offset = "0xA2A8E4", VA = "0xA2A8E4")]
	[DebuggerHidden]
	private IEnumerator DelayBeforeClosingPanel()
	{
		return null;
	}

	[Token(Token = "0x6001B23")]
	[Address(RVA = "0xA2A958", Offset = "0xA2A958", VA = "0xA2A958")]
	private void SkipOrClose()
	{
	}

	[Token(Token = "0x6001B24")]
	[Address(RVA = "0xA2AC7C", Offset = "0xA2AC7C", VA = "0xA2AC7C", Slot = "20")]
	public void OnPointerClick(PointerEventData eventData)
	{
	}

	[Token(Token = "0x6001B25")]
	[Address(RVA = "0xA2AC80", Offset = "0xA2AC80", VA = "0xA2AC80", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001B26")]
	[Address(RVA = "0xA2AC98", Offset = "0xA2AC98", VA = "0xA2AC98")]
	public void OnPanelClosedCollectCredits()
	{
	}

	[Token(Token = "0x6001B27")]
	[Address(RVA = "0xA2AA80", Offset = "0xA2AA80", VA = "0xA2AA80")]
	private void SkipAnimation()
	{
	}

	[Token(Token = "0x6001B28")]
	[Address(RVA = "0xA2A96C", Offset = "0xA2A96C", VA = "0xA2A96C")]
	private void ClosePanel()
	{
	}

	[Token(Token = "0x6001B29")]
	[Address(RVA = "0xA2AE10", Offset = "0xA2AE10", VA = "0xA2AE10")]
	[DebuggerHidden]
	private IEnumerator WaitForAnimAndCollect()
	{
		return null;
	}

	[Token(Token = "0x6001B2A")]
	[Address(RVA = "0xA2ADA4", Offset = "0xA2ADA4", VA = "0xA2ADA4")]
	[DebuggerHidden]
	private IEnumerator CollectBonusThenDeletePanel()
	{
		return null;
	}

	[Token(Token = "0x6001B2B")]
	[Address(RVA = "0xA2AE8C", Offset = "0xA2AE8C", VA = "0xA2AE8C", Slot = "21")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition populationInfo)
	{
	}
}
