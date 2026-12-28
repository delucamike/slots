using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000473")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x83D6E8", Offset = "0x83D6E8")]
public class ToasterPopupPanel : TemplateToastPanel
{
	[Token(Token = "0x2000D53")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D79C", Offset = "0x83D79C")]
	private sealed class _003CToasterActivation_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004295")]
		[FieldOffset(Offset = "0x10")]
		internal ToasterPopupPanel _0024this;

		[Token(Token = "0x4004296")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4004297")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4004298")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000CBF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60056C9")]
			[Address(RVA = "0xAEA708", Offset = "0xAEA708", VA = "0xAEA708", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CC0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60056CA")]
			[Address(RVA = "0xAEA710", Offset = "0xAEA710", VA = "0xAEA710", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60056C7")]
		[Address(RVA = "0xAEA03C", Offset = "0xAEA03C", VA = "0xAEA03C")]
		[DebuggerHidden]
		public _003CToasterActivation_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60056C8")]
		[Address(RVA = "0xAEA4B4", Offset = "0xAEA4B4", VA = "0xAEA4B4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60056CB")]
		[Address(RVA = "0xAEA718", Offset = "0xAEA718", VA = "0xAEA718", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60056CC")]
		[Address(RVA = "0xAEA72C", Offset = "0xAEA72C", VA = "0xAEA72C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D54")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D7FC", Offset = "0x83D7FC")]
	private sealed class _003COnSlideInStart_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004299")]
		[FieldOffset(Offset = "0x10")]
		internal object _0024current;

		[Token(Token = "0x400429A")]
		[FieldOffset(Offset = "0x18")]
		internal bool _0024disposing;

		[Token(Token = "0x400429B")]
		[FieldOffset(Offset = "0x1C")]
		internal int _0024PC;

		[Token(Token = "0x400429C")]
		[FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000CC1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60056CF")]
			[Address(RVA = "0xAEA320", Offset = "0xAEA320", VA = "0xAEA320", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CC2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60056D0")]
			[Address(RVA = "0xAEA328", Offset = "0xAEA328", VA = "0xAEA328", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60056CD")]
		[Address(RVA = "0xAEA0A0", Offset = "0xAEA0A0", VA = "0xAEA0A0")]
		[DebuggerHidden]
		public _003COnSlideInStart_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60056CE")]
		[Address(RVA = "0xAEA1F8", Offset = "0xAEA1F8", VA = "0xAEA1F8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60056D1")]
		[Address(RVA = "0xAEA330", Offset = "0xAEA330", VA = "0xAEA330", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60056D2")]
		[Address(RVA = "0xAEA344", Offset = "0xAEA344", VA = "0xAEA344", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60056D3")]
		[Address(RVA = "0xAEA3A8", Offset = "0xAEA3A8", VA = "0xAEA3A8")]
		private static bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000D55")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D85C", Offset = "0x83D85C")]
	private sealed class _003COnIdle_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400429D")]
		[FieldOffset(Offset = "0x10")]
		internal object _0024current;

		[Token(Token = "0x400429E")]
		[FieldOffset(Offset = "0x18")]
		internal bool _0024disposing;

		[Token(Token = "0x400429F")]
		[FieldOffset(Offset = "0x1C")]
		internal int _0024PC;

		[Token(Token = "0x17000CC3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60056D6")]
			[Address(RVA = "0xAEA180", Offset = "0xAEA180", VA = "0xAEA180", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CC4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60056D7")]
			[Address(RVA = "0xAEA188", Offset = "0xAEA188", VA = "0xAEA188", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60056D4")]
		[Address(RVA = "0xAEA104", Offset = "0xAEA104", VA = "0xAEA104")]
		[DebuggerHidden]
		public _003COnIdle_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x60056D5")]
		[Address(RVA = "0xAEA170", Offset = "0xAEA170", VA = "0xAEA170", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60056D8")]
		[Address(RVA = "0xAEA190", Offset = "0xAEA190", VA = "0xAEA190", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60056D9")]
		[Address(RVA = "0xAEA194", Offset = "0xAEA194", VA = "0xAEA194", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D56")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D8BC", Offset = "0x83D8BC")]
	private sealed class _003COnSlideOutEnd_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40042A0")]
		[FieldOffset(Offset = "0x10")]
		internal object _0024current;

		[Token(Token = "0x40042A1")]
		[FieldOffset(Offset = "0x18")]
		internal bool _0024disposing;

		[Token(Token = "0x40042A2")]
		[FieldOffset(Offset = "0x1C")]
		internal int _0024PC;

		[Token(Token = "0x17000CC5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60056DC")]
			[Address(RVA = "0xAEA43C", Offset = "0xAEA43C", VA = "0xAEA43C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CC6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60056DD")]
			[Address(RVA = "0xAEA444", Offset = "0xAEA444", VA = "0xAEA444", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60056DA")]
		[Address(RVA = "0xAEA168", Offset = "0xAEA168", VA = "0xAEA168")]
		[DebuggerHidden]
		public _003COnSlideOutEnd_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x60056DB")]
		[Address(RVA = "0xAEA42C", Offset = "0xAEA42C", VA = "0xAEA42C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60056DE")]
		[Address(RVA = "0xAEA44C", Offset = "0xAEA44C", VA = "0xAEA44C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60056DF")]
		[Address(RVA = "0xAEA450", Offset = "0xAEA450", VA = "0xAEA450", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001AED")]
	[FieldOffset(Offset = "0xF0")]
	private bool _shouldActivate;

	[Token(Token = "0x4001AEE")]
	[FieldOffset(Offset = "0xF4")]
	[SerializeField]
	public float IdleTime;

	[Token(Token = "0x4001AEF")]
	[FieldOffset(Offset = "0xF8")]
	protected Animator _animator;

	[Token(Token = "0x6001BDA")]
	[Address(RVA = "0xAE9EB8", Offset = "0xAE9EB8", VA = "0xAE9EB8")]
	public ToasterPopupPanel()
	{
	}

	[Token(Token = "0x6001BDB")]
	[Address(RVA = "0xAE9EC0", Offset = "0xAE9EC0", VA = "0xAE9EC0", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001BDC")]
	[Address(RVA = "0xAE9F24", Offset = "0xAE9F24", VA = "0xAE9F24")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001BDD")]
	[Address(RVA = "0xAE9FD4", Offset = "0xAE9FD4", VA = "0xAE9FD4", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001BDE")]
	[Address(RVA = "0xAE9F68", Offset = "0xAE9F68", VA = "0xAE9F68")]
	[DebuggerHidden]
	private IEnumerator ToasterActivation()
	{
		return null;
	}

	[Token(Token = "0x6001BDF")]
	[Address(RVA = "0xAEA044", Offset = "0xAEA044", VA = "0xAEA044", Slot = "21")]
	[DebuggerHidden]
	protected virtual IEnumerator OnSlideInStart()
	{
		return null;
	}

	[Token(Token = "0x6001BE0")]
	[Address(RVA = "0xAEA0A8", Offset = "0xAEA0A8", VA = "0xAEA0A8", Slot = "22")]
	[DebuggerHidden]
	protected virtual IEnumerator OnIdle()
	{
		return null;
	}

	[Token(Token = "0x6001BE1")]
	[Address(RVA = "0xAEA10C", Offset = "0xAEA10C", VA = "0xAEA10C", Slot = "23")]
	[DebuggerHidden]
	protected virtual IEnumerator OnSlideOutEnd()
	{
		return null;
	}
}
