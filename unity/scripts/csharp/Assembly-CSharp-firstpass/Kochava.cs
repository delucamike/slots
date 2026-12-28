using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000049")]
public class Kochava : MonoBehaviour
{
	[Token(Token = "0x200004A")]
	public enum DebugLogLevel
	{
		[Token(Token = "0x40000A0")]
		none,
		[Token(Token = "0x40000A1")]
		error,
		[Token(Token = "0x40000A2")]
		warn,
		[Token(Token = "0x40000A3")]
		info,
		[Token(Token = "0x40000A4")]
		debug,
		[Token(Token = "0x40000A5")]
		trace
	}

	[Token(Token = "0x200004B")]
	public enum EventType
	{
		[Token(Token = "0x40000A7")]
		Achievement,
		[Token(Token = "0x40000A8")]
		AddToCart,
		[Token(Token = "0x40000A9")]
		AddToWishList,
		[Token(Token = "0x40000AA")]
		CheckoutStart,
		[Token(Token = "0x40000AB")]
		LevelComplete,
		[Token(Token = "0x40000AC")]
		Purchase,
		[Token(Token = "0x40000AD")]
		Rating,
		[Token(Token = "0x40000AE")]
		RegistrationComplete,
		[Token(Token = "0x40000AF")]
		Search,
		[Token(Token = "0x40000B0")]
		TutorialComplete,
		[Token(Token = "0x40000B1")]
		View,
		[Token(Token = "0x40000B2")]
		AdView,
		[Token(Token = "0x40000B3")]
		PushReceived,
		[Token(Token = "0x40000B4")]
		PushOpened,
		[Token(Token = "0x40000B5")]
		ConsentGranted
	}

	[Token(Token = "0x200004C")]
	public static class Tracker
	{
		[Token(Token = "0x200004D")]
		public static class Config
		{
			[Token(Token = "0x60001DC")]
			[Address(RVA = "0x19B7E0C", Offset = "0x19B7E0C", VA = "0x19B7E0C")]
			public static void SetAppGuid(string value)
			{
			}

			[Token(Token = "0x60001DD")]
			[Address(RVA = "0x19B7FFC", Offset = "0x19B7FFC", VA = "0x19B7FFC")]
			public static void SetPartnerName(string value)
			{
			}

			[Token(Token = "0x60001DE")]
			[Address(RVA = "0x19B8114", Offset = "0x19B8114", VA = "0x19B8114")]
			public static void SetLogLevel(DebugLogLevel value)
			{
			}

			[Token(Token = "0x60001DF")]
			[Address(RVA = "0x19B8254", Offset = "0x19B8254", VA = "0x19B8254")]
			public static void SetAppLimitAdTracking(bool value)
			{
			}

			[Token(Token = "0x60001E0")]
			[Address(RVA = "0x19B8398", Offset = "0x19B8398", VA = "0x19B8398")]
			public static void SetRetrieveAttribution(bool value)
			{
			}

			[Token(Token = "0x60001E1")]
			[Address(RVA = "0x19B84DC", Offset = "0x19B84DC", VA = "0x19B84DC")]
			public static void SetCustomKeyValuePair(string key, object value)
			{
			}

			[Token(Token = "0x60001E2")]
			[Address(RVA = "0x19B8608", Offset = "0x19B8608", VA = "0x19B8608")]
			public static void SetIntelligentConsentManagement(bool value)
			{
			}

			[Token(Token = "0x60001E3")]
			[Address(RVA = "0x19B7F24", Offset = "0x19B7F24", VA = "0x19B7F24")]
			private static bool CheckInitialized()
			{
				return default;
			}
		}

		[Token(Token = "0x60001C1")]
		[Address(RVA = "0x19B3668", Offset = "0x19B3668", VA = "0x19B3668")]
		public static void Initialize()
		{
		}

		[Token(Token = "0x60001C2")]
		[Address(RVA = "0x19B52E8", Offset = "0x19B52E8", VA = "0x19B52E8")]
		public static void DeInitialize()
		{
		}

