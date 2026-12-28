using Il2CppDummyDll;

[Token(Token = "0x20003AC")]
internal abstract class SerializedTrackerWithSpecifierParent<T, E> : SerializedTrackerParent<T> where T : SerializedParent<T>, new()
{
	[Token(Token = "0x1700026C")]
	protected override int TrackerProgressionsCount
	{
		[Token(Token = "0x6001762")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6001761")]
	protected SerializedTrackerWithSpecifierParent()
	{
	}
}
