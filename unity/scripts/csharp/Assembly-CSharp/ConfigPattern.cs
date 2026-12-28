using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000729")]
public class ConfigPattern<M, T> where M : class, new() where T : ScriptableObject
{
	[Token(Token = "0x40025F1")]
	[FieldOffset(Offset = "0x0")]
	protected static readonly string kAssetFolder;

	[Token(Token = "0x40025F2")]
	[FieldOffset(Offset = "0x0")]
	protected static readonly string kResourceFolder;

	[Token(Token = "0x40025F3")]
	[FieldOffset(Offset = "0x0")]
	protected static readonly string kConfigFileFolder;

	[Token(Token = "0x40025F4")]
	[FieldOffset(Offset = "0x0")]
	protected static readonly string kConfigFileExtension;

	[Token(Token = "0x40025F5")]
	[FieldOffset(Offset = "0x0")]
	protected T _config;

	[Token(Token = "0x40025F6")]
	[FieldOffset(Offset = "0x0")]
	private static M _instance;

	[Token(Token = "0x170003C1")]
	public static M Instance
	{
		[Token(Token = "0x6002820")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003C2")]
	public static string ConfigPath
	{
		[Token(Token = "0x6002821")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003C3")]
	public static string ConfigPathWithoutExtension
	{
		[Token(Token = "0x6002822")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003C4")]
	public static string FullPath
	{
		[Token(Token = "0x6002823")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003C5")]
	public static string FullPathDirectoryOnly
	{
		[Token(Token = "0x6002824")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003C6")]
	public static string AbsoluteFullPath
	{
		[Token(Token = "0x6002825")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003C7")]
	public T Config
	{
		[Token(Token = "0x6002826")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600281F")]
	public ConfigPattern()
	{
	}

	[Token(Token = "0x6002827")]
	protected virtual void LoadConfig()
	{
	}

	[Token(Token = "0x6002828")]
	public virtual bool IsValid()
	{
		return default;
	}

	[Token(Token = "0x6002829")]
	protected static string ConvertPath(string path)
	{
		return null;
	}
}
