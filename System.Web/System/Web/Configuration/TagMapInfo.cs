using System;
using System.Configuration;
using System.Web.Util;
using System.Xml;

namespace System.Web.Configuration
{
	/// <summary>Contains a single configuration tag remapping statement. This class cannot be inherited.</summary>
	// Token: 0x0200075C RID: 1884
	public sealed class TagMapInfo : ConfigurationElement
	{
		// Token: 0x06005ADF RID: 23263 RVA: 0x0013BC68 File Offset: 0x00139E68
		static TagMapInfo()
		{
			TagMapInfo._properties.Add(TagMapInfo._propTagTypeName);
			TagMapInfo._properties.Add(TagMapInfo._propMappedTagTypeName);
		}

		// Token: 0x06005AE0 RID: 23264 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal TagMapInfo()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.TagMapInfo" /> class based on the passed property values.</summary>
		/// <param name="tagTypeName">The fully qualified name of the type for the tag that is being remapped.</param>
		/// <param name="mappedTagTypeName">The name of the type to which the tag is remapped, along with the supporting details.</param>
		// Token: 0x06005AE1 RID: 23265 RVA: 0x0013BCDF File Offset: 0x00139EDF
		public TagMapInfo(string tagTypeName, string mappedTagTypeName)
			: this()
		{
			this.TagType = tagTypeName;
			this.MappedTagType = mappedTagTypeName;
		}

		/// <summary>Compares this instance to another object.</summary>
		/// <param name="o">Object to compare.</param>
		/// <returns>
		///     <see langword="true" /> if the objects are identical; otherwise, <see langword="false" />.</returns>
		// Token: 0x06005AE2 RID: 23266 RVA: 0x0013BCF8 File Offset: 0x00139EF8
		public override bool Equals(object o)
		{
			TagMapInfo tagMapInfo = o as TagMapInfo;
			return StringUtil.Equals(this.TagType, tagMapInfo.TagType) && StringUtil.Equals(this.MappedTagType, tagMapInfo.MappedTagType);
		}

		/// <summary>Returns a hash value for the current instance.</summary>
		/// <returns>A hash value for the current instance.</returns>
		// Token: 0x06005AE3 RID: 23267 RVA: 0x0013BD32 File Offset: 0x00139F32
		public override int GetHashCode()
		{
			return this.TagType.GetHashCode() ^ this.MappedTagType.GetHashCode();
		}

		// Token: 0x17001A99 RID: 6809
		// (get) Token: 0x06005AE4 RID: 23268 RVA: 0x0013BD4B File Offset: 0x00139F4B
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TagMapInfo._properties;
			}
		}

		/// <summary>Gets or sets the name of the type to which the tag is remapped.</summary>
		/// <returns>The name of the type to which the tag is remapped. The default is an empty string.</returns>
		// Token: 0x17001A9A RID: 6810
		// (get) Token: 0x06005AE5 RID: 23269 RVA: 0x0013BD52 File Offset: 0x00139F52
		// (set) Token: 0x06005AE6 RID: 23270 RVA: 0x0013BD64 File Offset: 0x00139F64
		[ConfigurationProperty("mappedTagType")]
		[StringValidator(MinLength = 1)]
		public string MappedTagType
		{
			get
			{
				return (string)base[TagMapInfo._propMappedTagTypeName];
			}
			set
			{
				base[TagMapInfo._propMappedTagTypeName] = value;
			}
		}

		/// <summary>Gets or sets the name of the original type for the tag that is being remapped.</summary>
		/// <returns>The name of the original type for the tag that is being remapped. </returns>
		// Token: 0x17001A9B RID: 6811
		// (get) Token: 0x06005AE7 RID: 23271 RVA: 0x0013BD72 File Offset: 0x00139F72
		// (set) Token: 0x06005AE8 RID: 23272 RVA: 0x0013BD84 File Offset: 0x00139F84
		[ConfigurationProperty("tagType", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string TagType
		{
			get
			{
				return (string)base[TagMapInfo._propTagTypeName];
			}
			set
			{
				base[TagMapInfo._propTagTypeName] = value;
			}
		}

		// Token: 0x06005AE9 RID: 23273 RVA: 0x0013BD94 File Offset: 0x00139F94
		private void Verify()
		{
			if (string.IsNullOrEmpty(this.TagType))
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_required_attribute_missing", new object[] { "tagType" }));
			}
			if (string.IsNullOrEmpty(this.MappedTagType))
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_required_attribute_missing", new object[] { "mappedTagType" }));
			}
		}

		// Token: 0x06005AEA RID: 23274 RVA: 0x0013BDF7 File Offset: 0x00139FF7
		protected override bool SerializeElement(XmlWriter writer, bool serializeCollectionKey)
		{
			this.Verify();
			return base.SerializeElement(writer, serializeCollectionKey);
		}

		// Token: 0x04003008 RID: 12296
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04003009 RID: 12297
		private static readonly ConfigurationProperty _propTagTypeName = new ConfigurationProperty("tagType", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x0400300A RID: 12298
		private static readonly ConfigurationProperty _propMappedTagTypeName = new ConfigurationProperty("mappedTagType", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);
	}
}
