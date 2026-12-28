using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Token(Token = "0x20005A6")]
public class DebugDynamicPaytablePanel : MonoBehaviour
{
	[Token(Token = "0x40020F0")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Transform _content;

	[Token(Token = "0x40020F1")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject _scrollRect;

	[Token(Token = "0x40020F2")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Button _buttonPrefab;

	[Token(Token = "0x40020F3")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Text _currentSlotPaytable;

	[Token(Token = "0x40020F4")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Text _currentMetaFeaturePaytable;

	[Token(Token = "0x40020F5")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Text _slotForcedText;

	[Token(Token = "0x40020F6")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private Text _metaFeatureForcedText;

	[Token(Token = "0x40020F7")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private Text _payoutOverride;

	[Token(Token = "0x40020F8")]
	[FieldOffset(Offset = "0x58")]
	private bool _paytablesShown;

	[Token(Token = "0x40020F9")]
	[FieldOffset(Offset = "0x60")]
	private List<Button> _buttons;

	[Token(Token = "0x40020FA")]
	[FieldOffset(Offset = "0x68")]
	private DynamicRTPProvider _dynamicRTPProvider;

	[Token(Token = "0x60020CF")]
	[Address(RVA = "0x95B0B0", Offset = "0x95B0B0", VA = "0x95B0B0")]
	public DebugDynamicPaytablePanel()
	{
	}

	[Token(Token = "0x60020D0")]
	[Address(RVA = "0x95B0B8", Offset = "0x95B0B8", VA = "0x95B0B8")]
	private void Awake()
	{
	}

	[Token(Token = "0x60020D1")]
	[Address(RVA = "0x95B300", Offset = "0x95B300", VA = "0x95B300")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60020D2")]
	[Address(RVA = "0x95B698", Offset = "0x95B698", VA = "0x95B698")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60020D3")]
	[Address(RVA = "0x95B6A4", Offset = "0x95B6A4", VA = "0x95B6A4")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60020D4")]
	[Address(RVA = "0x95B6A8", Offset = "0x95B6A8", VA = "0x95B6A8")]
	public void ReleaseForcedSlotPaytable()
	{
	}

	[Token(Token = "0x60020D5")]
	[Address(RVA = "0x95B6AC", Offset = "0x95B6AC", VA = "0x95B6AC")]
	public void ReleaseForcedMetaFeaturePaytable()
	{
	}

	[Token(Token = "0x60020D6")]
	[Address(RVA = "0x95B6B0", Offset = "0x95B6B0", VA = "0x95B6B0")]
	public void ShowAvailableSlotPaytables()
	{
	}

	[Token(Token = "0x60020D7")]
	[Address(RVA = "0x95BC94", Offset = "0x95BC94", VA = "0x95BC94")]
	public void ShowAvailableMetaFeaturePaytables()
	{
	}

	[Token(Token = "0x60020D8")]
	[Address(RVA = "0x95B69C", Offset = "0x95B69C", VA = "0x95B69C")]
	private void UpdateSlotForcedText()
	{
	}

	[Token(Token = "0x60020D9")]
	[Address(RVA = "0x95B6A0", Offset = "0x95B6A0", VA = "0x95B6A0")]
	private void UpdateMetaFeatureForcedText()
	{
	}

	[Token(Token = "0x60020DA")]
	[Address(RVA = "0x95B754", Offset = "0x95B754", VA = "0x95B754")]
	private void ShowDynamicPaytables(Action<DynamicRTPInfos.Type> callback)
	{
	}

	[Token(Token = "0x60020DB")]
	[Address(RVA = "0x95B510", Offset = "0x95B510", VA = "0x95B510")]
	private void HideDynamicPaytables()
	{
	}

	[Token(Token = "0x60020DC")]
	[Address(RVA = "0x95BD48", Offset = "0x95BD48", VA = "0x95BD48")]
	private void OnClickForceSlotPaytable(DynamicRTPInfos.Type dynamicRTPInfoType)
	{
	}

	[Token(Token = "0x60020DD")]
	[Address(RVA = "0x95BD4C", Offset = "0x95BD4C", VA = "0x95BD4C")]
	private void OnClickForceMetaFeaturePaytable(DynamicRTPInfos.Type dynamicRTPInfoType)
	{
	}

	[Token(Token = "0x60020DE")]
	[Address(RVA = "0x95BD50", Offset = "0x95BD50", VA = "0x95BD50")]
	private void OnCurrenPaytableTypeChanged(string paytableReceiverId, DynamicRTPInfos.Type currentType)
	{
	}

	[Token(Token = "0x60020DF")]
	[Address(RVA = "0x95BE48", Offset = "0x95BE48", VA = "0x95BE48")]
	private void OnPayoutOverrideUsed(SlotPayoutOverride payoutOverride)
	{
	}

	[Token(Token = "0x60020E0")]
	[Address(RVA = "0x95BEF8", Offset = "0x95BEF8", VA = "0x95BEF8")]
	private void SceneChanged(Scene scn1, Scene scn2)
	{
	}
}
