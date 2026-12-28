using System;
using System.Collections.Generic;
using IGT.Game.Core.Metrics;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x2000880")]
public class PaytableLoaderMetrics : IMetrics
{
	[Token(Token = "0x2000881")]
	private class PaytableLoadingMetrics
	{
		[Token(Token = "0x4002B59")]
		[FieldOffset(Offset = "0x10")]
		private TimeSpan lastValidationTime;

		[Token(Token = "0x4002B5A")]
		[FieldOffset(Offset = "0x18")]
		private TimeSpan totalValidationTime;

		[Token(Token = "0x4002B5B")]
		[FieldOffset(Offset = "0x20")]
		private int validationCount;

		[Token(Token = "0x4002B5C")]
		[FieldOffset(Offset = "0x28")]
		private TimeSpan lastTransformationTime;

		[Token(Token = "0x4002B5D")]
		[FieldOffset(Offset = "0x30")]
		private TimeSpan totalTransformationTime;

		[Token(Token = "0x4002B5E")]
		[FieldOffset(Offset = "0x38")]
		private int transformationCount;

		[Token(Token = "0x4002B5F")]
		[FieldOffset(Offset = "0x40")]
		private TimeSpan lastLoadTime;

		[Token(Token = "0x4002B60")]
		[FieldOffset(Offset = "0x48")]
		private TimeSpan totalLoadTime;

		[Token(Token = "0x4002B61")]
		[FieldOffset(Offset = "0x50")]
		private int loadCount;

