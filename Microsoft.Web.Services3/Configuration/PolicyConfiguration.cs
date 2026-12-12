using System;
using System.Configuration;
using System.IO;
using System.Xml;
using Microsoft.Web.Services3.Design;

namespace Microsoft.Web.Services3.Configuration
{
	// Token: 0x02000067 RID: 103
	public class PolicyConfiguration : ConfigurationElement
	{
		// Token: 0x060003B9 RID: 953 RVA: 0x0000ECE8 File Offset: 0x0000DCE8
		public PolicyConfiguration()
		{
			this._properties.Add(this._name);
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060003BA RID: 954 RVA: 0x0000ED39 File Offset: 0x0000DD39
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x060003BB RID: 955 RVA: 0x0000ED44 File Offset: 0x0000DD44
		public Policies GetPolicies()
		{
			Policies policies = new Policies();
			if (this.FileName != null)
			{
				XmlTextReader xmlTextReader = null;
				try
				{
					xmlTextReader = new XmlTextReader(this.FileName);
					policies.ReadXml(xmlTextReader);
				}
				finally
				{
					if (xmlTextReader != null)
					{
						xmlTextReader.Close();
					}
				}
			}
			return policies;
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060003BC RID: 956 RVA: 0x0000ED94 File Offset: 0x0000DD94
		public string FileName
		{
			get
			{
				string text = (string)base[this._name];
				if (text != null && !Path.IsPathRooted(text))
				{
					text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, text);
				}
				return text;
			}
		}

		// Token: 0x040003FE RID: 1022
		private ConfigurationProperty _name = new ConfigurationProperty("fileName", typeof(string), null, null, new PolicyConfiguration.PolicyFileValidationAttribute(), ConfigurationPropertyOptions.IsRequired);

		// Token: 0x040003FF RID: 1023
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x02000068 RID: 104
		private class PolicyFileValidationAttribute : ConfigurationValidatorBase
		{
			// Token: 0x060003BD RID: 957 RVA: 0x0000EDD0 File Offset: 0x0000DDD0
			public override void Validate(object value)
			{
				string text = value as string;
				if (text != null && Path.IsPathRooted(text) && !Utility.IsLocalPath(Path.GetPathRoot(text)))
				{
					throw new ConfigurationErrorsException(SR.GetString("WSE024", new object[] { text }));
				}
			}

			// Token: 0x060003BE RID: 958 RVA: 0x0000EE18 File Offset: 0x0000DE18
			public override bool CanValidate(Type type)
			{
				return type == typeof(string);
			}
		}
	}
}
