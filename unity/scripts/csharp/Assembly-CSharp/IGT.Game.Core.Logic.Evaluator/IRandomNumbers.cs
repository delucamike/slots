using System.Collections.Generic;
using IGT.Game.Core.Communication.Foundation;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator;

[Token(Token = "0x200085F")]
public interface IRandomNumbers
{
	[Token(Token = "0x60031DB")]
	ICollection<int> GetRandomNumbers(RandomValueRequest request);

	[Token(Token = "0x60031DC")]
	ICollection<int> GetRandomNumbers(ICollection<RandomValueRequest> requestList);
}
