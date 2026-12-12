using System;
using System.Configuration;
using System.Security.Permissions;

namespace System.Web.Configuration.Common
{
	// Token: 0x0200077F RID: 1919
	internal class ModulesEntry
	{
		// Token: 0x06005C30 RID: 23600 RVA: 0x0013F024 File Offset: 0x0013D224
		internal ModulesEntry(string name, string typeName, string propertyName, ConfigurationElement configElement)
		{
			this._name = ((name != null) ? name : string.Empty);
			this._type = this.SecureGetType(typeName, propertyName, configElement);
			if (typeof(IHttpModule).IsAssignableFrom(this._type))
			{
				return;
			}
			if (configElement == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("Type_not_module", new object[] { typeName }));
			}
			throw new ConfigurationErrorsException(SR.GetString("Type_not_module", new object[] { typeName }), configElement.ElementInformation.Properties["type"].Source, configElement.ElementInformation.Properties["type"].LineNumber);
		}

		// Token: 0x06005C31 RID: 23601 RVA: 0x0013F0DD File Offset: 0x0013D2DD
		internal static bool IsTypeMatch(Type type, string typeName)
		{
			return type.Name.Equals(typeName) || type.FullName.Equals(typeName);
		}

		// Token: 0x17001AFF RID: 6911
		// (get) Token: 0x06005C32 RID: 23602 RVA: 0x0013F0FB File Offset: 0x0013D2FB
		internal string ModuleName
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x06005C33 RID: 23603 RVA: 0x0013F103 File Offset: 0x0013D303
		internal IHttpModule Create()
		{
			return (IHttpModule)HttpRuntime.CreateNonPublicInstanceByWebObjectActivator(this._type);
		}

		// Token: 0x06005C34 RID: 23604 RVA: 0x0013F115 File Offset: 0x0013D315
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private Type SecureGetType(string typeName, string propertyName, ConfigurationElement configElement)
		{
			return ConfigUtil.GetType(typeName, propertyName, configElement, false);
		}

		// Token: 0x04003085 RID: 12421
		private string _name;

		// Token: 0x04003086 RID: 12422
		private Type _type;
	}
}
