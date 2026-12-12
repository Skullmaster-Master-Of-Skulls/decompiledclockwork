using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x020004A6 RID: 1190
	[ConfigurationCollection(typeof(SwitchElement))]
	internal class SwitchElementsCollection : ConfigurationElementCollection
	{
		// Token: 0x17000AAB RID: 2731
		public SwitchElement this[string name]
		{
			get
			{
				return (SwitchElement)base.BaseGet(name);
			}
		}

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06002C12 RID: 11282 RVA: 0x000C7034 File Offset: 0x000C5234
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.AddRemoveClearMap;
			}
		}

		// Token: 0x06002C13 RID: 11283 RVA: 0x000C7037 File Offset: 0x000C5237
		protected override ConfigurationElement CreateNewElement()
		{
			return new SwitchElement();
		}

		// Token: 0x06002C14 RID: 11284 RVA: 0x000C703E File Offset: 0x000C523E
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((SwitchElement)element).Name;
		}
	}
}
