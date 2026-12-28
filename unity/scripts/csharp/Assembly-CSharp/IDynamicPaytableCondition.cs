using Il2CppDummyDll;

[Token(Token = "0x2000125")]
public interface IDynamicPaytableCondition
{
	[Token(Token = "0x60005C8")]
	DynamicRTPInfos.Type GetConditionType();

	[Token(Token = "0x60005C9")]
	void SetConditions(DynamicRTPProvider.SlotMachineParameters slotMachineParameters, string metaFeatureId, IDynamicPaytableParameters parameters);

	[Token(Token = "0x60005CA")]
	bool IsValid();
}
