using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x0200049B RID: 1179
	[ConfigurationCollection(typeof(ListenerElement), AddItemName = "add", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	internal class SharedListenerElementsCollection : ListenerElementsCollection
	{
		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06002BB6 RID: 11190 RVA: 0x000C5D40 File Offset: 0x000C3F40
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x06002BB7 RID: 11191 RVA: 0x000C5D43 File Offset: 0x000C3F43
		protected override ConfigurationElement CreateNewElement()
		{
			return new ListenerElement(false);
		}

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06002BB8 RID: 11192 RVA: 0x000C5D4B File Offset: 0x000C3F4B
		protected override string ElementName
		{
			get
			{
				return "add";
			}
		}
	}
}
