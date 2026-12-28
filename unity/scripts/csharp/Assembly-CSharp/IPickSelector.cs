using System;
using System.Collections;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

[Token(Token = "0x20002BF")]
public interface IPickSelector
{
	[Token(Token = "0x170001D2")]
	Func<Pick, bool, IEnumerator> OnSelected
	{
		[Token(Token = "0x60010FB")]
		set;
	}

	[Token(Token = "0x60010FC")]
	void SetPick(Pick pick);
}
