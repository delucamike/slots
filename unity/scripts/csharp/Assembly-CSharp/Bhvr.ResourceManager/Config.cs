using Il2CppDummyDll;

namespace Bhvr.ResourceManager;

[Token(Token = "0x2000750")]
public static class Config
{
	[Token(Token = "0x2000753")]
	public enum PackageLocationPolicy
	{
		[Token(Token = "0x40026C6")]
		Custom,
		[Token(Token = "0x40026C7")]
		Local,
		[Token(Token = "0x40026C8")]
		External
	}

	[Token(Token = "0x400269C")]
	private const string _kServerAddress = "https://du77ibtdt864v.cloudfront.net/";

	[Token(Token = "0x400269D")]
	public const string kMenuPath = "Behaviour/Resource Manager/Packager/Package Resources";

	[Token(Token = "0x400269E")]
	public const string kAssetBundleMenuPath = "Behaviour/Resource Manager/Packager/Build AssetBundles";

	[Token(Token = "0x400269F")]
	public const string kPrepareEditorBundlesPath = "Behaviour/Resource Manager/Packager/Prepare Editor Bundles";

	[Token(Token = "0x40026A0")]
	public const string kReportMenuPath = "Behaviour/Resource Manager/Generate AssetBundle Report";

	[Token(Token = "0x40026A1")]
	public const string kWindowMenuPath = "Window/Behaviour/Resource Manager/Configuration";

	[Token(Token = "0x40026A2")]
	public const string kAssetBundleEnvironmentVariableName = "ASSETBUNDLE_ENVIRONMENT";

	[Token(Token = "0x40026A3")]
	public const string sPrefPrefix = "Bhvr_ResourceManager_";

	[Token(Token = "0x40026A4")]
	public const string sPrefNameShouldPackage = "Bhvr_ResourceManager_ShouldPackage";

	[Token(Token = "0x40026A5")]
	private const string _kResourcesPathKey = "Bhvr_ResourceManager_ResourcesPath";

	[Token(Token = "0x40026A6")]
	private const string _kInsideAssetPathKey = "Bhvr_ResourceManager_InsideAssetPath";

	[Token(Token = "0x40026A7")]
	private const string _kAssetPathKey = "Bhvr_ResourceManager_AssetPath";

	[Token(Token = "0x40026A8")]
	private const string _kDatabaseNameKey = "Bhvr_ResourceManager_DatabaseName";

	[Token(Token = "0x40026A9")]
	private const string _kPackageNamePrefixKey = "Bhvr_ResourceManager_PackageNamePrefix";

	[Token(Token = "0x40026AA")]
	private const string _kResourceAccessNamePrefixKey = "Bhvr_ResourceManager_ResourceAccessNamePrefix";

	[Token(Token = "0x40026AB")]
	private const string _kEditorOwnersFolderKey = "Bhvr_ResourceManager_EditorOwnersFolder";

	[Token(Token = "0x40026AC")]
	private const string _kOwnersFolderKey = "Bhvr_ResourceManager_OwnersFolder";

	[Token(Token = "0x40026AD")]
	private const string _kBundleFolderKey = "Bhvr_ResourceManager_BundleFolder";

	[Token(Token = "0x40026AE")]
	private const string _kLiveVersionFolderKey = "Bhvr_ResourceManager_LiveVersionFolder";

	[Token(Token = "0x40026AF")]
	private const string _kResourcesPackagesTempKey = "Bhvr_ResourceManager_ResourcesPackagesTemp";

	[Token(Token = "0x40026B0")]
	private const string _kLiveVersionBackupKey = "Bhvr_ResourceManager_LiveVersionBackup";

	[Token(Token = "0x40026B1")]
	private const string _kVersionKey = "Bhvr_ResourceManager_LiveVersion";

	[Token(Token = "0x40026B2")]
	private const string _kMaxSimultaneousLoadingKey = "Bhvr_ResourceManager_MaxSimultaneousLoading";

	[Token(Token = "0x40026B3")]
	private const string _kMaxSimultaneousDownloadingKey = "Bhvr_ResourceManager_MaxSimultaneousDonwloading";

	[Token(Token = "0x40026B4")]
	private const string _kSynchronousLoadingKey = "Bhvr_ResourceManager_SynchronousLoading";

	[Token(Token = "0x40026B5")]
	private const string _kEnvironmentOverrideKey = "Bhvr_ResourceManager_EnvironmentOverride";

	[Token(Token = "0x40026B6")]
	private const string _kEnvironmentOverridNameKey = "Bhvr_ResourceManager_EnvironmentOverrideName";

	[Token(Token = "0x40026B7")]
	private const string _kPackageLocationPolicyKey = "Bhvr_ResourceManager_PackageLocationPolicy";

