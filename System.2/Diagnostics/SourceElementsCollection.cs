using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x0200049F RID: 1183
	[ConfigurationCollection(typeof(SourceElement), AddItemName = "source", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	internal class SourceElementsCollection : ConfigurationElementCollection
	{
		// Token: 0x17000A97 RID: 2711
		public SourceElement this[string name]
		{
			get
			{
				return (SourceElement)base.BaseGet(name);
			}
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06002BD6 RID: 11222 RVA: 0x000C652F File Offset: 0x000C472F
		protected override string ElementName
		{
			get
			{
				return "source";
			}
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06002BD7 RID: 11223 RVA: 0x000C6536 File Offset: 0x000C4736
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x06002BD8 RID: 11224 RVA: 0x000C653C File Offset: 0x000C473C
		protected override ConfigurationElement CreateNewElement()
		{
			SourceElement sourceElement = new SourceElement();
			sourceElement.Listeners.InitializeDefaultInternal();
			return sourceElement;
		}

		// Token: 0x06002BD9 RID: 11225 RVA: 0x000C655B File Offset: 0x000C475B
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((SourceElement)element).Name;
		}
	}
}
