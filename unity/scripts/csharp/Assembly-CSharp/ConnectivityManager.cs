using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;

[Token(Token = "0x20004F8")]
public static class ConnectivityManager
{
	[Token(Token = "0x20004F9")]
	public enum ConnectivityStatus
	{
		[Token(Token = "0x4001E13")]
		Unknown,
		[Token(Token = "0x4001E14")]
		Checking,
		[Token(Token = "0x4001E15")]
		NotReachable,
		[Token(Token = "0x4001E16")]
		ConnectedToLocalNetwork,
		[Token(Token = "0x4001E17")]
		ConnectedToInternet
	}

	[Token(Token = "0x20004FA")]
	public delegate void OnConnectivityStatusHandler(ConnectivityStatus oldStatus, ConnectivityStatus newStatus);

	[Token(Token = "0x2000DAA")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8427AC", Offset = "0x8427AC")]
	private sealed class _003CWaitForMirrorsAnswer_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400448D")]
		[FieldOffset(Offset = "0x10")]
		internal ConnectivityStatus oldStatus;

		[Token(Token = "0x400448E")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x400448F")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4004490")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000D4B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600589E")]
			[Address(RVA = "0x94BA38", Offset = "0x94BA38", VA = "0x94BA38", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D4C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600589F")]
			[Address(RVA = "0x94BA40", Offset = "0x94BA40", VA = "0x94BA40", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600589C")]
		[Address(RVA = "0x94B75C", Offset = "0x94B75C", VA = "0x94B75C")]
		[DebuggerHidden]
		public _003CWaitForMirrorsAnswer_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600589D")]
		[Address(RVA = "0x94B80C", Offset = "0x94B80C", VA = "0x94B80C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60058A0")]
		[Address(RVA = "0x94BA48", Offset = "0x94BA48", VA = "0x94BA48", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60058A1")]
		[Address(RVA = "0x94BA5C", Offset = "0x94BA5C", VA = "0x94BA5C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001E0E")]
	[FieldOffset(Offset = "0x0")]
	public static float kConnectivityCheckFrequency;

	[Token(Token = "0x4001E0F")]
	[FieldOffset(Offset = "0x4")]
	private static float _kLastDetectTime;

	[Token(Token = "0x4001E10")]
	[FieldOffset(Offset = "0x8")]
	private static ConnectivityStatus _kStatus;

	[Token(Token = "0x4001E11")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x842750", Offset = "0x842750")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x842750", Offset = "0x842750")]
	private static OnConnectivityStatusHandler m_OnConnectivityStatusUpdated;

	[Token(Token = "0x170002BB")]
	public static ConnectivityStatus Status
	{
		[Token(Token = "0x6001EF1")]
		[Address(RVA = "0x94AEEC", Offset = "0x94AEEC", VA = "0x94AEEC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x140000D5")]
	public static event OnConnectivityStatusHandler OnConnectivityStatusUpdated
	{
		[Token(Token = "0x6001EF2")]
		[Address(RVA = "0x94AF54", Offset = "0x94AF54", VA = "0x94AF54")]
		add
		{
		}
		[Token(Token = "0x6001EF3")]
		[Address(RVA = "0x94B090", Offset = "0x94B090", VA = "0x94B090")]
		remove
		{
		}
	}

	[Token(Token = "0x6001EF4")]
	[Address(RVA = "0x94B1CC", Offset = "0x94B1CC", VA = "0x94B1CC")]
	public static ConnectivityStatus UpdateStatus(bool force = false)
	{
		return default;
	}

	[Token(Token = "0x6001EF5")]
	[Address(RVA = "0x94B4BC", Offset = "0x94B4BC", VA = "0x94B4BC")]
	[DebuggerHidden]
	private static IEnumerator WaitForMirrorsAnswer(ConnectivityStatus oldStatus)
	{
		return null;
	}

	[Token(Token = "0x6001EF7")]
	[Address(RVA = "0x94B808", Offset = "0x94B808", VA = "0x94B808")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84279C", Offset = "0x84279C")]
	private static void _003COnConnectivityStatusUpdated_003Em__0(ConnectivityStatus P_0, ConnectivityStatus P_1)
	{
	}
}
