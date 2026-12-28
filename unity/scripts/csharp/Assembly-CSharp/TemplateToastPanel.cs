using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000791")]
public class TemplateToastPanel : BaseTemplatePanel
{
	[Token(Token = "0x2000792")]
	private delegate void Function();

	[Token(Token = "0x2000E13")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A240", Offset = "0x84A240")]
	private sealed class _003CSlideUpAndDown_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400468C")]
		[FieldOffset(Offset = "0x10")]
		internal Vector3 _003Cpos_003E__0;

		[Token(Token = "0x400468D")]
		[FieldOffset(Offset = "0x1C")]
		internal float _003Ctime_003E__0;

		[Token(Token = "0x400468E")]
		[FieldOffset(Offset = "0x20")]
		internal float _003CendTime_003E__0;

		[Token(Token = "0x400468F")]
		[FieldOffset(Offset = "0x28")]
		internal TemplateToastPanel _0024this;

		[Token(Token = "0x4004690")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4004691")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4004692")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000DBD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005A61")]
			[Address(RVA = "0xA5A0A8", Offset = "0xA5A0A8", VA = "0xA5A0A8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DBE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005A62")]
			[Address(RVA = "0xA5A0B0", Offset = "0xA5A0B0", VA = "0xA5A0B0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005A5F")]
		[Address(RVA = "0xA59D18", Offset = "0xA59D18", VA = "0xA59D18")]
		[DebuggerHidden]
		public _003CSlideUpAndDown_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005A60")]
		[Address(RVA = "0xA59D28", Offset = "0xA59D28", VA = "0xA59D28", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005A63")]
		[Address(RVA = "0xA5A0B8", Offset = "0xA5A0B8", VA = "0xA5A0B8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005A64")]
		[Address(RVA = "0xA5A0CC", Offset = "0xA5A0CC", VA = "0xA5A0CC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400278F")]
	[FieldOffset(Offset = "0xC4")]
	public float SlideTime;

	[Token(Token = "0x4002790")]
	[FieldOffset(Offset = "0xC8")]
	public float RestTime;

	[Token(Token = "0x4002791")]
	[FieldOffset(Offset = "0xCC")]
	public float SlideDistance;

	[Token(Token = "0x4002792")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private GameObject _messageText;

	[Token(Token = "0x4002793")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private Text _templateMessage;

	[Token(Token = "0x4002794")]
	[FieldOffset(Offset = "0xE0")]
	private RectTransform _rectTransform;

	[Token(Token = "0x4002795")]
	[FieldOffset(Offset = "0xE8")]
	private CanvasGroup _panelCanvasGroup;

	[Token(Token = "0x6002AF9")]
	[Address(RVA = "0xA598C0", Offset = "0xA598C0", VA = "0xA598C0")]
	public TemplateToastPanel()
	{
	}

	[Token(Token = "0x6002AFA")]
	[Address(RVA = "0xA598D0", Offset = "0xA598D0", VA = "0xA598D0", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6002AFB")]
	[Address(RVA = "0xA59934", Offset = "0xA59934", VA = "0xA59934", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6002AFC")]
	[Address(RVA = "0xA59AF4", Offset = "0xA59AF4", VA = "0xA59AF4", Slot = "20")]
	public virtual TemplateToastPanel AddContent(string message)
	{
		return null;
	}

	[Token(Token = "0x6002AFD")]
	[Address(RVA = "0xA59C30", Offset = "0xA59C30", VA = "0xA59C30")]
	public void DeleteThis()
	{
	}

	[Token(Token = "0x6002AFE")]
	[Address(RVA = "0xA59CD0", Offset = "0xA59CD0", VA = "0xA59CD0")]
	public void SetVisible(bool visible)
	{
	}

	[Token(Token = "0x6002AFF")]
	[Address(RVA = "0xA59A88", Offset = "0xA59A88", VA = "0xA59A88")]
	[DebuggerHidden]
	public IEnumerator SlideUpAndDown()
	{
		return null;
	}

	[Token(Token = "0x6002B00")]
	[Address(RVA = "0xA59D20", Offset = "0xA59D20", VA = "0xA59D20", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}
}
