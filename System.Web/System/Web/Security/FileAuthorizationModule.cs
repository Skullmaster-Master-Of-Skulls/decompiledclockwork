using System;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web.Caching;
using System.Web.Configuration;
using System.Web.Management;
using System.Web.Util;

namespace System.Web.Security
{
	/// <summary>Verifies that the user has permission to access the file requested. This class cannot be inherited.</summary>
	// Token: 0x020005D9 RID: 1497
	public sealed class FileAuthorizationModule : IHttpModule
	{
		/// <summary>Creates an instance of the <see cref="T:System.Web.Security.FileAuthorizationModule" /> class.</summary>
		// Token: 0x06004BA2 RID: 19362 RVA: 0x000030B5 File Offset: 0x000012B5
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		public FileAuthorizationModule()
		{
		}

		/// <summary>Determines whether the user has access to the requested file.</summary>
		/// <param name="virtualPath">The virtual path to the file.</param>
		/// <param name="token">A Windows access token representing the user.</param>
		/// <param name="verb">The HTTP verb used to make the request.</param>
		/// <returns>
		///     <see langword="true" /> if the current Windows user represented by <paramref name="token" /> has access to the file using the specified HTTP verb or if the <see cref="T:System.Web.Security.FileAuthorizationModule" /> module is not defined in the application's configuration file; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="virtualPath" /> is <see langword="null" />.-or-
		///         <paramref name="token" /> is <see cref="F:System.IntPtr.Zero" />.-or-
		///         <paramref name="verb" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="virtualPath" /> is not in the application directory structure of the Web application.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The file specified by <paramref name="virtualPath" /> does not exist.</exception>
		// Token: 0x06004BA3 RID: 19363 RVA: 0x00101644 File Offset: 0x000FF844
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		public static bool CheckFileAccessForUser(string virtualPath, IntPtr token, string verb)
		{
			if (virtualPath == null)
			{
				throw new ArgumentNullException("virtualPath");
			}
			if (token == IntPtr.Zero)
			{
				throw new ArgumentNullException("token");
			}
			if (verb == null)
			{
				throw new ArgumentNullException("verb");
			}
			VirtualPath virtualPath2 = VirtualPath.Create(virtualPath);
			if (!virtualPath2.IsWithinAppRoot)
			{
				throw new ArgumentException(SR.GetString("Virtual_path_outside_application_not_supported"), "virtualPath");
			}
			if (!FileAuthorizationModule.s_EnabledDetermined)
			{
				if (HttpRuntime.UseIntegratedPipeline)
				{
					FileAuthorizationModule.s_Enabled = true;
				}
				else
				{
					HttpModulesSection httpModules = RuntimeConfig.GetConfig().HttpModules;
					int count = httpModules.Modules.Count;
					for (int i = 0; i < count; i++)
					{
						HttpModuleAction httpModuleAction = httpModules.Modules[i];
						if (Type.GetType(httpModuleAction.Type, false) == typeof(FileAuthorizationModule))
						{
							FileAuthorizationModule.s_Enabled = true;
							break;
						}
					}
				}
				FileAuthorizationModule.s_EnabledDetermined = true;
			}
			if (!FileAuthorizationModule.s_Enabled)
			{
				return true;
			}
			bool flag;
			FileSecurityDescriptorWrapper fileSecurityDescriptorWrapper = FileAuthorizationModule.GetFileSecurityDescriptorWrapper(virtualPath2.MapPath(), out flag);
			int num = 3;
			if (verb == "GET" || verb == "POST" || verb == "HEAD" || verb == "OPTIONS")
			{
				num = 1;
			}
			bool flag2 = fileSecurityDescriptorWrapper.IsAccessAllowed(token, num);
			if (flag)
			{
				fileSecurityDescriptorWrapper.FreeSecurityDescriptor();
			}
			return flag2;
		}

		/// <summary>Initializes the <see cref="T:System.Web.Security.FileAuthorizationModule" /> object.</summary>
		/// <param name="app">The current <see cref="T:System.Web.HttpApplication" /> instance. </param>
		// Token: 0x06004BA4 RID: 19364 RVA: 0x0010178A File Offset: 0x000FF98A
		public void Init(HttpApplication app)
		{
			app.AuthorizeRequest += this.OnEnter;
		}

