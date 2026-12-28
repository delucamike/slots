using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20002A3")]
public class PickerItem : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20002A4")]
	public class PickerItemData
	{
		[Token(Token = "0x4000F97")]
		[FieldOffset(Offset = "0x10")]
		public long ItemValue;

		[Token(Token = "0x4000F98")]
		[FieldOffset(Offset = "0x18")]
		public int ItemMultiplier;

		[Token(Token = "0x4000F99")]
		[FieldOffset(Offset = "0x20")]
		public string ItemName;

		[Token(Token = "0x600107E")]
		[Address(RVA = "0x1872A90", Offset = "0x1872A90", VA = "0x1872A90")]
		public PickerItemData(long itemValue, int itemMultiplier, string itemName)
		{
		}
	}

	[Token(Token = "0x4000F8E")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject _vfxObject;

	[Token(Token = "0x4000F8F")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private GameObject _vfxBonusReveal;

	[Token(Token = "0x4000F90")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private GameObject _icon;

	[Token(Token = "0x4000F91")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82CED8", Offset = "0x82CED8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82CED8", Offset = "0x82CED8")]
	private Action<PickerItem> m_OnItemSelected;

	[Token(Token = "0x4000F92")]
	[FieldOffset(Offset = "0x40")]
	private Button _pickerButton;

	[Token(Token = "0x4000F93")]
	[FieldOffset(Offset = "0x48")]
	private Text _itemLabel;

	[Token(Token = "0x4000F94")]
	[FieldOffset(Offset = "0x50")]
	private Animator _animator;

	[Token(Token = "0x4000F95")]
	private const string kDefaultItemName = "PickerItem";

	[Token(Token = "0x4000F96")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82CF14", Offset = "0x82CF14")]
	private static Action<PickerItem> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x170001C9")]
	[field: Token(Token = "0x4000F8D")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82CE6C", Offset = "0x82CE6C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82CE6C", Offset = "0x82CE6C")]
	public PickerItemData Data
	{
		[Token(Token = "0x6001070")]
		[Address(RVA = "0x18724C4", Offset = "0x18724C4", VA = "0x18724C4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82CF24", Offset = "0x82CF24")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001071")]
		[Address(RVA = "0x18724CC", Offset = "0x18724CC", VA = "0x18724CC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82CF34", Offset = "0x82CF34")]
		private set
		{
		}
	}

	[Token(Token = "0x170001CA")]
	public Button PickerButton
	{
		[Token(Token = "0x6001074")]
		[Address(RVA = "0x18726A4", Offset = "0x18726A4", VA = "0x18726A4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170001CB")]
	public Text ItemLabel
	{
		[Token(Token = "0x6001075")]
		[Address(RVA = "0x1872744", Offset = "0x1872744", VA = "0x1872744")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170001CC")]
	public Animator Animator
	{
		[Token(Token = "0x6001076")]
		[Address(RVA = "0x18727E8", Offset = "0x18727E8", VA = "0x18727E8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1400008B")]
	public event Action<PickerItem> OnItemSelected
	{
		[Token(Token = "0x6001072")]
		[Address(RVA = "0x18724D4", Offset = "0x18724D4", VA = "0x18724D4")]
		add
		{
		}
		[Token(Token = "0x6001073")]
		[Address(RVA = "0x18725BC", Offset = "0x18725BC", VA = "0x18725BC")]
		remove
		{
		}
	}

	[Token(Token = "0x600106F")]
	[Address(RVA = "0x1872400", Offset = "0x1872400", VA = "0x1872400")]
	public PickerItem()
	{
	}

	[Token(Token = "0x6001077")]
	[Address(RVA = "0x1872888", Offset = "0x1872888", VA = "0x1872888")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001078")]
	[Address(RVA = "0x18729B8", Offset = "0x18729B8", VA = "0x18729B8")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001079")]
	[Address(RVA = "0x1872A08", Offset = "0x1872A08", VA = "0x1872A08")]
	public void SetData(long itemValue, int itemMultiplier = 1, string itemName = "PickerItem")
	{
	}

	[Token(Token = "0x600107A")]
	[Address(RVA = "0x1872AD4", Offset = "0x1872AD4", VA = "0x1872AD4")]
	public void SelectItem()
	{
	}

	[Token(Token = "0x600107B")]
	[Address(RVA = "0x1872890", Offset = "0x1872890", VA = "0x1872890")]
	public void ShowValueLabel(bool shouldShow)
	{
	}

	[Token(Token = "0x600107C")]
	[Address(RVA = "0x1872B34", Offset = "0x1872B34", VA = "0x1872B34")]
	public void ShowVFX(bool shouldShow)
	{
	}

	[Token(Token = "0x600107D")]
	[Address(RVA = "0x1872BE8", Offset = "0x1872BE8", VA = "0x1872BE8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82CF44", Offset = "0x82CF44")]
	private static void _003COnItemSelected_003Em__0(PickerItem P_0)
	{
	}
}
