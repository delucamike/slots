using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200072D")]
public class PlatformConfigPattern<M, T, TSetting, TConfig> : ConfigPattern<M, T> where M : class, new() where T : ScriptableObject, IUnityPlatformConfig<TSetting> where TSetting : ISetting<TConfig> where TConfig : IPlatformConfig
{
	[Token(Token = "0x40025F7")]
	[FieldOffset(Offset = "0x0")]
	protected TConfig _currentPlatformConfig;

	[Token(Token = "0x170003C8")]
	public TConfig CurrentPlatformConfig
	{
		[Token(Token = "0x6002830")]
		get
		{
			//IL_0002: Expected VT, but got Obj
			return (TConfig)null;
		}
	}

	[Token(Token = "0x600282F")]
	public PlatformConfigPattern()
	{
	}

	[Token(Token = "0x6002831")]
	protected override void LoadConfig()
	{
	}

	[Token(Token = "0x6002832")]
	public override bool IsValid()
	{
		return default;
	}

	[Token(Token = "0x6002833")]
	protected virtual string GetSettingName()
	{
		return null;
	}
}
