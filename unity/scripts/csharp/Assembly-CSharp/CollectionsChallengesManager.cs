using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;

[Token(Token = "0x2000177")]
public class CollectionsChallengesManager : ManagerSingleton<CollectionsChallengesManager>
{
	[Token(Token = "0x2000AB8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F858", Offset = "0x81F858")]
	private sealed class _003CWaitAndRegister_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400353B")]
		[FieldOffset(Offset = "0x10")]
		internal CollectionsChallengesManager _0024this;

		[Token(Token = "0x400353C")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x400353D")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x400353E")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x400353F")]
		[FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x1700093D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004A37")]
			[Address(RVA = "0x93E8BC", Offset = "0x93E8BC", VA = "0x93E8BC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700093E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004A38")]
			[Address(RVA = "0x93E8C4", Offset = "0x93E8C4", VA = "0x93E8C4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004A35")]
		[Address(RVA = "0x93E5E8", Offset = "0x93E5E8", VA = "0x93E5E8")]
		[DebuggerHidden]
		public _003CWaitAndRegister_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004A36")]
		[Address(RVA = "0x93E5F0", Offset = "0x93E5F0", VA = "0x93E5F0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004A39")]
		[Address(RVA = "0x93E8CC", Offset = "0x93E8CC", VA = "0x93E8CC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004A3A")]
		[Address(RVA = "0x93E8E0", Offset = "0x93E8E0", VA = "0x93E8E0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004A3B")]
		[Address(RVA = "0x93E944", Offset = "0x93E944", VA = "0x93E944")]
		private static bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000AB9")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F8B8", Offset = "0x81F8B8")]
	private sealed class _003COnUserLoadedWaitForChallenges_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003540")]
		[FieldOffset(Offset = "0x10")]
		internal CollectionsChallengesManager _0024this;

		[Token(Token = "0x4003541")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003542")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003543")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x4003544")]
		[FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x1700093F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004A3E")]
			[Address(RVA = "0xA7DD2C", Offset = "0xA7DD2C", VA = "0xA7DD2C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000940")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004A3F")]
			[Address(RVA = "0xA7DD34", Offset = "0xA7DD34", VA = "0xA7DD34", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004A3C")]
		[Address(RVA = "0xA7B284", Offset = "0xA7B284", VA = "0xA7B284")]
		[DebuggerHidden]
		public _003COnUserLoadedWaitForChallenges_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004A3D")]
		[Address(RVA = "0xA7DB24", Offset = "0xA7DB24", VA = "0xA7DB24", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004A40")]
		[Address(RVA = "0xA7DD3C", Offset = "0xA7DD3C", VA = "0xA7DD3C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004A41")]
		[Address(RVA = "0xA7DD50", Offset = "0xA7DD50", VA = "0xA7DD50", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004A42")]
		[Address(RVA = "0xA7DDB4", Offset = "0xA7DDB4", VA = "0xA7DDB4")]
		private static bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000ABA")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F918", Offset = "0x81F918")]
	private sealed class _003CCreateNextChallengeOnSlot_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003545")]
		[FieldOffset(Offset = "0x10")]
		internal string slotId;

		[Token(Token = "0x4003546")]
		[FieldOffset(Offset = "0x18")]
		internal List<ChallengeFactory.ChallengeData> _003CchallengeDatas_003E__0;

		[Token(Token = "0x4003547")]
		[FieldOffset(Offset = "0x20")]
		internal Challenge _003Cchallenge_003E__0;

		[Token(Token = "0x4003548")]
		[FieldOffset(Offset = "0x28")]
		internal CollectionsChallengesManager _0024this;

		[Token(Token = "0x4003549")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x400354A")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x400354B")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x400354C")]
		[FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000941")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004A45")]
			[Address(RVA = "0xA7D964", Offset = "0xA7D964", VA = "0xA7D964", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000942")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004A46")]
			[Address(RVA = "0xA7D96C", Offset = "0xA7D96C", VA = "0xA7D96C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004A43")]
		[Address(RVA = "0xA7BBB8", Offset = "0xA7BBB8", VA = "0xA7BBB8")]
		[DebuggerHidden]
		public _003CCreateNextChallengeOnSlot_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004A44")]
		[Address(RVA = "0xA7D54C", Offset = "0xA7D54C", VA = "0xA7D54C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004A47")]
		[Address(RVA = "0xA7D974", Offset = "0xA7D974", VA = "0xA7D974", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004A48")]
		[Address(RVA = "0xA7D988", Offset = "0xA7D988", VA = "0xA7D988", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004A49")]
		[Address(RVA = "0xA7D9EC", Offset = "0xA7D9EC", VA = "0xA7D9EC")]
		private static bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000ABC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F988", Offset = "0x81F988")]
	private sealed class _003CCheatCompleteCurrentTier_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000ABF")]
		private sealed class _003CCheatCompleteCurrentTier_003Ec__AnonStorey5
		{
			[Token(Token = "0x400355F")]
			[FieldOffset(Offset = "0x10")]
			internal string currentSlotId;

			[Token(Token = "0x4003560")]
			[FieldOffset(Offset = "0x18")]
			internal string challengeId;

			[Token(Token = "0x4003561")]
			[FieldOffset(Offset = "0x20")]
			internal _003CCheatCompleteCurrentTier_003Ec__Iterator3 _003C_003Ef__ref_00243;

			[Token(Token = "0x6004A55")]
			[Address(RVA = "0xA7D2C4", Offset = "0xA7D2C4", VA = "0xA7D2C4")]
			public _003CCheatCompleteCurrentTier_003Ec__AnonStorey5()
			{
			}

			[Token(Token = "0x6004A56")]
			[Address(RVA = "0xA7D354", Offset = "0xA7D354", VA = "0xA7D354")]
			internal bool _003C_003Em__0(Challenge c)
			{
				return default;
			}
		}

		[Token(Token = "0x400354E")]
		[FieldOffset(Offset = "0x10")]
		internal TieredCollectionsData _003CcollectionsDatabase_003E__0;

		[Token(Token = "0x400354F")]
		[FieldOffset(Offset = "0x18")]
		internal SerializedUserData _003CserializedUserData_003E__0;

		[Token(Token = "0x4003550")]
		[FieldOffset(Offset = "0x20")]
		internal int _003CpiecesUnlocked_003E__0;

		[Token(Token = "0x4003551")]
		[FieldOffset(Offset = "0x24")]
		internal int _003CnumberOfPiecesLeft_003E__0;

		[Token(Token = "0x4003552")]
		[FieldOffset(Offset = "0x28")]
		internal SlotMachine _003CcurrentSlotMachine_003E__0;

		[Token(Token = "0x4003553")]
		[FieldOffset(Offset = "0x30")]
		internal CollectionsUnlockHandler _003CcollectionsHandler_003E__0;

		[Token(Token = "0x4003554")]
		[FieldOffset(Offset = "0x38")]
		internal int _003Ci_003E__1;

		[Token(Token = "0x4003555")]
		[FieldOffset(Offset = "0x40")]
		internal List<Challenge> _003CcollectionChallenges_003E__2;

		[Token(Token = "0x4003556")]
		[FieldOffset(Offset = "0x48")]
		internal Challenge _003CcurrentSlotChallenge_003E__3;

		[Token(Token = "0x4003557")]
		[FieldOffset(Offset = "0x50")]
		internal CollectionsChallengesManager _0024this;

		[Token(Token = "0x4003558")]
		[FieldOffset(Offset = "0x58")]
		internal object _0024current;

		[Token(Token = "0x4003559")]
		[FieldOffset(Offset = "0x60")]
		internal bool _0024disposing;

		[Token(Token = "0x400355A")]
		[FieldOffset(Offset = "0x64")]
		internal int _0024PC;

		[Token(Token = "0x400355B")]
		[FieldOffset(Offset = "0x68")]
		private _003CCheatCompleteCurrentTier_003Ec__AnonStorey5 _0024locvar0;

		[Token(Token = "0x17000943")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004A4E")]
			[Address(RVA = "0xA7D2CC", Offset = "0xA7D2CC", VA = "0xA7D2CC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000944")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004A4F")]
			[Address(RVA = "0xA7D2D4", Offset = "0xA7D2D4", VA = "0xA7D2D4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004A4C")]
		[Address(RVA = "0xA7C780", Offset = "0xA7C780", VA = "0xA7C780")]
		[DebuggerHidden]
		public _003CCheatCompleteCurrentTier_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6004A4D")]
		[Address(RVA = "0xA7CC7C", Offset = "0xA7CC7C", VA = "0xA7CC7C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004A50")]
		[Address(RVA = "0xA7D2DC", Offset = "0xA7D2DC", VA = "0xA7D2DC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004A51")]
		[Address(RVA = "0xA7D2F0", Offset = "0xA7D2F0", VA = "0xA7D2F0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40006A6")]
	[FieldOffset(Offset = "0x0")]
	public static string sCollectionsChallengeCategory;

	[Token(Token = "0x40006A7")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F780", Offset = "0x81F780")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81F780", Offset = "0x81F780")]
	private Action<string> m_OnCollectionChallengeComplete;

	[Token(Token = "0x40006A8")]
	[FieldOffset(Offset = "0x20")]
	private List<string> _collectionRewardsToApply;

	[Token(Token = "0x170000C2")]
	[field: Token(Token = "0x40006A9")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F7BC", Offset = "0x81F7BC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81F7BC", Offset = "0x81F7BC")]
	public bool IsLoaded
	{
		[Token(Token = "0x6000731")]
		[Address(RVA = "0xA7ADCC", Offset = "0xA7ADCC", VA = "0xA7ADCC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F7F8", Offset = "0x81F7F8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000732")]
		[Address(RVA = "0xA7ADD4", Offset = "0xA7ADD4", VA = "0xA7ADD4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F808", Offset = "0x81F808")]
		private set
		{
		}
	}

	[Token(Token = "0x1400004F")]
	public event Action<string> OnCollectionChallengeComplete
	{
		[Token(Token = "0x600072F")]
		[Address(RVA = "0xA7ABFC", Offset = "0xA7ABFC", VA = "0xA7ABFC")]
		add
		{
		}
		[Token(Token = "0x6000730")]
		[Address(RVA = "0xA7ACE4", Offset = "0xA7ACE4", VA = "0xA7ACE4")]
		remove
		{
		}
	}

	[Token(Token = "0x600072E")]
	[Address(RVA = "0xA7AB64", Offset = "0xA7AB64", VA = "0xA7AB64")]
	public CollectionsChallengesManager()
	{
	}

	[Token(Token = "0x6000733")]
	[Address(RVA = "0xA7ADE0", Offset = "0xA7ADE0", VA = "0xA7ADE0")]
	public List<Challenge> GetCollectionsChallenges()
	{
		return null;
	}

	[Token(Token = "0x6000734")]
	[Address(RVA = "0xA7AE94", Offset = "0xA7AE94", VA = "0xA7AE94", Slot = "5")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6000735")]
	[Address(RVA = "0xA7AF98", Offset = "0xA7AF98", VA = "0xA7AF98", Slot = "7")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6000736")]
	[Address(RVA = "0xA7AF2C", Offset = "0xA7AF2C", VA = "0xA7AF2C")]
	[DebuggerHidden]
	private IEnumerator WaitAndRegister()
	{
		return null;
	}

	[Token(Token = "0x6000737")]
	[Address(RVA = "0xA7B198", Offset = "0xA7B198", VA = "0xA7B198")]
	private void OnUserLoaded()
	{
	}

	[Token(Token = "0x6000738")]
	[Address(RVA = "0xA7B218", Offset = "0xA7B218", VA = "0xA7B218")]
	[DebuggerHidden]
	private IEnumerator OnUserLoadedWaitForChallenges()
	{
		return null;
	}

	[Token(Token = "0x6000739")]
	[Address(RVA = "0xA7B28C", Offset = "0xA7B28C", VA = "0xA7B28C")]
	private void OnLevelUp(int level)
	{
	}

	[Token(Token = "0x600073A")]
	[Address(RVA = "0xA7B5F8", Offset = "0xA7B5F8", VA = "0xA7B5F8")]
	private void OnSlotsUnlocked(List<string> unlockedSlots)
	{
	}

	[Token(Token = "0x600073B")]
	[Address(RVA = "0xA7B8E0", Offset = "0xA7B8E0", VA = "0xA7B8E0")]
	private void OnEllenPointsSlotUnlocked(string slotId)
	{
	}

	[Token(Token = "0x600073C")]
	[Address(RVA = "0xA7B850", Offset = "0xA7B850", VA = "0xA7B850")]
	private void CreateChallengeForNewSlot(string slotId)
	{
	}

	[Token(Token = "0x600073D")]
	[Address(RVA = "0xA7B374", Offset = "0xA7B374", VA = "0xA7B374")]
	private void CreateCollectionsChallenges()
	{
	}

	[Token(Token = "0x600073E")]
	[Address(RVA = "0xA7BA08", Offset = "0xA7BA08", VA = "0xA7BA08")]
	private void AddChallengeCompleteListeners()
	{
	}

	[Token(Token = "0x600073F")]
	[Address(RVA = "0xA7B97C", Offset = "0xA7B97C", VA = "0xA7B97C")]
	[DebuggerHidden]
	private IEnumerator CreateNextChallengeOnSlot(string slotId)
	{
		return null;
	}

	[Token(Token = "0x6000740")]
	[Address(RVA = "0xA7BBC0", Offset = "0xA7BBC0", VA = "0xA7BBC0")]
	private void VerifyCollectionChallenges()
	{
	}

	[Token(Token = "0x6000741")]
	[Address(RVA = "0xA7BFA4", Offset = "0xA7BFA4", VA = "0xA7BFA4")]
	private void OnCollectionChallengeCompleted(Challenge challenge)
	{
	}

	[Token(Token = "0x6000742")]
	[Address(RVA = "0xA7C5CC", Offset = "0xA7C5CC", VA = "0xA7C5CC")]
	public void ApplyCollectionRewards()
	{
	}

	[Token(Token = "0x6000743")]
	[Address(RVA = "0xA7C714", Offset = "0xA7C714", VA = "0xA7C714")]
	[DebuggerHidden]
	public IEnumerator CheatCompleteCurrentTier()
	{
		return null;
	}

	[Token(Token = "0x6000744")]
	[Address(RVA = "0xA7C788", Offset = "0xA7C788", VA = "0xA7C788")]
	public void CheatUnlockCurrentPiece()
	{
	}
}