	[Token(Token = "0x170003EB")]
	public static string sAssetBundleURL
	{
		[Token(Token = "0x6002934")]
		[Address(RVA = "0x1926394", Offset = "0x1926394", VA = "0x1926394")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003EC")]
	public static string sDatabaseURL
	{
		[Token(Token = "0x6002935")]
		[Address(RVA = "0x192641C", Offset = "0x192641C", VA = "0x192641C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003ED")]
	public static string sResourcesPath
	{
		[Token(Token = "0x6002936")]
		[Address(RVA = "0x19264A4", Offset = "0x19264A4", VA = "0x19264A4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002937")]
		[Address(RVA = "0x192657C", Offset = "0x192657C", VA = "0x192657C")]
		private set
		{
		}
	}

	[Token(Token = "0x170003EE")]
	public static string sInsideAssetPath
	{
		[Token(Token = "0x6002938")]
		[Address(RVA = "0x19265F4", Offset = "0x19265F4", VA = "0x19265F4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002939")]
		[Address(RVA = "0x192671C", Offset = "0x192671C", VA = "0x192671C")]
		private set
		{
		}
	}

	[Token(Token = "0x170003EF")]
	public static string sAssetPath
	{
		[Token(Token = "0x600293A")]
		[Address(RVA = "0x1926794", Offset = "0x1926794", VA = "0x1926794")]
		get
		{
			return null;
		}
		[Token(Token = "0x600293B")]
		[Address(RVA = "0x19268BC", Offset = "0x19268BC", VA = "0x19268BC")]
		set
		{
		}
	}

	[Token(Token = "0x170003F0")]
	public static string sDatabaseName
	{
		[Token(Token = "0x600293C")]
		[Address(RVA = "0x1926C38", Offset = "0x1926C38", VA = "0x1926C38")]
		get
		{
			return null;
		}
		[Token(Token = "0x600293D")]
		[Address(RVA = "0x1926D70", Offset = "0x1926D70", VA = "0x1926D70")]
		set
		{
		}
	}

	[Token(Token = "0x170003F1")]
	public static string sDatabaseResourcesPath
	{
		[Token(Token = "0x600293E")]
		[Address(RVA = "0x1926E60", Offset = "0x1926E60", VA = "0x1926E60")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003F2")]
	public static string sDatabaseInsideAssetPath
	{
		[Token(Token = "0x600293F")]
		[Address(RVA = "0x1926F30", Offset = "0x1926F30", VA = "0x1926F30")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003F3")]
	public static string sDatabaseAssetPath
	{
		[Token(Token = "0x6002940")]
		[Address(RVA = "0x1926FBC", Offset = "0x1926FBC", VA = "0x1926FBC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003F4")]
	public static string sPackageNamePrefix
	{
		[Token(Token = "0x6002941")]
		[Address(RVA = "0x1927048", Offset = "0x1927048", VA = "0x1927048")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002942")]
		[Address(RVA = "0x1927120", Offset = "0x1927120", VA = "0x1927120")]
		set
		{
		}
	}

	[Token(Token = "0x170003F5")]
	public static string sResourceAccessNamePrefix
	{
		[Token(Token = "0x6002943")]
		[Address(RVA = "0x1927210", Offset = "0x1927210", VA = "0x1927210")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002944")]
		[Address(RVA = "0x19272E8", Offset = "0x19272E8", VA = "0x19272E8")]
		set
		{
		}
	}

	[Token(Token = "0x170003F6")]
	public static string sResourceAccessNamePrefixResourcesPath
	{
		[Token(Token = "0x6002945")]
		[Address(RVA = "0x192743C", Offset = "0x192743C", VA = "0x192743C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003F7")]
	public static string sEditorOwnersFolder
	{
		[Token(Token = "0x6002946")]
		[Address(RVA = "0x192750C", Offset = "0x192750C", VA = "0x192750C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002947")]
		[Address(RVA = "0x19275E4", Offset = "0x19275E4", VA = "0x19275E4")]
		set
		{
		}
	}

	[Token(Token = "0x170003F8")]
	public static string sOwnersFolder
	{
		[Token(Token = "0x6002948")]
		[Address(RVA = "0x19277EC", Offset = "0x19277EC", VA = "0x19277EC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002949")]
		[Address(RVA = "0x19278C4", Offset = "0x19278C4", VA = "0x19278C4")]
		set
		{
		}
	}

	[Token(Token = "0x170003F9")]
	public static string sBundleFolder
	{
		[Token(Token = "0x600294A")]
		[Address(RVA = "0x1927AD0", Offset = "0x1927AD0", VA = "0x1927AD0")]
		get
		{
			return null;
		}
		[Token(Token = "0x600294B")]
		[Address(RVA = "0x1927BA8", Offset = "0x1927BA8", VA = "0x1927BA8")]
		set
		{
		}
	}

	[Token(Token = "0x170003FA")]
	public static string sVersionFolder
	{
		[Token(Token = "0x600294C")]
		[Address(RVA = "0x1927D90", Offset = "0x1927D90", VA = "0x1927D90")]
		get
		{
			return null;
		}
		[Token(Token = "0x600294D")]
		[Address(RVA = "0x1927E68", Offset = "0x1927E68", VA = "0x1927E68")]
		set
		{
		}
	}

	[Token(Token = "0x170003FB")]
	public static string sResourcesPackagesTemp
	{
		[Token(Token = "0x600294E")]
		[Address(RVA = "0x1928050", Offset = "0x1928050", VA = "0x1928050")]
		get
		{
			return null;
		}
		[Token(Token = "0x600294F")]
		[Address(RVA = "0x1928128", Offset = "0x1928128", VA = "0x1928128")]
		set
		{
		}
	}

	[Token(Token = "0x170003FC")]
	public static string sVersionBackupPath
	{
		[Token(Token = "0x6002950")]
		[Address(RVA = "0x1928364", Offset = "0x1928364", VA = "0x1928364")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002951")]
		[Address(RVA = "0x192843C", Offset = "0x192843C", VA = "0x192843C")]
		set
		{
		}
	}

	[Token(Token = "0x170003FD")]
	public static int sMaxSimultaneousLoading
	{
		[Token(Token = "0x6002956")]
		[Address(RVA = "0x1928C6C", Offset = "0x1928C6C", VA = "0x1928C6C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002957")]
		[Address(RVA = "0x1928D7C", Offset = "0x1928D7C", VA = "0x1928D7C")]
		set
		{
		}
	}

	[Token(Token = "0x170003FE")]
	public static int sMaxSimultaneousDonwloading
	{
		[Token(Token = "0x6002958")]
		[Address(RVA = "0x1928E14", Offset = "0x1928E14", VA = "0x1928E14")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002959")]
		[Address(RVA = "0x1928F24", Offset = "0x1928F24", VA = "0x1928F24")]
		set
		{
		}
	}

	[Token(Token = "0x170003FF")]
	public static bool sSynchronousLoading
	{
		[Token(Token = "0x600295A")]
		[Address(RVA = "0x1928FBC", Offset = "0x1928FBC", VA = "0x1928FBC")]
		get
		{
			return default;
		}
		[Token(Token = "0x600295B")]
		[Address(RVA = "0x19290FC", Offset = "0x19290FC", VA = "0x19290FC")]
		set
		{
		}
	}

	[Token(Token = "0x17000400")]
	public static bool sEnvironmentOverride
	{
		[Token(Token = "0x600295C")]
		[Address(RVA = "0x1929198", Offset = "0x1929198", VA = "0x1929198")]
		private get
		{
			return default;
		}
		[Token(Token = "0x600295D")]
		[Address(RVA = "0x19292D4", Offset = "0x19292D4", VA = "0x19292D4")]
		set
		{
		}
	}

	[Token(Token = "0x17000401")]
	public static string sEnvironmentOverrideName
	{
		[Token(Token = "0x600295E")]
		[Address(RVA = "0x1929370", Offset = "0x1929370", VA = "0x1929370")]
		private get
		{
			return null;
		}
		[Token(Token = "0x600295F")]
		[Address(RVA = "0x1929448", Offset = "0x1929448", VA = "0x1929448")]
		set
		{
		}
	}

	[Token(Token = "0x17000402")]
	public static string sEnvironmentName
	{
		[Token(Token = "0x6002960")]
		[Address(RVA = "0x1926274", Offset = "0x1926274", VA = "0x1926274")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000403")]
	public static PackageLocationPolicy sPackageLocationPolicy
	{
		[Token(Token = "0x6002961")]
		[Address(RVA = "0x19295A0", Offset = "0x19295A0", VA = "0x19295A0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002962")]
		[Address(RVA = "0x19296B0", Offset = "0x19296B0", VA = "0x19296B0")]
		set
		{
		}
	}

	[Token(Token = "0x6002931")]
	[Address(RVA = "0x19261B8", Offset = "0x19261B8", VA = "0x19261B8")]
	private static void GetAssetBundleBaseURL(ref string url)
	{
	}

	[Token(Token = "0x6002932")]
	[Address(RVA = "0x19262D0", Offset = "0x19262D0", VA = "0x19262D0")]
	private static void GetDatabaseURL(ref string url)
	{
	}

	[Token(Token = "0x6002933")]
	[Address(RVA = "0x192638C", Offset = "0x192638C", VA = "0x192638C")]
	public static bool ShouldPreloadAssetBundlesFromLeaves()
	{
		return default;
	}

	[Token(Token = "0x6002952")]
	[Address(RVA = "0x1928678", Offset = "0x1928678", VA = "0x1928678")]
	public static int GetPlatformVersion(string platform)
	{
		return default;
	}

	[Token(Token = "0x6002953")]
	[Address(RVA = "0x1928880", Offset = "0x1928880", VA = "0x1928880")]
	public static void SetPlatformVersion(int version, string platform)
	{
	}

	[Token(Token = "0x6002954")]
	[Address(RVA = "0x1928970", Offset = "0x1928970", VA = "0x1928970")]
	public static int GetPlatformBuildFromVersion(string platform)
	{
		return default;
	}

	[Token(Token = "0x6002955")]
	[Address(RVA = "0x1928B7C", Offset = "0x1928B7C", VA = "0x1928B7C")]
	public static void SetPlatformBuildFromVersion(int version, string platform)
	{
	}
}
