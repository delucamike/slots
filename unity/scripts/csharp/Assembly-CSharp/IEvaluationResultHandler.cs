using System.Collections;
using IGT.Game.Core.Logic.Evaluator;
using Il2CppDummyDll;

[Token(Token = "0x2000306")]
public interface IEvaluationResultHandler : ISpinHandler
{
	[Token(Token = "0x60012B7")]
	IEnumerator HandleEvaluationResult(EvaluationResult evalResult);
}
