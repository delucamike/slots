using System.IO;
using Il2CppDummyDll;

[Token(Token = "0x20006F7")]
public class OutputToFileLogger : UnityService<OutputToFileLogger>
{
	[Token(Token = "0x20006F8")]
	public enum LogType
	{
		[Token(Token = "0x40025D0")]
		GAMECENTER_LOGIN,
		[Token(Token = "0x40025D1")]
		WWWREQUEST,
		[Token(Token = "0x40025D2")]
		DEBUG,
		[Token(Token = "0x40025D3")]
		NONE
	}

	[Token(Token = "0x40025CC")]
	private const string FILE_NAME = "DebugLogFile.txt";

	[Token(Token = "0x40025CD")]
	private const string PlayerImage_File_NAME = "PlayerImageTest.png";

	[Token(Token = "0x40025CE")]
	[FieldOffset(Offset = "0x18")]
	private StreamWriter _logFile;

	[Token(Token = "0x6002730")]
	[Address(RVA = "0x1863BBC", Offset = "0x1863BBC", VA = "0x1863BBC")]
	public OutputToFileLogger()
	{
	}

	[Token(Token = "0x6002731")]
	[Address(RVA = "0x1863C0C", Offset = "0x1863C0C", VA = "0x1863C0C")]
	private static bool UseLog()
	{
		return default;
	}

	[Token(Token = "0x6002732")]
	[Address(RVA = "0x1863C14", Offset = "0x1863C14", VA = "0x1863C14")]
	public void CreateLogFile()
	{
	}

	[Token(Token = "0x6002733")]
	[Address(RVA = "0x1863C50", Offset = "0x1863C50", VA = "0x1863C50", Slot = "12")]
	public override void OnApplicationPauseOrQuit()
	{
	}

	[Token(Token = "0x6002734")]
	[Address(RVA = "0x1863C54", Offset = "0x1863C54", VA = "0x1863C54")]
	public void AddLogInfo(string logText, LogType logType)
	{
	}

	[Token(Token = "0x6002735")]
	[Address(RVA = "0x1863C90", Offset = "0x1863C90", VA = "0x1863C90")]
	public void WritePlayerImagePNGFile(byte[] pngByte)
	{
	}
}
