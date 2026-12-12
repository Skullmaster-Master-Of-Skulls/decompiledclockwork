using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.X509.Store
{
	// Token: 0x0200065B RID: 1627
	internal class X509CollectionStore : IX509Store
	{
		// Token: 0x0600335F RID: 13151 RVA: 0x00118A44 File Offset: 0x00117A44
		internal X509CollectionStore(ICollection collection)
		{
			this._local = Platform.CreateArrayList(collection);
		}

		// Token: 0x06003360 RID: 13152 RVA: 0x00118A64 File Offset: 0x00117A64
		public ICollection GetMatches(IX509Selector selector)
		{
			if (selector == null)
			{
				return Platform.CreateArrayList(this._local);
			}
			IList list = Platform.CreateArrayList();
			foreach (object obj in this._local)
			{
				if (selector.Match(obj))
				{
					list.Add(obj);
				}
			}
			return list;
		}

		// Token: 0x040019D9 RID: 6617
		private ICollection _local;
	}
}
