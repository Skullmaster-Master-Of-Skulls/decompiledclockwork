using System;
using System.Configuration;

namespace System.Web.Configuration.Common
{
	// Token: 0x020000AC RID: 172
	internal class ModulesEntry
	{
		// Token: 0x06000877 RID: 2167 RVA: 0x00025E88 File Offset: 0x00024E88
		internal ModulesEntry(string name, string typeName, string propertyName, ConfigurationElement configElement)
		{
			this._name = ((name != null) ? name : string.Empty);
			this._type = ConfigUtil.GetType(typeName, propertyName, configElement, false);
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

		// Token: 0x06000878 RID: 2168 RVA: 0x00025F45 File Offset: 0x00024F45
		internal static bool IsTypeMatch(Type type, string typeName)
		{
			return type.Name.Equals(typeName) || type.FullName.Equals(typeName);
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x00025F63 File Offset: 0x00024F63
		internal string ModuleName
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x00025F6B File Offset: 0x00024F6B
		internal IHttpModule Create()
		{
			return (IHttpModule)HttpRuntime.CreateNonPublicInstance(this._type);
		}

		// Token: 0x040011AC RID: 4524
		private string _name;

		// Token: 0x040011AD RID: 4525
		private Type _type;
	}
}
