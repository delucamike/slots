using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x200060E")]
public static class CognitoTokenBridge
{
	[Serializable]
	[Token(Token = "0x200060F")]
	public class CognitoAuthentication
	{
		[Token(Token = "0x4002365")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public string User;

		[Token(Token = "0x4002366")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public string Password;

		[Token(Token = "0x4002367")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public string PoolId;

		[Token(Token = "0x4002368")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string ClientId;

		[Token(Token = "0x4002369")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public string RegionName;

		[Token(Token = "0x60022AC")]
		[Address(RVA = "0xA73770", Offset = "0xA73770", VA = "0xA73770")]
		public CognitoAuthentication()
		{
		}
	}

	[Token(Token = "0x4002364")]
	public const string kPathToScript = "Tools/cognito_srp/cognito_srp/cognito_token.py";

	[Token(Token = "0x60022AA")]
	[Address(RVA = "0xA72D04", Offset = "0xA72D04", VA = "0xA72D04")]
	public static string GetToken(CognitoAuthentication auth)
	{
		return null;
	}

	[Token(Token = "0x60022AB")]
	[Address(RVA = "0xA72FAC", Offset = "0xA72FAC", VA = "0xA72FAC")]
	public static bool RunProcess(string processPath, out string output, out string error, [Optional] string arguments, [Optional] string workingDir, [Optional] string input)
	{
		return default;
	}
}
