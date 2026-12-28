using System.Collections.Generic;
using System.Reflection;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x2000883")]
public class PaytableTransformer
{
	[Token(Token = "0x2000884")]
	private class TransformationStep
	{
		[Token(Token = "0x4002B6E")]
		[FieldOffset(Offset = "0x10")]
		private readonly XslCompiledTransform xsltProcessor;

		[Token(Token = "0x1700059B")]
		[field: Token(Token = "0x4002B6F")]
		[field: FieldOffset(Offset = "0x18")]
		[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851DF0", Offset = "0x851DF0")]
		[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851DF0", Offset = "0x851DF0")]
		internal PaytableVersion FromVersion
		{
			[Token(Token = "0x6003329")]
			[Address(RVA = "0xCC593C", Offset = "0xCC593C", VA = "0xCC593C")]
			[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851E68", Offset = "0x851E68")]
			get
			{
				return default;
			}
			[Token(Token = "0x600332A")]
			[Address(RVA = "0xCC6298", Offset = "0xCC6298", VA = "0xCC6298")]
			[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851E78", Offset = "0x851E78")]
			private set
			{
			}
		}

		[Token(Token = "0x1700059C")]
		[field: Token(Token = "0x4002B70")]
		[field: FieldOffset(Offset = "0x1C")]
		[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851E2C", Offset = "0x851E2C")]
		[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851E2C", Offset = "0x851E2C")]
		internal PaytableVersion ToVersion
		{
			[Token(Token = "0x600332B")]
			[Address(RVA = "0xCC5944", Offset = "0xCC5944", VA = "0xCC5944")]
			[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851E88", Offset = "0x851E88")]
			get
			{
				return default;
			}
			[Token(Token = "0x600332C")]
			[Address(RVA = "0xCC62A0", Offset = "0xCC62A0", VA = "0xCC62A0")]
			[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851E98", Offset = "0x851E98")]
			private set
			{
			}
		}

		[Token(Token = "0x6003328")]
		[Address(RVA = "0xCC614C", Offset = "0xCC614C", VA = "0xCC614C")]
		internal TransformationStep(PaytableVersion fromVersion, PaytableVersion toVersion, XslCompiledTransform xsltProcessor)
		{
		}

		[Token(Token = "0x600332D")]
		[Address(RVA = "0xCC58F8", Offset = "0xCC58F8", VA = "0xCC58F8")]
		internal void Apply(XmlReader reader, XmlWriter writer)
		{
		}
	}

	[Token(Token = "0x4002B67")]
	private const string XsltPatternFormat = ".*\\.Transforms\\.MigrateFrom{0}To{1}\\.xslt$";

	[Token(Token = "0x4002B68")]
	private const string CouldNotLocateTransformWithPatternMessageFormat = "Could not locate transform with pattern {0}";

	[Token(Token = "0x4002B69")]
	private const string ResourceStreamWasNullMessage = "The resource stream was null.";

	[Token(Token = "0x4002B6A")]
	[FieldOffset(Offset = "0x10")]
	private readonly IList<TransformationStep> transformChain;

	[Token(Token = "0x4002B6B")]
	[FieldOffset(Offset = "0x18")]
	private readonly Assembly resourceAssembly;

	[Token(Token = "0x17000599")]
	[field: Token(Token = "0x4002B6C")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851D38", Offset = "0x851D38")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851D38", Offset = "0x851D38")]
	public PaytableVersion FromVersion
	{
		[Token(Token = "0x600331F")]
		[Address(RVA = "0xCC28D0", Offset = "0xCC28D0", VA = "0xCC28D0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851DB0", Offset = "0x851DB0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003320")]
		[Address(RVA = "0xCC58D4", Offset = "0xCC58D4", VA = "0xCC58D4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851DC0", Offset = "0x851DC0")]
		private set
		{
		}
	}

	[Token(Token = "0x1700059A")]
	[field: Token(Token = "0x4002B6D")]
	[field: FieldOffset(Offset = "0x24")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851D74", Offset = "0x851D74")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851D74", Offset = "0x851D74")]
	public PaytableVersion ToVersion
	{
		[Token(Token = "0x6003321")]
		[Address(RVA = "0xCC28D8", Offset = "0xCC28D8", VA = "0xCC28D8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851DD0", Offset = "0x851DD0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003322")]
		[Address(RVA = "0xCC58DC", Offset = "0xCC58DC", VA = "0xCC58DC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851DE0", Offset = "0x851DE0")]
		private set
		{
		}
	}

	[Token(Token = "0x600331D")]
	[Address(RVA = "0xCC2824", Offset = "0xCC2824", VA = "0xCC2824")]
	public PaytableTransformer(PaytableVersion fromVersion, PaytableVersion toVersion)
	{
	}

	[Token(Token = "0x600331E")]
	[Address(RVA = "0xCC57C0", Offset = "0xCC57C0", VA = "0xCC57C0")]
	public PaytableTransformer(PaytableVersion fromVersion, PaytableVersion toVersion, Assembly resourceAssembly)
	{
	}

	[Token(Token = "0x6003323")]
	[Address(RVA = "0xCC28E0", Offset = "0xCC28E0", VA = "0xCC28E0")]
	public XDocument Transform(XDocument paytableDocument)
	{
		return null;
	}

	[Token(Token = "0x6003324")]
	[Address(RVA = "0xCC58E4", Offset = "0xCC58E4", VA = "0xCC58E4")]
	private void InitializeTransformChain()
	{
	}

	[Token(Token = "0x6003325")]
	[Address(RVA = "0xCC594C", Offset = "0xCC594C", VA = "0xCC594C")]
	private void BuildForwardTransformChain(int initialVersionIndex, int finalVersionIndex)
	{
	}

	[Token(Token = "0x6003326")]
	[Address(RVA = "0xCC5BD4", Offset = "0xCC5BD4", VA = "0xCC5BD4")]
	private void BuildReverseTransformChain(int initialVersionIndex, int finalVersionIndex)
	{
	}

	[Token(Token = "0x6003327")]
	[Address(RVA = "0xCC5E5C", Offset = "0xCC5E5C", VA = "0xCC5E5C")]
	private static XslCompiledTransform LoadXsltProcessor(Assembly resourceAssembly, string regexPattern)
	{
		return null;
	}
}
