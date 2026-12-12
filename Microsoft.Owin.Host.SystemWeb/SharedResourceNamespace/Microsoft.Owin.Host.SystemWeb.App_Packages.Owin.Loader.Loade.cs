using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace SharedResourceNamespace
{
	/// <summary>
	///   A strongly-typed resource class, for looking up localized strings, etc.
	/// </summary>
	// Token: 0x02000006 RID: 6
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[CompilerGenerated]
	[DebuggerNonUserCode]
	internal class LoaderResources
	{
		// Token: 0x0600001D RID: 29 RVA: 0x00003209 File Offset: 0x00001409
		internal LoaderResources()
		{
		}

		/// <summary>
		///   Returns the cached ResourceManager instance used by this class.
		/// </summary>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00003214 File Offset: 0x00001414
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(LoaderResources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("Microsoft.Owin.Host.SystemWeb.App_Packages.Owin.Loader.LoaderResources", typeof(LoaderResources).Assembly);
					LoaderResources.resourceMan = resourceManager;
				}
				return LoaderResources.resourceMan;
			}
		}

		/// <summary>
		///   Overrides the current thread's CurrentUICulture property for all
		///   resource lookups using this strongly typed resource class.
		/// </summary>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00003253 File Offset: 0x00001453
		// (set) Token: 0x06000020 RID: 32 RVA: 0x0000325A File Offset: 0x0000145A
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return LoaderResources.resourceCulture;
			}
			set
			{
				LoaderResources.resourceCulture = value;
			}
		}

		/// <summary>
		///   Looks up a localized string similar to For the app startup parameter value '{0}', the assembly '{1}' was not found..
		/// </summary>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00003262 File Offset: 0x00001462
		internal static string AssemblyNotFound
		{
			get
			{
				return LoaderResources.ResourceManager.GetString("AssemblyNotFound", LoaderResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to For the app startup parameter value '{0}', the class '{1}' was not found in assembly '{2}'..
		/// </summary>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00003278 File Offset: 0x00001478
		internal static string ClassNotFoundInAssembly
		{
			get
			{
				return LoaderResources.ResourceManager.GetString("ClassNotFoundInAssembly", LoaderResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The OwinStartup attribute discovered in assembly '{0}' referencing startup type '{1}' conflicts with the attribute in assembly '{2}' referencing startup type '{3}' because they have the same FriendlyName '{4}'. Remove or rename one of the attributes, or reference the desired type directly..
		/// </summary>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000023 RID: 35 RVA: 0x0000328E File Offset: 0x0000148E
		internal static string Exception_AttributeNameConflict
		{
			get
			{
				return LoaderResources.ResourceManager.GetString("Exception_AttributeNameConflict", LoaderResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The discovered startup type '{0}' conflicts with the type '{1}'. Remove or rename one of the types, or reference the desired type directly..
		/// </summary>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000032A4 File Offset: 0x000014A4
		internal static string Exception_StartupTypeConflict
		{
			get
			{
				return LoaderResources.ResourceManager.GetString("Exception_StartupTypeConflict", LoaderResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The OwinStartupAttribute.FriendlyName value '{0}' does not match the given value '{1}' in Assembly '{2}'..
		/// </summary>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000032BA File Offset: 0x000014BA
		internal static string FriendlyNameMismatch
		{
			get
			{
				return LoaderResources.ResourceManager.GetString("FriendlyNameMismatch", LoaderResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to No '{0}' method was found in class '{1}'..
		/// </summary>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000032D0 File Offset: 0x000014D0
		internal static string MethodNotFoundInClass
		{
			get
			{
				return LoaderResources.ResourceManager.GetString("MethodNotFoundInClass", LoaderResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to No assembly found containing a Startup or [AssemblyName].Startup class..
		/// </summary>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000027 RID: 39 RVA: 0x000032E6 File Offset: 0x000014E6
		internal static string NoAssemblyWithStartupClass
		{
			get
			{
				return LoaderResources.ResourceManager.GetString("NoAssemblyWithStartupClass", LoaderResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to No assembly found containing an OwinStartupAttribute..
		/// </summary>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000032FC File Offset: 0x000014FC
		internal static string NoOwinStartupAttribute
		{
			get
			{
				return LoaderResources.ResourceManager.GetString("NoOwinStartupAttribute", LoaderResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The OwinStartupAttribute.StartupType value is empty in Assembly '{0}'..
		/// </summary>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00003312 File Offset: 0x00001512
		internal static string StartupTypePropertyEmpty
		{
			get
			{
				return LoaderResources.ResourceManager.GetString("StartupTypePropertyEmpty", LoaderResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The type '{0}' referenced from assembly '{1}' does not define a property 'StartupType' of type 'Type'..
		/// </summary>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00003328 File Offset: 0x00001528
		internal static string StartupTypePropertyMissing
		{
			get
			{
				return LoaderResources.ResourceManager.GetString("StartupTypePropertyMissing", LoaderResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The given type or method '{0}' was not found. Try specifying the Assembly..
		/// </summary>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600002B RID: 43 RVA: 0x0000333E File Offset: 0x0000153E
		internal static string TypeOrMethodNotFound
		{
			get
			{
				return LoaderResources.ResourceManager.GetString("TypeOrMethodNotFound", LoaderResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The '{0}' method on class '{1}' does not have the expected signature 'void {0}(IAppBuilder)'..
		/// </summary>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00003354 File Offset: 0x00001554
		internal static string UnexpectedMethodSignature
		{
			get
			{
				return LoaderResources.ResourceManager.GetString("UnexpectedMethodSignature", LoaderResources.resourceCulture);
			}
		}

		// Token: 0x04000010 RID: 16
		private static ResourceManager resourceMan;

		// Token: 0x04000011 RID: 17
		private static CultureInfo resourceCulture;
	}
}
