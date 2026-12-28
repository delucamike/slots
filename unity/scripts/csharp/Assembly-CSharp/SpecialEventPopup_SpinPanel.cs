using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Bhvr.ResourceManager;
using DDI.Utility;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000467")]
public class SpecialEventPopup_SpinPanel : EventChallengePopup<SpecialEventPopup_SpinPanel>
{
	[Token(Token = "0x2000D50")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D4A8", Offset = "0x83D4A8")]
	private sealed class _003CLoadIconAsync_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004289")]
		[FieldOffset(Offset = "0x10")]
		internal SoftReference iconRef;

		[Token(Token = "0x400428A")]
		[FieldOffset(Offset = "0x18")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__0;

		[Token(Token = "0x400428B")]
		[FieldOffset(Offset = "0x20")]
		internal RectTransform _003CrectTransform_003E__0;

		[Token(Token = "0x400428C")]
		[FieldOffset(Offset = "0x28")]
		internal SpecialEventPopup_SpinPanel _0024this;

		[Token(Token = "0x400428D")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x400428E")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x400428F")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000CBB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60056BB")]
			[Address(RVA = "0xA917E4", Offset = "0xA917E4", VA = "0xA917E4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CBC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60056BC")]
			[Address(RVA = "0xA917EC", Offset = "0xA917EC", VA = "0xA917EC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60056B9")]
		[Address(RVA = "0xA91398", Offset = "0xA91398", VA = "0xA91398")]
		[DebuggerHidden]
		public _003CLoadIconAsync_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60056BA")]
		[Address(RVA = "0xA913F0", Offset = "0xA913F0", VA = "0xA913F0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60056BD")]
		[Address(RVA = "0xA917F4", Offset = "0xA917F4", VA = "0xA917F4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60056BE")]
		[Address(RVA = "0xA91808", Offset = "0xA91808", VA = "0xA91808", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001ABF")]
	[FieldOffset(Offset = "0x1A0")]
	[SerializeField]
	private Image _icon;

	[Token(Token = "0x4001AC0")]
	[FieldOffset(Offset = "0x1A8")]
	public ChangeSceneTransition SceneChanger;

	[Token(Token = "0x4001AC1")]
	[FieldOffset(Offset = "0x1B0")]
	public Text FreebieAmountText;

	[Token(Token = "0x4001AC2")]
	[FieldOffset(Offset = "0x1B8")]
	public Text FooterText;

	[Token(Token = "0x4001AC3")]
	[FieldOffset(Offset = "0x1C0")]
	public string FooterFreebies;

	[Token(Token = "0x4001AC4")]
	[FieldOffset(Offset = "0x1C8")]
	public string FooterOutOfFreebies;

	[Token(Token = "0x4001AC5")]
	[FieldOffset(Offset = "0x1D0")]
	public string OnExitSoundId;

	[Token(Token = "0x4001AC6")]
	[FieldOffset(Offset = "0x1D8")]
	private SimpleRoutine _iconLoadRoutine;

	[Token(Token = "0x4001AC7")]
	[FieldOffset(Offset = "0x1E0")]
	private int _iconMaxSizeToRescale;

	[Token(Token = "0x6001BA8")]
	[Address(RVA = "0xA90C8C", Offset = "0xA90C8C", VA = "0xA90C8C")]
	public SpecialEventPopup_SpinPanel()
	{
	}

	[Token(Token = "0x6001BA9")]
	[Address(RVA = "0xA90D14", Offset = "0xA90D14", VA = "0xA90D14", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001BAA")]
	[Address(RVA = "0xA90E04", Offset = "0xA90E04", VA = "0xA90E04", Slot = "21")]
	protected override void OnPopulate()
	{
	}

	[Token(Token = "0x6001BAB")]
	[Address(RVA = "0xA9130C", Offset = "0xA9130C", VA = "0xA9130C")]
	[DebuggerHidden]
	private IEnumerator LoadIconAsync(SoftReference iconRef)
	{
		return null;
	}

	[Token(Token = "0x6001BAC")]
	[Address(RVA = "0xA913A0", Offset = "0xA913A0", VA = "0xA913A0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D498", Offset = "0x83D498")]
	private bool _003COnPopulate_003Em__0(DynamicEventIconAsset x)
	{
		return default;
	}
}