		[Token(Token = "0x60001C3")]
		[Address(RVA = "0x19B55A0", Offset = "0x19B55A0", VA = "0x19B55A0")]
		public static void SetAttributionHandler(AttributionCallbackDelegate callback)
		{
		}

		[Token(Token = "0x60001C4")]
		[Address(RVA = "0x19B561C", Offset = "0x19B561C", VA = "0x19B561C")]
		public static void SetConsentStatusChangeHandler(ConsentStatusChangeDelegate callback)
		{
		}

		[Token(Token = "0x60001C5")]
		[Address(RVA = "0x19B5698", Offset = "0x19B5698", VA = "0x19B5698")]
		public static void SendEvent(string eventName, string eventData)
		{
		}

		[Token(Token = "0x60001C6")]
		[Address(RVA = "0x19B5A78", Offset = "0x19B5A78", VA = "0x19B5A78")]
		public static void SendEvent(string eventName)
		{
		}

		[Token(Token = "0x60001C7")]
		[Address(RVA = "0x19B5AE8", Offset = "0x19B5AE8", VA = "0x19B5AE8")]
		public static void SendEvent(Event kochavaEvent)
		{
		}

		[Token(Token = "0x60001C8")]
		[Address(RVA = "0x19B62B0", Offset = "0x19B62B0", VA = "0x19B62B0")]
		public static void SendDeepLink(string deepLinkURI, string sourceApplication = "")
		{
		}

		[Token(Token = "0x60001C9")]
		[Address(RVA = "0x19B64B8", Offset = "0x19B64B8", VA = "0x19B64B8")]
		public static string GetAttribution()
		{
			return null;
		}

		[Token(Token = "0x60001CA")]
		[Address(RVA = "0x19B65BC", Offset = "0x19B65BC", VA = "0x19B65BC")]
		public static string GetDeviceId()
		{
			return null;
		}

		[Token(Token = "0x60001CB")]
		[Address(RVA = "0x19B66C0", Offset = "0x19B66C0", VA = "0x19B66C0")]
		public static void SetAppLimitAdTracking(bool desiredAppLimitAdTracking)
		{
		}

		[Token(Token = "0x60001CC")]
		[Address(RVA = "0x19B686C", Offset = "0x19B686C", VA = "0x19B686C")]
		public static void SetIdentityLink(Dictionary<string, string> identityLinkDictionary)
		{
		}

		[Token(Token = "0x60001CD")]
		[Address(RVA = "0x19B6DC4", Offset = "0x19B6DC4", VA = "0x19B6DC4")]
		public static string GetVersion()
		{
			return null;
		}

		[Token(Token = "0x60001CE")]
		[Address(RVA = "0x19B6EC8", Offset = "0x19B6EC8", VA = "0x19B6EC8")]
		public static void AddPushToken(byte[] token)
		{
		}

		[Token(Token = "0x60001CF")]
		[Address(RVA = "0x19B6FB8", Offset = "0x19B6FB8", VA = "0x19B6FB8")]
		public static void AddPushToken(string token)
		{
		}

		[Token(Token = "0x60001D0")]
		[Address(RVA = "0x19B7198", Offset = "0x19B7198", VA = "0x19B7198")]
		public static void RemovePushToken(byte[] token)
		{
		}

		[Token(Token = "0x60001D1")]
		[Address(RVA = "0x19B7288", Offset = "0x19B7288", VA = "0x19B7288")]
		public static void RemovePushToken(string token)
		{
		}

		[Token(Token = "0x60001D2")]
		[Address(RVA = "0x19B7468", Offset = "0x19B7468", VA = "0x19B7468")]
		public static bool GetConsentRequired()
		{
			return default;
		}

		[Token(Token = "0x60001D3")]
		[Address(RVA = "0x19B7550", Offset = "0x19B7550", VA = "0x19B7550")]
		public static void SetConsentGranted(bool isGranted)
		{
		}

