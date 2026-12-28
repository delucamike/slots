using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Il2CppDummyDll;
using UnityEngine.UI;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000050")]
internal class UIFakeStore : FakeStore
{
	[Token(Token = "0x2000051")]
	protected class DialogRequest
	{
		[Token(Token = "0x40000DD")]
		[FieldOffset(Offset = "0x10")]
		public string QueryText;

		[Token(Token = "0x40000DE")]
		[FieldOffset(Offset = "0x18")]
		public string OkayButtonText;

		[Token(Token = "0x40000DF")]
		[FieldOffset(Offset = "0x20")]
		public string CancelButtonText;

		[Token(Token = "0x40000E0")]
		[FieldOffset(Offset = "0x28")]
		public List<string> Options;

		[Token(Token = "0x40000E1")]
		[FieldOffset(Offset = "0x30")]
		public Action<bool, int> Callback;

		[Token(Token = "0x600011B")]
		[Address(RVA = "0x19AC3DC", Offset = "0x19AC3DC", VA = "0x19AC3DC")]
		public DialogRequest()
		{
		}
	}

	[Token(Token = "0x2000052")]
	protected class LifecycleNotifier : MonoBehaviour
	{
		[Token(Token = "0x40000E2")]
		[FieldOffset(Offset = "0x18")]
		public Action OnDestroyCallback;

		[Token(Token = "0x600011C")]
		[Address(RVA = "0x19AD898", Offset = "0x19AD898", VA = "0x19AD898")]
		private void OnDestroy()
		{
		}

		[Token(Token = "0x600011D")]
		[Address(RVA = "0x19AD8AC", Offset = "0x19AD8AC", VA = "0x19AD8AC")]
		public LifecycleNotifier()
		{
		}
	}

	[Token(Token = "0x40000D7")]
	[FieldOffset(Offset = "0x50")]
	private DialogRequest m_CurrentDialog;

	[Token(Token = "0x40000D8")]
	[FieldOffset(Offset = "0x58")]
	private int m_LastSelectedDropdownIndex;

	[Token(Token = "0x40000D9")]
	[FieldOffset(Offset = "0x60")]
	private GameObject UIFakeStoreCanvasPrefab;

	[Token(Token = "0x40000DA")]
	[FieldOffset(Offset = "0x68")]
	private Canvas m_Canvas;

	[Token(Token = "0x40000DB")]
	[FieldOffset(Offset = "0x70")]
	private GameObject m_EventSystem;

	[Token(Token = "0x40000DC")]
	[FieldOffset(Offset = "0x78")]
	private string m_ParentGameObjectPath;

	[Token(Token = "0x6000105")]
	[Address(RVA = "0x19AB860", Offset = "0x19AB860", VA = "0x19AB860")]
	public UIFakeStore()
	{
	}

	[Token(Token = "0x6000106")]
	protected override bool StartUI<T>(object model, DialogType dialogType, Action<bool, T> callback)
	{
		return default;
	}

	[Token(Token = "0x6000107")]
	[Address(RVA = "0x19AC2DC", Offset = "0x19AC2DC", VA = "0x19AC2DC")]
	private bool StartUI(string queryText, string okayButtonText, string cancelButtonText, List<string> options, Action<bool, int> callback)
	{
		return default;
	}

	[Token(Token = "0x6000108")]
	[Address(RVA = "0x19AC3E4", Offset = "0x19AC3E4", VA = "0x19AC3E4")]
	private void InstantiateDialog()
	{
	}

	[Token(Token = "0x6000109")]
	[Address(RVA = "0x19AD1F4", Offset = "0x19AD1F4", VA = "0x19AD1F4")]
	private string CreatePurchaseQuestion(ProductDefinition definition)
	{
		return null;
	}

	[Token(Token = "0x600010A")]
	[Address(RVA = "0x19AD294", Offset = "0x19AD294", VA = "0x19AD294")]
	private string CreateRetrieveProductsQuestion(ReadOnlyCollection<ProductDefinition> definitions)
	{
		return null;
	}

