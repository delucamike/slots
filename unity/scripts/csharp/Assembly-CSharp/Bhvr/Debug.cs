using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr;

[Token(Token = "0x20005CF")]
public class Debug
{
	[Token(Token = "0x20005D0")]
	public class LogInfo
	{
		[Token(Token = "0x4002199")]
		[FieldOffset(Offset = "0x10")]
		public int Id;

		[Token(Token = "0x400219A")]
		[FieldOffset(Offset = "0x18")]
		public string Msg;

		[Token(Token = "0x400219B")]
		[FieldOffset(Offset = "0x20")]
		public DebugConstant.WarningLevel WarningLevel;

		[Token(Token = "0x400219C")]
		[FieldOffset(Offset = "0x28")]
		public ToggleLogStyle Style;

		[Token(Token = "0x6002184")]
		[Address(RVA = "0x1918CA0", Offset = "0x1918CA0", VA = "0x1918CA0")]
		public LogInfo(string msg, DebugConstant.WarningLevel warningLevel, ToggleLogStyle style, int logid)
		{
		}
	}

	[Token(Token = "0x20005D1")]
	public delegate void LogMessageReceived(LogInfo newLogInfo);

	[Token(Token = "0x20005D2")]
	public class ToggleLogStyle
	{
		[Token(Token = "0x20005D3")]
		public class FormatMessageData
		{
			[Token(Token = "0x40021A7")]
			[FieldOffset(Offset = "0x10")]
			public string Message;

			[Token(Token = "0x40021A8")]
			[FieldOffset(Offset = "0x18")]
			public string File;

			[Token(Token = "0x40021A9")]
			[FieldOffset(Offset = "0x20")]
			public int Line;

			[Token(Token = "0x40021AA")]
			[FieldOffset(Offset = "0x24")]
			public int Col;

			[Token(Token = "0x600219D")]
			[Address(RVA = "0x1919A20", Offset = "0x1919A20", VA = "0x1919A20")]
			public FormatMessageData(string message)
			{
			}

			[Token(Token = "0x600219E")]
			[Address(RVA = "0x1919ABC", Offset = "0x1919ABC", VA = "0x1919ABC")]
			public void SetExtraInfo(string file, int line, int col)
			{
			}
		}

		[Token(Token = "0x400219D")]
		[FieldOffset(Offset = "0x10")]
		public bool Value;

		[Token(Token = "0x400219E")]
		[FieldOffset(Offset = "0x14")]
		private int _HashC;

		[Token(Token = "0x400219F")]
		private const int _kTitleSizeBonus = 4;

		[Token(Token = "0x40021A0")]
		[FieldOffset(Offset = "0x0")]
		private static int _sHashList;

		[Token(Token = "0x40021A1")]
		[FieldOffset(Offset = "0x4")]
		public static bool sUseGotoAssertLog;

		[Token(Token = "0x40021A2")]
		[FieldOffset(Offset = "0x5")]
		public static bool sShowStackParameter;

		[Token(Token = "0x40021A3")]
		[FieldOffset(Offset = "0x6")]
		public static bool sShowStackParameterName;

		[Token(Token = "0x40021A4")]
		[FieldOffset(Offset = "0x7")]
		public static bool sForceShowError;

		[Token(Token = "0x40021A5")]
		[FieldOffset(Offset = "0x8")]
		public static bool sForceShowException;

		[Token(Token = "0x40021A6")]
		[FieldOffset(Offset = "0x9")]
		public static bool sForceShowWarning;

		[Token(Token = "0x6002189")]
		[Address(RVA = "0x1919594", Offset = "0x1919594", VA = "0x1919594")]
		public ToggleLogStyle(bool defaultValue, string CategoryDefaultText, DebugConstant.TextColor CategoryDefaultColor = DebugConstant.TextColor.grey, int size = 11, bool boldText = false, bool italicText = false)
		{
		}