		[Token(Token = "0x60001D4")]
		[Address(RVA = "0x19B7694", Offset = "0x19B7694", VA = "0x19B7694")]
		public static bool GetConsentGranted()
		{
			return default;
		}

		[Token(Token = "0x60001D5")]
		[Address(RVA = "0x19B777C", Offset = "0x19B777C", VA = "0x19B777C")]
		public static bool GetConsentShouldPrompt()
		{
			return default;
		}

		[Token(Token = "0x60001D6")]
		[Address(RVA = "0x19B7864", Offset = "0x19B7864", VA = "0x19B7864")]
		public static void SetConsentPrompted()
		{
		}

		[Token(Token = "0x60001D7")]
		[Address(RVA = "0x19B7940", Offset = "0x19B7940", VA = "0x19B7940")]
		public static string GetConsentPartnersJson()
		{
			return null;
		}

		[Token(Token = "0x60001D8")]
		[Address(RVA = "0x19B7A44", Offset = "0x19B7A44", VA = "0x19B7A44")]
		public static string GetConsentDescription()
		{
			return null;
		}

		[Token(Token = "0x60001D9")]
		[Address(RVA = "0x19B7B48", Offset = "0x19B7B48", VA = "0x19B7B48")]
		public static long GetConsentResponseTime()
		{
			return default;
		}

		[Token(Token = "0x60001DA")]
		[Address(RVA = "0x19B7C30", Offset = "0x19B7C30", VA = "0x19B7C30")]
		private static byte[] hexStringToByteArr(string hexString)
		{
			return null;
		}

		[Token(Token = "0x60001DB")]
		[Address(RVA = "0x19B5988", Offset = "0x19B5988", VA = "0x19B5988")]
		private static bool CheckTrackerInitialized(string sourceName)
		{
			return default;
		}
	}

	[Token(Token = "0x200004E")]
	public class Event
	{
		[Token(Token = "0x40000B6")]
		[FieldOffset(Offset = "0x10")]
		private string eventName;

		[Token(Token = "0x40000B7")]
		[FieldOffset(Offset = "0x18")]
		private Dictionary<string, object> dictionary;

		[Token(Token = "0x17000028")]
		public string checkoutAsGuest
		{
			[Token(Token = "0x60001E9")]
			[Address(RVA = "0x19B19A0", Offset = "0x19B19A0", VA = "0x19B19A0")]
			set
			{
			}
		}

		[Token(Token = "0x17000029")]
		public string contentId
		{
			[Token(Token = "0x60001EA")]
			[Address(RVA = "0x19B1A18", Offset = "0x19B1A18", VA = "0x19B1A18")]
			set
			{
			}
		}

		[Token(Token = "0x1700002A")]
		public string contentType
		{
			[Token(Token = "0x60001EB")]
			[Address(RVA = "0x19B1A90", Offset = "0x19B1A90", VA = "0x19B1A90")]
			set
			{
			}
		}

		[Token(Token = "0x1700002B")]
		public string currency
		{
			[Token(Token = "0x60001EC")]
			[Address(RVA = "0x19B1B08", Offset = "0x19B1B08", VA = "0x19B1B08")]
			set
			{
			}
		}

		[Token(Token = "0x1700002C")]
		public string dateString
		{
			[Token(Token = "0x60001ED")]
			[Address(RVA = "0x19B1B80", Offset = "0x19B1B80", VA = "0x19B1B80")]
			set
			{
			}
		}

		[Token(Token = "0x1700002D")]
		public DateTime date
		{
			[Token(Token = "0x60001EE")]
			[Address(RVA = "0x19B1BF8", Offset = "0x19B1BF8", VA = "0x19B1BF8")]
			set
			{
			}
		}

		[Token(Token = "0x1700002E")]
		public string description
		{
			[Token(Token = "0x60001EF")]
			[Address(RVA = "0x19B1CA8", Offset = "0x19B1CA8", VA = "0x19B1CA8")]
			set
			{
			}
		}

