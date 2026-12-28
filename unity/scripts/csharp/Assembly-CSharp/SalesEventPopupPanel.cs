using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200045D")]
public class SalesEventPopupPanel : PromoPopupPanel
{
	[Token(Token = "0x2000D3F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83CA98", Offset = "0x83CA98")]
	private sealed class _003CSetIcon_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000D40")]
		private sealed class _003CSetIcon_003Ec__AnonStorey1
		{
			[Token(Token = "0x4004238")]
			[FieldOffset(Offset = "0x10")]
			internal PopupData.PopupDefinition popupDef;

			[Token(Token = "0x4004239")]
			[FieldOffset(Offset = "0x50")]
			internal _003CSetIcon_003Ec__Iterator0 _003C_003Ef__ref_00240;

			[Token(Token = "0x6005663")]
			[Address(RVA = "0xA362C0", Offset = "0xA362C0", VA = "0xA362C0")]
			public _003CSetIcon_003Ec__AnonStorey1()
			{
			}

			[Token(Token = "0x6005664")]
			[Address(RVA = "0xA36350", Offset = "0xA36350", VA = "0xA36350")]
			internal bool _003C_003Em__0(DynamicEventIconAsset x)
			{
				return default;
			}
		}

		[Token(Token = "0x4004231")]
		[FieldOffset(Offset = "0x10")]
		internal PlayerFeedbackManager.PlayerFeedbackDefinition eventDef;

		[Token(Token = "0x4004232")]
		[FieldOffset(Offset = "0x18")]
		internal DynamicEventIconAsset _003CiconRef_003E__0;

		[Token(Token = "0x4004233")]
		[FieldOffset(Offset = "0x20")]
		internal SalesEventPopupPanel _0024this;

		[Token(Token = "0x4004234")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4004235")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4004236")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x4004237")]
		[FieldOffset(Offset = "0x38")]
		private _003CSetIcon_003Ec__AnonStorey1 _0024locvar0;

		[Token(Token = "0x17000C9F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600565F")]
			[Address(RVA = "0xA362C8", Offset = "0xA362C8", VA = "0xA362C8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CA0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005660")]
			[Address(RVA = "0xA362D0", Offset = "0xA362D0", VA = "0xA362D0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600565D")]
		[Address(RVA = "0xA35DA8", Offset = "0xA35DA8", VA = "0xA35DA8")]
		[DebuggerHidden]
		public _003CSetIcon_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600565E")]
		[Address(RVA = "0xA35EB8", Offset = "0xA35EB8", VA = "0xA35EB8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005661")]
		[Address(RVA = "0xA362D8", Offset = "0xA362D8", VA = "0xA362D8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005662")]
		[Address(RVA = "0xA362EC", Offset = "0xA362EC", VA = "0xA362EC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001A77")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private GameObject _iconRoot;

	[Token(Token = "0x4001A78")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	private SpriteLoader _iconLoader;

	[Token(Token = "0x4001A79")]
	[FieldOffset(Offset = "0x110")]
	public Color LastItemBgColor;

	[Token(Token = "0x4001A7A")]
	[FieldOffset(Offset = "0x120")]
	public Color LastItemCreditFieldColor;

	[Token(Token = "0x4001A7B")]
	[FieldOffset(Offset = "0x130")]
	public Color LastItemGradientColor;

	[Token(Token = "0x4001A7C")]
	[FieldOffset(Offset = "0x140")]
	public Color LastItemLoyaltyPointFieldColor;

	[Token(Token = "0x6001B49")]
	[Address(RVA = "0xA35A74", Offset = "0xA35A74", VA = "0xA35A74")]
	public SalesEventPopupPanel()
	{
	}

	[Token(Token = "0x6001B4A")]
	[Address(RVA = "0xA35A7C", Offset = "0xA35A7C", VA = "0xA35A7C", Slot = "22")]
	public override void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition eventDef)
	{
	}

	[Token(Token = "0x6001B4B")]
	[Address(RVA = "0xA35D1C", Offset = "0xA35D1C", VA = "0xA35D1C")]
	[DebuggerHidden]
	private IEnumerator SetIcon(PlayerFeedbackManager.PlayerFeedbackDefinition eventDef)
	{
		return null;
	}

	[Token(Token = "0x6001B4C")]
	[Address(RVA = "0xA35DB0", Offset = "0xA35DB0", VA = "0xA35DB0", Slot = "19")]
	public override List<SoftReference> GetAllSoftReferences()
	{
		return null;
	}
}
