using System;

namespace Org.BouncyCastle.X509.Store
{
	// Token: 0x0200065A RID: 1626
	public class X509CertPairStoreSelector : IX509Selector, ICloneable
	{
		// Token: 0x06003354 RID: 13140 RVA: 0x001188B8 File Offset: 0x001178B8
		private static X509CertStoreSelector CloneSelector(X509CertStoreSelector s)
		{
			if (s != null)
			{
				return (X509CertStoreSelector)s.Clone();
			}
			return null;
		}

		// Token: 0x06003355 RID: 13141 RVA: 0x001188D8 File Offset: 0x001178D8
		public X509CertPairStoreSelector()
		{
		}

		// Token: 0x06003356 RID: 13142 RVA: 0x001188EC File Offset: 0x001178EC
		private X509CertPairStoreSelector(X509CertPairStoreSelector o)
		{
			this.certPair = o.CertPair;
			this.forwardSelector = o.ForwardSelector;
			this.reverseSelector = o.ReverseSelector;
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06003357 RID: 13143 RVA: 0x00118924 File Offset: 0x00117924
		// (set) Token: 0x06003358 RID: 13144 RVA: 0x00118938 File Offset: 0x00117938
		public X509CertificatePair CertPair
		{
			get
			{
				return this.certPair;
			}
			set
			{
				this.certPair = value;
			}
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06003359 RID: 13145 RVA: 0x0011894C File Offset: 0x0011794C
		// (set) Token: 0x0600335A RID: 13146 RVA: 0x00118964 File Offset: 0x00117964
		public X509CertStoreSelector ForwardSelector
		{
			get
			{
				return X509CertPairStoreSelector.CloneSelector(this.forwardSelector);
			}
			set
			{
				this.forwardSelector = X509CertPairStoreSelector.CloneSelector(value);
			}
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x0600335B RID: 13147 RVA: 0x00118980 File Offset: 0x00117980
		// (set) Token: 0x0600335C RID: 13148 RVA: 0x00118998 File Offset: 0x00117998
		public X509CertStoreSelector ReverseSelector
		{
			get
			{
				return X509CertPairStoreSelector.CloneSelector(this.reverseSelector);
			}
			set
			{
				this.reverseSelector = X509CertPairStoreSelector.CloneSelector(value);
			}
		}

		// Token: 0x0600335D RID: 13149 RVA: 0x001189B4 File Offset: 0x001179B4
		public bool Match(object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			X509CertificatePair x509CertificatePair = obj as X509CertificatePair;
			return x509CertificatePair != null && (this.certPair == null || this.certPair.Equals(x509CertificatePair)) && (this.forwardSelector == null || this.forwardSelector.Match(x509CertificatePair.Forward)) && (this.reverseSelector == null || this.reverseSelector.Match(x509CertificatePair.Reverse));
		}

		// Token: 0x0600335E RID: 13150 RVA: 0x00118A30 File Offset: 0x00117A30
		public object Clone()
		{
			return new X509CertPairStoreSelector(this);
		}

		// Token: 0x040019D6 RID: 6614
		private X509CertificatePair certPair;

		// Token: 0x040019D7 RID: 6615
		private X509CertStoreSelector forwardSelector;

		// Token: 0x040019D8 RID: 6616
		private X509CertStoreSelector reverseSelector;
	}
}
