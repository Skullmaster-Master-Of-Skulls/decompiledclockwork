using System;
using System.Globalization;
using System.Reflection;
using System.Web.Hosting;

namespace System.Web.Administration
{
	// Token: 0x020001B4 RID: 436
	[Serializable]
	internal sealed class WebAdminConfigurationHelper : MarshalByRefObject, IRegisteredObject
	{
		// Token: 0x0600167B RID: 5755 RVA: 0x00047478 File Offset: 0x00045678
		public WebAdminConfigurationHelper()
		{
			HostingEnvironment.RegisterObject(this);
		}

		// Token: 0x0600167C RID: 5756 RVA: 0x0000298D File Offset: 0x00000B8D
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x0600167D RID: 5757 RVA: 0x00047486 File Offset: 0x00045686
		public VirtualDirectory GetVirtualDirectory(string path)
		{
			if (HttpRuntime.NamedPermissionSet != null)
			{
				HttpRuntime.NamedPermissionSet.PermitOnly();
			}
			return HostingEnvironment.VirtualPathProvider.GetDirectory(path);
		}

		// Token: 0x0600167E RID: 5758 RVA: 0x000474A4 File Offset: 0x000456A4
		public object CallMembershipProviderMethod(string methodName, object[] parameters, Type[] paramTypes)
		{
			Type type = typeof(HttpContext).Assembly.GetType("System.Web.Security.Membership");
			object obj = null;
			BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
			MethodInfo methodInfo;
			if (paramTypes != null)
			{
				methodInfo = type.GetMethod(methodName, bindingFlags, null, paramTypes, null);
			}
			else
			{
				methodInfo = type.GetMethod(methodName, bindingFlags);
			}
			if (methodInfo != null)
			{
				if (HttpRuntime.NamedPermissionSet != null)
				{
					HttpRuntime.NamedPermissionSet.PermitOnly();
				}
				obj = methodInfo.Invoke(null, parameters);
			}
			object[] array = new object[parameters.Length + 1];
			array[0] = obj;
			int num = 1;
			for (int i = 0; i < parameters.Length; i++)
			{
				array[num++] = parameters[i];
			}
			return array;
		}

		// Token: 0x0600167F RID: 5759 RVA: 0x00047548 File Offset: 0x00045748
		public object GetMembershipProviderProperty(string propertyName)
		{
			Type type = typeof(HttpContext).Assembly.GetType("System.Web.Security.Membership");
			BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetProperty;
			if (HttpRuntime.NamedPermissionSet != null)
			{
				HttpRuntime.NamedPermissionSet.PermitOnly();
			}
			return type.InvokeMember(propertyName, bindingFlags, null, null, null, CultureInfo.InvariantCulture);
		}

		// Token: 0x06001680 RID: 5760 RVA: 0x0004759C File Offset: 0x0004579C
		public object CallRoleProviderMethod(string methodName, object[] parameters, Type[] paramTypes)
		{
			Type type = typeof(HttpContext).Assembly.GetType("System.Web.Security.Roles");
			object obj = null;
			BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
			MethodInfo methodInfo;
			if (paramTypes != null)
			{
				methodInfo = type.GetMethod(methodName, bindingFlags, null, paramTypes, null);
			}
			else
			{
				methodInfo = type.GetMethod(methodName, bindingFlags);
			}
			if (methodInfo != null)
			{
				if (HttpRuntime.NamedPermissionSet != null)
				{
					HttpRuntime.NamedPermissionSet.PermitOnly();
				}
				obj = methodInfo.Invoke(null, parameters);
			}
			object[] array = new object[parameters.Length + 1];
			array[0] = obj;
			int num = 1;
			for (int i = 0; i < parameters.Length; i++)
			{
				array[num++] = parameters[i];
			}
			return array;
		}

		// Token: 0x06001681 RID: 5761 RVA: 0x0004763F File Offset: 0x0004583F
		void IRegisteredObject.Stop(bool immediate)
		{
			HostingEnvironment.UnregisterObject(this);
		}
	}
}
