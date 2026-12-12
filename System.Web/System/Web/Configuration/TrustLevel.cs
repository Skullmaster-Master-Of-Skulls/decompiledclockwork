using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Defines the mapping of specific security levels to named policy files. This class cannot be inherited.</summary>
	// Token: 0x02000764 RID: 1892
	public sealed class TrustLevel : ConfigurationElement
	{
		// Token: 0x06005B31 RID: 23345 RVA: 0x0013C910 File Offset: 0x0013AB10
		static TrustLevel()
		{
			TrustLevel._properties.Add(TrustLevel._propName);
			TrustLevel._properties.Add(TrustLevel._propPolicyFile);
		}

		// Token: 0x06005B32 RID: 23346 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal TrustLevel()
		{
		}

		/// <summary>Creates an instance of the <see cref="T:System.Web.Configuration.TrustLevel" /> class that is initialized based on the provided values, which define the mapping of specific security levels to named policy files.</summary>
		/// <param name="name">A named security level that is mapped to a policy file.</param>
		/// <param name="policyFile">The configuration file that contains security policy settings for the named security level.</param>
		// Token: 0x06005B33 RID: 23347 RVA: 0x0013C989 File Offset: 0x0013AB89
		public TrustLevel(string name, string policyFile)
		{
			this.Name = name;
			this.PolicyFile = policyFile;
		}

		// Token: 0x17001AB5 RID: 6837
		// (get) Token: 0x06005B34 RID: 23348 RVA: 0x0013C99F File Offset: 0x0013AB9F
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TrustLevel._properties;
			}
		}

		/// <summary>Gets or sets a named security level that is mapped to a policy file.</summary>
		/// <returns>The <see cref="P:System.Web.Configuration.TrustLevel.Name" /> that is mapped to a policy file.</returns>
		// Token: 0x17001AB6 RID: 6838
		// (get) Token: 0x06005B35 RID: 23349 RVA: 0x0013C9A6 File Offset: 0x0013ABA6
		// (set) Token: 0x06005B36 RID: 23350 RVA: 0x0013C9B8 File Offset: 0x0013ABB8
		[ConfigurationProperty("name", IsRequired = true, DefaultValue = "Full", IsKey = true)]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[TrustLevel._propName];
			}
			set
			{
				base[TrustLevel._propName] = value;
			}
		}

		/// <summary>Gets or sets the configuration file reference that contains the security policy settings for the named security level.</summary>
		/// <returns>The configuration file reference that contains the security policy settings for the associated security level.</returns>
		// Token: 0x17001AB7 RID: 6839
		// (get) Token: 0x06005B37 RID: 23351 RVA: 0x0013C9C6 File Offset: 0x0013ABC6
		// (set) Token: 0x06005B38 RID: 23352 RVA: 0x0013C9D8 File Offset: 0x0013ABD8
		[ConfigurationProperty("policyFile", IsRequired = true, DefaultValue = "internal")]
		public string PolicyFile
		{
			get
			{
				return (string)base[TrustLevel._propPolicyFile];
			}
			set
			{
				base[TrustLevel._propPolicyFile] = value;
			}
		}

		// Token: 0x17001AB8 RID: 6840
		// (get) Token: 0x06005B39 RID: 23353 RVA: 0x0013C9E8 File Offset: 0x0013ABE8
		internal string PolicyFileExpanded
		{
			get
			{
				if (this._PolicyFileExpanded == null)
				{
					string source = base.ElementInformation.Properties["policyFile"].Source;
					string text = source.Substring(0, source.LastIndexOf('\\') + 1);
					bool flag = true;
					if (this.PolicyFile.Length > 1)
					{
						char c = this.PolicyFile[1];
						char c2 = this.PolicyFile[0];
						if (c == ':')
						{
							flag = false;
						}
						else if (c2 == '\\' && c == '\\')
						{
							flag = false;
						}
					}
					if (flag)
					{
						this._PolicyFileExpanded = text + this.PolicyFile;
					}
					else
					{
						this._PolicyFileExpanded = this.PolicyFile;
					}
				}
				return this._PolicyFileExpanded;
			}
		}

		// Token: 0x17001AB9 RID: 6841
		// (get) Token: 0x06005B3A RID: 23354 RVA: 0x0013CA98 File Offset: 0x0013AC98
		internal string LegacyPolicyFileExpanded
		{
			get
			{
				if (this._LegacyPolicyFileExpanded == null)
				{
					string source = base.ElementInformation.Properties["policyFile"].Source;
					string text = source.Substring(0, source.LastIndexOf('\\') + 1);
					bool flag = true;
					if (this.PolicyFile.Length > 1)
					{
						char c = this.PolicyFile[1];
						char c2 = this.PolicyFile[0];
						if (c == ':')
						{
							flag = false;
						}
						else if (c2 == '\\' && c == '\\')
						{
							flag = false;
						}
					}
					if (flag)
					{
						this._LegacyPolicyFileExpanded = text + "legacy." + this.PolicyFile;
					}
					else
					{
						this._LegacyPolicyFileExpanded = this.PolicyFile;
					}
				}
				return this._LegacyPolicyFileExpanded;
			}
		}

		// Token: 0x04003026 RID: 12326
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04003027 RID: 12327
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), "Full", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04003028 RID: 12328
		private static readonly ConfigurationProperty _propPolicyFile = new ConfigurationProperty("policyFile", typeof(string), "internal", ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04003029 RID: 12329
		private string _PolicyFileExpanded;

		// Token: 0x0400302A RID: 12330
		private string _LegacyPolicyFileExpanded;
	}
}
