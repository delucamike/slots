using Il2CppDummyDll;

namespace UnityEngine.Store;

[Token(Token = "0x2000003")]
internal class ResultCode
{
	[Token(Token = "0x4000004")]
	[FieldOffset(Offset = "0x0")]
	public static readonly int SDK_INIT_SUCCESS;

	[Token(Token = "0x4000005")]
	[FieldOffset(Offset = "0x4")]
	public static readonly int SDK_INIT_ERROR;

	[Token(Token = "0x4000006")]
	[FieldOffset(Offset = "0x8")]
	public static readonly int SDK_NOT_INIT;

	[Token(Token = "0x4000007")]
	[FieldOffset(Offset = "0xC")]
	public static readonly int SDK_LOGIN_SUCCESS;

	[Token(Token = "0x4000008")]
	[FieldOffset(Offset = "0x10")]
	public static readonly int SDK_LOGIN_CANCEL;

	[Token(Token = "0x4000009")]
	[FieldOffset(Offset = "0x14")]
	public static readonly int SDK_LOGIN_FAILED;

	[Token(Token = "0x400000A")]
	[FieldOffset(Offset = "0x18")]
	public static readonly int SDK_NOT_LOGIN;

	[Token(Token = "0x400000B")]
	[FieldOffset(Offset = "0x1C")]
	public static readonly int SDK_PURCHASE_SUCCESS;

	[Token(Token = "0x400000C")]
	[FieldOffset(Offset = "0x20")]
	public static readonly int SDK_PURCHASE_FAILED;

	[Token(Token = "0x400000D")]
	[FieldOffset(Offset = "0x24")]
	public static readonly int SDK_PURCHASE_CANCEL;

	[Token(Token = "0x400000E")]
	[FieldOffset(Offset = "0x28")]
	public static readonly int SDK_PURCHASE_REPEAT;

	[Token(Token = "0x400000F")]
	[FieldOffset(Offset = "0x2C")]
	public static readonly int SDK_RECEIPT_VALIDATE_SUCCESS;

	[Token(Token = "0x4000010")]
	[FieldOffset(Offset = "0x30")]
	public static readonly int SDK_RECEIPT_VALIDATE_FAILED;

	[Token(Token = "0x4000011")]
	[FieldOffset(Offset = "0x34")]
	public static readonly int SDK_RECEIPT_VALIDATE_ERROR;

	[Token(Token = "0x4000012")]
	[FieldOffset(Offset = "0x38")]
	public static readonly int SDK_CONFIRM_PURCHASE_SUCCESS;

	[Token(Token = "0x4000013")]
	[FieldOffset(Offset = "0x3C")]
	public static readonly int SDK_CONFIRM_PURCHASE_FAILED;

	[Token(Token = "0x4000014")]
	[FieldOffset(Offset = "0x40")]
	public static readonly int SDK_CONFIRM_PURCHASE_ERROR;

	[Token(Token = "0x4000015")]
	[FieldOffset(Offset = "0x44")]
	public static readonly int SDK_SERVER_INVALID;
}