		[Token(Token = "0x1700002F")]
		public string destination
		{
			[Token(Token = "0x60001F0")]
			[Address(RVA = "0x19B1D20", Offset = "0x19B1D20", VA = "0x19B1D20")]
			set
			{
			}
		}

		[Token(Token = "0x17000030")]
		public double duration
		{
			[Token(Token = "0x60001F1")]
			[Address(RVA = "0x19B1D98", Offset = "0x19B1D98", VA = "0x19B1D98")]
			set
			{
			}
		}

		[Token(Token = "0x17000031")]
		public string endDateString
		{
			[Token(Token = "0x60001F2")]
			[Address(RVA = "0x19B1E38", Offset = "0x19B1E38", VA = "0x19B1E38")]
			set
			{
			}
		}

		[Token(Token = "0x17000032")]
		public DateTime endDate
		{
			[Token(Token = "0x60001F3")]
			[Address(RVA = "0x19B1EB0", Offset = "0x19B1EB0", VA = "0x19B1EB0")]
			set
			{
			}
		}

		[Token(Token = "0x17000033")]
		public string itemAddedFrom
		{
			[Token(Token = "0x60001F4")]
			[Address(RVA = "0x19B1F60", Offset = "0x19B1F60", VA = "0x19B1F60")]
			set
			{
			}
		}

		[Token(Token = "0x17000034")]
		public string level
		{
			[Token(Token = "0x60001F5")]
			[Address(RVA = "0x19B1FD8", Offset = "0x19B1FD8", VA = "0x19B1FD8")]
			set
			{
			}
		}

		[Token(Token = "0x17000035")]
		public double maxRatingValue
		{
			[Token(Token = "0x60001F6")]
			[Address(RVA = "0x19B2050", Offset = "0x19B2050", VA = "0x19B2050")]
			set
			{
			}
		}

		[Token(Token = "0x17000036")]
		public string name
		{
			[Token(Token = "0x60001F7")]
			[Address(RVA = "0x19B20F0", Offset = "0x19B20F0", VA = "0x19B20F0")]
			set
			{
			}
		}

		[Token(Token = "0x17000037")]
		public string orderId
		{
			[Token(Token = "0x60001F8")]
			[Address(RVA = "0x19B2168", Offset = "0x19B2168", VA = "0x19B2168")]
			set
			{
			}
		}

		[Token(Token = "0x17000038")]
		public string origin
		{
			[Token(Token = "0x60001F9")]
			[Address(RVA = "0x19B21E0", Offset = "0x19B21E0", VA = "0x19B21E0")]
			set
			{
			}
		}

		[Token(Token = "0x17000039")]
		public double price
		{
			[Token(Token = "0x60001FA")]
			[Address(RVA = "0x19B2258", Offset = "0x19B2258", VA = "0x19B2258")]
			set
			{
			}
		}

		[Token(Token = "0x1700003A")]
		public double quantity
		{
			[Token(Token = "0x60001FB")]
			[Address(RVA = "0x19B22F8", Offset = "0x19B22F8", VA = "0x19B22F8")]
			set
			{
			}
		}

		[Token(Token = "0x1700003B")]
		public double ratingValue
		{
			[Token(Token = "0x60001FC")]
			[Address(RVA = "0x19B2398", Offset = "0x19B2398", VA = "0x19B2398")]
			set
			{
			}
		}

		[Token(Token = "0x1700003C")]
		public string receiptId
		{
			[Token(Token = "0x60001FD")]
			[Address(RVA = "0x19B2438", Offset = "0x19B2438", VA = "0x19B2438")]
			set
			{
			}
		}

		[Token(Token = "0x1700003D")]
		public string referralFrom
		{
			[Token(Token = "0x60001FE")]
			[Address(RVA = "0x19B24B0", Offset = "0x19B24B0", VA = "0x19B24B0")]
			set
			{
			}
		}

		[Token(Token = "0x1700003E")]
		public string registrationMethod
		{
			[Token(Token = "0x60001FF")]
			[Address(RVA = "0x19B2528", Offset = "0x19B2528", VA = "0x19B2528")]
			set
			{
			}
		}

