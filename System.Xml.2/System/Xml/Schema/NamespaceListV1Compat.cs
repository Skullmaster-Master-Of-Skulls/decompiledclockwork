using System;

namespace System.Xml.Schema
{
	// Token: 0x02000251 RID: 593
	internal class NamespaceListV1Compat : NamespaceList
	{
		// Token: 0x0600231C RID: 8988 RVA: 0x000BA701 File Offset: 0x000B8901
		public NamespaceListV1Compat(string namespaces, string targetNamespace)
			: base(namespaces, targetNamespace)
		{
		}

		// Token: 0x0600231D RID: 8989 RVA: 0x000BA70B File Offset: 0x000B890B
		public override bool Allows(string ns)
		{
			if (base.Type == NamespaceList.ListType.Other)
			{
				return ns != base.Excluded;
			}
			return base.Allows(ns);
		}
	}
}
