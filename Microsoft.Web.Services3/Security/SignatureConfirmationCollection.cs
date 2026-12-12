using System;
using System.Collections;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x020001A4 RID: 420
	public class SignatureConfirmationCollection : ICollection, IEnumerable
	{
		// Token: 0x06000D58 RID: 3416 RVA: 0x0003C48C File Offset: 0x0003B48C
		public SignatureConfirmationCollection()
		{
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x0003C4A0 File Offset: 0x0003B4A0
		public SignatureConfirmationCollection(Security requestSecurity)
		{
			if (requestSecurity == null)
			{
				throw new ArgumentNullException("requestSecurity");
			}
			foreach (object obj in requestSecurity.Elements)
			{
				ISecurityElement securityElement = (ISecurityElement)obj;
				MessageSignature messageSignature = securityElement as MessageSignature;
				if (messageSignature != null)
				{
					this.Add(new SignatureConfirmation(messageSignature.SignatureValue));
				}
			}
			if (this.Count == 0)
			{
				this.Add(new SignatureConfirmation());
			}
		}

		// Token: 0x170002EF RID: 751
		public SignatureConfirmation this[int index]
		{
			get
			{
				if (index < 0 || index >= this._elements.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this._elements[index] as SignatureConfirmation;
			}
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x0003C570 File Offset: 0x0003B570
		public void Add(SignatureConfirmation element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (this._elements.Contains(element))
			{
				throw new ArgumentException(SR.GetString("WSE2339"));
			}
			this._elements.Add(element);
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x0003C5AC File Offset: 0x0003B5AC
		public bool ContainsReference(string reference)
		{
			if (reference == null)
			{
				throw new ArgumentNullException("reference");
			}
			string text = reference;
			if (reference.StartsWith("#", StringComparison.Ordinal))
			{
				text = reference.Substring(1);
			}
			for (int i = 0; i < this.Count; i++)
			{
				SignatureConfirmation signatureConfirmation = this._elements[i] as SignatureConfirmation;
				if (text == signatureConfirmation.Id)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x0003C614 File Offset: 0x0003B614
		public bool ContainsSignatureValue(byte[] signatureValue)
		{
			for (int i = 0; i < this.Count; i++)
			{
				SignatureConfirmation signatureConfirmation = this._elements[i] as SignatureConfirmation;
				if (Convert.ToBase64String(signatureValue) == signatureConfirmation.SignatureValue)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x0003C65A File Offset: 0x0003B65A
		public void Clear()
		{
			this._elements.Clear();
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x0003C667 File Offset: 0x0003B667
		void ICollection.CopyTo(Array array, int index)
		{
			this._elements.CopyTo(array, index);
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x0003C676 File Offset: 0x0003B676
		public void CopyTo(SignatureConfirmation[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000D61 RID: 3425 RVA: 0x0003C680 File Offset: 0x0003B680
		public int Count
		{
			get
			{
				return this._elements.Count;
			}
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x0003C68D File Offset: 0x0003B68D
		public IEnumerator GetEnumerator()
		{
			return this._elements.GetEnumerator();
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000D63 RID: 3427 RVA: 0x0003C69A File Offset: 0x0003B69A
		public bool IsSynchronized
		{
			get
			{
				return this._elements.IsSynchronized;
			}
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x0003C6A7 File Offset: 0x0003B6A7
		public void Remove(SignatureConfirmation element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			this._elements.Remove(element);
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000D65 RID: 3429 RVA: 0x0003C6C3 File Offset: 0x0003B6C3
		public object SyncRoot
		{
			get
			{
				return this._elements.SyncRoot;
			}
		}

		// Token: 0x040007FD RID: 2045
		private ArrayList _elements = new ArrayList();
	}
}
