using System;
using System.Collections;
using System.Text;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.X509.Store
{
	// Token: 0x0200065C RID: 1628
	public class X509CollectionStoreParameters : IX509StoreParameters
	{
		// Token: 0x06003361 RID: 13153 RVA: 0x00118AE4 File Offset: 0x00117AE4
		public X509CollectionStoreParameters(ICollection collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			this.collection = Platform.CreateArrayList(collection);
		}

		// Token: 0x06003362 RID: 13154 RVA: 0x00118B14 File Offset: 0x00117B14
		public ICollection GetCollection()
		{
			return Platform.CreateArrayList(this.collection);
		}

		// Token: 0x06003363 RID: 13155 RVA: 0x00118B2C File Offset: 0x00117B2C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("X509CollectionStoreParameters: [\n");
			stringBuilder.Append("  collection: " + this.collection + "\n");
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x040019DA RID: 6618
		private readonly IList collection;
	}
}
