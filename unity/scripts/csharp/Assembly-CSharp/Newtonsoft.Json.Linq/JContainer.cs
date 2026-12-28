using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Linq;

[Token(Token = "0x20008F4")]
public abstract class JContainer : JToken, IList<JToken>, IList, ICollection<JToken>, IEnumerable<JToken>, IEnumerable, ICollection
{
	[Token(Token = "0x20008F5")]
	private class JTokenReferenceEqualityComparer : IEqualityComparer<JToken>
	{
		[Token(Token = "0x4002D26")]
		[FieldOffset(Offset = "0x0")]
		public static readonly JTokenReferenceEqualityComparer Instance;

		[Token(Token = "0x600380A")]
		[Address(RVA = "0xDE6F84", Offset = "0xDE6F84", VA = "0xDE6F84")]
		public JTokenReferenceEqualityComparer()
		{
		}

		[Token(Token = "0x600380B")]
		[Address(RVA = "0xDE6F8C", Offset = "0xDE6F8C", VA = "0xDE6F8C", Slot = "4")]
		public bool Equals(JToken x, JToken y)
		{
			return default;
		}

		[Token(Token = "0x600380C")]
		[Address(RVA = "0xDE6F98", Offset = "0xDE6F98", VA = "0xDE6F98", Slot = "5")]
		public int GetHashCode(JToken obj)
		{
			return default;
		}
	}

