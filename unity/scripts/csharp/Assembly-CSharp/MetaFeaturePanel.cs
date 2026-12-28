using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000447")]
public class MetaFeaturePanel : BaseAnimatedPanel<MetaFeaturePanel>, IUIAnimationStartListener, IUIAnimationEndListener
{
	[Token(Token = "0x2000D27")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B810", Offset = "0x83B810")]
	private sealed class _003COnAnimationEventStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40041BC")]
		[FieldOffset(Offset = "0x10")]
		internal string name;

		[Token(Token = "0x40041BD")]
		[FieldOffset(Offset = "0x18")]
		internal bool _003CbonusOrFreeSpin_003E__0;

		[Token(Token = "0x40041BE")]
		[FieldOffset(Offset = "0x20")]
		internal MetaFeaturePanel _0024this;

		[Token(Token = "0x40041BF")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40041C0")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40041C1")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000C77")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60055DA")]
			[Address(RVA = "0x18A5EDC", Offset = "0x18A5EDC", VA = "0x18A5EDC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C78")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60055DB")]
			[Address(RVA = "0x18A5EE4", Offset = "0x18A5EE4", VA = "0x18A5EE4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60055D8")]
		[Address(RVA = "0x18A5640", Offset = "0x18A5640", VA = "0x18A5640")]
		[DebuggerHidden]
		public _003COnAnimationEventStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60055D9")]
		[Address(RVA = "0x18A5C1C", Offset = "0x18A5C1C", VA = "0x18A5C1C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60055DC")]
		[Address(RVA = "0x18A5EEC", Offset = "0x18A5EEC", VA = "0x18A5EEC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60055DD")]
		[Address(RVA = "0x18A5F00", Offset = "0x18A5F00", VA = "0x18A5F00", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B870", Offset = "0x83B870")]
	private sealed class _003COnAnimationEventEnd_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40041C2")]
		[FieldOffset(Offset = "0x10")]
		internal string name;

		[Token(Token = "0x40041C3")]
		[FieldOffset(Offset = "0x18")]
		internal bool _003CbonusOrFreeSpin_003E__0;

		[Token(Token = "0x40041C4")]
		[FieldOffset(Offset = "0x1C")]
		internal int _003ChiddenStateHash_003E__1;

		[Token(Token = "0x40041C5")]
		[FieldOffset(Offset = "0x20")]
		internal MetaFeaturePanel _0024this;

		[Token(Token = "0x40041C6")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40041C7")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40041C8")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000C79")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60055E0")]
			[Address(RVA = "0x18A5B94", Offset = "0x18A5B94", VA = "0x18A5B94", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C7A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60055E1")]
			[Address(RVA = "0x18A5B9C", Offset = "0x18A5B9C", VA = "0x18A5B9C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60055DE")]
		[Address(RVA = "0x18A56D4", Offset = "0x18A56D4", VA = "0x18A56D4")]
		[DebuggerHidden]
		public _003COnAnimationEventEnd_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60055DF")]
		[Address(RVA = "0x18A56DC", Offset = "0x18A56DC", VA = "0x18A56DC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60055E2")]
		[Address(RVA = "0x18A5BA4", Offset = "0x18A5BA4", VA = "0x18A5BA4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60055E3")]
		[Address(RVA = "0x18A5BB8", Offset = "0x18A5BB8", VA = "0x18A5BB8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40019AF")]
	[FieldOffset(Offset = "0xF0")]
	[AttributeAttribute(Name = "SpaceAttribute", RVA = "0x83B724", Offset = "0x83B724")]
	[SerializeField]
	private List<string> _appearanceEventNames;

	[Token(Token = "0x40019B0")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private List<string> _disappearanceEventNames;

	[Token(Token = "0x40019B1")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private MetaFeatureStatus _status;

	[Token(Token = "0x40019B2")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	[ReadOnly]
	private string _moveOutOfScreenAnimTriggerName;

	[Token(Token = "0x40019B3")]
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	[ReadOnly]
	private string _moveInScreenAnimTriggerName;

	[Token(Token = "0x40019B4")]
	[FieldOffset(Offset = "0x118")]
	public Action<bool> OnInitialBetPopupTriggered;

	[Token(Token = "0x40019B5")]
	private const string _kIdleAnimatorState = "MetaGamesWidgets_Idle";

	[Token(Token = "0x40019B6")]
	private const string _kHiddenAnimatorState = "MetaGamesWidgets_Hidden";

	[Token(Token = "0x40019B7")]
	[FieldOffset(Offset = "0x120")]
	private int _idleStateHash;

	[Token(Token = "0x40019B8")]
	[FieldOffset(Offset = "0x124")]
	private bool _interactable;

	[Token(Token = "0x6001A89")]
	[Address(RVA = "0x18A5224", Offset = "0x18A5224", VA = "0x18A5224")]
	public MetaFeaturePanel()
	{
	}

	[Token(Token = "0x6001A8A")]
	[Address(RVA = "0x18A529C", Offset = "0x18A529C", VA = "0x18A529C", Slot = "8")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6001A8B")]
	[Address(RVA = "0x18A5304", Offset = "0x18A5304", VA = "0x18A5304", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001A8C")]
	[Address(RVA = "0x18A4890", Offset = "0x18A4890", VA = "0x18A4890")]
	public void SetInteractable(bool interactable)
	{
	}

	[Token(Token = "0x6001A8D")]
	[Address(RVA = "0x18A4784", Offset = "0x18A4784", VA = "0x18A4784")]
	public bool GetMetaFeatureStatus()
	{
		return default;
	}

	[Token(Token = "0x6001A8E")]
	[Address(RVA = "0x18A5314", Offset = "0x18A5314", VA = "0x18A5314")]
	public void TriggerInitialBetPopup()
	{
	}

	[Token(Token = "0x6001A8F")]
	[Address(RVA = "0x18A3184", Offset = "0x18A3184", VA = "0x18A3184")]
	public void UpdateMetaFeatureStatus(bool activate)
	{
	}

	[Token(Token = "0x6001A90")]
	[Address(RVA = "0x18A47AC", Offset = "0x18A47AC", VA = "0x18A47AC")]
	public void Appear()
	{
	}

	[Token(Token = "0x6001A91")]
	[Address(RVA = "0x18A3EA8", Offset = "0x18A3EA8", VA = "0x18A3EA8")]
	public void Disappear()
	{
	}

	[Token(Token = "0x6001A92")]
	[Address(RVA = "0x18A55B4", Offset = "0x18A55B4", VA = "0x18A55B4", Slot = "20")]
	[DebuggerHidden]
	public IEnumerator OnAnimationEventStart(string name)
	{
		return null;
	}

	[Token(Token = "0x6001A93")]
	[Address(RVA = "0x18A5648", Offset = "0x18A5648", VA = "0x18A5648", Slot = "21")]
	[DebuggerHidden]
	public IEnumerator OnAnimationEventEnd(string name)
	{
		return null;
	}
}
