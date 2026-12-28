using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using Il2CppDummyDll;

[Token(Token = "0x20009D0")]
public static class AkBankManager
{
	[Token(Token = "0x20009D1")]
	private class BankHandle
	{
		[Token(Token = "0x4003229")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		protected readonly string bankName;

		[Token(Token = "0x400322A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		protected uint m_BankID;

		[Token(Token = "0x170008B5")]
		[field: Token(Token = "0x400322B")]
		[field: Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A7C8", Offset = "0x85A7C8")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85A7C8", Offset = "0x85A7C8")]
		public int RefCount
		{
			[Token(Token = "0x6004668")]
			[Address(RVA = "0x19817A4", Offset = "0x19817A4", VA = "0x19817A4")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A804", Offset = "0x85A804")]
			get
			{
				return default;
			}
			[Token(Token = "0x6004669")]
			[Address(RVA = "0x198207C", Offset = "0x198207C", VA = "0x198207C")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A814", Offset = "0x85A814")]
			private set
			{
			}
		}

		[Token(Token = "0x6004667")]
		[Address(RVA = "0x1981578", Offset = "0x1981578", VA = "0x1981578")]
		public BankHandle(string name)
		{
		}

		[Token(Token = "0x600466A")]
		[Address(RVA = "0x1982084", Offset = "0x1982084", VA = "0x1982084", Slot = "4")]
		public virtual AKRESULT DoLoadBank()
		{
			return default;
		}

		[Token(Token = "0x600466B")]
		[Address(RVA = "0x19815A4", Offset = "0x19815A4", VA = "0x19815A4")]
		public void LoadBank()
		{
		}

		[Token(Token = "0x600466C")]
		[Address(RVA = "0x1982100", Offset = "0x1982100", VA = "0x1982100", Slot = "5")]
		public virtual void UnloadBank()
		{
		}

		[Token(Token = "0x600466D")]
		[Address(RVA = "0x19816B4", Offset = "0x19816B4", VA = "0x19816B4")]
		public void IncRef()
		{
		}

		[Token(Token = "0x600466E")]
		[Address(RVA = "0x1981700", Offset = "0x1981700", VA = "0x1981700")]
		public void DecRef()
		{
		}

		[Token(Token = "0x600466F")]
		[Address(RVA = "0x1981A60", Offset = "0x1981A60", VA = "0x1981A60")]
		protected void LogLoadResult(AKRESULT result)
		{
		}
	}

	[Token(Token = "0x20009D2")]
	private class AsyncBankHandle : BankHandle
	{
		[Token(Token = "0x400322C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		private readonly AkCallbackManager.BankCallback bankCallback;

		[Token(Token = "0x400322D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A824", Offset = "0x85A824")]
		private static AkCallbackManager.BankCallback _003C_003Ef__mg_0024cache0;

		[Token(Token = "0x6004670")]
		[Address(RVA = "0x19816C4", Offset = "0x19816C4", VA = "0x19816C4")]
		public AsyncBankHandle(string name, AkCallbackManager.BankCallback callback)
		{
		}

		[Token(Token = "0x6004671")]
		[Address(RVA = "0x1981878", Offset = "0x1981878", VA = "0x1981878")]
		private static void GlobalBankCallback(uint in_bankID, IntPtr in_pInMemoryBankPtr, AKRESULT in_eLoadResult, uint in_memPoolId, object in_Cookie)
		{
		}

		[Token(Token = "0x6004672")]
		[Address(RVA = "0x1981F88", Offset = "0x1981F88", VA = "0x1981F88", Slot = "4")]
		public override AKRESULT DoLoadBank()
		{
			return default;
		}
	}

	[Token(Token = "0x20009D3")]
	private class DecodableBankHandle : BankHandle
	{
		[Token(Token = "0x400322E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		private readonly bool decodeBank;

		[Token(Token = "0x400322F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		private readonly string decodedBankPath;

		[Token(Token = "0x4003230")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		private readonly bool saveDecodedBank;

		[Token(Token = "0x6004673")]
		[Address(RVA = "0x1981280", Offset = "0x1981280", VA = "0x1981280")]
		public DecodableBankHandle(string name, bool save)
		{
		}

		[Token(Token = "0x6004674")]
		[Address(RVA = "0x1982304", Offset = "0x1982304", VA = "0x1982304", Slot = "4")]
		public override AKRESULT DoLoadBank()
		{
			return default;
		}

		[Token(Token = "0x6004675")]
		[Address(RVA = "0x19824E4", Offset = "0x19824E4", VA = "0x19824E4", Slot = "5")]
		public override void UnloadBank()
		{
		}
	}

	[Token(Token = "0x4003226")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static readonly Dictionary<string, BankHandle> m_BankHandles;

	[Token(Token = "0x4003227")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	private static readonly List<BankHandle> BanksToUnload;

	[Token(Token = "0x4003228")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private static readonly Mutex m_Mutex;

	[Token(Token = "0x6004661")]
	[Address(RVA = "0x1981084", Offset = "0x1981084", VA = "0x1981084")]
	internal static void DoUnloadBanks()
	{
	}

	[Token(Token = "0x6004662")]
	[Address(RVA = "0x19811D8", Offset = "0x19811D8", VA = "0x19811D8")]
	internal static void Reset()
	{
	}

	[Token(Token = "0x6004663")]
	[Address(RVA = "0x19790E8", Offset = "0x19790E8", VA = "0x19790E8")]
	public static void LoadBank(string name, bool decodeBank, bool saveDecodedBank)
	{
	}

	[Token(Token = "0x6004664")]
	[Address(RVA = "0x1979388", Offset = "0x1979388", VA = "0x1979388")]
	public static void LoadBankAsync(string name, [Optional] AkCallbackManager.BankCallback callback)
	{
	}

	[Token(Token = "0x6004665")]
	[Address(RVA = "0x19795D8", Offset = "0x19795D8", VA = "0x19795D8")]
	public static void UnloadBank(string name)
	{
	}
}
