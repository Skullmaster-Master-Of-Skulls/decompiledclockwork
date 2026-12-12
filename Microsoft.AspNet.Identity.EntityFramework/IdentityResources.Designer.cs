using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.AspNet.Identity.EntityFramework
{
	/// <summary>
	///   A strongly-typed resource class, for looking up localized strings, etc.
	/// </summary>
	// Token: 0x0200000D RID: 13
	[DebuggerNonUserCode]
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	internal class IdentityResources
	{
		// Token: 0x0600007D RID: 125 RVA: 0x00007238 File Offset: 0x00005438
		internal IdentityResources()
		{
		}

		/// <summary>
		///   Returns the cached ResourceManager instance used by this class.
		/// </summary>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00007240 File Offset: 0x00005440
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(IdentityResources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("Microsoft.AspNet.Identity.EntityFramework.IdentityResources", typeof(IdentityResources).Assembly);
					IdentityResources.resourceMan = resourceManager;
				}
				return IdentityResources.resourceMan;
			}
		}

		/// <summary>
		///   Overrides the current thread's CurrentUICulture property for all
		///   resource lookups using this strongly typed resource class.
		/// </summary>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600007F RID: 127 RVA: 0x0000727F File Offset: 0x0000547F
		// (set) Token: 0x06000080 RID: 128 RVA: 0x00007286 File Offset: 0x00005486
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return IdentityResources.resourceCulture;
			}
			set
			{
				IdentityResources.resourceCulture = value;
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Database Validation failed..
		/// </summary>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000081 RID: 129 RVA: 0x0000728E File Offset: 0x0000548E
		internal static string DbValidationFailed
		{
			get
			{
				return IdentityResources.ResourceManager.GetString("DbValidationFailed", IdentityResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Email {0} is already taken..
		/// </summary>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000082 RID: 130 RVA: 0x000072A4 File Offset: 0x000054A4
		internal static string DuplicateEmail
		{
			get
			{
				return IdentityResources.ResourceManager.GetString("DuplicateEmail", IdentityResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to User name {0} is already taken..
		/// </summary>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000083 RID: 131 RVA: 0x000072BA File Offset: 0x000054BA
		internal static string DuplicateUserName
		{
			get
			{
				return IdentityResources.ResourceManager.GetString("DuplicateUserName", IdentityResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Entity Type {0} failed validation..
		/// </summary>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000072D0 File Offset: 0x000054D0
		internal static string EntityFailedValidation
		{
			get
			{
				return IdentityResources.ResourceManager.GetString("EntityFailedValidation", IdentityResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to A user with that external login already exists..
		/// </summary>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000085 RID: 133 RVA: 0x000072E6 File Offset: 0x000054E6
		internal static string ExternalLoginExists
		{
			get
			{
				return IdentityResources.ResourceManager.GetString("ExternalLoginExists", IdentityResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The model backing the 'ApplicationDbContext' context has changed since the database was created. This could have happened because the model used by ASP.NET Identity Framework has changed or the model being used in your application has changed. To resolve this issue, you need to update your database. Consider using Code First Migrations to update the database (http://go.microsoft.com/fwlink/?LinkId=301867).  Before you update your database using Code First Migrations, please disable the schema consistency ch [rest of string was truncated]";.
		/// </summary>
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000086 RID: 134 RVA: 0x000072FC File Offset: 0x000054FC
		internal static string IdentityV1SchemaError
		{
			get
			{
				return IdentityResources.ResourceManager.GetString("IdentityV1SchemaError", IdentityResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Incorrect type, expected type of {0}..
		/// </summary>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00007312 File Offset: 0x00005512
		internal static string IncorrectType
		{
			get
			{
				return IdentityResources.ResourceManager.GetString("IncorrectType", IdentityResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to {0} cannot be null or empty..
		/// </summary>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00007328 File Offset: 0x00005528
		internal static string PropertyCannotBeEmpty
		{
			get
			{
				return IdentityResources.ResourceManager.GetString("PropertyCannotBeEmpty", IdentityResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Role {0} already exists..
		/// </summary>
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000089 RID: 137 RVA: 0x0000733E File Offset: 0x0000553E
		internal static string RoleAlreadyExists
		{
			get
			{
				return IdentityResources.ResourceManager.GetString("RoleAlreadyExists", IdentityResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Role is not empty..
		/// </summary>
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00007354 File Offset: 0x00005554
		internal static string RoleIsNotEmpty
		{
			get
			{
				return IdentityResources.ResourceManager.GetString("RoleIsNotEmpty", IdentityResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Role {0} does not exist..
		/// </summary>
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600008B RID: 139 RVA: 0x0000736A File Offset: 0x0000556A
		internal static string RoleNotFound
		{
			get
			{
				return IdentityResources.ResourceManager.GetString("RoleNotFound", IdentityResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to User already in role..
		/// </summary>
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00007380 File Offset: 0x00005580
		internal static string UserAlreadyInRole
		{
			get
			{
				return IdentityResources.ResourceManager.GetString("UserAlreadyInRole", IdentityResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The UserId cannot be found..
		/// </summary>
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00007396 File Offset: 0x00005596
		internal static string UserIdNotFound
		{
			get
			{
				return IdentityResources.ResourceManager.GetString("UserIdNotFound", IdentityResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to UserLogin already exists for loginProvider: {0} with providerKey: {1}.
		/// </summary>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600008E RID: 142 RVA: 0x000073AC File Offset: 0x000055AC
		internal static string UserLoginAlreadyExists
		{
			get
			{
				return IdentityResources.ResourceManager.GetString("UserLoginAlreadyExists", IdentityResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to User {0} does not exist..
		/// </summary>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600008F RID: 143 RVA: 0x000073C2 File Offset: 0x000055C2
		internal static string UserNameNotFound
		{
			get
			{
				return IdentityResources.ResourceManager.GetString("UserNameNotFound", IdentityResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to User is not in role..
		/// </summary>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000090 RID: 144 RVA: 0x000073D8 File Offset: 0x000055D8
		internal static string UserNotInRole
		{
			get
			{
				return IdentityResources.ResourceManager.GetString("UserNotInRole", IdentityResources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Value cannot be null or empty..
		/// </summary>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000091 RID: 145 RVA: 0x000073EE File Offset: 0x000055EE
		internal static string ValueCannotBeNullOrEmpty
		{
			get
			{
				return IdentityResources.ResourceManager.GetString("ValueCannotBeNullOrEmpty", IdentityResources.resourceCulture);
			}
		}

		// Token: 0x0400001A RID: 26
		private static ResourceManager resourceMan;

		// Token: 0x0400001B RID: 27
		private static CultureInfo resourceCulture;
	}
}