		[Token(Token = "0x1700003F")]
		public string results
		{
			[Token(Token = "0x6000200")]
			[Address(RVA = "0x19B25A0", Offset = "0x19B25A0", VA = "0x19B25A0")]
			set
			{
			}
		}

		[Token(Token = "0x17000040")]
		public string score
		{
			[Token(Token = "0x6000201")]
			[Address(RVA = "0x19B2618", Offset = "0x19B2618", VA = "0x19B2618")]
			set
			{
			}
		}

		[Token(Token = "0x17000041")]
		public string searchTerm
		{
			[Token(Token = "0x6000202")]
			[Address(RVA = "0x19B2690", Offset = "0x19B2690", VA = "0x19B2690")]
			set
			{
			}
		}

		[Token(Token = "0x17000042")]
		public double spatialX
		{
			[Token(Token = "0x6000203")]
			[Address(RVA = "0x19B2708", Offset = "0x19B2708", VA = "0x19B2708")]
			set
			{
			}
		}

		[Token(Token = "0x17000043")]
		public double spatialY
		{
			[Token(Token = "0x6000204")]
			[Address(RVA = "0x19B27A8", Offset = "0x19B27A8", VA = "0x19B27A8")]
			set
			{
			}
		}

		[Token(Token = "0x17000044")]
		public double spatialZ
		{
			[Token(Token = "0x6000205")]
			[Address(RVA = "0x19B2848", Offset = "0x19B2848", VA = "0x19B2848")]
			set
			{
			}
		}

		[Token(Token = "0x17000045")]
		public string startDateString
		{
			[Token(Token = "0x6000206")]
			[Address(RVA = "0x19B28E8", Offset = "0x19B28E8", VA = "0x19B28E8")]
			set
			{
			}
		}

		[Token(Token = "0x17000046")]
		public DateTime startDate
		{
			[Token(Token = "0x6000207")]
			[Address(RVA = "0x19B2960", Offset = "0x19B2960", VA = "0x19B2960")]
			set
			{
			}
		}

		[Token(Token = "0x17000047")]
		public string success
		{
			[Token(Token = "0x6000208")]
			[Address(RVA = "0x19B2A10", Offset = "0x19B2A10", VA = "0x19B2A10")]
			set
			{
			}
		}

		[Token(Token = "0x17000048")]
		public string userId
		{
			[Token(Token = "0x6000209")]
			[Address(RVA = "0x19B2A88", Offset = "0x19B2A88", VA = "0x19B2A88")]
			set
			{
			}
		}

		[Token(Token = "0x17000049")]
		public string userName
		{
			[Token(Token = "0x600020A")]
			[Address(RVA = "0x19B2B00", Offset = "0x19B2B00", VA = "0x19B2B00")]
			set
			{
			}
		}

		[Token(Token = "0x1700004A")]
		public string validated
		{
			[Token(Token = "0x600020B")]
			[Address(RVA = "0x19B2B78", Offset = "0x19B2B78", VA = "0x19B2B78")]
			set
			{
			}
		}

		[Token(Token = "0x1700004B")]
		public bool background
		{
			[Token(Token = "0x600020C")]
			[Address(RVA = "0x19B2BF0", Offset = "0x19B2BF0", VA = "0x19B2BF0")]
			set
			{
			}
		}

		[Token(Token = "0x1700004C")]
		public string action
		{
			[Token(Token = "0x600020D")]
			[Address(RVA = "0x19B2C94", Offset = "0x19B2C94", VA = "0x19B2C94")]
			set
			{
			}
		}

		[Token(Token = "0x1700004D")]
		public bool completed
		{
			[Token(Token = "0x600020E")]
			[Address(RVA = "0x19B2D0C", Offset = "0x19B2D0C", VA = "0x19B2D0C")]
			set
			{
			}
		}

		[Token(Token = "0x1700004E")]
		public Dictionary<string, object> payload
		{
			[Token(Token = "0x600020F")]
			[Address(RVA = "0x19B2DB0", Offset = "0x19B2DB0", VA = "0x19B2DB0")]
			set
			{
			}
		}

