using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003BF")]
[Attribute(Name = "RequireComponent", RVA = "0x836EC4", Offset = "0x836EC4")]
public class AppInfo : MonoBehaviour
{
	[Token(Token = "0x4001644")]
	[FieldOffset(Offset = "0x18")]
	[ReadOnly]
	[SerializeField]
	private string _versionLocalizationKey;

	[Token(Token = "0x4001645")]
	[FieldOffset(Offset = "0x20")]
	[ReadOnly]
	[SerializeField]
	private string _playerIdLocalizationKey;

	[Token(Token = "0x60017B3")]
	[Address(RVA = "0x18D9554", Offset = "0x18D9554", VA = "0x18D9554")]
	public AppInfo()
	{
	}

	[Token(Token = "0x60017B4")]
	[Address(RVA = "0x18D95BC", Offset = "0x18D95BC", VA = "0x18D95BC")]
	private void OnEnable()
	{
	}
}
