using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004E1")]
public class WorldNavigationScrolling : MonoBehaviour
{
	[Token(Token = "0x4001DC5")]
	[FieldOffset(Offset = "0x18")]
	public ScrollRect ScrollView;

	[Token(Token = "0x4001DC6")]
	[FieldOffset(Offset = "0x20")]
	public int NumberOfWorlds;

	[Token(Token = "0x6001E72")]
	[Address(RVA = "0x17674E4", Offset = "0x17674E4", VA = "0x17674E4")]
	public WorldNavigationScrolling()
	{
	}

	[Token(Token = "0x6001E73")]
	[Address(RVA = "0x17674EC", Offset = "0x17674EC", VA = "0x17674EC")]
	private void Start()
	{
	}
}