		/// <summary>Releases all resources, other than memory, used by the <see cref="T:System.Web.Security.FileAuthorizationModule" />.</summary>
		// Token: 0x06004BA5 RID: 19365 RVA: 0x00006164 File Offset: 0x00004364
		public void Dispose()
		{
		}

		// Token: 0x06004BA6 RID: 19366 RVA: 0x001017A0 File Offset: 0x000FF9A0
		private void OnEnter(object source, EventArgs eventArgs)
		{
			if (HttpRuntime.IsOnUNCShareInternal)
			{
				return;
			}
			HttpApplication httpApplication = (HttpApplication)source;
			HttpContext context = httpApplication.Context;
			if (!FileAuthorizationModule.IsUserAllowedToFile(context, null))
			{
				context.Response.SetStatusCode(401, 3);
				this.WriteErrorMessage(context);
				httpApplication.CompleteRequest();
			}
		}

		// Token: 0x06004BA7 RID: 19367 RVA: 0x001017EA File Offset: 0x000FF9EA
		internal static bool IsWindowsIdentity(HttpContext context)
		{
			return context.User != null && context.User.Identity != null && context.User.Identity is WindowsIdentity;
		}

		// Token: 0x06004BA8 RID: 19368 RVA: 0x00101818 File Offset: 0x000FFA18
		private static bool IsUserAllowedToFile(HttpContext context, string fileName)
		{
			if (!FileAuthorizationModule.IsWindowsIdentity(context))
			{
				return true;
			}
			if (fileName == null)
			{
				fileName = context.Request.PhysicalPathInternal;
			}
			bool flag = context.User == null || !context.User.Identity.IsAuthenticated;
			CachedPathData cachedPathData = null;
			int num = 3;
			HttpVerb httpVerb = context.Request.HttpVerb;
			if (httpVerb == HttpVerb.GET || httpVerb == HttpVerb.POST || httpVerb == HttpVerb.HEAD || context.Request.HttpMethod == "OPTIONS")
			{
				num = 1;
				if (!CachedPathData.DoNotCacheUrlMetadata)
				{
					cachedPathData = context.GetConfigurationPathData();
					if (!StringUtil.EqualsIgnoreCase(fileName, cachedPathData.PhysicalPath))
					{
						cachedPathData = null;
					}
					else
					{
						if (cachedPathData.AnonymousAccessAllowed)
						{
							return true;
						}
						if (cachedPathData.AnonymousAccessChecked && flag)
						{
							return cachedPathData.AnonymousAccessAllowed;
						}
					}
				}
			}
			bool flag2;
			FileSecurityDescriptorWrapper fileSecurityDescriptorWrapper = FileAuthorizationModule.GetFileSecurityDescriptorWrapper(fileName, out flag2);
			bool flag3;
			if (num == 1)
			{
				if (fileSecurityDescriptorWrapper._AnonymousAccessChecked && flag)
				{
					flag3 = fileSecurityDescriptorWrapper._AnonymousAccess;
				}
				else
				{
					flag3 = fileSecurityDescriptorWrapper.IsAccessAllowed(context.WorkerRequest.GetUserToken(), num);
				}
				if (!fileSecurityDescriptorWrapper._AnonymousAccessChecked && flag)
				{
					fileSecurityDescriptorWrapper._AnonymousAccess = flag3;
					fileSecurityDescriptorWrapper._AnonymousAccessChecked = true;
				}
				if (cachedPathData != null && cachedPathData.Exists && fileSecurityDescriptorWrapper._AnonymousAccessChecked)
				{
					cachedPathData.AnonymousAccessAllowed = fileSecurityDescriptorWrapper._AnonymousAccess;
					cachedPathData.AnonymousAccessChecked = true;
				}
			}
			else
			{
				flag3 = fileSecurityDescriptorWrapper.IsAccessAllowed(context.WorkerRequest.GetUserToken(), num);
			}
			if (flag2)
			{
				fileSecurityDescriptorWrapper.FreeSecurityDescriptor();
			}
			if (flag3)
			{
				WebBaseEvent.RaiseSystemEvent(null, 4004);
			}
			else if (!flag)
			{
				WebBaseEvent.RaiseSystemEvent(null, 4008);
			}
			return flag3;
		}

