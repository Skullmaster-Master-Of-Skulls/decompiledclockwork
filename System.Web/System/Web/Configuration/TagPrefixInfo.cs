using System;
using System.Configuration;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Defines a configuration element containing tag-related information.</summary>
	// Token: 0x0200075E RID: 1886
	public sealed class TagPrefixInfo : ConfigurationElement
	{
		// Token: 0x06005AF8 RID: 23288 RVA: 0x0013BEB4 File Offset: 0x0013A0B4
		static TagPrefixInfo()
		{
			TagPrefixInfo._properties.Add(TagPrefixInfo._propTagPrefix);
			TagPrefixInfo._properties.Add(TagPrefixInfo._propTagName);
			TagPrefixInfo._properties.Add(TagPrefixInfo._propNamespace);
			TagPrefixInfo._properties.Add(TagPrefixInfo._propAssembly);
			TagPrefixInfo._properties.Add(TagPrefixInfo._propSource);
		}

		// Token: 0x06005AF9 RID: 23289 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal TagPrefixInfo()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.TagPrefixInfo" /> class using the passed values.</summary>
		/// <param name="tagPrefix">The tag prefix being mapped to a source file or namespace and assembly. </param>
		/// <param name="nameSpace">The namespace associated with the tag prefix.</param>
		/// <param name="assembly">The assembly where the namespace resides.</param>
		/// <param name="tagName">The name of the control to be used in the page.</param>
		/// <param name="source">The name of the file that contains the user control.</param>
		// Token: 0x06005AFA RID: 23290 RVA: 0x0013BFE5 File Offset: 0x0013A1E5
		public TagPrefixInfo(string tagPrefix, string nameSpace, string assembly, string tagName, string source)
			: this()
		{
			this.TagPrefix = tagPrefix;
			this.Namespace = nameSpace;
			this.Assembly = assembly;
			this.TagName = tagName;
			this.Source = source;
		}

		/// <summary>Compares this instance to another object.</summary>
		/// <param name="prefix">Object to compare.</param>
		/// <returns>
		///     <see langword="true" /> if the objects are identical; otherwise, <see langword="false" />.</returns>
		// Token: 0x06005AFB RID: 23291 RVA: 0x0013C014 File Offset: 0x0013A214
		public override bool Equals(object prefix)
		{
			TagPrefixInfo tagPrefixInfo = prefix as TagPrefixInfo;
			return StringUtil.Equals(this.TagPrefix, tagPrefixInfo.TagPrefix) && StringUtil.Equals(this.TagName, tagPrefixInfo.TagName) && StringUtil.Equals(this.Namespace, tagPrefixInfo.Namespace) && StringUtil.Equals(this.Assembly, tagPrefixInfo.Assembly) && StringUtil.Equals(this.Source, tagPrefixInfo.Source);
		}

		/// <summary>Returns a hash value for the current instance.</summary>
		/// <returns>A hash value for the current instance.</returns>
		// Token: 0x06005AFC RID: 23292 RVA: 0x0013C087 File Offset: 0x0013A287
		public override int GetHashCode()
		{
			return this.TagPrefix.GetHashCode() ^ this.TagName.GetHashCode() ^ this.Namespace.GetHashCode() ^ this.Assembly.GetHashCode() ^ this.Source.GetHashCode();
		}

		// Token: 0x17001AA1 RID: 6817
		// (get) Token: 0x06005AFD RID: 23293 RVA: 0x0013C0C4 File Offset: 0x0013A2C4
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TagPrefixInfo._properties;
			}
		}

		/// <summary>Gets or sets the tag prefix that is being associated with a source file or namespace and assembly. </summary>
		/// <returns>The tag prefix. </returns>
		// Token: 0x17001AA2 RID: 6818
		// (get) Token: 0x06005AFE RID: 23294 RVA: 0x0013C0CB File Offset: 0x0013A2CB
		// (set) Token: 0x06005AFF RID: 23295 RVA: 0x0013C0DD File Offset: 0x0013A2DD
		[ConfigurationProperty("tagPrefix", IsRequired = true, DefaultValue = "/")]
		[StringValidator(MinLength = 1)]
		public string TagPrefix
		{
			get
			{
				return (string)base[TagPrefixInfo._propTagPrefix];
			}
			set
			{
				base[TagPrefixInfo._propTagPrefix] = value;
			}
		}

		/// <summary>Gets or sets the name of the user control.</summary>
		/// <returns>The name of the user control.</returns>
		// Token: 0x17001AA3 RID: 6819
		// (get) Token: 0x06005B00 RID: 23296 RVA: 0x0013C0EB File Offset: 0x0013A2EB
		// (set) Token: 0x06005B01 RID: 23297 RVA: 0x0013C0FD File Offset: 0x0013A2FD
		[ConfigurationProperty("tagName")]
		public string TagName
		{
			get
			{
				return (string)base[TagPrefixInfo._propTagName];
			}
			set
			{
				base[TagPrefixInfo._propTagName] = value;
			}
		}

		/// <summary>Gets or sets the namespace in which the control resides.</summary>
		/// <returns>The name of the namespace. The default is an empty string.</returns>
		// Token: 0x17001AA4 RID: 6820
		// (get) Token: 0x06005B02 RID: 23298 RVA: 0x0013C10B File Offset: 0x0013A30B
		// (set) Token: 0x06005B03 RID: 23299 RVA: 0x0013C11D File Offset: 0x0013A31D
		[ConfigurationProperty("namespace")]
		public string Namespace
		{
			get
			{
				return (string)base[TagPrefixInfo._propNamespace];
			}
			set
			{
				base[TagPrefixInfo._propNamespace] = value;
			}
		}

		/// <summary>Gets or sets the name of the assembly containing the control implementation.</summary>
		/// <returns>The name of the assembly (without an extension). The default is an empty string.</returns>
		// Token: 0x17001AA5 RID: 6821
		// (get) Token: 0x06005B04 RID: 23300 RVA: 0x0013C12B File Offset: 0x0013A32B
		// (set) Token: 0x06005B05 RID: 23301 RVA: 0x0013C13D File Offset: 0x0013A33D
		[ConfigurationProperty("assembly")]
		public string Assembly
		{
			get
			{
				return (string)base[TagPrefixInfo._propAssembly];
			}
			set
			{
				base[TagPrefixInfo._propAssembly] = value;
			}
		}

		/// <summary>Gets or sets the name and path of the file containing the user control.</summary>
		/// <returns>The name and path of the file containing the user control.</returns>
		// Token: 0x17001AA6 RID: 6822
		// (get) Token: 0x06005B06 RID: 23302 RVA: 0x0013C14B File Offset: 0x0013A34B
		// (set) Token: 0x06005B07 RID: 23303 RVA: 0x0013C15D File Offset: 0x0013A35D
		[ConfigurationProperty("src")]
		public string Source
		{
			get
			{
				return (string)base[TagPrefixInfo._propSource];
			}
			set
			{
				if (!string.IsNullOrEmpty(value))
				{
					base[TagPrefixInfo._propSource] = value;
					return;
				}
				base[TagPrefixInfo._propSource] = null;
			}
		}

		// Token: 0x17001AA7 RID: 6823
		// (get) Token: 0x06005B08 RID: 23304 RVA: 0x0013C180 File Offset: 0x0013A380
		protected override ConfigurationElementProperty ElementProperty
		{
			get
			{
				return TagPrefixInfo.s_elemProperty;
			}
		}

		// Token: 0x06005B09 RID: 23305 RVA: 0x0013C188 File Offset: 0x0013A388
		private static void Validate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("control");
			}
			TagPrefixInfo tagPrefixInfo = (TagPrefixInfo)value;
			if (Util.ContainsWhiteSpace(tagPrefixInfo.TagPrefix))
			{
				throw new ConfigurationErrorsException(SR.GetString("Space_attribute", new object[] { "tagPrefix" }));
			}
			bool flag = false;
			if (!string.IsNullOrEmpty(tagPrefixInfo.Namespace))
			{
				if (!string.IsNullOrEmpty(tagPrefixInfo.TagName) || !string.IsNullOrEmpty(tagPrefixInfo.Source))
				{
					flag = true;
				}
			}
			else if (!string.IsNullOrEmpty(tagPrefixInfo.TagName))
			{
				if (!string.IsNullOrEmpty(tagPrefixInfo.Namespace) || !string.IsNullOrEmpty(tagPrefixInfo.Assembly) || string.IsNullOrEmpty(tagPrefixInfo.Source))
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_tagprefix_entry"));
			}
		}

		// Token: 0x0400300C RID: 12300
		private static readonly ConfigurationElementProperty s_elemProperty = new ConfigurationElementProperty(new CallbackValidator(typeof(TagPrefixInfo), new ValidatorCallback(TagPrefixInfo.Validate)));

		// Token: 0x0400300D RID: 12301
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x0400300E RID: 12302
		private static readonly ConfigurationProperty _propTagPrefix = new ConfigurationProperty("tagPrefix", typeof(string), "/", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x0400300F RID: 12303
		private static readonly ConfigurationProperty _propTagName = new ConfigurationProperty("tagName", typeof(string), string.Empty, null, null, ConfigurationPropertyOptions.None);

		// Token: 0x04003010 RID: 12304
		private static readonly ConfigurationProperty _propNamespace = new ConfigurationProperty("namespace", typeof(string), string.Empty, null, null, ConfigurationPropertyOptions.None);

		// Token: 0x04003011 RID: 12305
		private static readonly ConfigurationProperty _propAssembly = new ConfigurationProperty("assembly", typeof(string), string.Empty, null, null, ConfigurationPropertyOptions.IsAssemblyStringTransformationRequired);

		// Token: 0x04003012 RID: 12306
		private static readonly ConfigurationProperty _propSource = new ConfigurationProperty("src", typeof(string), string.Empty, null, null, ConfigurationPropertyOptions.None);
	}
}