		[Token(Token = "0x1700058E")]
		public TimeSpan AverageValidationTime
		{
			[Token(Token = "0x6003308")]
			[Address(RVA = "0xCC4F38", Offset = "0xCC4F38", VA = "0xCC4F38")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x1700058F")]
		public TimeSpan LastValidationTime
		{
			[Token(Token = "0x6003309")]
			[Address(RVA = "0xCC50D8", Offset = "0xCC50D8", VA = "0xCC50D8")]
			get
			{
				return default;
			}
			[Token(Token = "0x600330A")]
			[Address(RVA = "0xCC4CD0", Offset = "0xCC4CD0", VA = "0xCC4CD0")]
			set
			{
			}
		}

		[Token(Token = "0x17000590")]
		[field: Token(Token = "0x4002B62")]
		[field: FieldOffset(Offset = "0x58")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851B08", Offset = "0x851B08")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851B08", Offset = "0x851B08")]
		public TimeSpan PeakValidationTime
		{
			[Token(Token = "0x600330B")]
			[Address(RVA = "0xCC50F0", Offset = "0xCC50F0", VA = "0xCC50F0")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851BBC", Offset = "0x851BBC")]
			get
			{
				return default;
			}
			[Token(Token = "0x600330C")]
			[Address(RVA = "0xCC50F8", Offset = "0xCC50F8", VA = "0xCC50F8")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851BCC", Offset = "0x851BCC")]
			private set
			{
			}
		}

		[Token(Token = "0x17000591")]
		public TimeSpan AverageTransformationTime
		{
			[Token(Token = "0x600330D")]
			[Address(RVA = "0xCC5000", Offset = "0xCC5000", VA = "0xCC5000")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x17000592")]
		public TimeSpan LastTransformationTime
		{
			[Token(Token = "0x600330E")]
			[Address(RVA = "0xCC50D0", Offset = "0xCC50D0", VA = "0xCC50D0")]
			get
			{
				return default;
			}
			[Token(Token = "0x600330F")]
			[Address(RVA = "0xCC4DA0", Offset = "0xCC4DA0", VA = "0xCC4DA0")]
			set
			{
			}
		}

		[Token(Token = "0x17000593")]
		[field: Token(Token = "0x4002B63")]
		[field: FieldOffset(Offset = "0x60")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851B44", Offset = "0x851B44")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851B44", Offset = "0x851B44")]
		public TimeSpan PeakTransformationTime
		{
			[Token(Token = "0x6003310")]
			[Address(RVA = "0xCC50E8", Offset = "0xCC50E8", VA = "0xCC50E8")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851BDC", Offset = "0x851BDC")]
			get
			{
				return default;
			}
			[Token(Token = "0x6003311")]
			[Address(RVA = "0xCC5100", Offset = "0xCC5100", VA = "0xCC5100")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851BEC", Offset = "0x851BEC")]
			private set
			{
			}
		}

		[Token(Token = "0x17000594")]
		public TimeSpan AverageLoadTime
		{
			[Token(Token = "0x6003312")]
			[Address(RVA = "0xCC4E70", Offset = "0xCC4E70", VA = "0xCC4E70")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x17000595")]
		public TimeSpan LastLoadTime
		{
			[Token(Token = "0x6003313")]
			[Address(RVA = "0xCC50C8", Offset = "0xCC50C8", VA = "0xCC50C8")]
			get
			{
				return default;
			}
			[Token(Token = "0x6003314")]
			[Address(RVA = "0xCC4C00", Offset = "0xCC4C00", VA = "0xCC4C00")]
			set
			{
			}
		}

		[Token(Token = "0x17000596")]
		[field: Token(Token = "0x4002B64")]
		[field: FieldOffset(Offset = "0x68")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851B80", Offset = "0x851B80")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851B80", Offset = "0x851B80")]
		public TimeSpan PeakLoadTime
		{
			[Token(Token = "0x6003315")]
			[Address(RVA = "0xCC50E0", Offset = "0xCC50E0", VA = "0xCC50E0")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851BFC", Offset = "0x851BFC")]
			get
			{
				return default;
			}
			[Token(Token = "0x6003316")]
			[Address(RVA = "0xCC5108", Offset = "0xCC5108", VA = "0xCC5108")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851C0C", Offset = "0x851C0C")]
			private set
			{
			}
		}

		[Token(Token = "0x6003307")]
		[Address(RVA = "0xCC4BF8", Offset = "0xCC4BF8", VA = "0xCC4BF8")]
		public PaytableLoadingMetrics()
		{
		}
	}

	[Token(Token = "0x4002B4D")]
	public const string LastLoadTimeKey = "Last Paytable Load Time (in ms)";

	[Token(Token = "0x4002B4E")]
	public const string LastValidationTimeKey = "Last Paytable Validation Time (in ms)";

	[Token(Token = "0x4002B4F")]
	public const string LastTransformationTimeKey = "Last Paytable Transformation Time (in ms)";

	[Token(Token = "0x4002B50")]
	public const string AverageLoadTimeKey = "Average Paytable Load Time (in ms)";

	[Token(Token = "0x4002B51")]
	public const string AverageValidationTimeKey = "Average Paytable Validation Time (in ms)";

	[Token(Token = "0x4002B52")]
	public const string AverageTransformationTimeKey = "Average Paytable Transformation Time (in ms)";

	[Token(Token = "0x4002B53")]
	public const string PeakLoadTimeKey = "Peak Paytable Load Time (in ms)";

	[Token(Token = "0x4002B54")]
	public const string PeakTransformTimeKey = "Peak Paytable Transform Time (in ms)";

	[Token(Token = "0x4002B55")]
	public const string PeakValidationTimeKey = "Peak Paytable Validation Time (in ms)";

	[Token(Token = "0x4002B56")]
	[FieldOffset(Offset = "0x10")]
	private readonly List<PaytableLoadingMetrics> metrics;

	[Token(Token = "0x1700058C")]
	[field: Token(Token = "0x4002B57")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851A50", Offset = "0x851A50")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851A50", Offset = "0x851A50")]
	public bool MetricsEnabled
	{
		[Token(Token = "0x6003302")]
		[Address(RVA = "0xCC3A94", Offset = "0xCC3A94", VA = "0xCC3A94", Slot = "6")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851AC8", Offset = "0x851AC8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003303")]
		[Address(RVA = "0xCC3ACC", Offset = "0xCC3ACC", VA = "0xCC3ACC", Slot = "5")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851AD8", Offset = "0x851AD8")]
		set
		{
		}
	}

	[Token(Token = "0x1700058D")]
	[field: Token(Token = "0x4002B58")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851A8C", Offset = "0x851A8C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851A8C", Offset = "0x851A8C")]
	public IMetricsConfiguration MetricsConfig
	{
		[Token(Token = "0x6003305")]
		[Address(RVA = "0xCC3FE4", Offset = "0xCC3FE4", VA = "0xCC3FE4", Slot = "8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851AE8", Offset = "0x851AE8")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003306")]
		[Address(RVA = "0xCC4018", Offset = "0xCC4018", VA = "0xCC4018", Slot = "9")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851AF8", Offset = "0x851AF8")]
		set
		{
		}
	}

	[Token(Token = "0x60032FD")]
	[Address(RVA = "0xCC0768", Offset = "0xCC0768", VA = "0xCC0768")]
	public PaytableLoaderMetrics()
	{
	}

	[Token(Token = "0x60032FE")]
	[Address(RVA = "0xCC0230", Offset = "0xCC0230", VA = "0xCC0230")]
	public void AddLoadTime(PaytableVersion version, TimeSpan loadTime)
	{
	}

	[Token(Token = "0x60032FF")]
	[Address(RVA = "0xCC4528", Offset = "0xCC4528", VA = "0xCC4528")]
	public void AddValidationTime(PaytableVersion version, TimeSpan validationTime)
	{
	}

	[Token(Token = "0x6003300")]
	[Address(RVA = "0xCC470C", Offset = "0xCC470C", VA = "0xCC470C")]
	public void AddTransformationTime(PaytableVersion version, TimeSpan transformationTime)
	{
	}

	[Token(Token = "0x6003301")]
	[Address(RVA = "0xCC3328", Offset = "0xCC3328", VA = "0xCC3328", Slot = "4")]
	public IDictionary<string, IDictionary<string, object>> GetMetrics()
	{
		return null;
	}

	[Token(Token = "0x6003304")]
	[Address(RVA = "0xCC3E6C", Offset = "0xCC3E6C", VA = "0xCC3E6C", Slot = "7")]
	public void ResetMetrics()
	{
	}
}