		// Token: 0x06004BA9 RID: 19369 RVA: 0x00101994 File Offset: 0x000FFB94
		private static FileSecurityDescriptorWrapper GetFileSecurityDescriptorWrapper(string fileName, out bool freeDescriptor)
		{
			if (CachedPathData.DoNotCacheUrlMetadata)
			{
				freeDescriptor = true;
				return new FileSecurityDescriptorWrapper(fileName);
			}
			freeDescriptor = false;
			string text = "h" + fileName;
			FileSecurityDescriptorWrapper fileSecurityDescriptorWrapper = HttpRuntime.Cache.InternalCache.Get(text) as FileSecurityDescriptorWrapper;
			if (fileSecurityDescriptorWrapper == null)
			{
				fileSecurityDescriptorWrapper = new FileSecurityDescriptorWrapper(fileName);
				string cacheDependencyPath = fileSecurityDescriptorWrapper.GetCacheDependencyPath();
				if (cacheDependencyPath != null)
				{
					try
					{
						CacheDependency cacheDependency = new CacheDependency(0, cacheDependencyPath);
						TimeSpan urlMetadataSlidingExpiration = CachedPathData.UrlMetadataSlidingExpiration;
						HttpRuntime.Cache.InternalCache.Insert(text, fileSecurityDescriptorWrapper, new CacheInsertOptions
						{
							Dependencies = cacheDependency,
							SlidingExpiration = urlMetadataSlidingExpiration,
							OnRemovedCallback = new CacheItemRemovedCallback(fileSecurityDescriptorWrapper.OnCacheItemRemoved)
						});
					}
					catch (Exception ex)
					{
						freeDescriptor = true;
					}
				}
			}
			return fileSecurityDescriptorWrapper;
		}

		// Token: 0x06004BAA RID: 19370 RVA: 0x00101A4C File Offset: 0x000FFC4C
		private void WriteErrorMessage(HttpContext context)
		{
			if (!context.IsCustomErrorEnabled)
			{
				context.Response.Write(new FileAccessFailedErrorFormatter(context.Request.PhysicalPathInternal).GetErrorMessage(context, false));
			}
			else
			{
				context.Response.Write(new FileAccessFailedErrorFormatter(null).GetErrorMessage(context, true));
			}
			context.Response.GenerateResponseHeadersForHandler();
		}

		// Token: 0x06004BAB RID: 19371 RVA: 0x00101AA8 File Offset: 0x000FFCA8
		internal static bool RequestRequiresAuthorization(HttpContext context)
		{
			if (!FileAuthorizationModule.IsWindowsIdentity(context))
			{
				return false;
			}
			string text = "h" + context.Request.PhysicalPathInternal;
			object obj = HttpRuntime.Cache.InternalCache.Get(text);
			if (obj == null || !(obj is FileSecurityDescriptorWrapper))
			{
				return true;
			}
			FileSecurityDescriptorWrapper fileSecurityDescriptorWrapper = (FileSecurityDescriptorWrapper)obj;
			return !fileSecurityDescriptorWrapper._AnonymousAccessChecked || !fileSecurityDescriptorWrapper._AnonymousAccess;
		}

		// Token: 0x06004BAC RID: 19372 RVA: 0x00101B0D File Offset: 0x000FFD0D
		internal static bool IsUserAllowedToPath(HttpContext context, VirtualPath virtualPath)
		{
			return FileAuthorizationModule.IsUserAllowedToFile(context, virtualPath.MapPath());
		}

		// Token: 0x040028C2 RID: 10434
		private static bool s_EnabledDetermined;

		// Token: 0x040028C3 RID: 10435
		private static bool s_Enabled;
	}
}
