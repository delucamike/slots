using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000738")]
public class KeyChainBinding
{
	[Token(Token = "0x200073C")]
	private class RestoreCompleteCallback : AndroidJavaProxy
	{
		[Token(Token = "0x4002657")]
		[FieldOffset(Offset = "0x20")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8478F4", Offset = "0x8478F4")]
		[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8478F4", Offset = "0x8478F4")]
		private Action<bool> m_OnRestoreCompletedAction;

		[Token(Token = "0x140000F3")]
		private event Action<bool> OnRestoreCompletedAction
		{
			[Token(Token = "0x60028E2")]
			[Address(RVA = "0x90ADE4", Offset = "0x90ADE4", VA = "0x90ADE4")]
			add
			{
			}
			[Token(Token = "0x60028E3")]
			[Address(RVA = "0x90AECC", Offset = "0x90AECC", VA = "0x90AECC")]
			remove
			{
			}
		}

		[Token(Token = "0x60028E1")]
		[Address(RVA = "0x90AD54", Offset = "0x90AD54", VA = "0x90AD54")]
		public RestoreCompleteCallback(Action<bool> onRestoreComplete)
		{
		}

		[Token(Token = "0x60028E4")]
		[Address(RVA = "0x90AFB4", Offset = "0x90AFB4", VA = "0x90AFB4")]
		public void OnRestoreCompleted(int error)
		{
		}
	}

	[Token(Token = "0x4002641")]
	[FieldOffset(Offset = "0x0")]
	protected static readonly bool UseKeyValueBackup;

	[Token(Token = "0x4002642")]
	private const char seperatorChar = '|';

	[Token(Token = "0x4002643")]
	private const string logPrefix = "KeyChainBinding -> {0}";

	[Token(Token = "0x4002644")]
	private const string setLog = "Set keychain values";

	[Token(Token = "0x4002645")]
	private const string getLog = "Retrieved applicationKey={0} applicationData={1}";

	[Token(Token = "0x4002646")]
	private const string deleteLog = "Cleared keychain values";

	[Token(Token = "0x4002647")]
	[FieldOffset(Offset = "0x8")]
	private static AndroidJavaObject _androidKeychainBackupManager;

	[Token(Token = "0x170003D1")]
	private static AndroidJavaObject AndroidKeychainBackupManager
	{
		[Token(Token = "0x60028A4")]
		[Address(RVA = "0x909104", Offset = "0x909104", VA = "0x909104")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003D2")]
	private static string mSavePath
	{
		[Token(Token = "0x60028A5")]
		[Address(RVA = "0x909300", Offset = "0x909300", VA = "0x909300")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003D3")]
	private static string mAlternateSavePath
	{
		[Token(Token = "0x60028A6")]
		[Address(RVA = "0x9093E0", Offset = "0x9093E0", VA = "0x9093E0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003D4")]
	[field: Token(Token = "0x4002648")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847888", Offset = "0x847888")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x847888", Offset = "0x847888")]
	private static string mUniqueIdentifier
	{
		[Token(Token = "0x60028A7")]
		[Address(RVA = "0x9094B4", Offset = "0x9094B4", VA = "0x9094B4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8478C4", Offset = "0x8478C4")]
		get
		{
			return null;
		}
		[Token(Token = "0x60028A8")]
		[Address(RVA = "0x90951C", Offset = "0x90951C", VA = "0x90951C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8478D4", Offset = "0x8478D4")]
		set
		{
		}
	}

	[Token(Token = "0x60028A3")]
	[Address(RVA = "0x9090FC", Offset = "0x9090FC", VA = "0x9090FC")]
	public KeyChainBinding()
	{
	}

	[Token(Token = "0x60028A9")]
	[Address(RVA = "0x909588", Offset = "0x909588", VA = "0x909588")]
	public static void GetKeyChainData(out string applicationKey, out string data)
	{
	}

	[Token(Token = "0x60028AA")]
	[Address(RVA = "0x90A1F0", Offset = "0x90A1F0", VA = "0x90A1F0")]
	public static void SetKeyChainData(string applicationKey, string data)
	{
	}

	[Token(Token = "0x60028AB")]
	[Address(RVA = "0x90A924", Offset = "0x90A924", VA = "0x90A924")]
	public static void DeleteKeyChainData()
	{
	}

	[Token(Token = "0x60028AC")]
	[Address(RVA = "0x90A008", Offset = "0x90A008", VA = "0x90A008")]
	private static void Log(string log)
	{
	}

	[Token(Token = "0x60028AD")]
	[Address(RVA = "0x90A00C", Offset = "0x90A00C", VA = "0x90A00C")]
	private static void LogFormat(string format, params object[] parms)
	{
	}

	[Token(Token = "0x60028AE")]
	[Address(RVA = "0x90ABD0", Offset = "0x90ABD0", VA = "0x90ABD0")]
	public static void TryRecoverKeychainFromBackup(Action<bool> callback)
	{
	}

	[Token(Token = "0x60028AF")]
	[Address(RVA = "0x909C9C", Offset = "0x909C9C", VA = "0x909C9C")]
	private static void TryRecoverKeychainFromFile(string path)
	{
	}
}
