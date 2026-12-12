using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.Owin
{
	/// <summary>
	///   A strongly-typed resource class, for looking up localized strings, etc.
	/// </summary>
	// Token: 0x0200002B RID: 43
	[CompilerGenerated]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	internal class Resources
	{
		// Token: 0x06000145 RID: 325 RVA: 0x0000511A File Offset: 0x0000331A
		internal Resources()
		{
		}

		/// <summary>
		///   Returns the cached ResourceManager instance used by this class.
		/// </summary>
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00005124 File Offset: 0x00003324
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("Microsoft.Owin.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		/// <summary>
		///   Overrides the current thread's CurrentUICulture property for all
		///   resource lookups using this strongly typed resource class.
		/// </summary>
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00005163 File Offset: 0x00003363
		// (set) Token: 0x06000148 RID: 328 RVA: 0x0000516A File Offset: 0x0000336A
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resources.resourceCulture;
			}
			set
			{
				Resources.resourceCulture = value;
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Conversion delegate must take one parameter..
		/// </summary>
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00005172 File Offset: 0x00003372
		internal static string Exception_ConversionTakesOneParameter
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_ConversionTakesOneParameter", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The cookie key and options are larger than ChunksSize, leaving no room for data..
		/// </summary>
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00005188 File Offset: 0x00003388
		internal static string Exception_CookieLimitTooSmall
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_CookieLimitTooSmall", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The chunked cookie is incomplete. Only {0} of the expected {1} chunks were found, totaling {2} characters. A client size limit may have been exceeded..
		/// </summary>
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600014B RID: 331 RVA: 0x0000519E File Offset: 0x0000339E
		internal static string Exception_ImcompleteChunkedCookie
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_ImcompleteChunkedCookie", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The type '{0}' does not match any known middleware pattern..
		/// </summary>
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600014C RID: 332 RVA: 0x000051B4 File Offset: 0x000033B4
		internal static string Exception_MiddlewareNotSupported
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_MiddlewareNotSupported", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The OWIN key 'server.OnSendingHeaders' is not available for this request..
		/// </summary>
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600014D RID: 333 RVA: 0x000051CA File Offset: 0x000033CA
		internal static string Exception_MissingOnSendingHeaders
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_MissingOnSendingHeaders", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The class '{0}' does not have a constructor taking {1} arguments..
		/// </summary>
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600014E RID: 334 RVA: 0x000051E0 File Offset: 0x000033E0
		internal static string Exception_NoConstructorFound
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_NoConstructorFound", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to No conversion available between {0} and {1}..
		/// </summary>
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600014F RID: 335 RVA: 0x000051F6 File Offset: 0x000033F6
		internal static string Exception_NoConversionExists
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_NoConversionExists", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The path must not end with a '/'.
		/// </summary>
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000150 RID: 336 RVA: 0x0000520C File Offset: 0x0000340C
		internal static string Exception_PathMustNotEndWithSlash
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_PathMustNotEndWithSlash", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The path must start with a '/' followed by one or more characters..
		/// </summary>
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00005222 File Offset: 0x00003422
		internal static string Exception_PathMustStartWithSlash
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_PathMustStartWithSlash", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The path is required.
		/// </summary>
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00005238 File Offset: 0x00003438
		internal static string Exception_PathRequired
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_PathRequired", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The query string must start with a '?' unless null or empty..
		/// </summary>
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000153 RID: 339 RVA: 0x0000524E File Offset: 0x0000344E
		internal static string Exception_QueryStringMustStartWithDelimiter
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_QueryStringMustStartWithDelimiter", Resources.resourceCulture);
			}
		}

		// Token: 0x04000086 RID: 134
		private static ResourceManager resourceMan;

		// Token: 0x04000087 RID: 135
		private static CultureInfo resourceCulture;
	}
}