		[Token(Token = "0x600218A")]
		[Address(RVA = "0x191962C", Offset = "0x191962C", VA = "0x191962C", Slot = "2")]
		public override int GetHashCode()
		{
			return default;
		}

		[Token(Token = "0x600218B")]
		[Address(RVA = "0x1919634", Offset = "0x1919634", VA = "0x1919634")]
		public static explicit operator bool(ToggleLogStyle x)
		{
			return default;
		}

		[Token(Token = "0x600218C")]
		[Address(RVA = "0x191965C", Offset = "0x191965C", VA = "0x191965C")]
		public static bool operator ==(ToggleLogStyle x, bool b)
		{
			return default;
		}

		[Token(Token = "0x600218D")]
		[Address(RVA = "0x1919698", Offset = "0x1919698", VA = "0x1919698")]
		public static bool operator ==(ToggleLogStyle x, ToggleLogStyle b)
		{
			return default;
		}

		[Token(Token = "0x600218E")]
		[Address(RVA = "0x19196E8", Offset = "0x19196E8", VA = "0x19196E8")]
		public static bool operator !=(ToggleLogStyle x, bool b)
		{
			return default;
		}

		[Token(Token = "0x600218F")]
		[Address(RVA = "0x1919724", Offset = "0x1919724", VA = "0x1919724")]
		public static bool operator !=(ToggleLogStyle x, ToggleLogStyle b)
		{
			return default;
		}