	[Token(Token = "0x2000E83")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85699C", Offset = "0x85699C")]
	private sealed class _003CDescendants_003Ec__Iterator0 : IEnumerable, IEnumerable<JToken>, IEnumerator, IDisposable, IEnumerator<JToken>
	{
		[Token(Token = "0x40047E9")]
		[FieldOffset(Offset = "0x10")]
		internal IEnumerator<JToken> _0024locvar0;

		[Token(Token = "0x40047EA")]
		[FieldOffset(Offset = "0x18")]
		internal JToken _003Co_003E__1;

		[Token(Token = "0x40047EB")]
		[FieldOffset(Offset = "0x20")]
		internal JContainer _003Cc_003E__2;

		[Token(Token = "0x40047EC")]
		[FieldOffset(Offset = "0x28")]
		internal IEnumerator<JToken> _0024locvar1;

		[Token(Token = "0x40047ED")]
		[FieldOffset(Offset = "0x30")]
		internal JToken _003Cd_003E__3;

		[Token(Token = "0x40047EE")]
		[FieldOffset(Offset = "0x38")]
		internal JContainer _0024this;

		[Token(Token = "0x40047EF")]
		[FieldOffset(Offset = "0x40")]
		internal JToken _0024current;

		[Token(Token = "0x40047F0")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x40047F1")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000DFA")]
		private JToken System_002ECollections_002EGeneric_002EIEnumerator_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002ECurrent
		{
			[Token(Token = "0x6005BD7")]
			[Address(RVA = "0xDE6CAC", Offset = "0xDE6CAC", VA = "0xDE6CAC", Slot = "10")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DFB")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005BD8")]
			[Address(RVA = "0xDE6CB4", Offset = "0xDE6CB4", VA = "0xDE6CB4", Slot = "6")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005BD5")]
		[Address(RVA = "0xDE2E34", Offset = "0xDE2E34", VA = "0xDE2E34")]
		[DebuggerHidden]
		public _003CDescendants_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005BD6")]
		[Address(RVA = "0xDE66B4", Offset = "0xDE66B4", VA = "0xDE66B4", Slot = "7")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005BD9")]
		[Address(RVA = "0xDE6CBC", Offset = "0xDE6CBC", VA = "0xDE6CBC", Slot = "9")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005BDA")]
		[Address(RVA = "0xDE6E84", Offset = "0xDE6E84", VA = "0xDE6E84", Slot = "8")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005BDB")]
		[Address(RVA = "0xDE6EE8", Offset = "0xDE6EE8", VA = "0xDE6EE8", Slot = "4")]
		[DebuggerHidden]
		private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
		{
			return null;
		}

		[Token(Token = "0x6005BDC")]
		[Address(RVA = "0xDE6EEC", Offset = "0xDE6EEC", VA = "0xDE6EEC", Slot = "5")]
		[DebuggerHidden]
		private IEnumerator<JToken> System_002ECollections_002EGeneric_002EIEnumerable_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002EGetEnumerator()
		{
			return null;
		}
	}

	[Token(Token = "0x4002D24")]
	[FieldOffset(Offset = "0x38")]
	private object _syncRoot;

	[Token(Token = "0x4002D25")]
	[FieldOffset(Offset = "0x40")]
	private bool _busy;

	// C# has no syntax for parameterized property 'System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x170006B9")]
	[Token(Token = "0x60037F2")]
	[Address(RVA = "0xDE6350", Offset = "0xDE6350", VA = "0xDE6350", Slot = "27")]
	private JToken System_002ECollections_002EGeneric_002EIList_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002Eget_Item(int index)
	{
		return null;
	}

	[Token(Token = "0x60037F3")]
	[Address(RVA = "0xDE6360", Offset = "0xDE6360", VA = "0xDE6360", Slot = "28")]
	private void System_002ECollections_002EGeneric_002EIList_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002Eset_Item(int index, JToken value)
	{
	}

	[Token(Token = "0x170006BA")]
	private bool System_002ECollections_002EGeneric_002EICollection_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002EIsReadOnly
	{
		[Token(Token = "0x60037F8")]
		[Address(RVA = "0xDE63B0", Offset = "0xDE63B0", VA = "0xDE63B0", Slot = "30")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170006BB")]
	private bool System_002ECollections_002EIList_002EIsFixedSize
	{
		[Token(Token = "0x6003800")]
		[Address(RVA = "0xDE6578", Offset = "0xDE6578", VA = "0xDE6578", Slot = "36")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170006BC")]
	private bool System_002ECollections_002EIList_002EIsReadOnly
	{
		[Token(Token = "0x6003801")]
		[Address(RVA = "0xDE6580", Offset = "0xDE6580", VA = "0xDE6580", Slot = "37")]
		get
		{
			return default;
		}
	}

	// C# has no syntax for parameterized property 'System.Collections.IList.Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x170006BD")]
	[Token(Token = "0x6003804")]
	[Address(RVA = "0xDE65CC", Offset = "0xDE65CC", VA = "0xDE65CC", Slot = "38")]
	private object System_002ECollections_002EIList_002Eget_Item(int index)
	{
		return null;
	}

	[Token(Token = "0x6003805")]
	[Address(RVA = "0xDE65DC", Offset = "0xDE65DC", VA = "0xDE65DC", Slot = "39")]
	private void System_002ECollections_002EIList_002Eset_Item(int index, object value)
	{
	}

	[Token(Token = "0x170006BE")]
	private bool System_002ECollections_002EICollection_002EIsSynchronized
	{
		[Token(Token = "0x6003808")]
		[Address(RVA = "0xDE662C", Offset = "0xDE662C", VA = "0xDE662C", Slot = "48")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170006BF")]
	private object System_002ECollections_002EICollection_002ESyncRoot
	{
		[Token(Token = "0x6003809")]
		[Address(RVA = "0xDE6634", Offset = "0xDE6634", VA = "0xDE6634", Slot = "49")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170006C0")]
	protected abstract IList<JToken> ChildrenTokens
	{
		[Token(Token = "0x60037CE")]
		get;
	}

	[Token(Token = "0x170006C1")]
	public override bool HasValues
	{
		[Token(Token = "0x60037D0")]
		[Address(RVA = "0xDE2A5C", Offset = "0xDE2A5C", VA = "0xDE2A5C", Slot = "14")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170006C2")]
	public override JToken First
	{
		[Token(Token = "0x60037D2")]
		[Address(RVA = "0xDE2C64", Offset = "0xDE2C64", VA = "0xDE2C64", Slot = "18")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170006C3")]
	public override JToken Last
	{
		[Token(Token = "0x60037D3")]
		[Address(RVA = "0xDE2CCC", Offset = "0xDE2CCC", VA = "0xDE2CCC", Slot = "19")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170006C4")]
	public int Count
	{
		[Token(Token = "0x6003807")]
		[Address(RVA = "0xDE47A0", Offset = "0xDE47A0", VA = "0xDE47A0", Slot = "47")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60037CC")]
	[Address(RVA = "0xDE2654", Offset = "0xDE2654", VA = "0xDE2654")]
	internal JContainer()
	{
	}

	[Token(Token = "0x60037CD")]
	[Address(RVA = "0xDE2664", Offset = "0xDE2664", VA = "0xDE2664")]
	internal JContainer(JContainer other)
	{
	}

	[Token(Token = "0x60037CF")]
	[Address(RVA = "0xDE2900", Offset = "0xDE2900", VA = "0xDE2900")]
	internal void CheckReentrancy()
	{
	}

	[Token(Token = "0x60037D1")]
	[Address(RVA = "0xDE2B2C", Offset = "0xDE2B2C", VA = "0xDE2B2C")]
	internal bool ContentsEqual(JContainer container)
	{
		return default;
	}

	[Token(Token = "0x60037D4")]
	[Address(RVA = "0xDE2D34", Offset = "0xDE2D34", VA = "0xDE2D34", Slot = "20")]
	public override JEnumerable<JToken> Children()
	{
		return default;
	}

	[Token(Token = "0x60037D5")]
	public override IEnumerable<T> Values<T>()
	{
		return null;
	}

	[Token(Token = "0x60037D6")]
	[Address(RVA = "0xDE2DB0", Offset = "0xDE2DB0", VA = "0xDE2DB0")]
	[DebuggerHidden]
	public IEnumerable<JToken> Descendants()
	{
		return null;
	}

	[Token(Token = "0x60037D7")]
	[Address(RVA = "0xDE2E3C", Offset = "0xDE2E3C", VA = "0xDE2E3C")]
	internal bool IsMultiContent(object content)
	{
		return default;
	}

	[Token(Token = "0x60037D8")]
	[Address(RVA = "0xDE2F04", Offset = "0xDE2F04", VA = "0xDE2F04")]
	internal JToken EnsureParentToken(JToken item)
	{
		return null;
	}

	[Token(Token = "0x60037D9")]
	[Address(RVA = "0xDE3040", Offset = "0xDE3040", VA = "0xDE3040")]
	internal int IndexOfItem(JToken item)
	{
		return default;
	}

	[Token(Token = "0x60037DA")]
	[Address(RVA = "0xDE30EC", Offset = "0xDE30EC", VA = "0xDE30EC", Slot = "52")]
	internal virtual void InsertItem(int index, JToken item)
	{
	}

	[Token(Token = "0x60037DB")]
	[Address(RVA = "0xDE34F8", Offset = "0xDE34F8", VA = "0xDE34F8", Slot = "53")]
	internal virtual void RemoveItemAt(int index)
	{
	}

	[Token(Token = "0x60037DC")]
	[Address(RVA = "0xDE3970", Offset = "0xDE3970", VA = "0xDE3970", Slot = "54")]
	internal virtual bool RemoveItem(JToken item)
	{
		return default;
	}

	[Token(Token = "0x60037DD")]
	[Address(RVA = "0xDE39C0", Offset = "0xDE39C0", VA = "0xDE39C0", Slot = "55")]
	internal virtual JToken GetItem(int index)
	{
		return null;
	}

	[Token(Token = "0x60037DE")]
	[Address(RVA = "0xDE3A98", Offset = "0xDE3A98", VA = "0xDE3A98", Slot = "56")]
	internal virtual void SetItem(int index, JToken item)
	{
	}

	[Token(Token = "0x60037DF")]
	[Address(RVA = "0xDE404C", Offset = "0xDE404C", VA = "0xDE404C", Slot = "57")]
	internal virtual void ClearItems()
	{
	}

	[Token(Token = "0x60037E0")]
	[Address(RVA = "0xDE4384", Offset = "0xDE4384", VA = "0xDE4384", Slot = "58")]
	internal virtual void ReplaceItem(JToken existing, JToken replacement)
	{
	}

	[Token(Token = "0x60037E1")]
	[Address(RVA = "0xDE43E0", Offset = "0xDE43E0", VA = "0xDE43E0", Slot = "59")]
	internal virtual bool ContainsItem(JToken item)
	{
		return default;
	}

	[Token(Token = "0x60037E2")]
	[Address(RVA = "0xDE43FC", Offset = "0xDE43FC", VA = "0xDE43FC", Slot = "60")]
	internal virtual void CopyItemsTo(Array array, int arrayIndex)
	{
	}

	[Token(Token = "0x60037E3")]
	[Address(RVA = "0xDE3F84", Offset = "0xDE3F84", VA = "0xDE3F84")]
	internal static bool IsTokenUnchanged(JToken currentValue, JToken newValue)
	{
		return default;
	}

	[Token(Token = "0x60037E4")]
	[Address(RVA = "0xDE4864", Offset = "0xDE4864", VA = "0xDE4864", Slot = "61")]
	internal virtual void ValidateToken(JToken o, JToken existing)
	{
	}

	[Token(Token = "0x60037E5")]
	[Address(RVA = "0xDE4A48", Offset = "0xDE4A48", VA = "0xDE4A48", Slot = "62")]
	public virtual void Add(object content)
	{
	}

	[Token(Token = "0x60037E6")]
	[Address(RVA = "0xDE4E54", Offset = "0xDE4E54", VA = "0xDE4E54")]
	public void AddFirst(object content)
	{
	}

	[Token(Token = "0x60037E7")]
	[Address(RVA = "0xDE4B28", Offset = "0xDE4B28", VA = "0xDE4B28")]
	internal void AddInternal(int index, object content)
	{
	}

	[Token(Token = "0x60037E8")]
	[Address(RVA = "0xDE4E64", Offset = "0xDE4E64", VA = "0xDE4E64")]
	internal JToken CreateFromContent(object content)
	{
		return null;
	}

	[Token(Token = "0x60037E9")]
	[Address(RVA = "0xDE4F24", Offset = "0xDE4F24", VA = "0xDE4F24")]
	public JsonWriter CreateWriter()
	{
		return null;
	}

	[Token(Token = "0x60037EA")]
	[Address(RVA = "0xDE501C", Offset = "0xDE501C", VA = "0xDE501C")]
	public void ReplaceAll(object content)
	{
	}

	[Token(Token = "0x60037EB")]
	[Address(RVA = "0xDE5064", Offset = "0xDE5064", VA = "0xDE5064")]
	public void RemoveAll()
	{
	}

	[Token(Token = "0x60037EC")]
	[Address(RVA = "0xDE5074", Offset = "0xDE5074", VA = "0xDE5074")]
	internal void ReadTokenFrom(JsonReader r)
	{
	}

	[Token(Token = "0x60037ED")]
	[Address(RVA = "0xDE5314", Offset = "0xDE5314", VA = "0xDE5314")]
	internal void ReadContentFrom(JsonReader r)
	{
	}

	[Token(Token = "0x60037EE")]
	[Address(RVA = "0xDE6090", Offset = "0xDE6090", VA = "0xDE6090")]
	internal int ContentsHashCode()
	{
		return default;
	}

	[Token(Token = "0x60037EF")]
	[Address(RVA = "0xDE632C", Offset = "0xDE632C", VA = "0xDE632C", Slot = "24")]
	private int System_002ECollections_002EGeneric_002EIList_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002EIndexOf(JToken item)
	{
		return default;
	}

	[Token(Token = "0x60037F0")]
	[Address(RVA = "0xDE6330", Offset = "0xDE6330", VA = "0xDE6330", Slot = "25")]
	private void System_002ECollections_002EGeneric_002EIList_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002EInsert(int index, JToken item)
	{
	}

	[Token(Token = "0x60037F1")]
	[Address(RVA = "0xDE6340", Offset = "0xDE6340", VA = "0xDE6340", Slot = "26")]
	private void System_002ECollections_002EGeneric_002EIList_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002ERemoveAt(int index)
	{
	}

	[Token(Token = "0x60037F4")]
	[Address(RVA = "0xDE6370", Offset = "0xDE6370", VA = "0xDE6370", Slot = "31")]
	private void System_002ECollections_002EGeneric_002EICollection_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002EAdd(JToken item)
	{
	}

	[Token(Token = "0x60037F5")]
	[Address(RVA = "0xDE6380", Offset = "0xDE6380", VA = "0xDE6380", Slot = "32")]
	private void System_002ECollections_002EGeneric_002EICollection_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002EClear()
	{
	}

	[Token(Token = "0x60037F6")]
	[Address(RVA = "0xDE6390", Offset = "0xDE6390", VA = "0xDE6390", Slot = "33")]
	private bool System_002ECollections_002EGeneric_002EICollection_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002EContains(JToken item)
	{
		return default;
	}

	[Token(Token = "0x60037F7")]
	[Address(RVA = "0xDE63A0", Offset = "0xDE63A0", VA = "0xDE63A0", Slot = "34")]
	private void System_002ECollections_002EGeneric_002EICollection_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002ECopyTo(JToken[] array, int arrayIndex)
	{
	}

	[Token(Token = "0x60037F9")]
	[Address(RVA = "0xDE63B8", Offset = "0xDE63B8", VA = "0xDE63B8", Slot = "35")]
	private bool System_002ECollections_002EGeneric_002EICollection_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002ERemove(JToken item)
	{
		return default;
	}

	[Token(Token = "0x60037FA")]
	[Address(RVA = "0xDE63C8", Offset = "0xDE63C8", VA = "0xDE63C8")]
	private JToken EnsureValue(object value)
	{
		return null;
	}

	[Token(Token = "0x60037FB")]
	[Address(RVA = "0xDE6488", Offset = "0xDE6488", VA = "0xDE6488", Slot = "40")]
	private int System_002ECollections_002EIList_002EAdd(object value)
	{
		return default;
	}

	[Token(Token = "0x60037FC")]
	[Address(RVA = "0xDE64CC", Offset = "0xDE64CC", VA = "0xDE64CC", Slot = "41")]
	private void System_002ECollections_002EIList_002EClear()
	{
	}

	[Token(Token = "0x60037FD")]
	[Address(RVA = "0xDE64DC", Offset = "0xDE64DC", VA = "0xDE64DC", Slot = "42")]
	private bool System_002ECollections_002EIList_002EContains(object value)
	{
		return default;
	}

	[Token(Token = "0x60037FE")]
	[Address(RVA = "0xDE6510", Offset = "0xDE6510", VA = "0xDE6510", Slot = "43")]
	private int System_002ECollections_002EIList_002EIndexOf(object value)
	{
		return default;
	}

	[Token(Token = "0x60037FF")]
	[Address(RVA = "0xDE6538", Offset = "0xDE6538", VA = "0xDE6538", Slot = "44")]
	private void System_002ECollections_002EIList_002EInsert(int index, object value)
	{
	}

	[Token(Token = "0x6003802")]
	[Address(RVA = "0xDE6588", Offset = "0xDE6588", VA = "0xDE6588", Slot = "45")]
	private void System_002ECollections_002EIList_002ERemove(object value)
	{
	}

	[Token(Token = "0x6003803")]
	[Address(RVA = "0xDE65BC", Offset = "0xDE65BC", VA = "0xDE65BC", Slot = "46")]
	private void System_002ECollections_002EIList_002ERemoveAt(int index)
	{
	}

	[Token(Token = "0x6003806")]
	[Address(RVA = "0xDE661C", Offset = "0xDE661C", VA = "0xDE661C", Slot = "50")]
	private void System_002ECollections_002EICollection_002ECopyTo(Array array, int index)
	{
	}
}
