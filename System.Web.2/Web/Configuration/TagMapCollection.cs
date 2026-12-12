using System;
using System.Collections;
using System.Configuration;
using System.Security.Permissions;

namespace System.Web.Configuration
{
	// Token: 0x02000252 RID: 594
	[ConfigurationCollection(typeof(TagMapInfo))]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class TagMapCollection : ConfigurationElementCollection
	{
		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06001F71 RID: 8049 RVA: 0x0008B130 File Offset: 0x0008A130
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TagMapCollection._properties;
			}
		}

		// Token: 0x170006AF RID: 1711
		public TagMapInfo this[int index]
		{
			get
			{
				return (TagMapInfo)base.BaseGet(index);
			}
			set
			{
				if (base.BaseGet(index) != null)
				{
					base.BaseRemoveAt(index);
				}
				this.BaseAdd(index, value);
			}
		}

		// Token: 0x06001F74 RID: 8052 RVA: 0x0008B15F File Offset: 0x0008A15F
		public void Add(TagMapInfo tagMapInformation)
		{
			this.BaseAdd(tagMapInformation);
		}

		// Token: 0x06001F75 RID: 8053 RVA: 0x0008B168 File Offset: 0x0008A168
		public void Remove(TagMapInfo tagMapInformation)
		{
			base.BaseRemove(this.GetElementKey(tagMapInformation));
		}

		// Token: 0x06001F76 RID: 8054 RVA: 0x0008B177 File Offset: 0x0008A177
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06001F77 RID: 8055 RVA: 0x0008B17F File Offset: 0x0008A17F
		protected override ConfigurationElement CreateNewElement()
		{
			return new TagMapInfo();
		}

		// Token: 0x06001F78 RID: 8056 RVA: 0x0008B186 File Offset: 0x0008A186
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((TagMapInfo)element).TagType;
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06001F79 RID: 8057 RVA: 0x0008B194 File Offset: 0x0008A194
		internal Hashtable TagTypeMappingInternal
		{
			get
			{
				if (this._tagMappings == null)
				{
					lock (this)
					{
						if (this._tagMappings == null)
						{
							Hashtable hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
							foreach (object obj in this)
							{
								TagMapInfo tagMapInfo = (TagMapInfo)obj;
								Type type = ConfigUtil.GetType(tagMapInfo.TagType, "tagType", tagMapInfo);
								Type type2 = ConfigUtil.GetType(tagMapInfo.MappedTagType, "mappedTagType", tagMapInfo);
								if (!type.IsAssignableFrom(type2))
								{
									throw new ConfigurationErrorsException(SR.GetString("Mapped_type_must_inherit", new object[] { tagMapInfo.MappedTagType, tagMapInfo.TagType }), tagMapInfo.ElementInformation.Properties["mappedTagType"].Source, tagMapInfo.ElementInformation.Properties["mappedTagType"].LineNumber);
								}
								hashtable[type] = type2;
							}
							this._tagMappings = hashtable;
						}
					}
				}
				return this._tagMappings;
			}
		}

		// Token: 0x04001A52 RID: 6738
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04001A53 RID: 6739
		private Hashtable _tagMappings;
	}
}
