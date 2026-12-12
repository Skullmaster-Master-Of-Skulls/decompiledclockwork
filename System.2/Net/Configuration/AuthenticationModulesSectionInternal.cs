using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading;

namespace System.Net.Configuration
{
	// Token: 0x02000327 RID: 807
	internal sealed class AuthenticationModulesSectionInternal
	{
		// Token: 0x06001CE3 RID: 7395 RVA: 0x0008A55C File Offset: 0x0008875C
		internal AuthenticationModulesSectionInternal(AuthenticationModulesSection section)
		{
			if (section.AuthenticationModules.Count > 0)
			{
				this.authenticationModules = new List<Type>(section.AuthenticationModules.Count);
				foreach (object obj in section.AuthenticationModules)
				{
					AuthenticationModuleElement authenticationModuleElement = (AuthenticationModuleElement)obj;
					Type type = null;
					try
					{
						type = Type.GetType(authenticationModuleElement.Type, true, true);
						if (!typeof(IAuthenticationModule).IsAssignableFrom(type))
						{
							throw new InvalidCastException(SR.GetString("net_invalid_cast", new object[] { type.FullName, "IAuthenticationModule" }));
						}
					}
					catch (Exception ex)
					{
						if (NclUtilities.IsFatal(ex))
						{
							throw;
						}
						throw new ConfigurationErrorsException(SR.GetString("net_config_authenticationmodules"), ex);
					}
					this.authenticationModules.Add(type);
				}
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06001CE4 RID: 7396 RVA: 0x0008A660 File Offset: 0x00088860
		internal List<Type> AuthenticationModules
		{
			get
			{
				List<Type> list = this.authenticationModules;
				if (list == null)
				{
					list = new List<Type>(0);
				}
				return list;
			}
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06001CE5 RID: 7397 RVA: 0x0008A680 File Offset: 0x00088880
		internal static object ClassSyncObject
		{
			get
			{
				if (AuthenticationModulesSectionInternal.classSyncObject == null)
				{
					object obj = new object();
					Interlocked.CompareExchange(ref AuthenticationModulesSectionInternal.classSyncObject, obj, null);
				}
				return AuthenticationModulesSectionInternal.classSyncObject;
			}
		}

		// Token: 0x06001CE6 RID: 7398 RVA: 0x0008A6AC File Offset: 0x000888AC
		internal static AuthenticationModulesSectionInternal GetSection()
		{
			object obj = AuthenticationModulesSectionInternal.ClassSyncObject;
			AuthenticationModulesSectionInternal authenticationModulesSectionInternal;
			lock (obj)
			{
				AuthenticationModulesSection authenticationModulesSection = PrivilegedConfigurationManager.GetSection(ConfigurationStrings.AuthenticationModulesSectionPath) as AuthenticationModulesSection;
				if (authenticationModulesSection == null)
				{
					authenticationModulesSectionInternal = null;
				}
				else
				{
					authenticationModulesSectionInternal = new AuthenticationModulesSectionInternal(authenticationModulesSection);
				}
			}
			return authenticationModulesSectionInternal;
		}

		// Token: 0x04001BAD RID: 7085
		private List<Type> authenticationModules;

		// Token: 0x04001BAE RID: 7086
		private static object classSyncObject;
	}
}
