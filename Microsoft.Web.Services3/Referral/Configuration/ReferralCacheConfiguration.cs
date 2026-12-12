using System;
using System.Configuration;
using System.IO;

namespace Microsoft.Web.Services3.Referral.Configuration
{
	// Token: 0x0200014A RID: 330
	public class ReferralCacheConfiguration : ConfigurationElement
	{
		// Token: 0x06000A61 RID: 2657 RVA: 0x0002C778 File Offset: 0x0002B778
		public ReferralCacheConfiguration()
		{
			this._properties.Add(this._name);
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x0002C7B8 File Offset: 0x0002B7B8
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x0002C7C0 File Offset: 0x0002B7C0
		protected override void PostDeserialize()
		{
			string name = this.Name;
			if (!Path.IsPathRooted(name))
			{
				base[this._name] = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, name);
				return;
			}
			if (Utility.IsLocalPath(Path.GetPathRoot(name)))
			{
				base[this._name] = name;
				return;
			}
			throw new ConfigurationErrorsException(SR.GetString("WSE632", new object[] { this.Name }));
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x0002C834 File Offset: 0x0002B834
		public string Name
		{
			get
			{
				return (string)base[this._name];
			}
		}

		// Token: 0x040006C8 RID: 1736
		private ConfigurationProperty _name = new ConfigurationProperty("name", typeof(string), null, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x040006C9 RID: 1737
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
