using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.X509
{
	// Token: 0x0200066D RID: 1645
	public class X509CrlParser
	{
		// Token: 0x06003425 RID: 13349 RVA: 0x0011C204 File Offset: 0x0011B204
		public X509CrlParser()
			: this(false)
		{
		}

		// Token: 0x06003426 RID: 13350 RVA: 0x0011C218 File Offset: 0x0011B218
		public X509CrlParser(bool lazyAsn1)
		{
			this.lazyAsn1 = lazyAsn1;
		}

		// Token: 0x06003427 RID: 13351 RVA: 0x0011C234 File Offset: 0x0011B234
		private X509Crl ReadPemCrl(Stream inStream)
		{
			Asn1Sequence asn1Sequence = X509CrlParser.PemCrlParser.ReadPemObject(inStream);
			if (asn1Sequence != null)
			{
				return this.CreateX509Crl(CertificateList.GetInstance(asn1Sequence));
			}
			return null;
		}

		// Token: 0x06003428 RID: 13352 RVA: 0x0011C260 File Offset: 0x0011B260
		private X509Crl ReadDerCrl(Asn1InputStream dIn)
		{
			Asn1Sequence asn1Sequence = (Asn1Sequence)dIn.ReadObject();
			if (asn1Sequence.Count > 1 && asn1Sequence[0] is DerObjectIdentifier && asn1Sequence[0].Equals(PkcsObjectIdentifiers.SignedData))
			{
				this.sCrlData = SignedData.GetInstance(Asn1Sequence.GetInstance((Asn1TaggedObject)asn1Sequence[1], true)).Crls;
				return this.GetCrl();
			}
			return this.CreateX509Crl(CertificateList.GetInstance(asn1Sequence));
		}

		// Token: 0x06003429 RID: 13353 RVA: 0x0011C2D8 File Offset: 0x0011B2D8
		private X509Crl GetCrl()
		{
			if (this.sCrlData == null || this.sCrlDataObjectCount >= this.sCrlData.Count)
			{
				return null;
			}
			return this.CreateX509Crl(CertificateList.GetInstance(this.sCrlData[this.sCrlDataObjectCount++]));
		}

		// Token: 0x0600342A RID: 13354 RVA: 0x0011C32C File Offset: 0x0011B32C
		protected virtual X509Crl CreateX509Crl(CertificateList c)
		{
			return new X509Crl(c);
		}

		// Token: 0x0600342B RID: 13355 RVA: 0x0011C340 File Offset: 0x0011B340
		public X509Crl ReadCrl(byte[] input)
		{
			return this.ReadCrl(new MemoryStream(input, false));
		}

		// Token: 0x0600342C RID: 13356 RVA: 0x0011C35C File Offset: 0x0011B35C
		public ICollection ReadCrls(byte[] input)
		{
			return this.ReadCrls(new MemoryStream(input, false));
		}

		// Token: 0x0600342D RID: 13357 RVA: 0x0011C378 File Offset: 0x0011B378
		public X509Crl ReadCrl(Stream inStream)
		{
			if (inStream == null)
			{
				throw new ArgumentNullException("inStream");
			}
			if (!inStream.CanRead)
			{
				throw new ArgumentException("inStream must be read-able", "inStream");
			}
			if (this.currentCrlStream == null)
			{
				this.currentCrlStream = inStream;
				this.sCrlData = null;
				this.sCrlDataObjectCount = 0;
			}
			else if (this.currentCrlStream != inStream)
			{
				this.currentCrlStream = inStream;
				this.sCrlData = null;
				this.sCrlDataObjectCount = 0;
			}
			X509Crl x509Crl;
			try
			{
				if (this.sCrlData != null)
				{
					if (this.sCrlDataObjectCount != this.sCrlData.Count)
					{
						x509Crl = this.GetCrl();
					}
					else
					{
						this.sCrlData = null;
						this.sCrlDataObjectCount = 0;
						x509Crl = null;
					}
				}
				else
				{
					PushbackStream pushbackStream = new PushbackStream(inStream);
					int num = pushbackStream.ReadByte();
					if (num < 0)
					{
						x509Crl = null;
					}
					else
					{
						pushbackStream.Unread(num);
						if (num != 48)
						{
							x509Crl = this.ReadPemCrl(pushbackStream);
						}
						else
						{
							Asn1InputStream asn1InputStream = (this.lazyAsn1 ? new LazyAsn1InputStream(pushbackStream) : new Asn1InputStream(pushbackStream));
							x509Crl = this.ReadDerCrl(asn1InputStream);
						}
					}
				}
			}
			catch (CrlException ex)
			{
				throw ex;
			}
			catch (Exception ex2)
			{
				throw new CrlException(ex2.ToString());
			}
			return x509Crl;
		}

		// Token: 0x0600342E RID: 13358 RVA: 0x0011C4B8 File Offset: 0x0011B4B8
		public ICollection ReadCrls(Stream inStream)
		{
			IList list = Platform.CreateArrayList();
			X509Crl x509Crl;
			while ((x509Crl = this.ReadCrl(inStream)) != null)
			{
				list.Add(x509Crl);
			}
			return list;
		}

		// Token: 0x04001A05 RID: 6661
		private static readonly PemParser PemCrlParser = new PemParser("CRL");

		// Token: 0x04001A06 RID: 6662
		private readonly bool lazyAsn1;

		// Token: 0x04001A07 RID: 6663
		private Asn1Set sCrlData;

		// Token: 0x04001A08 RID: 6664
		private int sCrlDataObjectCount;

		// Token: 0x04001A09 RID: 6665
		private Stream currentCrlStream;
	}
}
