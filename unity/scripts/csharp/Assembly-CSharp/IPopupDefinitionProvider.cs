using System;
using Il2CppDummyDll;

[Token(Token = "0x200042C")]
public interface IPopupDefinitionProvider
{
	[Token(Token = "0x60019E6")]
	void AddPopupDefinitionListener(Action<PopupData.PopupDefinition> popupDefinitionListener);

	[Token(Token = "0x60019E7")]
	void RemovePopupDefinitionListener(Action<PopupData.PopupDefinition> popupDefinitionListener);
}
