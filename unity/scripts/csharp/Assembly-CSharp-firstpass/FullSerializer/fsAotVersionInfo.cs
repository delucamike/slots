using FullSerializer.Internal;
using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x2000006")]
public struct fsAotVersionInfo
{
	[Token(Token = "0x2000007")]
	public struct Member
	{
		[Token(Token = "0x400000C")]
		[FieldOffset(Offset = "0x0")]
		public string MemberName;

		[Token(Token = "0x400000D")]
		[FieldOffset(Offset = "0x8")]
		public string JsonName;

		[Token(Token = "0x400000E")]
		[FieldOffset(Offset = "0x10")]
		public string StorageType;

		[Token(Token = "0x400000F")]
		[FieldOffset(Offset = "0x18")]
		public string OverrideConverterType;

		[Token(Token = "0x600000F")]
		[Address(RVA = "0xD1FB90", Offset = "0xD1FB90", VA = "0xD1FB90")]
		public Member(fsMetaProperty property)
		{
		}

		[Token(Token = "0x6000010")]
		[Address(RVA = "0xD1FC48", Offset = "0xD1FC48", VA = "0xD1FC48", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default;
		}

		[Token(Token = "0x6000011")]
		[Address(RVA = "0xD1FD78", Offset = "0xD1FD78", VA = "0xD1FD78", Slot = "2")]
		public override int GetHashCode()
		{
			return default;
		}

		[Token(Token = "0x6000012")]
		[Address(RVA = "0xD1C8CC", Offset = "0xD1C8CC", VA = "0xD1C8CC")]
		public static bool operator ==(Member a, Member b)
		{
			return default;
		}

		[Token(Token = "0x6000013")]
		[Address(RVA = "0xD1FD80", Offset = "0xD1FD80", VA = "0xD1FD80")]
		public static bool operator !=(Member a, Member b)
		{
			return default;
		}
	}

	[Token(Token = "0x400000A")]
	[FieldOffset(Offset = "0x0")]
	public bool IsConstructorPublic;

	[Token(Token = "0x400000B")]
	[FieldOffset(Offset = "0x8")]
	public Member[] Members;
}
