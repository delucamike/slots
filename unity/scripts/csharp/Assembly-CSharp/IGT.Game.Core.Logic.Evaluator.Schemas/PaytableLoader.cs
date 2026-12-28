using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Xml.Serialization;
using IGT.Game.Core.Metrics;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x200087D")]
public class PaytableLoader : IMetrics
{
	[Token(Token = "0x200087E")]
	public class PaytableErrorInfo
	{
		[Token(Token = "0x17000588")]
		[field: Token(Token = "0x4002B47")]
		[field: FieldOffset(Offset = "0x10")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8518B0", Offset = "0x8518B0")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8518B0", Offset = "0x8518B0")]
		public bool HasLineInfo
		{
			[Token(Token = "0x60032F5")]
			[Address(RVA = "0xCC2ED8", Offset = "0xCC2ED8", VA = "0xCC2ED8")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8519A0", Offset = "0x8519A0")]
			get
			{
				return default;
			}
			[Token(Token = "0x60032F6")]
			[Address(RVA = "0xCC4B90", Offset = "0xCC4B90", VA = "0xCC4B90")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8519B0", Offset = "0x8519B0")]
			private set
			{
			}
		}

		[Token(Token = "0x17000589")]
		[field: Token(Token = "0x4002B48")]
		[field: FieldOffset(Offset = "0x14")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8518EC", Offset = "0x8518EC")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8518EC", Offset = "0x8518EC")]
		public int LineNumber
		{
			[Token(Token = "0x60032F7")]
			[Address(RVA = "0xCC2EE0", Offset = "0xCC2EE0", VA = "0xCC2EE0")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8519C0", Offset = "0x8519C0")]
			get
			{
				return default;
			}
			[Token(Token = "0x60032F8")]
			[Address(RVA = "0xCC4B9C", Offset = "0xCC4B9C", VA = "0xCC4B9C")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8519D0", Offset = "0x8519D0")]
			private set
			{
			}
		}

		[Token(Token = "0x1700058A")]
		[field: Token(Token = "0x4002B49")]
		[field: FieldOffset(Offset = "0x18")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851928", Offset = "0x851928")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851928", Offset = "0x851928")]
		public int LinePosition
		{
			[Token(Token = "0x60032F9")]
			[Address(RVA = "0xCC2EE8", Offset = "0xCC2EE8", VA = "0xCC2EE8")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8519E0", Offset = "0x8519E0")]
			get
			{
				return default;
			}
			[Token(Token = "0x60032FA")]
			[Address(RVA = "0xCC4BA4", Offset = "0xCC4BA4", VA = "0xCC4BA4")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8519F0", Offset = "0x8519F0")]
			private set
			{
			}
		}

		[Token(Token = "0x1700058B")]
		[field: Token(Token = "0x4002B4A")]
		[field: FieldOffset(Offset = "0x20")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851964", Offset = "0x851964")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851964", Offset = "0x851964")]
		public ValidationEventArgs ValidationEvent
		{
			[Token(Token = "0x60032FB")]
			[Address(RVA = "0xCC2ED0", Offset = "0xCC2ED0", VA = "0xCC2ED0")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851A00", Offset = "0x851A00")]
			get
			{
				return null;
			}
			[Token(Token = "0x60032FC")]
			[Address(RVA = "0xCC4BAC", Offset = "0xCC4BAC", VA = "0xCC4BAC")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851A10", Offset = "0x851A10")]
			private set
			{
			}
		}

		[Token(Token = "0x60032F4")]
		[Address(RVA = "0xCC499C", Offset = "0xCC499C", VA = "0xCC499C")]
		public PaytableErrorInfo(IXmlLineInfo lineInfo, ValidationEventArgs validationEvent)
		{
		}
	}

	[Token(Token = "0x200087F")]
	private struct PaytableLoadResult
	{
		[Token(Token = "0x4002B4B")]
		[FieldOffset(Offset = "0x0")]
		public Paytable LoadedPaytable;

		[Token(Token = "0x4002B4C")]
		[FieldOffset(Offset = "0x8")]
		public PaytableVersion LoadedVersion;
	}

	[Token(Token = "0x4002B3C")]
	public const PaytableVersion TipVersion = PaytableVersion.Ver4;

	[Token(Token = "0x4002B3D")]
	[FieldOffset(Offset = "0x10")]
	private readonly IDictionary<string, PaytableVersion> validationResults;

	[Token(Token = "0x4002B3E")]
	[FieldOffset(Offset = "0x18")]
	private readonly IList<PaytableValidator> validators;

	[Token(Token = "0x4002B3F")]
	[FieldOffset(Offset = "0x20")]
	private readonly IDictionary<PaytableVersion, IList<PaytableErrorInfo>> validationEvents;

	[Token(Token = "0x4002B40")]
	[FieldOffset(Offset = "0x28")]
	private readonly XmlSerializer paytableSerializer;

	[Token(Token = "0x4002B41")]
	[FieldOffset(Offset = "0x30")]
	private readonly PaytableLoaderMetrics metrics;

	[Token(Token = "0x4002B43")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851810", Offset = "0x851810")]
	private static Func<KeyValuePair<PaytableVersion, IList<PaytableErrorInfo>>, bool> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4002B44")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851820", Offset = "0x851820")]
	private static Func<KeyValuePair<PaytableVersion, IList<PaytableErrorInfo>>, PaytableVersion> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x4002B45")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851830", Offset = "0x851830")]
	private static Func<PaytableVersion, bool> _003C_003Ef__am_0024cache2;

	[Token(Token = "0x4002B46")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851840", Offset = "0x851840")]
	private static Func<XDocument, PaytableVersion, XDocument> _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x17000584")]
	public IEnumerable<PaytableVersion> VersionsWithErrors
	{
		[Token(Token = "0x60032DD")]
		[Address(RVA = "0xCC1260", Offset = "0xCC1260", VA = "0xCC1260")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000585")]
	[field: Token(Token = "0x4002B42")]
	[field: FieldOffset(Offset = "0x0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8517D4", Offset = "0x8517D4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8517D4", Offset = "0x8517D4")]
	public static PaytableLoader Instance
	{
		[Token(Token = "0x60032DE")]
		[Address(RVA = "0xCC1420", Offset = "0xCC1420", VA = "0xCC1420")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851850", Offset = "0x851850")]
		get
		{
			return null;
		}
		[Token(Token = "0x60032DF")]
		[Address(RVA = "0xCC1170", Offset = "0xCC1170", VA = "0xCC1170")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851860", Offset = "0x851860")]
		private set
		{
		}
	}

	[Token(Token = "0x17000586")]
	public bool MetricsEnabled
	{
		[Token(Token = "0x60032EB")]
		[Address(RVA = "0xCC3A6C", Offset = "0xCC3A6C", VA = "0xCC3A6C", Slot = "6")]
		get
		{
			return default;
		}
		[Token(Token = "0x60032EC")]
		[Address(RVA = "0xCC3A9C", Offset = "0xCC3A9C", VA = "0xCC3A9C", Slot = "5")]
		set
		{
		}
	}

	[Token(Token = "0x17000587")]
	public IMetricsConfiguration MetricsConfig
	{
		[Token(Token = "0x60032EE")]
		[Address(RVA = "0xCC3FBC", Offset = "0xCC3FBC", VA = "0xCC3FBC", Slot = "8")]
		get
		{
			return null;
		}
		[Token(Token = "0x60032EF")]
		[Address(RVA = "0xCC3FEC", Offset = "0xCC3FEC", VA = "0xCC3FEC", Slot = "9")]
		set
		{
		}
	}

	[Token(Token = "0x60032DB")]
	[Address(RVA = "0xCC0B1C", Offset = "0xCC0B1C", VA = "0xCC0B1C")]
	static PaytableLoader()
	{
	}

	[Token(Token = "0x60032DC")]
	[Address(RVA = "0xCC0B74", Offset = "0xCC0B74", VA = "0xCC0B74")]
	private PaytableLoader()
	{
	}

	[Token(Token = "0x60032E0")]
	[Address(RVA = "0xCC1488", Offset = "0xCC1488", VA = "0xCC1488")]
	public IList<PaytableErrorInfo> GetErrorsForVersion(PaytableVersion paytableVersion)
	{
		return null;
	}

	[Token(Token = "0x60032E1")]
	[Address(RVA = "0xCC15D8", Offset = "0xCC15D8", VA = "0xCC15D8")]
	public Paytable Load(XDocument paytableDocument, string key)
	{
		return null;
	}

	[Token(Token = "0x60032E2")]
	[Address(RVA = "0xCC16C0", Offset = "0xCC16C0", VA = "0xCC16C0")]
	public void ResetValidationCache()
	{
	}

	[Token(Token = "0x60032E3")]
	[Address(RVA = "0xCC1774", Offset = "0xCC1774", VA = "0xCC1774")]
	private PaytableVersion? GetValidVersion(XDocument paytableDocument, string key)
	{
		return null;
	}

	[Token(Token = "0x60032E4")]
	[Address(RVA = "0xCC1A5C", Offset = "0xCC1A5C", VA = "0xCC1A5C")]
	private PaytableLoadResult LoadInternal(XDocument paytableDocument, string key)
	{
		return default;
	}

	[Token(Token = "0x60032E5")]
	[Address(RVA = "0xCC2628", Offset = "0xCC2628", VA = "0xCC2628")]
	private static XDocument Transform(XDocument paytableDocument, PaytableVersion fromVersion)
	{
		return null;
	}

	[Token(Token = "0x60032E6")]
	private TResult MetricTimeFunction<T1, T2, TResult>(Func<T1, T2, TResult> fn, T1 arg1, T2 arg2, Action<TResult, TimeSpan> storeTime)
	{
		//IL_0002: Expected VT, but got Obj
		return (TResult)null;
	}

	[Token(Token = "0x60032E7")]
	[Address(RVA = "0xCC21A4", Offset = "0xCC21A4", VA = "0xCC21A4")]
	private string BuildErrorMessage()
	{
		return null;
	}

	[Token(Token = "0x60032E8")]
	[Address(RVA = "0xCC1E4C", Offset = "0xCC1E4C", VA = "0xCC1E4C")]
	private void ClearValidationErrors()
	{
	}

	[Token(Token = "0x60032E9")]
	[Address(RVA = "0xCC2EF0", Offset = "0xCC2EF0", VA = "0xCC2EF0")]
	private bool Validate(XDocument document, PaytableValidator validator)
	{
		return default;
	}

	[Token(Token = "0x60032EA")]
	[Address(RVA = "0xCC3300", Offset = "0xCC3300", VA = "0xCC3300", Slot = "4")]
	public IDictionary<string, IDictionary<string, object>> GetMetrics()
	{
		return null;
	}

	[Token(Token = "0x60032ED")]
	[Address(RVA = "0xCC3AD8", Offset = "0xCC3AD8", VA = "0xCC3AD8", Slot = "7")]
	public void ResetMetrics()
	{
	}

	[Token(Token = "0x60032F0")]
	[Address(RVA = "0xCC4020", Offset = "0xCC4020", VA = "0xCC4020")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851870", Offset = "0x851870")]
	private static bool _003Cget_VersionsWithErrors_003Em__0(KeyValuePair<PaytableVersion, IList<PaytableErrorInfo>> kvp)
	{
		return default;
	}

	[Token(Token = "0x60032F1")]
	[Address(RVA = "0xCC4094", Offset = "0xCC4094", VA = "0xCC4094")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851880", Offset = "0x851880")]
	private static PaytableVersion _003Cget_VersionsWithErrors_003Em__1(KeyValuePair<PaytableVersion, IList<PaytableErrorInfo>> kvp)
	{
		return default;
	}

	[Token(Token = "0x60032F2")]
	[Address(RVA = "0xCC40EC", Offset = "0xCC40EC", VA = "0xCC40EC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851890", Offset = "0x851890")]
	private static bool _003CPaytableLoader_003Em__2(PaytableVersion x)
	{
		return default;
	}

	[Token(Token = "0x60032F3")]
	[Address(RVA = "0xCC40F8", Offset = "0xCC40F8", VA = "0xCC40F8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8518A0", Offset = "0x8518A0")]
	private void _003CLoad_003Em__3(PaytableLoadResult paytableLoadResult, TimeSpan span)
	{
	}
}
