using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x2000886")]
public interface IPick
{
	[Token(Token = "0x1700059E")]
	string Name
	{
		[Token(Token = "0x6003336")]
		get;
	}

	[Token(Token = "0x1700059F")]
	uint Weight
	{
		[Token(Token = "0x6003337")]
		get;
		[Token(Token = "0x6003338")]
		set;
	}
}
