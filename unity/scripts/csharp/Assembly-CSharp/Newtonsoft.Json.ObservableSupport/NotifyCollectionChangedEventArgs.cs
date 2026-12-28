using System.Collections;
using Il2CppDummyDll;

namespace Newtonsoft.Json.ObservableSupport;

[Token(Token = "0x200090D")]
public class NotifyCollectionChangedEventArgs
{
	[Token(Token = "0x170006EC")]
	[field: Token(Token = "0x4002D68")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x857158", Offset = "0x857158")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x857158", Offset = "0x857158")]
	internal NotifyCollectionChangedAction Action
	{
		[Token(Token = "0x6003975")]
		[Address(RVA = "0xDF8A28", Offset = "0xDF8A28", VA = "0xDF8A28")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x857284", Offset = "0x857284")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003976")]
		[Address(RVA = "0xDF86B0", Offset = "0xDF86B0", VA = "0xDF86B0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x857294", Offset = "0x857294")]
		set
		{
		}
	}

	[Token(Token = "0x170006ED")]
	[field: Token(Token = "0x4002D69")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x857194", Offset = "0x857194")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x857194", Offset = "0x857194")]
	internal IList NewItems
	{
		[Token(Token = "0x6003977")]
		[Address(RVA = "0xDF8A30", Offset = "0xDF8A30", VA = "0xDF8A30")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8572A4", Offset = "0x8572A4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003978")]
		[Address(RVA = "0xDF86F4", Offset = "0xDF86F4", VA = "0xDF86F4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8572B4", Offset = "0x8572B4")]
		set
		{
		}
	}

	[Token(Token = "0x170006EE")]
	[field: Token(Token = "0x4002D6A")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8571D0", Offset = "0x8571D0")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8571D0", Offset = "0x8571D0")]
	internal int NewStartingIndex
	{
		[Token(Token = "0x6003979")]
		[Address(RVA = "0xDF8A38", Offset = "0xDF8A38", VA = "0xDF8A38")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8572C4", Offset = "0x8572C4")]
		get
		{
			return default;
		}
		[Token(Token = "0x600397A")]
		[Address(RVA = "0xDF8834", Offset = "0xDF8834", VA = "0xDF8834")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8572D4", Offset = "0x8572D4")]
		set
		{
		}
	}

	[Token(Token = "0x170006EF")]
	[field: Token(Token = "0x4002D6B")]
	[field: FieldOffset(Offset = "0x28")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85720C", Offset = "0x85720C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85720C", Offset = "0x85720C")]
	internal IList OldItems
	{
		[Token(Token = "0x600397B")]
		[Address(RVA = "0xDF8A40", Offset = "0xDF8A40", VA = "0xDF8A40")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8572E4", Offset = "0x8572E4")]
		get
		{
			return null;
		}
		[Token(Token = "0x600397C")]
		[Address(RVA = "0xDF87E8", Offset = "0xDF87E8", VA = "0xDF87E8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8572F4", Offset = "0x8572F4")]
		set
		{
		}
	}

	[Token(Token = "0x170006F0")]
	[field: Token(Token = "0x4002D6C")]
	[field: FieldOffset(Offset = "0x30")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x857248", Offset = "0x857248")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x857248", Offset = "0x857248")]
	internal int OldStartingIndex
	{
		[Token(Token = "0x600397D")]
		[Address(RVA = "0xDF8A48", Offset = "0xDF8A48", VA = "0xDF8A48")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x857304", Offset = "0x857304")]
		get
		{
			return default;
		}
		[Token(Token = "0x600397E")]
		[Address(RVA = "0xDF89C0", Offset = "0xDF89C0", VA = "0xDF89C0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x857314", Offset = "0x857314")]
		set
		{
		}
	}

	[Token(Token = "0x600396A")]
	[Address(RVA = "0xDF8684", Offset = "0xDF8684", VA = "0xDF8684")]
	internal NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action)
	{
	}

	[Token(Token = "0x600396B")]
	[Address(RVA = "0xDF86B8", Offset = "0xDF86B8", VA = "0xDF86B8")]
	internal NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList changedItems)
	{
	}

	[Token(Token = "0x600396C")]
	[Address(RVA = "0xDF86FC", Offset = "0xDF86FC", VA = "0xDF86FC")]
	internal NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object changedItem)
	{
	}

	[Token(Token = "0x600396D")]
	[Address(RVA = "0xDF87A4", Offset = "0xDF87A4", VA = "0xDF87A4")]
	internal NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList newItems, IList oldItems)
	{
	}

	[Token(Token = "0x600396E")]
	[Address(RVA = "0xDF87F0", Offset = "0xDF87F0", VA = "0xDF87F0")]
	internal NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList changedItems, int startingIndex)
	{
	}

	[Token(Token = "0x600396F")]
	[Address(RVA = "0xDF883C", Offset = "0xDF883C", VA = "0xDF883C")]
	internal NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object changedItem, int index)
	{
	}

	[Token(Token = "0x6003970")]
	[Address(RVA = "0xDF8864", Offset = "0xDF8864", VA = "0xDF8864")]
	internal NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object newItem, object oldItem)
	{
	}

	[Token(Token = "0x6003971")]
	[Address(RVA = "0xDF8918", Offset = "0xDF8918", VA = "0xDF8918")]
	internal NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList newItems, IList oldItems, int startingIndex)
	{
	}

	[Token(Token = "0x6003972")]
	[Address(RVA = "0xDF896C", Offset = "0xDF896C", VA = "0xDF896C")]
	internal NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList changedItems, int index, int oldIndex)
	{
	}

	[Token(Token = "0x6003973")]
	[Address(RVA = "0xDF89C8", Offset = "0xDF89C8", VA = "0xDF89C8")]
	internal NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object changedItem, int index, int oldIndex)
	{
	}

	[Token(Token = "0x6003974")]
	[Address(RVA = "0xDF8A00", Offset = "0xDF8A00", VA = "0xDF8A00")]
	internal NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object newItem, object oldItem, int index)
	{
	}
}
