using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004DC")]
public class NavigationSlotGrpController : MonoBehaviour
{
	[Token(Token = "0x2000D9D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x841A20", Offset = "0x841A20")]
	private sealed class _003CCheckDownload_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004447")]
		[FieldOffset(Offset = "0x10")]
		internal string sceneId;

		[Token(Token = "0x4004448")]
		[FieldOffset(Offset = "0x18")]
		internal List<SoftReference> _003Creferences_003E__0;

		[Token(Token = "0x4004449")]
		[FieldOffset(Offset = "0x20")]
		internal Reference<AssetsDownloadManager.VerificationResult> _003Cresult_003E__0;

		[Token(Token = "0x400444A")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x400444B")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x400444C")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000D33")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005853")]
			[Address(RVA = "0xAE57F8", Offset = "0xAE57F8", VA = "0xAE57F8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D34")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005854")]
			[Address(RVA = "0xAE5800", Offset = "0xAE5800", VA = "0xAE5800", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005851")]
		[Address(RVA = "0xAE55CC", Offset = "0xAE55CC", VA = "0xAE55CC")]
		[DebuggerHidden]
		public _003CCheckDownload_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005852")]
		[Address(RVA = "0xAE5650", Offset = "0xAE5650", VA = "0xAE5650", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005855")]
		[Address(RVA = "0xAE5808", Offset = "0xAE5808", VA = "0xAE5808", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005856")]
		[Address(RVA = "0xAE581C", Offset = "0xAE581C", VA = "0xAE581C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001DA1")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _slotId;

	[Token(Token = "0x4001DA2")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject _tooltipGameObject;

	[Token(Token = "0x4001DA3")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Text _tooltipText;

	[Token(Token = "0x4001DA4")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private string _lockedLvlDescLocalizationKey;

	[Token(Token = "0x4001DA5")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private string _lockedPWDescLocalizationKey;

	[Token(Token = "0x4001DA6")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private string _lockedLWDescLocalizationKey;

	[Token(Token = "0x4001DA7")]
	[FieldOffset(Offset = "0x48")]
	private Image _slotImage;

	[Token(Token = "0x4001DA8")]
	[FieldOffset(Offset = "0x50")]
	private Button _button;

	[Token(Token = "0x4001DA9")]
	[FieldOffset(Offset = "0x58")]
	private Animator _animator;

	[Token(Token = "0x4001DAA")]
	[FieldOffset(Offset = "0x60")]
	private Animator _tooltipAnimator;

	[Token(Token = "0x4001DAB")]
	private const string _kBaseLayerIndexName = "Base Layer";

	[Token(Token = "0x4001DAC")]
	private const string _kDownloadLayerIndexName = "Download Layer";

	[Token(Token = "0x4001DAD")]
	private const string _kLockedLayerIndexName = "Locked Layer";

	[Token(Token = "0x4001DAE")]
	private const string _kKillswitchLayerIndexName = "Killswitch Layer";

	[Token(Token = "0x4001DAF")]
	private const string _kTooltipTriggerOpen = "OpenIt";

	[Token(Token = "0x4001DB0")]
	private const string _kTooltipTriggerClose = "CloseIt";

	[Token(Token = "0x4001DB1")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8419E0", Offset = "0x8419E0")]
	private static Predicate<LoyaltyData.LoyaltyInfo> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x6001E57")]
	[Address(RVA = "0xAE442C", Offset = "0xAE442C", VA = "0xAE442C")]
	public NavigationSlotGrpController()
	{
	}

	[Token(Token = "0x6001E58")]
	[Address(RVA = "0xAE44A4", Offset = "0xAE44A4", VA = "0xAE44A4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001E59")]
	[Address(RVA = "0xAE45BC", Offset = "0xAE45BC", VA = "0xAE45BC")]
	public void Initalize(ImageWorldNavigationReference.SceneData worldData, WorldNavigationPanel worldNavigationPanel)
	{
	}

	[Token(Token = "0x6001E5A")]
	[Address(RVA = "0xAE4674", Offset = "0xAE4674", VA = "0xAE4674")]
	public void RefreshStatut()
	{
	}

	[Token(Token = "0x6001E5B")]
	[Address(RVA = "0xAE49EC", Offset = "0xAE49EC", VA = "0xAE49EC")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001E5C")]
	[Address(RVA = "0xAE4AA8", Offset = "0xAE4AA8", VA = "0xAE4AA8")]
	public void OnButtonClick()
	{
	}

	[Token(Token = "0x6001E5D")]
	[Address(RVA = "0xAE5408", Offset = "0xAE5408", VA = "0xAE5408")]
	public void DeactivateTooltip()
	{
	}

	[Token(Token = "0x6001E5E")]
	[Address(RVA = "0xAE5490", Offset = "0xAE5490", VA = "0xAE5490")]
	private void HandleOnSceneLoadExit(string sceneId)
	{
	}

	[Token(Token = "0x6001E5F")]
	[Address(RVA = "0xAE5560", Offset = "0xAE5560", VA = "0xAE5560")]
	[DebuggerHidden]
	public IEnumerator CheckDownload(string sceneId)
	{
		return null;
	}

	[Token(Token = "0x6001E60")]
	[Address(RVA = "0xAE4EC8", Offset = "0xAE4EC8", VA = "0xAE4EC8")]
	private string GetTextByUnlockConditions(List<SlotDatabase.UnlockCondition> listUnlockCondition)
	{
		return null;
	}

	[Token(Token = "0x6001E61")]
	[Address(RVA = "0xAE55D4", Offset = "0xAE55D4", VA = "0xAE55D4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x841A00", Offset = "0x841A00")]
	private void _003CAwake_003Em__0()
	{
	}

	[Token(Token = "0x6001E62")]
	[Address(RVA = "0xAE55D8", Offset = "0xAE55D8", VA = "0xAE55D8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x841A10", Offset = "0x841A10")]
	private static bool _003CGetTextByUnlockConditions_003Em__1(LoyaltyData.LoyaltyInfo x)
	{
		return default;
	}
}
