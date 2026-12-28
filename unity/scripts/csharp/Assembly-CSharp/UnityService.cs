using System.Collections;
using Il2CppDummyDll;

[Token(Token = "0x2000614")]
public class UnityService<T> : IUnityService where T : class, IUnityService
{
	[Token(Token = "0x400238D")]
	[FieldOffset(Offset = "0x0")]
	private static T _instance;

	[Token(Token = "0x17000307")]
	[field: Token(Token = "0x400238C")]
	[field: FieldOffset(Offset = "0x0")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x845730", Offset = "0x845730")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x845730", Offset = "0x845730")]
	public bool IsPaused
	{
		[Token(Token = "0x600230E")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84576C", Offset = "0x84576C")]
		get
		{
			return default;
		}
		[Token(Token = "0x600230F")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84577C", Offset = "0x84577C")]
		set
		{
		}
	}

	[Token(Token = "0x17000308")]
	public static T Instance
	{
		[Token(Token = "0x6002310")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600230D")]
	public UnityService()
	{
	}

	[Token(Token = "0x6002311")]
	public static void Instantiate()
	{
	}

	[Token(Token = "0x6002312")]
	public virtual void Start()
	{
	}

	[Token(Token = "0x6002313")]
	public virtual void Update()
	{
	}

	[Token(Token = "0x6002314")]
	public virtual void OnApplicationPauseOrQuit()
	{
	}

	[Token(Token = "0x6002315")]
	public virtual void OnApplicationUnpause()
	{
	}

	[Token(Token = "0x6002316")]
	protected void StartCoroutine(IEnumerator coroutine)
	{
	}

	[Token(Token = "0x6002317")]
	private static void NewInstance()
	{
	}

	[Token(Token = "0x6002318")]
	public virtual void Teardown()
	{
	}
}
