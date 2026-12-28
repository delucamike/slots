using System.Collections;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

[Token(Token = "0x2000305")]
public interface ICellPopulationOutcomeHandler : ISpinHandler
{
	[Token(Token = "0x60012B6")]
	IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome);
}
