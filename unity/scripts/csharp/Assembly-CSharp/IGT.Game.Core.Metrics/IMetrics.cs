using System.Collections.Generic;
using Il2CppDummyDll;

namespace IGT.Game.Core.Metrics;

[Token(Token = "0x20008A8")]
public interface IMetrics
{
	[Token(Token = "0x1700060E")]
	bool MetricsEnabled
	{
		[Token(Token = "0x600348C")]
		get;
		[Token(Token = "0x600348B")]
		set;
	}

	[Token(Token = "0x1700060F")]
	IMetricsConfiguration MetricsConfig
	{
		[Token(Token = "0x600348E")]
		get;
		[Token(Token = "0x600348F")]
		set;
	}

	[Token(Token = "0x600348A")]
	IDictionary<string, IDictionary<string, object>> GetMetrics();

	[Token(Token = "0x600348D")]
	void ResetMetrics();
}
