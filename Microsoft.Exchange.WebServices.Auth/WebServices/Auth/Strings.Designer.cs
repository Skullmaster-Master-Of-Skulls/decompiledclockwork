using System;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.Exchange.WebServices.Auth
{
	/// <summary>
	/// Localized Strings
	/// </summary>
	// Token: 0x0200001B RID: 27
	internal static class Strings
	{
		// Token: 0x0600005C RID: 92 RVA: 0x00003470 File Offset: 0x00001670
		static Strings()
		{
			Strings.stringIDs.Add(193401915U, "MalformedUrlBadHost");
			Strings.stringIDs.Add(711036561U, "RequiresValidation");
			Strings.stringIDs.Add(4250276236U, "MalformedUrl");
			Strings.stringIDs.Add(2165814571U, "InvalidSet");
			Strings.stringIDs.Add(1062848825U, "MetadataAccessFailure");
			Strings.stringIDs.Add(3807455230U, "NotASet");
			Strings.stringIDs.Add(3054857199U, "MissingUrl");
			Strings.stringIDs.Add(701752783U, "MalformedJson");
			Strings.stringIDs.Add(1504189790U, "MissingField");
			Strings.stringIDs.Add(3569083868U, "MalformedUrlBadScheme");
			Strings.stringIDs.Add(826933093U, "InvalidTokenSignatureException");
			Strings.stringIDs.Add(3606802482U, "InvalidToken");
			Strings.stringIDs.Add(2654541921U, "MalformedField");
			Strings.stringIDs.Add(411469874U, "InvalidTokenVersion");
			Strings.stringIDs.Add(1746620359U, "InvalidTokenFieldCount");
			Strings.stringIDs.Add(3100120053U, "NoMatchingKey");
			Strings.stringIDs.Add(229815769U, "MissingTokenVersion");
		}

		/// <summary>
		/// The authentication metadata document's URL found in the token does not have a valid DNS Hostname. Extracted URL: '{0}'
		/// </summary>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00003600 File Offset: 0x00001800
		public static LocalizedString MalformedUrlBadHost
		{
			get
			{
				return new LocalizedString("MalformedUrlBadHost", Strings.ResourceManager, new object[0]);
			}
		}

		/// <summary>
		/// The token has not been validated and requires a successful validation.
		/// </summary>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00003617 File Offset: 0x00001817
		public static LocalizedString RequiresValidation
		{
			get
			{
				return new LocalizedString("RequiresValidation", Strings.ResourceManager, new object[0]);
			}
		}

		/// <summary>
		/// The authentication metadata document's URL found in the token is malformed.  Extracted URL: '{0}'
		/// </summary>
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600005F RID: 95 RVA: 0x0000362E File Offset: 0x0000182E
		public static LocalizedString MalformedUrl
		{
			get
			{
				return new LocalizedString("MalformedUrl", Strings.ResourceManager, new object[0]);
			}
		}

		/// <summary>
		/// The field '{0}' could not be converted into a set.
		/// </summary>
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00003645 File Offset: 0x00001845
		public static LocalizedString InvalidSet
		{
			get
			{
				return new LocalizedString("InvalidSet", Strings.ResourceManager, new object[0]);
			}
		}

		/// <summary>
		/// The Metadocument could not be retrieved. {0}
		/// </summary>
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000061 RID: 97 RVA: 0x0000365C File Offset: 0x0000185C
		public static LocalizedString MetadataAccessFailure
		{
			get
			{
				return new LocalizedString("MetadataAccessFailure", Strings.ResourceManager, new object[0]);
			}
		}

		/// <summary>
		/// The field '{0}' does not contain a set.
		/// </summary>
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00003673 File Offset: 0x00001873
		public static LocalizedString NotASet
		{
			get
			{
				return new LocalizedString("NotASet", Strings.ResourceManager, new object[0]);
			}
		}

		/// <summary>
		/// The token does not contain an authentication metadata document URL.
		/// </summary>
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000063 RID: 99 RVA: 0x0000368A File Offset: 0x0000188A
		public static LocalizedString MissingUrl
		{
			get
			{
				return new LocalizedString("MissingUrl", Strings.ResourceManager, new object[0]);
			}
		}

		/// <summary>
		/// The JSON'd content could not be deserialized.
		/// </summary>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000064 RID: 100 RVA: 0x000036A1 File Offset: 0x000018A1
		public static LocalizedString MalformedJson
		{
			get
			{
				return new LocalizedString("MalformedJson", Strings.ResourceManager, new object[0]);
			}
		}

		/// <summary>
		/// The credentials do not contain a '{0}' field.
		/// </summary>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000065 RID: 101 RVA: 0x000036B8 File Offset: 0x000018B8
		public static LocalizedString MissingField
		{
			get
			{
				return new LocalizedString("MissingField", Strings.ResourceManager, new object[0]);
			}
		}

		/// <summary>
		/// The authentication metadata document's URL found in the token does not have a valid Scheme name. Extracted URL: '{0}'
		/// </summary>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000066 RID: 102 RVA: 0x000036CF File Offset: 0x000018CF
		public static LocalizedString MalformedUrlBadScheme
		{
			get
			{
				return new LocalizedString("MalformedUrlBadScheme", Strings.ResourceManager, new object[0]);
			}
		}

		/// <summary>
		/// The supplied token failed public key signature authentication.
		/// </summary>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000067 RID: 103 RVA: 0x000036E6 File Offset: 0x000018E6
		public static LocalizedString InvalidTokenSignatureException
		{
			get
			{
				return new LocalizedString("InvalidTokenSignatureException", Strings.ResourceManager, new object[0]);
			}
		}

		/// <summary>
		/// The given token is invalid.
		/// </summary>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000068 RID: 104 RVA: 0x000036FD File Offset: 0x000018FD
		public static LocalizedString InvalidToken
		{
			get
			{
				return new LocalizedString("InvalidToken", Strings.ResourceManager, new object[0]);
			}
		}

		/// <summary>
		/// The credentials contain an invalid '{0}' field.
		/// </summary>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00003714 File Offset: 0x00001914
		public static LocalizedString MalformedField
		{
			get
			{
				return new LocalizedString("MalformedField", Strings.ResourceManager, new object[0]);
			}
		}

		/// <summary>
		/// The token version {0} does not match the expected version {1}.
		/// </summary>
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600006A RID: 106 RVA: 0x0000372B File Offset: 0x0000192B
		public static LocalizedString InvalidTokenVersion
		{
			get
			{
				return new LocalizedString("InvalidTokenVersion", Strings.ResourceManager, new object[0]);
			}
		}

		/// <summary>
		/// The token contained {0} fields.  It is supposed to contain 3.
		/// </summary>
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00003742 File Offset: 0x00001942
		public static LocalizedString InvalidTokenFieldCount
		{
			get
			{
				return new LocalizedString("InvalidTokenFieldCount", Strings.ResourceManager, new object[0]);
			}
		}

		/// <summary>
		/// No matching key was found for this token with thumbprint '{0}'.
		/// </summary>
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00003759 File Offset: 0x00001959
		public static LocalizedString NoMatchingKey
		{
			get
			{
				return new LocalizedString("NoMatchingKey", Strings.ResourceManager, new object[0]);
			}
		}

		/// <summary>
		/// The token does not contain a version.
		/// </summary>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00003770 File Offset: 0x00001970
		public static LocalizedString MissingTokenVersion
		{
			get
			{
				return new LocalizedString("MissingTokenVersion", Strings.ResourceManager, new object[0]);
			}
		}

		/// <summary>
		/// Returns the localized string corresponding to the given key
		/// </summary>
		// Token: 0x0600006E RID: 110 RVA: 0x00003787 File Offset: 0x00001987
		public static LocalizedString GetLocalizedString(Strings.IDs key)
		{
			return new LocalizedString(Strings.stringIDs[(uint)key], Strings.ResourceManager, new object[0]);
		}

		/// <summary>
		/// IDS available on this class that do not require parameters.
		/// Using this array is faster than calling enum.ToString.
		/// </summary>
		// Token: 0x0400002E RID: 46
		private static Dictionary<uint, string> stringIDs = new Dictionary<uint, string>(17);

		/// <summary>
		/// Resource Manager
		/// </summary>
		// Token: 0x0400002F RID: 47
		private static ExchangeResourceManager ResourceManager = ExchangeResourceManager.GetResourceManager("Microsoft.Exchange.WebServices.Auth.Strings", typeof(Strings).GetTypeInfo().Assembly);

		/// <summary>
		/// ID of the strings available on this class that do not require parameters.
		/// </summary>
		// Token: 0x0200001C RID: 28
		public enum IDs : uint
		{
			/// <summary>
			/// The authentication metadata document's URL found in the token does not have a valid DNS Hostname. Extracted URL: '{0}'
			/// </summary>
			// Token: 0x04000031 RID: 49
			MalformedUrlBadHost = 193401915U,
			/// <summary>
			/// The token has not been validated and requires a successful validation.
			/// </summary>
			// Token: 0x04000032 RID: 50
			RequiresValidation = 711036561U,
			/// <summary>
			/// The authentication metadata document's URL found in the token is malformed.  Extracted URL: '{0}'
			/// </summary>
			// Token: 0x04000033 RID: 51
			MalformedUrl = 4250276236U,
			/// <summary>
			/// The field '{0}' could not be converted into a set.
			/// </summary>
			// Token: 0x04000034 RID: 52
			InvalidSet = 2165814571U,
			/// <summary>
			/// The Metadocument could not be retrieved. {0}
			/// </summary>
			// Token: 0x04000035 RID: 53
			MetadataAccessFailure = 1062848825U,
			/// <summary>
			/// The field '{0}' does not contain a set.
			/// </summary>
			// Token: 0x04000036 RID: 54
			NotASet = 3807455230U,
			/// <summary>
			/// The token does not contain an authentication metadata document URL.
			/// </summary>
			// Token: 0x04000037 RID: 55
			MissingUrl = 3054857199U,
			/// <summary>
			/// The JSON'd content could not be deserialized.
			/// </summary>
			// Token: 0x04000038 RID: 56
			MalformedJson = 701752783U,
			/// <summary>
			/// The credentials do not contain a '{0}' field.
			/// </summary>
			// Token: 0x04000039 RID: 57
			MissingField = 1504189790U,
			/// <summary>
			/// The authentication metadata document's URL found in the token does not have a valid Scheme name. Extracted URL: '{0}'
			/// </summary>
			// Token: 0x0400003A RID: 58
			MalformedUrlBadScheme = 3569083868U,
			/// <summary>
			/// The supplied token failed public key signature authentication.
			/// </summary>
			// Token: 0x0400003B RID: 59
			InvalidTokenSignatureException = 826933093U,
			/// <summary>
			/// The given token is invalid.
			/// </summary>
			// Token: 0x0400003C RID: 60
			InvalidToken = 3606802482U,
			/// <summary>
			/// The credentials contain an invalid '{0}' field.
			/// </summary>
			// Token: 0x0400003D RID: 61
			MalformedField = 2654541921U,
			/// <summary>
			/// The token version {0} does not match the expected version {1}.
			/// </summary>
			// Token: 0x0400003E RID: 62
			InvalidTokenVersion = 411469874U,
			/// <summary>
			/// The token contained {0} fields.  It is supposed to contain 3.
			/// </summary>
			// Token: 0x0400003F RID: 63
			InvalidTokenFieldCount = 1746620359U,
			/// <summary>
			/// No matching key was found for this token with thumbprint '{0}'.
			/// </summary>
			// Token: 0x04000040 RID: 64
			NoMatchingKey = 3100120053U,
			/// <summary>
			/// The token does not contain a version.
			/// </summary>
			// Token: 0x04000041 RID: 65
			MissingTokenVersion = 229815769U
		}
	}
}