		[Token(Token = "0x6002190")]
		[Address(RVA = "0x1919770", Offset = "0x1919770", VA = "0x1919770", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default;
		}

		[Token(Token = "0x6002191")]
		[Address(RVA = "0x191981C", Offset = "0x191981C", VA = "0x191981C")]
		public bool Equals(ToggleLogStyle p)
		{
			return default;
		}

		[Token(Token = "0x6002192")]
		[Address(RVA = "0x191984C", Offset = "0x191984C", VA = "0x191984C")]
		public bool Equals(bool p)
		{
			return default;
		}

		[Token(Token = "0x6002193")]
		[Address(RVA = "0x1919864", Offset = "0x1919864", VA = "0x1919864")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x84485C", Offset = "0x84485C")]
		public void Log(string msg, DebugConstant.TextStyle textMode = DebugConstant.TextStyle.Standard)
		{
		}

		[Token(Token = "0x6002194")]
		[Address(RVA = "0x1919868", Offset = "0x1919868", VA = "0x1919868")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x844894", Offset = "0x844894")]
		public void LogTimed(string log)
		{
		}

		[Token(Token = "0x6002195")]
		[Address(RVA = "0x191986C", Offset = "0x191986C", VA = "0x191986C")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x8448CC", Offset = "0x8448CC")]
		public void LogWarning(string msg, DebugConstant.TextStyle textMode = DebugConstant.TextStyle.Standard)
		{
		}

		[Token(Token = "0x6002196")]
		[Address(RVA = "0x1919870", Offset = "0x1919870", VA = "0x1919870")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x844904", Offset = "0x844904")]
		public void LogError(string msg, DebugConstant.TextStyle textMode = DebugConstant.TextStyle.Standard)
		{
		}

		[Token(Token = "0x6002197")]
		[Address(RVA = "0x1919874", Offset = "0x1919874", VA = "0x1919874")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x84493C", Offset = "0x84493C")]
		public void AssertLog(bool condition, string msg, DebugConstant.TextStyle textMode = DebugConstant.TextStyle.Standard)
		{
		}

		[Token(Token = "0x6002198")]
		[Address(RVA = "0x1919878", Offset = "0x1919878", VA = "0x1919878")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x844974", Offset = "0x844974")]
		public void AssertWarning(bool condition, string msg, DebugConstant.TextStyle textMode = DebugConstant.TextStyle.Standard)
		{
		}

		[Token(Token = "0x6002199")]
		[Address(RVA = "0x191987C", Offset = "0x191987C", VA = "0x191987C")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x8449AC", Offset = "0x8449AC")]
		public void AssertError(bool condition, string msg, DebugConstant.TextStyle textMode = DebugConstant.TextStyle.Standard)
		{
		}

		[Token(Token = "0x600219A")]
		[Address(RVA = "0x1919880", Offset = "0x1919880", VA = "0x1919880")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x8449E4", Offset = "0x8449E4")]
		private void LogInner(string msg, bool bAssert, DebugConstant.WarningLevel level, bool addBold, int sizeBonus, DebugConstant.TextStyle textMode = DebugConstant.TextStyle.Standard)
		{
		}

		[Token(Token = "0x600219B")]
		[Address(RVA = "0x1919884", Offset = "0x1919884", VA = "0x1919884")]
		private static string FormatFileName(string file)
		{
			return null;
		}
	}

	[Token(Token = "0x4002194")]
	[FieldOffset(Offset = "0x0")]
	public static int sLogEntries;

	[Token(Token = "0x4002195")]
	[FieldOffset(Offset = "0x4")]
	public static bool sLogEnabled;

	[Token(Token = "0x4002196")]
	[FieldOffset(Offset = "0x8")]
	private static int sMaxEntriesLogHistory;

	[Token(Token = "0x4002197")]
	[FieldOffset(Offset = "0x10")]
	public static List<LogInfo> sLogHistory;

	[Token(Token = "0x4002198")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8443D8", Offset = "0x8443D8")]
	[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8443D8", Offset = "0x8443D8")]
	private static LogMessageReceived m_OnLogMessageReceived;

	[Token(Token = "0x140000D8")]
	public static event LogMessageReceived OnLogMessageReceived
	{
		[Token(Token = "0x600216A")]
		[Address(RVA = "0x1916E7C", Offset = "0x1916E7C", VA = "0x1916E7C")]
		add
		{
		}
		[Token(Token = "0x600216B")]
		[Address(RVA = "0x1916A68", Offset = "0x1916A68", VA = "0x1916A68")]
		remove
		{
		}
	}

	[Token(Token = "0x6002168")]
	[Address(RVA = "0x1917908", Offset = "0x1917908", VA = "0x1917908")]
	public Debug()
	{
	}

	[Token(Token = "0x6002169")]
	[Address(RVA = "0x1917910", Offset = "0x1917910", VA = "0x1917910")]
	public static void CrashGame()
	{
	}

	[Token(Token = "0x600216C")]
	[Address(RVA = "0x1917914", Offset = "0x1917914", VA = "0x1917914")]
	private static int GetiOSVersion()
	{
		return default;
	}

	[Token(Token = "0x600216D")]
	[Address(RVA = "0x1917AD0", Offset = "0x1917AD0", VA = "0x1917AD0")]
	private static bool UseiOSNativeLog()
	{
		return default;
	}

	[Token(Token = "0x600216E")]
	[Address(RVA = "0x1917B38", Offset = "0x1917B38", VA = "0x1917B38")]
	private static void iOSNativeLog(string msg)
	{
	}

	[Token(Token = "0x600216F")]
	[Address(RVA = "0x1917B3C", Offset = "0x1917B3C", VA = "0x1917B3C")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x844414", Offset = "0x844414")]
	public static void Break()
	{
	}

	[Token(Token = "0x6002170")]
	[Address(RVA = "0x1917BA0", Offset = "0x1917BA0", VA = "0x1917BA0")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x84444C", Offset = "0x84444C")]
	public static void Clear()
	{
	}

	[Token(Token = "0x6002171")]
	[Address(RVA = "0x1917C04", Offset = "0x1917C04", VA = "0x1917C04")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x844484", Offset = "0x844484")]
	public static void Log(string msg)
	{
	}

	[Token(Token = "0x6002172")]
	[Address(RVA = "0x1917D80", Offset = "0x1917D80", VA = "0x1917D80")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x8444BC", Offset = "0x8444BC")]
	public static void LogFormat(string format, params object[] args)
	{
	}

	[Token(Token = "0x6002173")]
	[Address(RVA = "0x1917F2C", Offset = "0x1917F2C", VA = "0x1917F2C")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x844504", Offset = "0x844504")]
	public static void LogWarning(string msg)
	{
	}

	[Token(Token = "0x6002174")]
	[Address(RVA = "0x19180B4", Offset = "0x19180B4", VA = "0x19180B4")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x84453C", Offset = "0x84453C")]
	public static void LogError(string msg)
	{
	}

	[Token(Token = "0x6002175")]
	[Address(RVA = "0x191823C", Offset = "0x191823C", VA = "0x191823C")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x844574", Offset = "0x844574")]
	public static void LogException(string msg)
	{
	}

	[Token(Token = "0x6002176")]
	[Address(RVA = "0x19183C4", Offset = "0x19183C4", VA = "0x19183C4")]
	public static void LogErrorRelease(string msg)
	{
	}

	[Token(Token = "0x6002177")]
	[Address(RVA = "0x1918498", Offset = "0x1918498", VA = "0x1918498")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x8445AC", Offset = "0x8445AC")]
	public static void Assert(bool condition, string msg = "")
	{
	}

	[Token(Token = "0x6002178")]
	[Address(RVA = "0x1918598", Offset = "0x1918598", VA = "0x1918598")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x8445E4", Offset = "0x8445E4")]
	public static void AssertFormat(bool condition, string format, params object[] args)
	{
	}

	[Token(Token = "0x6002179")]
	[Address(RVA = "0x19186D0", Offset = "0x19186D0", VA = "0x19186D0")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x84462C", Offset = "0x84462C")]
	public static void AssertLog(bool condition, string msg)
	{
	}

	[Token(Token = "0x600217A")]
	[Address(RVA = "0x19186D4", Offset = "0x19186D4", VA = "0x19186D4")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x844664", Offset = "0x844664")]
	public static void AssertWarning(bool condition, string msg)
	{
	}

	[Token(Token = "0x600217B")]
	[Address(RVA = "0x19186D8", Offset = "0x19186D8", VA = "0x19186D8")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x84469C", Offset = "0x84469C")]
	public static void AssertError(bool condition, string msg)
	{
	}

	[Token(Token = "0x600217C")]
	[Address(RVA = "0x19186DC", Offset = "0x19186DC", VA = "0x19186DC")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x8446D4", Offset = "0x8446D4")]
	public static void ToggleLog(bool condition, string group, string msg, DebugConstant.TextColor colorText = DebugConstant.TextColor.grey)
	{
	}

	[Token(Token = "0x600217D")]
	[Address(RVA = "0x1918A90", Offset = "0x1918A90", VA = "0x1918A90")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x84470C", Offset = "0x84470C")]
	public static void SetNewLogInfo(string msg, DebugConstant.WarningLevel level, ToggleLogStyle style)
	{
	}

	[Token(Token = "0x600217E")]
	[Address(RVA = "0x191908C", Offset = "0x191908C", VA = "0x191908C")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x844744", Offset = "0x844744")]
	public static void DrawLine(Vector3 start, Vector3 end, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x600217F")]
	[Address(RVA = "0x1919178", Offset = "0x1919178", VA = "0x1919178")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x84477C", Offset = "0x84477C")]
	public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6002180")]
	[Address(RVA = "0x19192A4", Offset = "0x19192A4", VA = "0x19192A4")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x8447B4", Offset = "0x8447B4")]
	public static void DrawRay(Vector3 start, Vector3 end, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6002181")]
	[Address(RVA = "0x1919390", Offset = "0x1919390", VA = "0x1919390")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x8447EC", Offset = "0x8447EC")]
	public static void DrawRay(Vector3 start, Vector3 end, Color color, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6002182")]
	[Address(RVA = "0x19194BC", Offset = "0x19194BC", VA = "0x19194BC")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x844824", Offset = "0x844824")]
	public static void LogTimed(string log)
	{
	}
}
