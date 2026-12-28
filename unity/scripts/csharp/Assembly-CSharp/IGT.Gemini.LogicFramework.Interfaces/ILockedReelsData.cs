using System.Collections.Generic;
using Il2CppDummyDll;

namespace IGT.Gemini.LogicFramework.Interfaces;

[Token(Token = "0x20008AC")]
public interface ILockedReelsData
{
	[Token(Token = "0x1700061D")]
	List<LockedReelData> ReSpinDataList
	{
		[Token(Token = "0x60034AA")]
		get;
		[Token(Token = "0x60034AB")]
		set;
	}
}
