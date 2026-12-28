using System;
using Il2CppDummyDll;

[Token(Token = "0x2000633")]
public class PlayerLogout
{
	[Token(Token = "0x2000634")]
	public delegate void OnLogoutCompletedHandler(bool success, RequestErrorCode errorCode);

	[Token(Token = "0x40023D6")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x845954", Offset = "0x845954")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x845954", Offset = "0x845954")]
	private OnLogoutCompletedHandler m_OnLogoutCompleted;

	[Token(Token = "0x40023D7")]
	[FieldOffset(Offset = "0x18")]
	private BaseLogout _logout;

	[Token(Token = "0x40023D8")]
	[FieldOffset(Offset = "0x20")]
	private Type _backupActiveLoginType;

	[Token(Token = "0x40023D9")]
	[FieldOffset(Offset = "0x28")]
	private string _backupActiveAccountUserId;

	[Token(Token = "0x40023DA")]
	[FieldOffset(Offset = "0x30")]
	private string _backupActiveAccountUserName;

	[Token(Token = "0x40023DB")]
	[FieldOffset(Offset = "0x38")]
	private string _backupActiveAccountDisplayName;

	[Token(Token = "0x40023DC")]
	[FieldOffset(Offset = "0x40")]
	private string _backupActiveAccountPassword;

	[Token(Token = "0x40023DD")]
	[FieldOffset(Offset = "0x48")]
	private string _backupActiveAccountEmail;

	[Token(Token = "0x40023DE")]
	[FieldOffset(Offset = "0x50")]
	private string _backupActiveAccountCredential;

	[Token(Token = "0x40023DF")]
	[FieldOffset(Offset = "0x0")]
	private static PlayerLogout _instance;

	[Token(Token = "0x1700031B")]
	public static PlayerLogout Instance
	{
		[Token(Token = "0x60023AB")]
		[Address(RVA = "0x98768C", Offset = "0x98768C", VA = "0x98768C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x140000E4")]
	public event OnLogoutCompletedHandler OnLogoutCompleted
	{
		[Token(Token = "0x60023A9")]
		[Address(RVA = "0x9874BC", Offset = "0x9874BC", VA = "0x9874BC")]
		add
		{
		}
		[Token(Token = "0x60023AA")]
		[Address(RVA = "0x9875A4", Offset = "0x9875A4", VA = "0x9875A4")]
		remove
		{
		}
	}

	[Token(Token = "0x60023A8")]
	[Address(RVA = "0x9873B4", Offset = "0x9873B4", VA = "0x9873B4")]
	public PlayerLogout()
	{
	}

	[Token(Token = "0x60023AC")]
	[Address(RVA = "0x98774C", Offset = "0x98774C", VA = "0x98774C")]
	public void Logout()
	{
	}

	[Token(Token = "0x60023AD")]
	[Address(RVA = "0x9878AC", Offset = "0x9878AC", VA = "0x9878AC")]
	private void LogoutCompleted(bool succeeded, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60023AE")]
	[Address(RVA = "0x987B1C", Offset = "0x987B1C", VA = "0x987B1C")]
	public void BackupActiveAccountCredential()
	{
	}

	[Token(Token = "0x60023AF")]
	[Address(RVA = "0x987BEC", Offset = "0x987BEC", VA = "0x987BEC")]
	public void RestoreBackupCredentialToLoginCache(AccountProvider accountProvider)
	{
	}
}
