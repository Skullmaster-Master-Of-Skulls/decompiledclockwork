using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.Owin.Host.SystemWeb
{
	/// <summary>
	///   A strongly-typed resource class, for looking up localized strings, etc.
	/// </summary>
	// Token: 0x02000032 RID: 50
	[CompilerGenerated]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	internal class Resources
	{
		// Token: 0x06000213 RID: 531 RVA: 0x0000BF20 File Offset: 0x0000A120
		internal Resources()
		{
		}

		/// <summary>
		///   Returns the cached ResourceManager instance used by this class.
		/// </summary>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000214 RID: 532 RVA: 0x0000BF28 File Offset: 0x0000A128
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("Microsoft.Owin.Host.SystemWeb.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		/// <summary>
		///   Overrides the current thread's CurrentUICulture property for all
		///   resource lookups using this strongly typed resource class.
		/// </summary>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000215 RID: 533 RVA: 0x0000BF67 File Offset: 0x0000A167
		// (set) Token: 0x06000216 RID: 534 RVA: 0x0000BF6E File Offset: 0x0000A16E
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
		///   Looks up a localized string similar to The following errors occurred while attempting to load the app..
		/// </summary>
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000217 RID: 535 RVA: 0x0000BF76 File Offset: 0x0000A176
		internal static string Exception_AppLoderFailure
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_AppLoderFailure", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Cannot register for 'OnSendingHeaders' event after response headers have been sent..
		/// </summary>
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000218 RID: 536 RVA: 0x0000BF8C File Offset: 0x0000A18C
		internal static string Exception_CannotRegisterAfterHeadersSent
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_CannotRegisterAfterHeadersSent", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The cookie key and options are larger than ChunksSize, leaving no room for data..
		/// </summary>
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000219 RID: 537 RVA: 0x0000BFA2 File Offset: 0x0000A1A2
		internal static string Exception_CookieLimitTooSmall
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_CookieLimitTooSmall", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The key '{0}' is already present in the dictionary..
		/// </summary>
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600021A RID: 538 RVA: 0x0000BFB8 File Offset: 0x0000A1B8
		internal static string Exception_DuplicateKey
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_DuplicateKey", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to To disable OWIN startup discovery, add the appSetting owin:AutomaticAppStartup with a value of "false" in your web.config..
		/// </summary>
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600021B RID: 539 RVA: 0x0000BFCE File Offset: 0x0000A1CE
		internal static string Exception_HowToDisableAutoAppStartup
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_HowToDisableAutoAppStartup", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to To specify the OWIN startup Assembly, Class, or Method, add the appSetting owin:AppStartup with the fully qualified startup class or configuration method name in your web.config..
		/// </summary>
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600021C RID: 540 RVA: 0x0000BFE4 File Offset: 0x0000A1E4
		internal static string Exception_HowToSpecifyAppStartup
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_HowToSpecifyAppStartup", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The chunked cookie is incomplete. Only {0} of the expected {1} chunks were found, totaling {2} characters. A client size limit may have been exceeded..
		/// </summary>
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600021D RID: 541 RVA: 0x0000BFFA File Offset: 0x0000A1FA
		internal static string Exception_ImcompleteChunkedCookie
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_ImcompleteChunkedCookie", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The given stage '{0}' is not supported..
		/// </summary>
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600021E RID: 542 RVA: 0x0000C010 File Offset: 0x0000A210
		internal static string Exception_UnsupportedPipelineStage
		{
			get
			{
				return Resources.ResourceManager.GetString("Exception_UnsupportedPipelineStage", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to No owin.Environment item was found in the context..
		/// </summary>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600021F RID: 543 RVA: 0x0000C026 File Offset: 0x0000A226
		internal static string HttpContext_OwinEnvironmentNotFound
		{
			get
			{
				return Resources.ResourceManager.GetString("HttpContext_OwinEnvironmentNotFound", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to An exception was thrown while trying to load the client certificate:.
		/// </summary>
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000220 RID: 544 RVA: 0x0000C03C File Offset: 0x0000A23C
		internal static string Trace_ClientCertException
		{
			get
			{
				return Resources.ResourceManager.GetString("Trace_ClientCertException", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The OWIN entry point threw an exception:.
		/// </summary>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000C052 File Offset: 0x0000A252
		internal static string Trace_EntryPointException
		{
			get
			{
				return Resources.ResourceManager.GetString("Trace_EntryPointException", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The IAsyncResult callback for OwinCallHandler threw an exception:.
		/// </summary>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000222 RID: 546 RVA: 0x0000C068 File Offset: 0x0000A268
		internal static string Trace_OwinCallContextCallbackException
		{
			get
			{
				return Resources.ResourceManager.GetString("Trace_OwinCallContextCallbackException", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Failed to register the OWIN module:.
		/// </summary>
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0000C07E File Offset: 0x0000A27E
		internal static string Trace_RegisterModuleException
		{
			get
			{
				return Resources.ResourceManager.GetString("Trace_RegisterModuleException", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The application threw one or more exceptions when notified of a client disconnect:.
		/// </summary>
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000224 RID: 548 RVA: 0x0000C094 File Offset: 0x0000A294
		internal static string Trace_RequestDisconnectCallbackExceptions
		{
			get
			{
				return Resources.ResourceManager.GetString("Trace_RequestDisconnectCallbackExceptions", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Shutdown detection setup failed:.
		/// </summary>
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000225 RID: 549 RVA: 0x0000C0AA File Offset: 0x0000A2AA
		internal static string Trace_ShutdownDetectionSetupException
		{
			get
			{
				return Resources.ResourceManager.GetString("Trace_ShutdownDetectionSetupException", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to One or more exceptions were thrown during app pool shutdown:.
		/// </summary>
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000226 RID: 550 RVA: 0x0000C0C0 File Offset: 0x0000A2C0
		internal static string Trace_ShutdownException
		{
			get
			{
				return Resources.ResourceManager.GetString("Trace_ShutdownException", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to An exception was thrown from a timer callback:.
		/// </summary>
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000227 RID: 551 RVA: 0x0000C0D6 File Offset: 0x0000A2D6
		internal static string Trace_TimerCallbackException
		{
			get
			{
				return Resources.ResourceManager.GetString("Trace_TimerCallbackException", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to An exception was thrown while processing the WebSocket:.
		/// </summary>
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000228 RID: 552 RVA: 0x0000C0EC File Offset: 0x0000A2EC
		internal static string Trace_WebSocketException
		{
			get
			{
				return Resources.ResourceManager.GetString("Trace_WebSocketException", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Support for WebSockets has been detected..
		/// </summary>
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000229 RID: 553 RVA: 0x0000C102 File Offset: 0x0000A302
		internal static string Trace_WebSocketsSupportDetected
		{
			get
			{
				return Resources.ResourceManager.GetString("Trace_WebSocketsSupportDetected", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to No support for WebSockets has been detected..
		/// </summary>
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600022A RID: 554 RVA: 0x0000C118 File Offset: 0x0000A318
		internal static string Trace_WebSocketsSupportNotDetected
		{
			get
			{
				return Resources.ResourceManager.GetString("Trace_WebSocketsSupportNotDetected", Resources.resourceCulture);
			}
		}

		// Token: 0x040000DB RID: 219
		private static ResourceManager resourceMan;

		// Token: 0x040000DC RID: 220
		private static CultureInfo resourceCulture;
	}
}
