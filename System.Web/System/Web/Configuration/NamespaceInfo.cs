using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Contains a single configuration namespace reference, similar to the <see langword="Import" /> directive. This class cannot be inherited.</summary>
	// Token: 0x0200071B RID: 1819
	public sealed class NamespaceInfo : ConfigurationElement
	{
		// Token: 0x06005793 RID: 22419 RVA: 0x00132D24 File Offset: 0x00130F24
		static NamespaceInfo()
		{
			NamespaceInfo._properties.Add(NamespaceInfo._propNamespace);
		}

		// Token: 0x06005794 RID: 22420 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal NamespaceInfo()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.NamespaceInfo" /> class with the specified namespace reference.</summary>
		/// <param name="name">A namespace reference for the new <see cref="T:System.Web.Configuration.NamespaceInfo" /> object.</param>
		// Token: 0x06005795 RID: 22421 RVA: 0x00132D60 File Offset: 0x00130F60
		public NamespaceInfo(string name)
			: this()
		{
			this.Namespace = name;
		}

		/// <summary>Compares the current instance to the passed <see cref="T:System.Web.Configuration.NamespaceInfo" /> object.</summary>
		/// <param name="namespaceInformation">A <see cref="T:System.Web.Configuration.NamespaceInfo" /> object to compare to.</param>
		/// <returns>
		///     <see langword="true" /> if the two objects are identical. </returns>
		// Token: 0x06005796 RID: 22422 RVA: 0x00132D70 File Offset: 0x00130F70
		public override bool Equals(object namespaceInformation)
		{
			NamespaceInfo namespaceInfo = namespaceInformation as NamespaceInfo;
			return namespaceInfo != null && this.Namespace == namespaceInfo.Namespace;
		}

		/// <summary>Returns a hash value for the current instance.</summary>
		/// <returns>A hash value for the current instance.</returns>
		// Token: 0x06005797 RID: 22423 RVA: 0x00132D9A File Offset: 0x00130F9A
		public override int GetHashCode()
		{
			return this.Namespace.GetHashCode();
		}

		// Token: 0x17001941 RID: 6465
		// (get) Token: 0x06005798 RID: 22424 RVA: 0x00132DA7 File Offset: 0x00130FA7
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return NamespaceInfo._properties;
			}
		}

		/// <summary>Gets or sets the namespace reference.</summary>
		/// <returns>A string that specifies the name of the namespace.</returns>
		// Token: 0x17001942 RID: 6466
		// (get) Token: 0x06005799 RID: 22425 RVA: 0x00132DAE File Offset: 0x00130FAE
		// (set) Token: 0x0600579A RID: 22426 RVA: 0x00132DC0 File Offset: 0x00130FC0
		[ConfigurationProperty("namespace", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Namespace
		{
			get
			{
				return (string)base[NamespaceInfo._propNamespace];
			}
			set
			{
				base[NamespaceInfo._propNamespace] = value;
			}
		}

		// Token: 0x04002E91 RID: 11921
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002E92 RID: 11922
		private static readonly ConfigurationProperty _propNamespace = new ConfigurationProperty("namespace", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);
	}
}
