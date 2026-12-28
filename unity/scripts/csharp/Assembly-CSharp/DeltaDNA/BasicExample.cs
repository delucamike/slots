using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace DeltaDNA;

[Token(Token = "0x2000801")]
public class BasicExample : MonoBehaviour
{
	[Token(Token = "0x40028ED")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Transform cubeObj;

	[Token(Token = "0x40028EE")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject popUpObj;

	[Token(Token = "0x40028EF")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Text popUpContent;

	[Token(Token = "0x40028F0")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Text popUpTitle;

	[Token(Token = "0x40028F1")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D62C", Offset = "0x84D62C")]
	private static Action<string> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x40028F2")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D63C", Offset = "0x84D63C")]
	private static Action<string> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x40028F3")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D64C", Offset = "0x84D64C")]
	private static Action<string> _003C_003Ef__am_0024cache2;

	[Token(Token = "0x40028F4")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D65C", Offset = "0x84D65C")]
	private static Action<string> _003C_003Ef__am_0024cache3;

	[Token(Token = "0x40028F5")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D66C", Offset = "0x84D66C")]
	private static Action<string> _003C_003Ef__am_0024cache4;

	[Token(Token = "0x40028F6")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D67C", Offset = "0x84D67C")]
	private static Action<string> _003C_003Ef__am_0024cache5;

	[Token(Token = "0x40028F7")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D68C", Offset = "0x84D68C")]
	private static Action<string> _003C_003Ef__am_0024cache6;

	[Token(Token = "0x40028F8")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D69C", Offset = "0x84D69C")]
	private static Action<Dictionary<string, object>> _003C_003Ef__am_0024cache7;

	[Token(Token = "0x40028F9")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D6AC", Offset = "0x84D6AC")]
	private static Action<ImageMessage> _003C_003Ef__am_0024cache8;

	[Token(Token = "0x40028FA")]
	[FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D6BC", Offset = "0x84D6BC")]
	private static Action<ImageMessage> _003C_003Ef__am_0024cache9;

	[Token(Token = "0x40028FB")]
	[FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D6CC", Offset = "0x84D6CC")]
	private static Action<ImageMessage.EventArgs> _003C_003Ef__am_0024cacheA;

	[Token(Token = "0x40028FC")]
	[FieldOffset(Offset = "0x58")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D6DC", Offset = "0x84D6DC")]
	private static Action<ImageMessage.EventArgs> _003C_003Ef__am_0024cacheB;

	[Token(Token = "0x6002EB9")]
	[Address(RVA = "0x960444", Offset = "0x960444", VA = "0x960444")]
	public BasicExample()
	{
	}

	[Token(Token = "0x6002EBA")]
	[Address(RVA = "0x96044C", Offset = "0x96044C", VA = "0x96044C")]
	private void Start()
	{
	}

	[Token(Token = "0x6002EBB")]
	[Address(RVA = "0x960B40", Offset = "0x960B40", VA = "0x960B40")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x6002EBC")]
	[Address(RVA = "0x960C84", Offset = "0x960C84", VA = "0x960C84")]
	public void OnSimpleEventBtn_Clicked()
	{
	}

	[Token(Token = "0x6002EBD")]
	[Address(RVA = "0x960DA8", Offset = "0x960DA8", VA = "0x960DA8")]
	public void OnAchievementEventBtn_Clicked()
	{
	}

	[Token(Token = "0x6002EBE")]
	[Address(RVA = "0x96119C", Offset = "0x96119C", VA = "0x96119C")]
	public void OnTransactionEventBtn_Clicked()
	{
	}

	[Token(Token = "0x6002EBF")]
	[Address(RVA = "0x961454", Offset = "0x961454", VA = "0x961454")]
	public void OnEngagementBtn_Clicked()
	{
	}

	[Token(Token = "0x6002EC0")]
	[Address(RVA = "0x961684", Offset = "0x961684", VA = "0x961684")]
	public void OnImageMessageBtn_Clicked()
	{
	}

	[Token(Token = "0x6002EC1")]
	[Address(RVA = "0x961898", Offset = "0x961898", VA = "0x961898")]
	public void OnUploadEventsBtn_Clicked()
	{
	}

	[Token(Token = "0x6002EC2")]
	[Address(RVA = "0x96191C", Offset = "0x96191C", VA = "0x96191C")]
	public void OnStartSDKBtn_Clicked()
	{
	}

	[Token(Token = "0x6002EC3")]
	[Address(RVA = "0x961A60", Offset = "0x961A60", VA = "0x961A60")]
	public void OnStartSDKNewUserBtn_Clicked()
	{
	}

	[Token(Token = "0x6002EC4")]
	[Address(RVA = "0x961C00", Offset = "0x961C00", VA = "0x961C00")]
	public void OnStopSDKBtn_Clicked()
	{
	}

	[Token(Token = "0x6002EC5")]
	[Address(RVA = "0x961C84", Offset = "0x961C84", VA = "0x961C84")]
	public void OnNewSessionBtn_Clicked()
	{
	}

	[Token(Token = "0x6002EC6")]
	[Address(RVA = "0x961D08", Offset = "0x961D08", VA = "0x961D08")]
	public void OnForgetMeBtn_Clicked()
	{
	}

	[Token(Token = "0x6002EC7")]
	[Address(RVA = "0x961D8C", Offset = "0x961D8C", VA = "0x961D8C")]
	public void OnClearPersistentDataBtn_Clicked()
	{
	}

	[Token(Token = "0x6002EC8")]
	[Address(RVA = "0x961E10", Offset = "0x961E10", VA = "0x961E10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D6EC", Offset = "0x84D6EC")]
	private static void _003CStart_003Em__0(string n)
	{
	}

	[Token(Token = "0x6002EC9")]
	[Address(RVA = "0x961EC0", Offset = "0x961EC0", VA = "0x961EC0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D6FC", Offset = "0x84D6FC")]
	private static void _003CStart_003Em__1(string n)
	{
	}

	[Token(Token = "0x6002ECA")]
	[Address(RVA = "0x961F70", Offset = "0x961F70", VA = "0x961F70")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D70C", Offset = "0x84D70C")]
	private static void _003CStart_003Em__2(string n)
	{
	}

	[Token(Token = "0x6002ECB")]
	[Address(RVA = "0x962020", Offset = "0x962020", VA = "0x962020")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D71C", Offset = "0x84D71C")]
	private static void _003CStart_003Em__3(string n)
	{
	}

	[Token(Token = "0x6002ECC")]
	[Address(RVA = "0x9620D0", Offset = "0x9620D0", VA = "0x9620D0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D72C", Offset = "0x84D72C")]
	private static void _003CStart_003Em__4(string n)
	{
	}

	[Token(Token = "0x6002ECD")]
	[Address(RVA = "0x962180", Offset = "0x962180", VA = "0x962180")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D73C", Offset = "0x84D73C")]
	private static void _003CStart_003Em__5(string n)
	{
	}

	[Token(Token = "0x6002ECE")]
	[Address(RVA = "0x962230", Offset = "0x962230", VA = "0x962230")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D74C", Offset = "0x84D74C")]
	private static void _003CStart_003Em__6(string n)
	{
	}

	[Token(Token = "0x6002ECF")]
	[Address(RVA = "0x9622E0", Offset = "0x9622E0", VA = "0x9622E0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D75C", Offset = "0x84D75C")]
	private static void _003COnAchievementEventBtn_Clicked_003Em__7(Dictionary<string, object> gameParameters)
	{
	}

	[Token(Token = "0x6002ED0")]
	[Address(RVA = "0x962390", Offset = "0x962390", VA = "0x962390")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D76C", Offset = "0x84D76C")]
	private static void _003COnAchievementEventBtn_Clicked_003Em__8(ImageMessage imageMessage)
	{
	}

	[Token(Token = "0x6002ED1")]
	[Address(RVA = "0x9623BC", Offset = "0x9623BC", VA = "0x9623BC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D77C", Offset = "0x84D77C")]
	private void _003COnEngagementBtn_Clicked_003Em__9(Dictionary<string, object> gameParameters)
	{
	}

	[Token(Token = "0x6002ED2")]
	[Address(RVA = "0x962404", Offset = "0x962404", VA = "0x962404")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D78C", Offset = "0x84D78C")]
	private static void _003COnImageMessageBtn_Clicked_003Em__A(ImageMessage imageMessage)
	{
	}

	[Token(Token = "0x6002ED3")]
	[Address(RVA = "0x962694", Offset = "0x962694", VA = "0x962694")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D79C", Offset = "0x84D79C")]
	private static void _003COnImageMessageBtn_Clicked_003Em__B(ImageMessage.EventArgs obj)
	{
	}

	[Token(Token = "0x6002ED4")]
	[Address(RVA = "0x962760", Offset = "0x962760", VA = "0x962760")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D7AC", Offset = "0x84D7AC")]
	private static void _003COnImageMessageBtn_Clicked_003Em__C(ImageMessage.EventArgs obj)
	{
	}
}
