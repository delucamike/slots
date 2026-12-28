using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x2000832")]
internal class EventTrigger : IComparable<EventTrigger>
{
	[Token(Token = "0x40029E1")]
	[FieldOffset(Offset = "0x10")]
	private readonly DDNABase ddna;

	[Token(Token = "0x40029E2")]
	[FieldOffset(Offset = "0x18")]
	private readonly int index;

	[Token(Token = "0x40029E3")]
	[FieldOffset(Offset = "0x20")]
	private readonly string eventName;

	[Token(Token = "0x40029E4")]
	[FieldOffset(Offset = "0x28")]
	private readonly Dictionary<string, object> response;

	[Token(Token = "0x40029E5")]
	[FieldOffset(Offset = "0x30")]
	private readonly long priority;

	[Token(Token = "0x40029E6")]
	[FieldOffset(Offset = "0x38")]
	private readonly long limit;

	[Token(Token = "0x40029E7")]
	[FieldOffset(Offset = "0x40")]
	private readonly Dictionary<string, object>[] condition;

	[Token(Token = "0x40029E8")]
	[FieldOffset(Offset = "0x48")]
	private readonly long campaignId;

	[Token(Token = "0x40029E9")]
	[FieldOffset(Offset = "0x50")]
	private readonly long variantId;

	[Token(Token = "0x40029EA")]
	[FieldOffset(Offset = "0x58")]
	private readonly string campaignName;

	[Token(Token = "0x40029EB")]
	[FieldOffset(Offset = "0x60")]
	private readonly string variantName;

	[Token(Token = "0x40029EC")]
	[FieldOffset(Offset = "0x68")]
	private int runs;

	[Token(Token = "0x40029ED")]
	[FieldOffset(Offset = "0x0")]
	private static readonly Dictionary<string, Func<bool, bool, bool>> BOOLS;

	[Token(Token = "0x40029EE")]
	[FieldOffset(Offset = "0x8")]
	private static readonly Dictionary<string, Func<long, long, bool>> LONGS;

	[Token(Token = "0x40029EF")]
	[FieldOffset(Offset = "0x10")]
	private static readonly Dictionary<string, Func<double, double, bool>> DOUBLES;

	[Token(Token = "0x40029F0")]
	[FieldOffset(Offset = "0x18")]
	private static readonly Dictionary<string, Func<string, string, bool>> STRINGS;

	[Token(Token = "0x40029F1")]
	[FieldOffset(Offset = "0x20")]
	private static readonly Dictionary<string, Func<DateTime, DateTime, bool>> DATES;

