using Il2CppDummyDll;

[Token(Token = "0x2000126")]
public abstract class DynamicPaytableCondition : IDynamicPaytableCondition
{
	[Token(Token = "0x4000532")]
	[FieldOffset(Offset = "0x10")]
	protected IDynamicPaytableParameters _parameters;

	[Token(Token = "0x4000533")]
	[FieldOffset(Offset = "0x18")]
	protected DynamicRTPProvider.SlotMachineParameters _slotMachineParameters;

	[Token(Token = "0x4000534")]
	[FieldOffset(Offset = "0x30")]
	protected string _metaFeatureType;

	[Token(Token = "0x60005CB")]
	[Address(RVA = "0x930964", Offset = "0x930964", VA = "0x930964")]
	protected DynamicPaytableCondition()
	{
	}

	[Token(Token = "0x60005CC")]
	[Address(RVA = "0x932640", Offset = "0x932640", VA = "0x932640", Slot = "7")]
	public virtual DynamicRTPInfos.Type GetConditionType()
	{
		return default;
	}

	[Token(Token = "0x60005CD")]
	[Address(RVA = "0x932648", Offset = "0x932648", VA = "0x932648", Slot = "5")]
	public void SetConditions(DynamicRTPProvider.SlotMachineParameters slotMachineParameters, string metaFeatureType, IDynamicPaytableParameters parameters)
	{
	}

	[Token(Token = "0x60005CE")]
	[Address(RVA = "0x932668", Offset = "0x932668", VA = "0x932668", Slot = "8")]
	protected virtual void AfterSetConditions()
	{
	}

	[Token(Token = "0x60005CF")]
	[Address(RVA = "0x93266C", Offset = "0x93266C", VA = "0x93266C", Slot = "9")]
	public virtual bool IsValid()
	{
		return default;
	}
}
