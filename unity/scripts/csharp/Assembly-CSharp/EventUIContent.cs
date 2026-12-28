using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000356")]
public class EventUIContent : MonoBehaviour
{
	[Token(Token = "0x2000CB7")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83520C", Offset = "0x83520C")]
	private sealed class _003CLoadIconAsync_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003F72")]
		[FieldOffset(Offset = "0x10")]
		internal SoftReference iconRef;

		[Token(Token = "0x4003F73")]
		[FieldOffset(Offset = "0x18")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__0;

		[Token(Token = "0x4003F74")]
		[FieldOffset(Offset = "0x20")]
		internal RectTransform _003CrectTransform_003E__0;

		[Token(Token = "0x4003F75")]
		[FieldOffset(Offset = "0x28")]
		internal EventUIContent _0024this;

		[Token(Token = "0x4003F76")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003F77")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F78")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000BE3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60053BC")]
			[Address(RVA = "0x9F8964", Offset = "0x9F8964", VA = "0x9F8964", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BE4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60053BD")]
			[Address(RVA = "0x9F896C", Offset = "0x9F896C", VA = "0x9F896C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60053BA")]
		[Address(RVA = "0x9F8434", Offset = "0x9F8434", VA = "0x9F8434")]
		[DebuggerHidden]
		public _003CLoadIconAsync_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60053BB")]
		[Address(RVA = "0x9F8580", Offset = "0x9F8580", VA = "0x9F8580", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60053BE")]
		[Address(RVA = "0x9F8974", Offset = "0x9F8974", VA = "0x9F8974", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60053BF")]
		[Address(RVA = "0x9F8988", Offset = "0x9F8988", VA = "0x9F8988", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001456")]
	[FieldOffset(Offset = "0x18")]
	public Text NewsTitle;

	[Token(Token = "0x4001457")]
	[FieldOffset(Offset = "0x20")]
	public Text NewsDescription;

	[Token(Token = "0x4001458")]
	[FieldOffset(Offset = "0x28")]
	public Text TimeLeft;

	[Token(Token = "0x4001459")]
	[FieldOffset(Offset = "0x30")]
	public Image IconImage;

	[Token(Token = "0x400145A")]
	[FieldOffset(Offset = "0x38")]
	public Button GoButton;

	[Token(Token = "0x400145B")]
	[FieldOffset(Offset = "0x40")]
	public Text GoButtonText;

	[Token(Token = "0x400145C")]
	[FieldOffset(Offset = "0x48")]
	public string DurationLocalizationKey;

	[Token(Token = "0x400145D")]
	[FieldOffset(Offset = "0x50")]
	[HideInInspector]
	public DateTime EndTimeStamp;

	[Token(Token = "0x400145E")]
	[FieldOffset(Offset = "0x60")]
	private bool _shouldUpdate;

	[Token(Token = "0x400145F")]
	[FieldOffset(Offset = "0x68")]
	private TimeSpan _cachedDuration;

	[Token(Token = "0x4001460")]
	[FieldOffset(Offset = "0x70")]
	private DynamicEventIconAssetList _iconRefList;

	[Token(Token = "0x4001461")]
	[FieldOffset(Offset = "0x78")]
	private string _iconID;

	[Token(Token = "0x4001462")]
	[FieldOffset(Offset = "0x80")]
	private int _iconMaxSizeToRescale;

	[Token(Token = "0x4001463")]
	[FieldOffset(Offset = "0x84")]
	private bool _hasShownEvent;

	[Token(Token = "0x4001464")]
	[FieldOffset(Offset = "0x88")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8351A0", Offset = "0x8351A0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8351A0", Offset = "0x8351A0")]
	private Action m_OnTimerExpired;

	[Token(Token = "0x14000097")]
	public event Action OnTimerExpired
	{
		[Token(Token = "0x6001543")]
		[Address(RVA = "0x9F7870", Offset = "0x9F7870", VA = "0x9F7870")]
		add
		{
		}
		[Token(Token = "0x6001544")]
		[Address(RVA = "0x9F7958", Offset = "0x9F7958", VA = "0x9F7958")]
		remove
		{
		}
	}

	[Token(Token = "0x6001542")]
	[Address(RVA = "0x9F77E0", Offset = "0x9F77E0", VA = "0x9F77E0")]
	public EventUIContent()
	{
	}

	[Token(Token = "0x6001545")]
	[Address(RVA = "0x9F7A40", Offset = "0x9F7A40", VA = "0x9F7A40", Slot = "4")]
	public virtual void Start()
	{
	}

	[Token(Token = "0x6001546")]
	[Address(RVA = "0x9F7CF0", Offset = "0x9F7CF0", VA = "0x9F7CF0", Slot = "5")]
	public virtual void SetEventContent(SpecialEvent.SpecialEventPopupDefinition eventPopupDef)
	{
	}

	[Token(Token = "0x6001547")]
	[Address(RVA = "0x9F2948", Offset = "0x9F2948", VA = "0x9F2948")]
	public List<SoftReference> GetAllSoftReferences()
	{
		return null;
	}

	[Token(Token = "0x6001548")]
	[Address(RVA = "0x9F8424", Offset = "0x9F8424", VA = "0x9F8424")]
	private void Update()
	{
	}

	[Token(Token = "0x6001549")]
	[Address(RVA = "0x9F8064", Offset = "0x9F8064", VA = "0x9F8064")]
	private void UpdateDuration()
	{
	}

	[Token(Token = "0x600154A")]
	[Address(RVA = "0x9F7C64", Offset = "0x9F7C64", VA = "0x9F7C64")]
	[DebuggerHidden]
	private IEnumerator LoadIconAsync(SoftReference iconRef)
	{
		return null;
	}

	[Token(Token = "0x600154B")]
	[Address(RVA = "0x9F7BA0", Offset = "0x9F7BA0", VA = "0x9F7BA0")]
	private void Init()
	{
	}

	[Token(Token = "0x600154C")]
	[Address(RVA = "0x9F2764", Offset = "0x9F2764", VA = "0x9F2764")]
	public void SetBtnAction(Action btnOnClickCallback)
	{
	}

	[Token(Token = "0x600154D")]
	[Address(RVA = "0x9F8444", Offset = "0x9F8444", VA = "0x9F8444")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600154E")]
	[Address(RVA = "0x9F84F8", Offset = "0x9F84F8", VA = "0x9F84F8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8351EC", Offset = "0x8351EC")]
	private bool _003CStart_003Em__0(DynamicEventIconAsset x)
	{
		return default;
	}

	[Token(Token = "0x600154F")]
	[Address(RVA = "0x9F853C", Offset = "0x9F853C", VA = "0x9F853C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8351FC", Offset = "0x8351FC")]
	private bool _003CGetAllSoftReferences_003Em__1(DynamicEventIconAsset x)
	{
		return default;
	}
}