	[Token(Token = "0x600010B")]
	[Address(RVA = "0x19ACF3C", Offset = "0x19ACF3C", VA = "0x19ACF3C")]
	private Button GetOkayButton()
	{
		return null;
	}

	[Token(Token = "0x600010C")]
	[Address(RVA = "0x19ACFE8", Offset = "0x19ACFE8", VA = "0x19ACFE8")]
	private Button GetCancelButton()
	{
		return null;
	}

	[Token(Token = "0x600010D")]
	[Address(RVA = "0x19AD168", Offset = "0x19AD168", VA = "0x19AD168")]
	private GameObject GetCancelButtonGameObject()
	{
		return null;
	}

	[Token(Token = "0x600010E")]
	[Address(RVA = "0x19ACCF0", Offset = "0x19ACCF0", VA = "0x19ACCF0")]
	private Text GetOkayButtonText()
	{
		return null;
	}

	[Token(Token = "0x600010F")]
	[Address(RVA = "0x19ACD9C", Offset = "0x19ACD9C", VA = "0x19ACD9C")]
	private Text GetCancelButtonText()
	{
		return null;
	}

	[Token(Token = "0x6000110")]
	[Address(RVA = "0x19ACE48", Offset = "0x19ACE48", VA = "0x19ACE48")]
	private Dropdown GetDropdown()
	{
		return null;
	}

	[Token(Token = "0x6000111")]
	[Address(RVA = "0x19AD0DC", Offset = "0x19AD0DC", VA = "0x19AD0DC")]
	private GameObject GetDropdownContainerGameObject()
	{
		return null;
	}

	[Token(Token = "0x6000112")]
	[Address(RVA = "0x19AD4D4", Offset = "0x19AD4D4", VA = "0x19AD4D4")]
	private void OkayButtonClicked()
	{
	}

	[Token(Token = "0x6000113")]
	[Address(RVA = "0x19AD744", Offset = "0x19AD744", VA = "0x19AD744")]
	private void CancelButtonClicked()
	{
	}

	[Token(Token = "0x6000114")]
	[Address(RVA = "0x19AD7E0", Offset = "0x19AD7E0", VA = "0x19AD7E0")]
	private void DropdownValueChanged(int selectedItem)
	{
	}

	[Token(Token = "0x6000115")]
	[Address(RVA = "0x19AD588", Offset = "0x19AD588", VA = "0x19AD588")]
	private void CloseDialog()
	{
	}

	[Token(Token = "0x6000116")]
	[Address(RVA = "0x19AC3CC", Offset = "0x19AC3CC", VA = "0x19AC3CC")]
	public bool IsShowingDialog()
	{
		return default;
	}

	[Token(Token = "0x6000117")]
	[Address(RVA = "0x19AD7E8", Offset = "0x19AD7E8", VA = "0x19AD7E8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x810FA0", Offset = "0x810FA0")]
	private void _003CInstantiateDialog_003Eb__16_0()
	{
	}

	[Token(Token = "0x6000118")]
	[Address(RVA = "0x19AD7F0", Offset = "0x19AD7F0", VA = "0x19AD7F0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x810FB0", Offset = "0x810FB0")]
	private void _003CInstantiateDialog_003Eb__16_1()
	{
	}

	[Token(Token = "0x6000119")]
	[Address(RVA = "0x19AD7F4", Offset = "0x19AD7F4", VA = "0x19AD7F4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x810FC0", Offset = "0x810FC0")]
	private void _003CInstantiateDialog_003Eb__16_2()
	{
	}

	[Token(Token = "0x600011A")]
	[Address(RVA = "0x19AD7F8", Offset = "0x19AD7F8", VA = "0x19AD7F8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x810FD0", Offset = "0x810FD0")]
	private void _003CInstantiateDialog_003Eb__16_3(int selectedItem)
	{
	}
}