		[Token(Token = "0x1700004F")]
		public string adNetworkName
		{
			[Token(Token = "0x6000210")]
			[Address(RVA = "0x19B2E28", Offset = "0x19B2E28", VA = "0x19B2E28")]
			set
			{
			}
		}

		[Token(Token = "0x17000050")]
		public string adMediationName
		{
			[Token(Token = "0x6000211")]
			[Address(RVA = "0x19B2EA0", Offset = "0x19B2EA0", VA = "0x19B2EA0")]
			set
			{
			}
		}

		[Token(Token = "0x17000051")]
		public string adDeviceType
		{
			[Token(Token = "0x6000212")]
			[Address(RVA = "0x19B2F18", Offset = "0x19B2F18", VA = "0x19B2F18")]
			set
			{
			}
		}

		[Token(Token = "0x17000052")]
		public string adPlacement
		{
			[Token(Token = "0x6000213")]
			[Address(RVA = "0x19B2F90", Offset = "0x19B2F90", VA = "0x19B2F90")]
			set
			{
			}
		}

		[Token(Token = "0x17000053")]
		public string adType
		{
			[Token(Token = "0x6000214")]
			[Address(RVA = "0x19B3008", Offset = "0x19B3008", VA = "0x19B3008")]
			set
			{
			}
		}

		[Token(Token = "0x17000054")]
		public string adCampaignID
		{
			[Token(Token = "0x6000215")]
			[Address(RVA = "0x19B3080", Offset = "0x19B3080", VA = "0x19B3080")]
			set
			{
			}
		}

		[Token(Token = "0x17000055")]
		public string adCampiagnName
		{
			[Token(Token = "0x6000216")]
			[Address(RVA = "0x19B30F8", Offset = "0x19B30F8", VA = "0x19B30F8")]
			set
			{
			}
		}

		[Token(Token = "0x17000056")]
		public string adSize
		{
			[Token(Token = "0x6000217")]
			[Address(RVA = "0x19B3170", Offset = "0x19B3170", VA = "0x19B3170")]
			set
			{
			}
		}

		[Token(Token = "0x17000057")]
		public string adGroupName
		{
			[Token(Token = "0x6000218")]
			[Address(RVA = "0x19B31E8", Offset = "0x19B31E8", VA = "0x19B31E8")]
			set
			{
			}
		}

		[Token(Token = "0x17000058")]
		public string adGroupID
		{
			[Token(Token = "0x6000219")]
			[Address(RVA = "0x19B3260", Offset = "0x19B3260", VA = "0x19B3260")]
			set
			{
			}
		}

		[Token(Token = "0x60001E4")]
		[Address(RVA = "0x19B1764", Offset = "0x19B1764", VA = "0x19B1764")]
		public Event(EventType standardEventType)
		{
		}

		[Token(Token = "0x60001E5")]
		[Address(RVA = "0x19B18BC", Offset = "0x19B18BC", VA = "0x19B18BC")]
		public Event(string customEventType)
		{
		}

		[Token(Token = "0x60001E6")]
		[Address(RVA = "0x19B1970", Offset = "0x19B1970", VA = "0x19B1970")]
		public string Serialize()
		{
			return null;
		}

		[Token(Token = "0x60001E7")]
		[Address(RVA = "0x19B1990", Offset = "0x19B1990", VA = "0x19B1990")]
		public string getEventName()
		{
			return null;
		}

		[Token(Token = "0x60001E8")]
		[Address(RVA = "0x19B1998", Offset = "0x19B1998", VA = "0x19B1998")]
		public Dictionary<string, object> getDictionary()
		{
			return null;
		}

		[Token(Token = "0x600021A")]
		[Address(RVA = "0x19B32D8", Offset = "0x19B32D8", VA = "0x19B32D8")]
		public void SetCustomValue(string key, double value)
		{
		}

