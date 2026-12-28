using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000514")]
[Attribute(Name = "RequireComponent", RVA = "0x842B20", Offset = "0x842B20")]
public class LoadProgressionTransition : MonoBehaviour
{
	[Token(Token = "0x4001E44")]
	[FieldOffset(Offset = "0x18")]
	public Text ProgressText;

	[Token(Token = "0x4001E45")]
	[FieldOffset(Offset = "0x20")]
	private float _sceneLoadProgress;

	[Token(Token = "0x4001E46")]
	[FieldOffset(Offset = "0x24")]
	private float _sceneResourceRequestProgress;

	[Token(Token = "0x4001E47")]
	[FieldOffset(Offset = "0x28")]
	private float _downloadRequestProgress;

	[Token(Token = "0x4001E48")]
	[FieldOffset(Offset = "0x2C")]
	private int _progress;

	[Token(Token = "0x4001E49")]
	[FieldOffset(Offset = "0x30")]
	private bool _waiting;

	[Token(Token = "0x4001E4A")]
	[FieldOffset(Offset = "0x34")]
	private float _waitingTime;

	[Token(Token = "0x4001E4B")]
	private const int _kPercentageLimit = 25;

	[Token(Token = "0x4001E4C")]
	private const float _kDelayWaiting = 2f;

	[Token(Token = "0x170002BF")]
	public float SceneLoadProgress
	{
		[Token(Token = "0x6001F52")]
		[Address(RVA = "0x916230", Offset = "0x916230", VA = "0x916230")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001F53")]
		[Address(RVA = "0x916238", Offset = "0x916238", VA = "0x916238")]
		set
		{
		}
	}

	[Token(Token = "0x170002C0")]
	public float SceneResourceRequestProgress
	{
		[Token(Token = "0x6001F54")]
		[Address(RVA = "0x91628C", Offset = "0x91628C", VA = "0x91628C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001F55")]
		[Address(RVA = "0x916294", Offset = "0x916294", VA = "0x916294")]
		set
		{
		}
	}

	[Token(Token = "0x170002C1")]
	public float DownloadRequestProgress
	{
		[Token(Token = "0x6001F56")]
		[Address(RVA = "0x91629C", Offset = "0x91629C", VA = "0x91629C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001F57")]
		[Address(RVA = "0x9162A4", Offset = "0x9162A4", VA = "0x9162A4")]
		set
		{
		}
	}

	[Token(Token = "0x6001F51")]
	[Address(RVA = "0x916228", Offset = "0x916228", VA = "0x916228")]
	public LoadProgressionTransition()
	{
	}

	[Token(Token = "0x6001F58")]
	[Address(RVA = "0x9162AC", Offset = "0x9162AC", VA = "0x9162AC")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001F59")]
	[Address(RVA = "0x916390", Offset = "0x916390", VA = "0x916390")]
	private void Update()
	{
	}

	[Token(Token = "0x6001F5A")]
	[Address(RVA = "0x916240", Offset = "0x916240", VA = "0x916240")]
	private void UpdateProgress()
	{
	}

	[Token(Token = "0x6001F5B")]
	[Address(RVA = "0x9162C0", Offset = "0x9162C0", VA = "0x9162C0")]
	private void Refresh()
	{
	}
}
