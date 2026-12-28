using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000192")]
public class MinigameManager : ManagerSingleton<MinigameManager>
{
	[Serializable]
	[Token(Token = "0x2000193")]
	private class MinigameData
	{
		[Token(Token = "0x4000757")]
		[FieldOffset(Offset = "0x10")]
		public MinigameEventsData.MinigameType MinigameType;

		[Token(Token = "0x4000758")]
		[FieldOffset(Offset = "0x18")]
		public List<PaytableAsset> Paytables;

		[Token(Token = "0x4000759")]
		[FieldOffset(Offset = "0x20")]
		public List<ScriptedDemoStops> DemoStops;

		[Token(Token = "0x400075A")]
		[FieldOffset(Offset = "0x28")]
		public string InformationPopupType;

		[Token(Token = "0x600083D")]
		[Address(RVA = "0x18B5114", Offset = "0x18B5114", VA = "0x18B5114")]
		public MinigameData()
		{
		}
	}

	[Token(Token = "0x2000194")]
	private class MinigameInfo
	{
		[Token(Token = "0x400075B")]
		[FieldOffset(Offset = "0x10")]
		public MinigameBase Minigame;

		[Token(Token = "0x400075C")]
		[FieldOffset(Offset = "0x18")]
		public string EffectId;

		[Token(Token = "0x600083E")]
		[Address(RVA = "0x18B3F40", Offset = "0x18B3F40", VA = "0x18B3F40")]
		public MinigameInfo()
		{
		}
	}