		[Token(Token = "0x600021B")]
		[Address(RVA = "0x19B337C", Offset = "0x19B337C", VA = "0x19B337C")]
		public void SetCustomValue(string key, bool value)
		{
		}

		[Token(Token = "0x600021C")]
		[Address(RVA = "0x19B341C", Offset = "0x19B341C", VA = "0x19B341C")]
		public void SetCustomValue(string key, string value)
		{
		}

		[Token(Token = "0x600021D")]
		[Address(RVA = "0x19B3490", Offset = "0x19B3490", VA = "0x19B3490")]
		public void setReceiptFromGooglePlayStore(string receiptDataFromStore, string receiptDataSignatureFromStore)
		{
		}

		[Token(Token = "0x600021E")]
		[Address(RVA = "0x19B3598", Offset = "0x19B3598", VA = "0x19B3598")]
		public void setReceiptFromAppleAppStoreBase64EncodedString(string value)
		{
		}
	}

	[Token(Token = "0x200004F")]
	public delegate void AttributionCallbackDelegate(string response);

	[Token(Token = "0x2000050")]
	public delegate void ConsentStatusChangeDelegate();

	[Token(Token = "0x2000051")]
	private class Util
	{
		[Token(Token = "0x6000227")]
		[Address(RVA = "0x19B874C", Offset = "0x19B874C", VA = "0x19B874C")]
		public Util()
		{
		}

		[Token(Token = "0x6000228")]
		[Address(RVA = "0x19B8754", Offset = "0x19B8754", VA = "0x19B8754")]
		public static double GetNetworkRetryTime(int failedCount)
		{
			return default;
		}

		[Token(Token = "0x6000229")]
		[Address(RVA = "0x19B1120", Offset = "0x19B1120", VA = "0x19B1120")]
		public static string TimeStamp()
		{
			return null;
		}

		[Token(Token = "0x600022A")]
		[Address(RVA = "0x19B878C", Offset = "0x19B878C", VA = "0x19B878C")]
		public static double UnixTime()
		{
			return default;
		}

		[Token(Token = "0x600022B")]
		[Address(RVA = "0x19B8858", Offset = "0x19B8858", VA = "0x19B8858")]
		public static void SetValue(ref Dictionary<string, object> source, string key, object value, bool doNotReplace = true, bool doNotAllowEmptyString = true)
		{
		}
	}

	[Token(Token = "0x2000052")]
	private static class Json
	{
		[Token(Token = "0x600022C")]
		public static T ToObj<T>(string jsonString)
		{
			//IL_0002: Expected VT, but got Obj
			return (T)null;
		}

		[Token(Token = "0x600022D")]
		[Address(RVA = "0x19B1984", Offset = "0x19B1984", VA = "0x19B1984")]
		public static string ToString(object jsonObject)
		{
			return null;
		}
	}

	[Token(Token = "0x2000053")]
	private class AndroidAttributionHandler : AndroidJavaProxy
	{
		[Token(Token = "0x600022E")]
		[Address(RVA = "0x19B1328", Offset = "0x19B1328", VA = "0x19B1328")]
		public AndroidAttributionHandler()
		{
		}

		[Token(Token = "0x600022F")]
		[Address(RVA = "0x19B139C", Offset = "0x19B139C", VA = "0x19B139C")]
		private void onAttributionReceived(string msg)
		{
		}
	}

	[Token(Token = "0x2000054")]
	private class AndroidConsentStatusHandler : AndroidJavaProxy
	{
		[Token(Token = "0x6000230")]
		[Address(RVA = "0x19B1500", Offset = "0x19B1500", VA = "0x19B1500")]
		public AndroidConsentStatusHandler()
		{
		}

		[Token(Token = "0x6000231")]
		[Address(RVA = "0x19B1574", Offset = "0x19B1574", VA = "0x19B1574")]
		private void onConsentStatusChange()
		{
		}
	}

	[Token(Token = "0x4000084")]
	[FieldOffset(Offset = "0x0")]
	private static Kochava instance;

