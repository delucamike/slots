using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

[Token(Token = "0x200001B")]
public class AnimationEventScheduler : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x200001C")]
	public class AnimationEvent
	{
		[Token(Token = "0x2000A35")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x818598", Offset = "0x818598")]
		private sealed class _003CTrigger_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x400335E")]
			[FieldOffset(Offset = "0x10")]
			internal EventSystem _003Ccurrent_003E__0;

			[Token(Token = "0x400335F")]
			[FieldOffset(Offset = "0x18")]
			internal Animator[] _0024locvar0;

			[Token(Token = "0x4003360")]
			[FieldOffset(Offset = "0x20")]
			internal int _0024locvar1;

			[Token(Token = "0x4003361")]
			[FieldOffset(Offset = "0x28")]
			internal AnimationEvent _0024this;

			[Token(Token = "0x4003362")]
			[FieldOffset(Offset = "0x30")]
			internal object _0024current;

			[Token(Token = "0x4003363")]
			[FieldOffset(Offset = "0x38")]
			internal bool _0024disposing;

			[Token(Token = "0x4003364")]
			[FieldOffset(Offset = "0x3C")]
			internal int _0024PC;

			[Token(Token = "0x170008D1")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x6004841")]
				[Address(RVA = "0x18D1FE0", Offset = "0x18D1FE0", VA = "0x18D1FE0", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x170008D2")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x6004842")]
				[Address(RVA = "0x18D1FE8", Offset = "0x18D1FE8", VA = "0x18D1FE8", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x600483F")]
			[Address(RVA = "0x18D1914", Offset = "0x18D1914", VA = "0x18D1914")]
			[DebuggerHidden]
			public _003CTrigger_003Ec__Iterator0()
			{
			}

			[Token(Token = "0x6004840")]
			[Address(RVA = "0x18D1A04", Offset = "0x18D1A04", VA = "0x18D1A04", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x6004843")]
			[Address(RVA = "0x18D1FF0", Offset = "0x18D1FF0", VA = "0x18D1FF0", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x6004844")]
			[Address(RVA = "0x18D2004", Offset = "0x18D2004", VA = "0x18D2004", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x2000A36")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8185F8", Offset = "0x8185F8")]
		private sealed class _003CTriggerUIStartEvents_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x4003365")]
			[FieldOffset(Offset = "0x10")]
			internal IUIAnimationStartListener[] _003Clisteners_003E__0;

			[Token(Token = "0x4003366")]
			[FieldOffset(Offset = "0x18")]
			internal IEnumerator[] _003Cenumerators_003E__0;

			[Token(Token = "0x4003367")]
			[FieldOffset(Offset = "0x20")]
			internal AnimationEvent _0024this;

			[Token(Token = "0x4003368")]
			[FieldOffset(Offset = "0x28")]
			internal object _0024current;

			[Token(Token = "0x4003369")]
			[FieldOffset(Offset = "0x30")]
			internal bool _0024disposing;

			[Token(Token = "0x400336A")]
			[FieldOffset(Offset = "0x34")]
			internal int _0024PC;

			[Token(Token = "0x170008D3")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x6004847")]
				[Address(RVA = "0x18D2660", Offset = "0x18D2660", VA = "0x18D2660", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x170008D4")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x6004848")]
				[Address(RVA = "0x18D2668", Offset = "0x18D2668", VA = "0x18D2668", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x6004845")]
			[Address(RVA = "0x18D1988", Offset = "0x18D1988", VA = "0x18D1988")]
			[DebuggerHidden]
			public _003CTriggerUIStartEvents_003Ec__Iterator1()
			{
			}

			[Token(Token = "0x6004846")]
			[Address(RVA = "0x18D23A8", Offset = "0x18D23A8", VA = "0x18D23A8", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x6004849")]
			[Address(RVA = "0x18D2670", Offset = "0x18D2670", VA = "0x18D2670", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x600484A")]
			[Address(RVA = "0x18D2684", Offset = "0x18D2684", VA = "0x18D2684", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x2000A37")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x818658", Offset = "0x818658")]
		private sealed class _003CTriggerUIEndEvents_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x400336B")]
			[FieldOffset(Offset = "0x10")]
			internal IUIAnimationEndListener[] _003Clisteners_003E__0;

			[Token(Token = "0x400336C")]
			[FieldOffset(Offset = "0x18")]
			internal IEnumerator[] _003Cenumerators_003E__0;

			[Token(Token = "0x400336D")]
			[FieldOffset(Offset = "0x20")]
			internal AnimationEvent _0024this;

			[Token(Token = "0x400336E")]
			[FieldOffset(Offset = "0x28")]
			internal object _0024current;

			[Token(Token = "0x400336F")]
			[FieldOffset(Offset = "0x30")]
			internal bool _0024disposing;

			[Token(Token = "0x4003370")]
			[FieldOffset(Offset = "0x34")]
			internal int _0024PC;

			[Token(Token = "0x170008D5")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x600484D")]
				[Address(RVA = "0x18D2320", Offset = "0x18D2320", VA = "0x18D2320", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x170008D6")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x600484E")]
				[Address(RVA = "0x18D2328", Offset = "0x18D2328", VA = "0x18D2328", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x600484B")]
			[Address(RVA = "0x18D19FC", Offset = "0x18D19FC", VA = "0x18D19FC")]
			[DebuggerHidden]
			public _003CTriggerUIEndEvents_003Ec__Iterator2()
			{
			}

			[Token(Token = "0x600484C")]
			[Address(RVA = "0x18D2068", Offset = "0x18D2068", VA = "0x18D2068", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x600484F")]
			[Address(RVA = "0x18D2330", Offset = "0x18D2330", VA = "0x18D2330", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x6004850")]
			[Address(RVA = "0x18D2344", Offset = "0x18D2344", VA = "0x18D2344", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x400007B")]
		[FieldOffset(Offset = "0x10")]
		public string name;

		[Token(Token = "0x400007C")]
		[FieldOffset(Offset = "0x18")]
		public Animator[] Animators;

		[Token(Token = "0x400007D")]
		[FieldOffset(Offset = "0x20")]
		public string TriggerName;

		[Token(Token = "0x400007E")]
		[FieldOffset(Offset = "0x28")]
		private int _triggerNameHash;

		[Token(Token = "0x400007F")]
		[FieldOffset(Offset = "0x30")]
		public string EndState;

		[Token(Token = "0x4000080")]
		[FieldOffset(Offset = "0x38")]
		private int _endStateHash;

		[Token(Token = "0x4000081")]
		[FieldOffset(Offset = "0x40")]
		public string SoundEventId;

		[Token(Token = "0x60000AB")]
		[Address(RVA = "0x18D1818", Offset = "0x18D1818", VA = "0x18D1818")]
		public AnimationEvent()
		{
		}

		[Token(Token = "0x60000AC")]
		[Address(RVA = "0x18D18C0", Offset = "0x18D18C0", VA = "0x18D18C0")]
		private void ComputeHashes()
		{
		}

		[Token(Token = "0x60000AD")]
		[Address(RVA = "0x18D12F8", Offset = "0x18D12F8", VA = "0x18D12F8")]
		[DebuggerHidden]
		public IEnumerator Trigger()
		{
			return null;
		}

		[Token(Token = "0x60000AE")]
		[Address(RVA = "0x18D191C", Offset = "0x18D191C", VA = "0x18D191C")]
		[DebuggerHidden]
		private IEnumerator TriggerUIStartEvents()
		{
			return null;
		}

		[Token(Token = "0x60000AF")]
		[Address(RVA = "0x18D1990", Offset = "0x18D1990", VA = "0x18D1990")]
		[DebuggerHidden]
		private IEnumerator TriggerUIEndEvents()
		{
			return null;
		}
	}

	[Token(Token = "0x2000A38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8186B8", Offset = "0x8186B8")]
	private sealed class _003CStartIntroAnim_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003371")]
		[FieldOffset(Offset = "0x10")]
		internal AnimationEventScheduler _0024this;

		[Token(Token = "0x4003372")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003373")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003374")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x170008D7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004853")]
			[Address(RVA = "0x18D1478", Offset = "0x18D1478", VA = "0x18D1478", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170008D8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004854")]
			[Address(RVA = "0x18D1480", Offset = "0x18D1480", VA = "0x18D1480", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004851")]
		[Address(RVA = "0x18D1138", Offset = "0x18D1138", VA = "0x18D1138")]
		[DebuggerHidden]
		public _003CStartIntroAnim_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004852")]
		[Address(RVA = "0x18D1364", Offset = "0x18D1364", VA = "0x18D1364", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004855")]
		[Address(RVA = "0x18D1488", Offset = "0x18D1488", VA = "0x18D1488", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004856")]
		[Address(RVA = "0x18D149C", Offset = "0x18D149C", VA = "0x18D149C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000A39")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x818718", Offset = "0x818718")]
	private sealed class _003CTriggerAndWaitForAnimation_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000A3B")]
		private sealed class _003CTriggerAndWaitForAnimation_003Ec__AnonStorey2
		{
			[Token(Token = "0x400337D")]
			[FieldOffset(Offset = "0x10")]
			internal string name;

			[Token(Token = "0x400337E")]
			[FieldOffset(Offset = "0x18")]
			internal _003CTriggerAndWaitForAnimation_003Ec__Iterator1 _003C_003Ef__ref_00241;

			[Token(Token = "0x600485F")]
			[Address(RVA = "0x18D1670", Offset = "0x18D1670", VA = "0x18D1670")]
			public _003CTriggerAndWaitForAnimation_003Ec__AnonStorey2()
			{
			}

			[Token(Token = "0x6004860")]
			[Address(RVA = "0x18D1700", Offset = "0x18D1700", VA = "0x18D1700")]
			internal bool _003C_003Em__0(AnimationEvent x)
			{
				return default;
			}
		}

		[Token(Token = "0x4003375")]
		[FieldOffset(Offset = "0x10")]
		internal string name;

		[Token(Token = "0x4003376")]
		[FieldOffset(Offset = "0x18")]
		internal AnimationEvent _003CanimEvent_003E__0;

		[Token(Token = "0x4003377")]
		[FieldOffset(Offset = "0x20")]
		internal AnimationEventScheduler _0024this;

		[Token(Token = "0x4003378")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003379")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x400337A")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x400337B")]
		[FieldOffset(Offset = "0x38")]
		private _003CTriggerAndWaitForAnimation_003Ec__AnonStorey2 _0024locvar0;

		[Token(Token = "0x170008D9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004859")]
			[Address(RVA = "0x18D1678", Offset = "0x18D1678", VA = "0x18D1678", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170008DA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600485A")]
			[Address(RVA = "0x18D1680", Offset = "0x18D1680", VA = "0x18D1680", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004857")]
		[Address(RVA = "0x18D11CC", Offset = "0x18D11CC", VA = "0x18D11CC")]
		[DebuggerHidden]
		public _003CTriggerAndWaitForAnimation_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004858")]
		[Address(RVA = "0x18D1500", Offset = "0x18D1500", VA = "0x18D1500", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600485B")]
		[Address(RVA = "0x18D1688", Offset = "0x18D1688", VA = "0x18D1688", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600485C")]
		[Address(RVA = "0x18D169C", Offset = "0x18D169C", VA = "0x18D169C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000078")]
	[FieldOffset(Offset = "0x18")]
	public string StartingEvent;

	[Token(Token = "0x4000079")]
	[FieldOffset(Offset = "0x20")]
	public List<AnimationEvent> AnimationEvents;

	[Token(Token = "0x1700001B")]
	[field: Token(Token = "0x400007A")]
	[field: FieldOffset(Offset = "0x0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8184EC", Offset = "0x8184EC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8184EC", Offset = "0x8184EC")]
	public static AnimationEventScheduler Instance
	{
		[Token(Token = "0x60000A4")]
		[Address(RVA = "0x18D0F84", Offset = "0x18D0F84", VA = "0x18D0F84")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x818528", Offset = "0x818528")]
		get
		{
			return null;
		}
		[Token(Token = "0x60000A5")]
		[Address(RVA = "0x18D0FD4", Offset = "0x18D0FD4", VA = "0x18D0FD4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x818538", Offset = "0x818538")]
		private set
		{
		}
	}

	[Token(Token = "0x60000A3")]
	[Address(RVA = "0x18D0F2C", Offset = "0x18D0F2C", VA = "0x18D0F2C")]
	public AnimationEventScheduler()
	{
	}

	[Token(Token = "0x60000A6")]
	[Address(RVA = "0x18D1028", Offset = "0x18D1028", VA = "0x18D1028")]
	private void Awake()
	{
	}

	[Token(Token = "0x60000A7")]
	[Address(RVA = "0x18D107C", Offset = "0x18D107C", VA = "0x18D107C")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60000A8")]
	[Address(RVA = "0x18D10CC", Offset = "0x18D10CC", VA = "0x18D10CC")]
	[DebuggerHidden]
	public IEnumerator StartIntroAnim()
	{
		return null;
	}

	[Token(Token = "0x60000A9")]
	[Address(RVA = "0x18D1140", Offset = "0x18D1140", VA = "0x18D1140")]
	[DebuggerHidden]
	public IEnumerator TriggerAndWaitForAnimation(string name)
	{
		return null;
	}

	[Token(Token = "0x60000AA")]
	[Address(RVA = "0x18D11D4", Offset = "0x18D11D4", VA = "0x18D11D4")]
	public void TriggerAnimation(string name)
	{
	}
}
