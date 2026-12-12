using System;
using System.Configuration;
using System.Configuration.Internal;
using System.Security.Permissions;

namespace System.Web.Configuration
{
	// Token: 0x0200074D RID: 1869
	internal class RuntimeConfigLKG : RuntimeConfig
	{
		// Token: 0x06005A2C RID: 23084 RVA: 0x0013A338 File Offset: 0x00138538
		internal RuntimeConfigLKG(IInternalConfigRecord configRecord)
			: base(configRecord, true)
		{
		}

		// Token: 0x06005A2D RID: 23085 RVA: 0x0013A344 File Offset: 0x00138544
		[ConfigurationPermission(SecurityAction.Assert, Unrestricted = true)]
		protected override object GetSectionObject(string sectionName)
		{
			if (this._configRecord != null)
			{
				return this._configRecord.GetLkgSection(sectionName);
			}
			object obj;
			try
			{
				obj = ConfigurationManager.GetSection(sectionName);
			}
			catch
			{
				obj = null;
			}
			return obj;
		}
	}
}