	[Token(Token = "0x2000ADE")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820588", Offset = "0x820588")]
	private sealed class _003CActivateCurrentMinigameForPopup_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000AE1")]
		private sealed class _003CActivateCurrentMinigameForPopup_003Ec__AnonStorey2
		{
			[Token(Token = "0x40035F3")]
			[FieldOffset(Offset = "0x10")]
			internal MinigameInfo info;

			[Token(Token = "0x6004AF2")]
			[Address(RVA = "0x18B46B8", Offset = "0x18B46B8", VA = "0x18B46B8")]
			public _003CActivateCurrentMinigameForPopup_003Ec__AnonStorey2()
			{
			}

			[Token(Token = "0x6004AF3")]
			[Address(RVA = "0x18B4748", Offset = "0x18B4748", VA = "0x18B4748")]
			internal bool _003C_003Em__0()
			{
				return default;
			}
		}

		[Token(Token = "0x40035DF")]
		[FieldOffset(Offset = "0x10")]
		internal MinigameInfo info;

		[Token(Token = "0x40035E0")]
		[FieldOffset(Offset = "0x18")]
		internal string eventId;

		[Token(Token = "0x40035E1")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40035E2")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40035E3")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x40035E4")]
		[FieldOffset(Offset = "0x30")]
		private _003CActivateCurrentMinigameForPopup_003Ec__AnonStorey2 _0024locvar0;

		[Token(Token = "0x17000969")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004AE3")]
			[Address(RVA = "0x18B46C0", Offset = "0x18B46C0", VA = "0x18B46C0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700096A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004AE4")]
			[Address(RVA = "0x18B46C8", Offset = "0x18B46C8", VA = "0x18B46C8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004AE1")]
		[Address(RVA = "0x18B4518", Offset = "0x18B4518", VA = "0x18B4518")]
		[DebuggerHidden]
		public _003CActivateCurrentMinigameForPopup_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004AE2")]
		[Address(RVA = "0x18B4530", Offset = "0x18B4530", VA = "0x18B4530", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004AE5")]
		[Address(RVA = "0x18B46D0", Offset = "0x18B46D0", VA = "0x18B46D0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004AE6")]
		[Address(RVA = "0x18B46E4", Offset = "0x18B46E4", VA = "0x18B46E4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000ADF")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8205E8", Offset = "0x8205E8")]
	private sealed class _003CCreateMinigameContinueInfoPanel_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000AE2")]
		private sealed class _003CCreateMinigameContinueInfoPanel_003Ec__AnonStorey3
		{
			[Token(Token = "0x40035F4")]
			[FieldOffset(Offset = "0x10")]
			internal MinigameEventsData.MinigameDefinition currentMinigameDef;

			[Token(Token = "0x40035F5")]
			[FieldOffset(Offset = "0x28")]
			internal _003CCreateMinigameContinueInfoPanel_003Ec__Iterator1 _003C_003Ef__ref_00241;

			[Token(Token = "0x6004AF4")]
			[Address(RVA = "0x18B4E14", Offset = "0x18B4E14", VA = "0x18B4E14")]
			public _003CCreateMinigameContinueInfoPanel_003Ec__AnonStorey3()
			{
			}

			[Token(Token = "0x6004AF5")]
			[Address(RVA = "0x18B4F28", Offset = "0x18B4F28", VA = "0x18B4F28")]
			internal bool _003C_003Em__0(MinigameData x)
			{
				return default;
			}
		}

		[Token(Token = "0x40035E5")]
		[FieldOffset(Offset = "0x10")]
		internal string minigameEventId;

		[Token(Token = "0x40035E6")]
		[FieldOffset(Offset = "0x18")]
		internal PopupData _003CpopupDatabase_003E__0;

		[Token(Token = "0x40035E7")]
		[FieldOffset(Offset = "0x20")]
		internal MinigameData _003CsavedGameInfo_003E__0;

		[Token(Token = "0x40035E8")]
		[FieldOffset(Offset = "0x28")]
		internal PopupData.PopupDefinition _003CpopupDef_003E__0;

		[Token(Token = "0x40035E9")]
		[FieldOffset(Offset = "0x68")]
		internal bool _003CranPopup_003E__0;

		[Token(Token = "0x40035EA")]
		[FieldOffset(Offset = "0x70")]
		internal InformationSmallPopupPanel _003CnotificationPop_003E__1;

		[Token(Token = "0x40035EB")]
		[FieldOffset(Offset = "0x78")]
		internal MinigameManager _0024this;

		[Token(Token = "0x40035EC")]
		[FieldOffset(Offset = "0x80")]
		internal object _0024current;

		[Token(Token = "0x40035ED")]
		[FieldOffset(Offset = "0x88")]
		internal bool _0024disposing;

		[Token(Token = "0x40035EE")]
		[FieldOffset(Offset = "0x8C")]
		internal int _0024PC;

		[Token(Token = "0x40035EF")]
		[FieldOffset(Offset = "0x90")]
		private _003CCreateMinigameContinueInfoPanel_003Ec__AnonStorey3 _0024locvar0;

		[Token(Token = "0x40035F0")]
		[FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x1700096B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004AE9")]
			[Address(RVA = "0x18B4E1C", Offset = "0x18B4E1C", VA = "0x18B4E1C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700096C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004AEA")]
			[Address(RVA = "0x18B4E24", Offset = "0x18B4E24", VA = "0x18B4E24", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004AE7")]
		[Address(RVA = "0x18B4520", Offset = "0x18B4520", VA = "0x18B4520")]
		[DebuggerHidden]
		public _003CCreateMinigameContinueInfoPanel_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004AE8")]
		[Address(RVA = "0x18B4850", Offset = "0x18B4850", VA = "0x18B4850", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004AEB")]
		[Address(RVA = "0x18B4E2C", Offset = "0x18B4E2C", VA = "0x18B4E2C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004AEC")]
		[Address(RVA = "0x18B4E40", Offset = "0x18B4E40", VA = "0x18B4E40", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004AED")]
		[Address(RVA = "0x18B4EA4", Offset = "0x18B4EA4", VA = "0x18B4EA4")]
		private static bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x4000750")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<MinigameData> _minigameInfos;

	[Token(Token = "0x4000751")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _paytableNameSuffix;

	[Token(Token = "0x4000752")]
	[FieldOffset(Offset = "0x28")]
	private MinigameEventsData.MinigameDefinitionDictionaryValue.Dictionary _cachedMinigameDefs;

	[Token(Token = "0x4000753")]
	[FieldOffset(Offset = "0x30")]
	private Dictionary<string, MinigameInfo> _currentMinigameInfos;

	[Token(Token = "0x4000756")]
	[FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8204EC", Offset = "0x8204EC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8204EC", Offset = "0x8204EC")]
	private Action m_OnResumeMinigame;

	[Token(Token = "0x170000D2")]
	[field: Token(Token = "0x4000754")]
	[field: FieldOffset(Offset = "0x38")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820474", Offset = "0x820474")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x820474", Offset = "0x820474")]
	public Dictionary<string, string> IAPIdToMinigameId
	{
		[Token(Token = "0x600082F")]
		[Address(RVA = "0x18B3AE0", Offset = "0x18B3AE0", VA = "0x18B3AE0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820528", Offset = "0x820528")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000830")]
		[Address(RVA = "0x18B3AE8", Offset = "0x18B3AE8", VA = "0x18B3AE8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820538", Offset = "0x820538")]
		private set
		{
		}
	}

	[Token(Token = "0x170000D3")]
	[field: Token(Token = "0x4000755")]
	[field: FieldOffset(Offset = "0x40")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8204B0", Offset = "0x8204B0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8204B0", Offset = "0x8204B0")]
	public bool HasResumedMinigame
	{
		[Token(Token = "0x6000831")]
		[Address(RVA = "0x18B3AF0", Offset = "0x18B3AF0", VA = "0x18B3AF0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820548", Offset = "0x820548")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000832")]
		[Address(RVA = "0x18B3AF8", Offset = "0x18B3AF8", VA = "0x18B3AF8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820558", Offset = "0x820558")]
		private set
		{
		}
	}

	[Token(Token = "0x14000052")]
	public event Action OnResumeMinigame
	{
		[Token(Token = "0x6000833")]
		[Address(RVA = "0x18B3B04", Offset = "0x18B3B04", VA = "0x18B3B04")]
		add
		{
		}
		[Token(Token = "0x6000834")]
		[Address(RVA = "0x18B3BEC", Offset = "0x18B3BEC", VA = "0x18B3BEC")]
		remove
		{
		}
	}

	[Token(Token = "0x600082E")]
	[Address(RVA = "0x18B3A60", Offset = "0x18B3A60", VA = "0x18B3A60")]
	public MinigameManager()
	{
	}

	[Token(Token = "0x6000835")]
	[Address(RVA = "0x18B3CD4", Offset = "0x18B3CD4", VA = "0x18B3CD4", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6000836")]
	[Address(RVA = "0x18B3DE0", Offset = "0x18B3DE0", VA = "0x18B3DE0")]
	public void AddIdleMinigame(string minigameEventId, MinigameBase minigame)
	{
	}

	[Token(Token = "0x6000837")]
	[Address(RVA = "0x18B416C", Offset = "0x18B416C", VA = "0x18B416C")]
	public void ActivateMinigame(string minigameEventId, string effectId)
	{
	}

	[Token(Token = "0x6000838")]
	[Address(RVA = "0x18B447C", Offset = "0x18B447C", VA = "0x18B447C")]
	public void ActivateSavedMinigame(string minigameId)
	{
	}

	[Token(Token = "0x6000839")]
	[Address(RVA = "0x18B4364", Offset = "0x18B4364", VA = "0x18B4364")]
	[DebuggerHidden]
	private IEnumerator ActivateCurrentMinigameForPopup(string eventId, MinigameInfo info)
	{
		return null;
	}

	[Token(Token = "0x600083A")]
	[Address(RVA = "0x18B3588", Offset = "0x18B3588", VA = "0x18B3588")]
	public void RemoveMinigameSpecialEvent(string minigameEventId)
	{
	}

	[Token(Token = "0x600083B")]
	[Address(RVA = "0x18B43F0", Offset = "0x18B43F0", VA = "0x18B43F0")]
	[DebuggerHidden]
	private IEnumerator CreateMinigameContinueInfoPanel(string minigameEventId)
	{
		return null;
	}

	[Token(Token = "0x600083C")]
	[Address(RVA = "0x18B3F48", Offset = "0x18B3F48", VA = "0x18B3F48")]
	private void SwitchMinigamePaytable(MinigameBase minigame, MinigameEventsData.MinigameDefinition eventDef)
	{
	}
}
