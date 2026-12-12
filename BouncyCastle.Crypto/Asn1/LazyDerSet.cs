using System;
using System.Collections;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000201 RID: 513
	internal class LazyDerSet : DerSet
	{
		// Token: 0x06000CDF RID: 3295 RVA: 0x000329EC File Offset: 0x000319EC
		internal LazyDerSet(byte[] encoded)
		{
			this.encoded = encoded;
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x00032A08 File Offset: 0x00031A08
		private void Parse()
		{
			lock (this)
			{
				if (this.encoded != null)
				{
					Asn1InputStream asn1InputStream = new LazyAsn1InputStream(this.encoded);
					Asn1Object asn1Object;
					while ((asn1Object = asn1InputStream.ReadObject()) != null)
					{
						base.AddObject(asn1Object);
					}
					this.encoded = null;
				}
			}
		}

		// Token: 0x170002D1 RID: 721
		public override Asn1Encodable this[int index]
		{
			get
			{
				this.Parse();
				return base[index];
			}
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x00032A8C File Offset: 0x00031A8C
		public override IEnumerator GetEnumerator()
		{
			this.Parse();
			return base.GetEnumerator();
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000CE3 RID: 3299 RVA: 0x00032AA8 File Offset: 0x00031AA8
		public override int Count
		{
			get
			{
				this.Parse();
				return base.Count;
			}
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x00032AC4 File Offset: 0x00031AC4
		internal override void Encode(DerOutputStream derOut)
		{
			lock (this)
			{
				if (this.encoded == null)
				{
					base.Encode(derOut);
				}
				else
				{
					derOut.WriteEncoded(49, this.encoded);
				}
			}
		}

		// Token: 0x040007DC RID: 2012
		private byte[] encoded;
	}
}