	[Token(Token = "0x40029F2")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EE70", Offset = "0x84EE70")]
	private static Func<object, Dictionary<string, object>> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x6003050")]
	[Address(RVA = "0xC7D95C", Offset = "0xC7D95C", VA = "0xC7D95C")]
	internal EventTrigger(DDNABase ddna, int index, Dictionary<string, object> json)
	{
	}

	[Token(Token = "0x6003051")]
	[Address(RVA = "0xC7DE48", Offset = "0xC7DE48", VA = "0xC7DE48")]
	internal string GetEventName()
	{
		return null;
	}

	[Token(Token = "0x6003052")]
	[Address(RVA = "0xC854B8", Offset = "0xC854B8", VA = "0xC854B8", Slot = "5")]
	internal virtual string GetAction()
	{
		return null;
	}

	[Token(Token = "0x6003053")]
	[Address(RVA = "0xC855C4", Offset = "0xC855C4", VA = "0xC855C4", Slot = "6")]
	internal virtual Dictionary<string, object> GetResponse()
	{
		return null;
	}

	[Token(Token = "0x6003054")]
	[Address(RVA = "0xC855CC", Offset = "0xC855CC", VA = "0xC855CC", Slot = "7")]
	internal virtual long GetCampaignId()
	{
		return default;
	}

	[Token(Token = "0x6003055")]
	[Address(RVA = "0xC855D4", Offset = "0xC855D4", VA = "0xC855D4", Slot = "8")]
	internal virtual bool Evaluate(GameEvent evnt)
	{
		return default;
	}

	[Token(Token = "0x6003056")]
	[Address(RVA = "0xC87AEC", Offset = "0xC87AEC", VA = "0xC87AEC", Slot = "4")]
	public int CompareTo(EventTrigger other)
	{
		return default;
	}

	[Token(Token = "0x6003058")]
	[Address(RVA = "0xC88658", Offset = "0xC88658", VA = "0xC88658")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EE80", Offset = "0x84EE80")]
	private static Dictionary<string, object> _003CEventTrigger_003Em__0(object e)
	{
		return null;
	}

	[Token(Token = "0x6003059")]
	[Address(RVA = "0xC886D8", Offset = "0xC886D8", VA = "0xC886D8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EE90", Offset = "0x84EE90")]
	private static bool _003CBOOLS_003Em__1(bool left, bool right)
	{
		return default;
	}

	[Token(Token = "0x600305A")]
	[Address(RVA = "0xC886E4", Offset = "0xC886E4", VA = "0xC886E4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EEA0", Offset = "0x84EEA0")]
	private static bool _003CBOOLS_003Em__2(bool left, bool right)
	{
		return default;
	}

	[Token(Token = "0x600305B")]
	[Address(RVA = "0xC886F0", Offset = "0xC886F0", VA = "0xC886F0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EEB0", Offset = "0x84EEB0")]
	private static bool _003CBOOLS_003Em__3(bool left, bool right)
	{
		return default;
	}

	[Token(Token = "0x600305C")]
	[Address(RVA = "0xC886FC", Offset = "0xC886FC", VA = "0xC886FC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EEC0", Offset = "0x84EEC0")]
	private static bool _003CBOOLS_003Em__4(bool left, bool right)
	{
		return default;
	}

	[Token(Token = "0x600305D")]
	[Address(RVA = "0xC88708", Offset = "0xC88708", VA = "0xC88708")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EED0", Offset = "0x84EED0")]
	private static bool _003CLONGS_003Em__5(long left, long right)
	{
		return default;
	}

	[Token(Token = "0x600305E")]
	[Address(RVA = "0xC88714", Offset = "0xC88714", VA = "0xC88714")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EEE0", Offset = "0x84EEE0")]
	private static bool _003CLONGS_003Em__6(long left, long right)
	{
		return default;
	}

	[Token(Token = "0x600305F")]
	[Address(RVA = "0xC88720", Offset = "0xC88720", VA = "0xC88720")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EEF0", Offset = "0x84EEF0")]
	private static bool _003CLONGS_003Em__7(long left, long right)
	{
		return default;
	}

	[Token(Token = "0x6003060")]
	[Address(RVA = "0xC8872C", Offset = "0xC8872C", VA = "0xC8872C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EF00", Offset = "0x84EF00")]
	private static bool _003CLONGS_003Em__8(long left, long right)
	{
		return default;
	}

	[Token(Token = "0x6003061")]
	[Address(RVA = "0xC88738", Offset = "0xC88738", VA = "0xC88738")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EF10", Offset = "0x84EF10")]
	private static bool _003CLONGS_003Em__9(long left, long right)
	{
		return default;
	}

	[Token(Token = "0x6003062")]
	[Address(RVA = "0xC88744", Offset = "0xC88744", VA = "0xC88744")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EF20", Offset = "0x84EF20")]
	private static bool _003CLONGS_003Em__A(long left, long right)
	{
		return default;
	}

	[Token(Token = "0x6003063")]
	[Address(RVA = "0xC88750", Offset = "0xC88750", VA = "0xC88750")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EF30", Offset = "0x84EF30")]
	private static bool _003CDOUBLES_003Em__B(double left, double right)
	{
		return default;
	}

	[Token(Token = "0x6003064")]
	[Address(RVA = "0xC8875C", Offset = "0xC8875C", VA = "0xC8875C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EF40", Offset = "0x84EF40")]
	private static bool _003CDOUBLES_003Em__C(double left, double right)
	{
		return default;
	}

	[Token(Token = "0x6003065")]
	[Address(RVA = "0xC88768", Offset = "0xC88768", VA = "0xC88768")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EF50", Offset = "0x84EF50")]
	private static bool _003CDOUBLES_003Em__D(double left, double right)
	{
		return default;
	}

	[Token(Token = "0x6003066")]
	[Address(RVA = "0xC88774", Offset = "0xC88774", VA = "0xC88774")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EF60", Offset = "0x84EF60")]
	private static bool _003CDOUBLES_003Em__E(double left, double right)
	{
		return default;
	}

	[Token(Token = "0x6003067")]
	[Address(RVA = "0xC88780", Offset = "0xC88780", VA = "0xC88780")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EF70", Offset = "0x84EF70")]
	private static bool _003CDOUBLES_003Em__F(double left, double right)
	{
		return default;
	}

	[Token(Token = "0x6003068")]
	[Address(RVA = "0xC8878C", Offset = "0xC8878C", VA = "0xC8878C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EF80", Offset = "0x84EF80")]
	private static bool _003CDOUBLES_003Em__10(double left, double right)
	{
		return default;
	}

	[Token(Token = "0x6003069")]
	[Address(RVA = "0xC88798", Offset = "0xC88798", VA = "0xC88798")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EF90", Offset = "0x84EF90")]
	private static bool _003CSTRINGS_003Em__11(string left, string right)
	{
		return default;
	}

	[Token(Token = "0x600306A")]
	[Address(RVA = "0xC88814", Offset = "0xC88814", VA = "0xC88814")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EFA0", Offset = "0x84EFA0")]
	private static bool _003CSTRINGS_003Em__12(string left, string right)
	{
		return default;
	}

	[Token(Token = "0x600306B")]
	[Address(RVA = "0xC88894", Offset = "0xC88894", VA = "0xC88894")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EFB0", Offset = "0x84EFB0")]
	private static bool _003CSTRINGS_003Em__13(string left, string right)
	{
		return default;
	}

	[Token(Token = "0x600306C")]
	[Address(RVA = "0xC8891C", Offset = "0xC8891C", VA = "0xC8891C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EFC0", Offset = "0x84EFC0")]
	private static bool _003CSTRINGS_003Em__14(string left, string right)
	{
		return default;
	}

	[Token(Token = "0x600306D")]
	[Address(RVA = "0xC889A8", Offset = "0xC889A8", VA = "0xC889A8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EFD0", Offset = "0x84EFD0")]
	private static bool _003CSTRINGS_003Em__15(string left, string right)
	{
		return default;
	}

	[Token(Token = "0x600306E")]
	[Address(RVA = "0xC889E8", Offset = "0xC889E8", VA = "0xC889E8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EFE0", Offset = "0x84EFE0")]
	private static bool _003CSTRINGS_003Em__16(string left, string right)
	{
		return default;
	}

	[Token(Token = "0x600306F")]
	[Address(RVA = "0xC88A2C", Offset = "0xC88A2C", VA = "0xC88A2C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EFF0", Offset = "0x84EFF0")]
	private static bool _003CSTRINGS_003Em__17(string left, string right)
	{
		return default;
	}

	[Token(Token = "0x6003070")]
	[Address(RVA = "0xC88A60", Offset = "0xC88A60", VA = "0xC88A60")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F000", Offset = "0x84F000")]
	private static bool _003CSTRINGS_003Em__18(string left, string right)
	{
		return default;
	}

	[Token(Token = "0x6003071")]
	[Address(RVA = "0xC88A98", Offset = "0xC88A98", VA = "0xC88A98")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F010", Offset = "0x84F010")]
	private static bool _003CSTRINGS_003Em__19(string left, string right)
	{
		return default;
	}

	[Token(Token = "0x6003072")]
	[Address(RVA = "0xC88ACC", Offset = "0xC88ACC", VA = "0xC88ACC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F020", Offset = "0x84F020")]
	private static bool _003CSTRINGS_003Em__1A(string left, string right)
	{
		return default;
	}

	[Token(Token = "0x6003073")]
	[Address(RVA = "0xC88B04", Offset = "0xC88B04", VA = "0xC88B04")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F030", Offset = "0x84F030")]
	private static bool _003CDATES_003Em__1B(DateTime left, DateTime right)
	{
		return default;
	}

	[Token(Token = "0x6003074")]
	[Address(RVA = "0xC88B98", Offset = "0xC88B98", VA = "0xC88B98")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F040", Offset = "0x84F040")]
	private static bool _003CDATES_003Em__1C(DateTime left, DateTime right)
	{
		return default;
	}

	[Token(Token = "0x6003075")]
	[Address(RVA = "0xC88C2C", Offset = "0xC88C2C", VA = "0xC88C2C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F050", Offset = "0x84F050")]
	private static bool _003CDATES_003Em__1D(DateTime left, DateTime right)
	{
		return default;
	}

	[Token(Token = "0x6003076")]
	[Address(RVA = "0xC88CC0", Offset = "0xC88CC0", VA = "0xC88CC0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F060", Offset = "0x84F060")]
	private static bool _003CDATES_003Em__1E(DateTime left, DateTime right)
	{
		return default;
	}

	[Token(Token = "0x6003077")]
	[Address(RVA = "0xC88D54", Offset = "0xC88D54", VA = "0xC88D54")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F070", Offset = "0x84F070")]
	private static bool _003CDATES_003Em__1F(DateTime left, DateTime right)
	{
		return default;
	}

	[Token(Token = "0x6003078")]
	[Address(RVA = "0xC88DE8", Offset = "0xC88DE8", VA = "0xC88DE8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F080", Offset = "0x84F080")]
	private static bool _003CDATES_003Em__20(DateTime left, DateTime right)
	{
		return default;
	}
}
