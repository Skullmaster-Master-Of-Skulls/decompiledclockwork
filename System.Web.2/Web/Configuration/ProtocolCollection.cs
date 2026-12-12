using System;
using System.Configuration;
using System.Security.Permissions;

namespace System.Web.Configuration
{
	// Token: 0x02000233 RID: 563
	[ConfigurationCollection(typeof(ProtocolElement))]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ProtocolCollection : ConfigurationElementCollection
	{
		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06001E25 RID: 7717 RVA: 0x000873BF File Offset: 0x000863BF
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProtocolCollection._properties;
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06001E26 RID: 7718 RVA: 0x000873C6 File Offset: 0x000863C6
		public string[] AllKeys
		{
			get
			{
				return (string[])base.BaseGetAllKeys();
			}
		}

		// Token: 0x06001E27 RID: 7719 RVA: 0x000873D3 File Offset: 0x000863D3
		public void Add(ProtocolElement protocolElement)
		{
			this.BaseAdd(protocolElement);
		}

		// Token: 0x06001E28 RID: 7720 RVA: 0x000873DC File Offset: 0x000863DC
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x06001E29 RID: 7721 RVA: 0x000873E5 File Offset: 0x000863E5
		public void Remove(ProtocolElement protocolElement)
		{
			base.BaseRemove(this.GetElementKey(protocolElement));
		}

		// Token: 0x06001E2A RID: 7722 RVA: 0x000873F4 File Offset: 0x000863F4
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x17000628 RID: 1576
		public ProtocolElement this[string name]
		{
			get
			{
				return (ProtocolElement)base.BaseGet(name);
			}
		}

		// Token: 0x17000629 RID: 1577
		public ProtocolElement this[int index]
		{
			get
			{
				return (ProtocolElement)base.BaseGet(index);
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

		// Token: 0x06001E2E RID: 7726 RVA: 0x00087433 File Offset: 0x00086433
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06001E2F RID: 7727 RVA: 0x0008743B File Offset: 0x0008643B
		protected override ConfigurationElement CreateNewElement()
		{
			return new ProtocolElement();
		}

		// Token: 0x06001E30 RID: 7728 RVA: 0x00087444 File Offset: 0x00086444
		protected override object GetElementKey(ConfigurationElement element)
		{
			string name = ((ProtocolElement)element).Name;
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(SR.GetString("Config_collection_add_element_without_key"));
			}
			return name;
		}

		// Token: 0x040019AE RID: 6574
		private static readonly ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
