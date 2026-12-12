using System;
using System.Collections;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000200 RID: 512
	internal class LazyDerSequence : DerSequence
	{
		// Token: 0x06000CD9 RID: 3289 RVA: 0x000328B8 File Offset: 0x000318B8
		internal LazyDerSequence(byte[] encoded)
		{
			this.encoded = encoded;
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x000328D4 File Offset: 0x000318D4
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

		// Token: 0x170002CF RID: 719
		public override Asn1Encodable this[int index]
		{
			get
			{
				this.Parse();
				return base[index];
			}
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x00032958 File Offset: 0x00031958
		public override IEnumerator GetEnumerator()
		{
			this.Parse();
			return base.GetEnumerator();
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000CDD RID: 3293 RVA: 0x00032974 File Offset: 0x00031974
		public override int Count
		{
			get
			{
				this.Parse();
				return base.Count;
			}
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x00032990 File Offset: 0x00031990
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
					derOut.WriteEncoded(48, this.encoded);
				}
			}
		}

		// Token: 0x040007DB RID: 2011
		private byte[] encoded;
	}
}
