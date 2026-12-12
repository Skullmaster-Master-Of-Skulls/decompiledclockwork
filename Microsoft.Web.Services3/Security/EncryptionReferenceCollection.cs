using System;
using System.Collections;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000174 RID: 372
	public class EncryptionReferenceCollection
	{
		// Token: 0x06000B9A RID: 2970 RVA: 0x00032928 File Offset: 0x00031928
		public EncryptionReferenceCollection()
		{
			this._referencesList = new ArrayList();
		}

		// Token: 0x1700028B RID: 651
		public EncryptionReference this[int index]
		{
			get
			{
				if (index < 0 || index >= this._referencesList.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				if (this._referencesList.Count == 0)
				{
					return null;
				}
				int num = 0;
				foreach (object obj in this._referencesList)
				{
					EncryptionReference encryptionReference = (EncryptionReference)obj;
					if (num == index)
					{
						return encryptionReference;
					}
					num++;
				}
				return null;
			}
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x000329D0 File Offset: 0x000319D0
		public void Add(EncryptionReference reference)
		{
			this._referencesList.Add(reference);
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x000329DF File Offset: 0x000319DF
		public void Add(string reference, string type)
		{
			this._referencesList.Add(new EncryptionReference(reference, type));
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000B9E RID: 2974 RVA: 0x000329F4 File Offset: 0x000319F4
		public int Count
		{
			get
			{
				return this._referencesList.Count;
			}
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x00032A01 File Offset: 0x00031A01
		public IEnumerator GetEnumerator()
		{
			return this._referencesList.GetEnumerator();
		}

		// Token: 0x04000741 RID: 1857
		private ArrayList _referencesList;
	}
}