	[Token(Token = "0x4000085")]
	[FieldOffset(Offset = "0x18")]
	private GameObject kochavaGameObject;

	[Token(Token = "0x4000086")]
	[FieldOffset(Offset = "0x20")]
	private string instanceId;

	[Token(Token = "0x4000087")]
	[FieldOffset(Offset = "0x28")]
	private object cacheLock;

	[Token(Token = "0x4000088")]
	[FieldOffset(Offset = "0x30")]
	private string cacheAttributionCallback;

	[Token(Token = "0x4000089")]
	[FieldOffset(Offset = "0x38")]
	private bool cacheConsentStatusChangeCallback;

	[Token(Token = "0x400008A")]
	[FieldOffset(Offset = "0x8")]
	private static bool initialized;

	[Token(Token = "0x400008B")]
	[FieldOffset(Offset = "0x10")]
	private static string _appGUID;

	[Token(Token = "0x400008C")]
	[FieldOffset(Offset = "0x18")]
	private static bool _appAdLimitTracking;

	[Token(Token = "0x400008D")]
	[FieldOffset(Offset = "0x20")]
	private static string _productName;

	[Token(Token = "0x400008E")]
	[FieldOffset(Offset = "0x28")]
	private static int _logLevel;

	[Token(Token = "0x400008F")]
	[FieldOffset(Offset = "0x30")]
	private static string _partnerName;

	[Token(Token = "0x4000090")]
	[FieldOffset(Offset = "0x38")]
	private static bool _requestAttributionCallback;

	[Token(Token = "0x4000091")]
	[FieldOffset(Offset = "0x39")]
	private static bool _intelligentConsentManagement;

	[Token(Token = "0x4000092")]
	[FieldOffset(Offset = "0x40")]
	private static Dictionary<string, object> _dictionaryCustom;

	[Token(Token = "0x4000093")]
	[FieldOffset(Offset = "0x48")]
	private static Dictionary<string, object> _dictionaryConfig;

	[Token(Token = "0x4000094")]
	[FieldOffset(Offset = "0x50")]
	private static AttributionCallbackDelegate attributionCallbackDelegate;

	[Token(Token = "0x4000095")]
	[FieldOffset(Offset = "0x58")]
	private static ConsentStatusChangeDelegate consentStatusChangeDelegate;

	[Token(Token = "0x4000096")]
	[FieldOffset(Offset = "0x60")]
	private static AndroidJavaObject androidTracker;

	[Token(Token = "0x4000097")]
	private const string sdkVersionNumber = "3.2.1";

	[Token(Token = "0x4000098")]
	private const string sdkBuildDate = "2018-07-09T17:13:05Z";

	[Token(Token = "0x4000099")]
	private const int LOG_NONE = 0;

	[Token(Token = "0x400009A")]
	private const int LOG_ERROR = 1;

	[Token(Token = "0x400009B")]
	private const int LOG_WARN = 2;

	[Token(Token = "0x400009C")]
	private const int LOG_INFO = 3;

	[Token(Token = "0x400009D")]
	private const int LOG_DEBUG = 4;

	[Token(Token = "0x400009E")]
	private const int LOG_TRACE = 5;

	[Token(Token = "0x60001BC")]
	[Address(RVA = "0x19B0628", Offset = "0x19B0628", VA = "0x19B0628")]
	public Kochava()
	{
	}

	[Token(Token = "0x60001BD")]
	[Address(RVA = "0x19B0744", Offset = "0x19B0744", VA = "0x19B0744")]
	private void Update()
	{
	}

	[Token(Token = "0x60001BE")]
	[Address(RVA = "0x19B0E7C", Offset = "0x19B0E7C", VA = "0x19B0E7C")]
	public static bool IsInitialized()
	{
		return default;
	}

	[Token(Token = "0x60001BF")]
	[Address(RVA = "0x19B0EE4", Offset = "0x19B0EE4", VA = "0x19B0EE4")]
	private static void LOG(string msg, int msglogLevel)
	{
	}
}
