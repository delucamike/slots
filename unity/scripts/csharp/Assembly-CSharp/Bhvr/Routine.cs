using System;
using System.Collections;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace Bhvr;

[Token(Token = "0x20005DF")]
public abstract class Routine : IEnumerator
{
	[Token(Token = "0x40021ED")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static bool? _sShowLog;

	[Token(Token = "0x40021EE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844CEC", Offset = "0x844CEC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x844CEC", Offset = "0x844CEC")]
	private Action m_OnStartedCallback;

	[Token(Token = "0x40021EF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844D28", Offset = "0x844D28")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x844D28", Offset = "0x844D28")]
	private Action m_OnCanceledCallback;

	[Token(Token = "0x40021F0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844D64", Offset = "0x844D64")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x844D64", Offset = "0x844D64")]
	private Action m_OnFinishedCallback;

	[Token(Token = "0x40021F1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844DA0", Offset = "0x844DA0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x844DA0", Offset = "0x844DA0")]
	private Action<bool> m_OnPausedCallback;

	[Token(Token = "0x40021F4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x39")]
	private bool _Paused;

	[Token(Token = "0x170002F5")]
	public static bool sShowLog
	{
		[Token(Token = "0x60021C7")]
		[Address(RVA = "0x195D6C8", Offset = "0x195D6C8", VA = "0x195D6C8")]
		get
		{
			return default;
		}
		[Token(Token = "0x60021C8")]
		[Address(RVA = "0x195D79C", Offset = "0x195D79C", VA = "0x195D79C")]
		set
		{
		}
	}

	[Token(Token = "0x170002F6")]
	[field: Token(Token = "0x40021F2")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844DDC", Offset = "0x844DDC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x844DDC", Offset = "0x844DDC")]
	public string Name
	{
		[Token(Token = "0x60021D1")]
		[Address(RVA = "0x195DF78", Offset = "0x195DF78", VA = "0x195DF78")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844ECC", Offset = "0x844ECC")]
		get
		{
			return null;
		}
		[Token(Token = "0x60021D2")]
		[Address(RVA = "0x195D6C0", Offset = "0x195D6C0", VA = "0x195D6C0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844EDC", Offset = "0x844EDC")]
		private set
		{
		}
	}

	[Token(Token = "0x170002F7")]
	[field: Token(Token = "0x40021F3")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844E18", Offset = "0x844E18")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x844E18", Offset = "0x844E18")]
	public bool Started
	{
		[Token(Token = "0x60021D3")]
		[Address(RVA = "0x195DF80", Offset = "0x195DF80", VA = "0x195DF80")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844EEC", Offset = "0x844EEC")]
		get
		{
			return default;
		}
		[Token(Token = "0x60021D4")]
		[Address(RVA = "0x195DF88", Offset = "0x195DF88", VA = "0x195DF88")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844EFC", Offset = "0x844EFC")]
		private set
		{
		}
	}

	[Token(Token = "0x170002F8")]
	public bool Paused
	{
		[Token(Token = "0x60021D5")]
		[Address(RVA = "0x195DF94", Offset = "0x195DF94", VA = "0x195DF94")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170002F9")]
	[field: Token(Token = "0x40021F5")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x3A")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844E54", Offset = "0x844E54")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x844E54", Offset = "0x844E54")]
	public bool Canceled
	{
		[Token(Token = "0x60021D6")]
		[Address(RVA = "0x195DF9C", Offset = "0x195DF9C", VA = "0x195DF9C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844F0C", Offset = "0x844F0C")]
		get
		{
			return default;
		}
		[Token(Token = "0x60021D7")]
		[Address(RVA = "0x195DFA4", Offset = "0x195DFA4", VA = "0x195DFA4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844F1C", Offset = "0x844F1C")]
		private set
		{
		}
	}

	[Token(Token = "0x170002FA")]
	protected virtual bool MustFinish
	{
		[Token(Token = "0x60021D8")]
		[Address(RVA = "0x195DFB0", Offset = "0x195DFB0", VA = "0x195DFB0", Slot = "7")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170002FB")]
	[field: Token(Token = "0x40021F6")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x3B")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844E90", Offset = "0x844E90")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x844E90", Offset = "0x844E90")]
	public bool Finished
	{
		[Token(Token = "0x60021D9")]
		[Address(RVA = "0x195246C", Offset = "0x195246C", VA = "0x195246C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844F2C", Offset = "0x844F2C")]
		get
		{
			return default;
		}
		[Token(Token = "0x60021DA")]
		[Address(RVA = "0x195DFB8", Offset = "0x195DFB8", VA = "0x195DFB8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844F3C", Offset = "0x844F3C")]
		private set
		{
		}
	}

	[Token(Token = "0x170002FC")]
	public object Current
	{
		[Token(Token = "0x60021E4")]
		[Address(RVA = "0x195E138", Offset = "0x195E138", VA = "0x195E138", Slot = "4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x140000D9")]
	public event Action OnStartedCallback
	{
		[Token(Token = "0x60021C9")]
		[Address(RVA = "0x195D838", Offset = "0x195D838", VA = "0x195D838")]
		add
		{
		}
		[Token(Token = "0x60021CA")]
		[Address(RVA = "0x195D920", Offset = "0x195D920", VA = "0x195D920")]
		remove
		{
		}
	}

	[Token(Token = "0x140000DA")]
	public event Action OnCanceledCallback
	{
		[Token(Token = "0x60021CB")]
		[Address(RVA = "0x195DA08", Offset = "0x195DA08", VA = "0x195DA08")]
		add
		{
		}
		[Token(Token = "0x60021CC")]
		[Address(RVA = "0x195DAF0", Offset = "0x195DAF0", VA = "0x195DAF0")]
		remove
		{
		}
	}

	[Token(Token = "0x140000DB")]
	public event Action OnFinishedCallback
	{
		[Token(Token = "0x60021CD")]
		[Address(RVA = "0x195DBD8", Offset = "0x195DBD8", VA = "0x195DBD8")]
		add
		{
		}
		[Token(Token = "0x60021CE")]
		[Address(RVA = "0x195DCC0", Offset = "0x195DCC0", VA = "0x195DCC0")]
		remove
		{
		}
	}

	[Token(Token = "0x140000DC")]
	public event Action<bool> OnPausedCallback
	{
		[Token(Token = "0x60021CF")]
		[Address(RVA = "0x195DDA8", Offset = "0x195DDA8", VA = "0x195DDA8")]
		add
		{
		}
		[Token(Token = "0x60021D0")]
		[Address(RVA = "0x195DE90", Offset = "0x195DE90", VA = "0x195DE90")]
		remove
		{
		}
	}

	[Token(Token = "0x60021C6")]
	[Address(RVA = "0x195D694", Offset = "0x195D694", VA = "0x195D694")]
	public Routine([Optional] string name)
	{
	}

	[Token(Token = "0x60021DB")]
	[Address(RVA = "0x195DFC4", Offset = "0x195DFC4", VA = "0x195DFC4", Slot = "8")]
	public virtual void Pause(bool pause = true)
	{
	}

	[Token(Token = "0x60021DC")]
	[Address(RVA = "0x195E068", Offset = "0x195E068", VA = "0x195E068")]
	public void Resume()
	{
	}

	[Token(Token = "0x60021DD")]
	[Address(RVA = "0x195E078", Offset = "0x195E078", VA = "0x195E078", Slot = "9")]
	public virtual void Cancel()
	{
	}

	[Token(Token = "0x60021DE")]
	[Address(RVA = "0x1951CA8", Offset = "0x1951CA8", VA = "0x1951CA8")]
	protected void Finish()
	{
	}

	[Token(Token = "0x60021DF")]
	[Address(RVA = "0x195E0D4", Offset = "0x195E0D4", VA = "0x195E0D4", Slot = "10")]
	public virtual void Start()
	{
	}

	[Token(Token = "0x60021E0")]
	[Address(RVA = "0x195E12C", Offset = "0x195E12C", VA = "0x195E12C", Slot = "11")]
	protected virtual void OnStarted()
	{
	}

	[Token(Token = "0x60021E1")]
	[Address(RVA = "0x195E130", Offset = "0x195E130", VA = "0x195E130", Slot = "12")]
	protected virtual void OnCanceled()
	{
	}

	[Token(Token = "0x60021E2")]
	[Address(RVA = "0x19529C0", Offset = "0x19529C0", VA = "0x19529C0", Slot = "13")]
	protected virtual void OnFinished()
	{
	}

	[Token(Token = "0x60021E3")]
	[Address(RVA = "0x195E134", Offset = "0x195E134", VA = "0x195E134", Slot = "14")]
	protected virtual void OnPaused(bool pause)
	{
	}

	[Token(Token = "0x60021E5")]
	[Address(RVA = "0x195E140", Offset = "0x195E140", VA = "0x195E140", Slot = "6")]
	public void Reset()
	{
	}

	[Token(Token = "0x60021E6")]
	[Address(RVA = "0x195E144", Offset = "0x195E144", VA = "0x195E144", Slot = "5")]
	public bool MoveNext()
	{
		return default;
	}

	[Token(Token = "0x60021E7")]
	[Address(RVA = "0x195E190", Offset = "0x195E190", VA = "0x195E190", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x60021E8")]
	public static void Cancel<T>(ref T routine) where T : Routine
	{
	}
}
