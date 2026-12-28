using System;
using Il2CppDummyDll;

[Token(Token = "0x200042B")]
public interface ISpecialEventDefinitionProvider
{
	[Token(Token = "0x60019E4")]
	void AddEventDefinitionListener(Action<SpecialEvent.SpecialEventPopupDefinition> eventDefinitionListener);

	[Token(Token = "0x60019E5")]
	void RemoveEventDefinitionListener(Action<SpecialEvent.SpecialEventPopupDefinition> eventDefinitionListener);
}
