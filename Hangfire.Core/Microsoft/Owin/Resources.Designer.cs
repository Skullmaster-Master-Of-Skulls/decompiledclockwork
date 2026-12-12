using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.Owin
{
	// Token: 0x02000158 RID: 344
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal class Resources
	{
		// Token: 0x0600098A RID: 2442 RVA: 0x0001EF60 File Offset: 0x0001D160
		internal Resources()
		{
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x0600098B RID: 2443 RVA: 0x0001EF68 File Offset: 0x0001D168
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

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x0001EFB0 File Offset: 0x0001D1B0
		// (set) Token: 0x0600098D RID: 2445 RVA: 0x0001EFB8 File Offset: 0x0001D1B8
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

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x0600098E RID: 2446 RVA: 0x0001EFC0 File Offset: 0x0001D1C0
		internal static string Exception_ConversionTakesOneParameter
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_ConversionTakesOneParameter", Resources.resourceCulture);
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x0600098F RID: 2447 RVA: 0x0001EFD8 File Offset: 0x0001D1D8
		internal static string Exception_CookieLimitTooSmall
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_CookieLimitTooSmall", Resources.resourceCulture);
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x0001EFF0 File Offset: 0x0001D1F0
		internal static string Exception_ImcompleteChunkedCookie
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_ImcompleteChunkedCookie", Resources.resourceCulture);
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000991 RID: 2449 RVA: 0x0001F008 File Offset: 0x0001D208
		internal static string Exception_MiddlewareNotSupported
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_MiddlewareNotSupported", Resources.resourceCulture);
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x0001F020 File Offset: 0x0001D220
		internal static string Exception_MissingOnSendingHeaders
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_MissingOnSendingHeaders", Resources.resourceCulture);
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000993 RID: 2451 RVA: 0x0001F038 File Offset: 0x0001D238
		internal static string Exception_NoConstructorFound
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_NoConstructorFound", Resources.resourceCulture);
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000994 RID: 2452 RVA: 0x0001F050 File Offset: 0x0001D250
		internal static string Exception_NoConversionExists
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_NoConversionExists", Resources.resourceCulture);
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000995 RID: 2453 RVA: 0x0001F068 File Offset: 0x0001D268
		internal static string Exception_PathMustNotEndWithSlash
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_PathMustNotEndWithSlash", Resources.resourceCulture);
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000996 RID: 2454 RVA: 0x0001F080 File Offset: 0x0001D280
		internal static string Exception_PathMustStartWithSlash
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_PathMustStartWithSlash", Resources.resourceCulture);
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000997 RID: 2455 RVA: 0x0001F098 File Offset: 0x0001D298
		internal static string Exception_PathRequired
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_PathRequired", Resources.resourceCulture);
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000998 RID: 2456 RVA: 0x0001F0B0 File Offset: 0x0001D2B0
		internal static string Exception_QueryStringMustStartWithDelimiter
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_QueryStringMustStartWithDelimiter", Resources.resourceCulture);
			}
		}

		// Token: 0x040002FB RID: 763
		private static ResourceManager resourceMan;

		// Token: 0x040002FC RID: 764
		private static CultureInfo resourceCulture;
	}
}
