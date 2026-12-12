using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000228 RID: 552
	public abstract class ECPublicBcpgKey : BcpgObject, IBcpgKey
	{
		// Token: 0x06000DA7 RID: 3495 RVA: 0x00035C74 File Offset: 0x00034C74
		protected ECPublicBcpgKey(BcpgInputStream bcpgIn)
		{
			this.oid = DerObjectIdentifier.GetInstance(Asn1Object.FromByteArray(ECPublicBcpgKey.ReadBytesOfEncodedLength(bcpgIn)));
			this.point = new MPInteger(bcpgIn).Value;
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x00035CB0 File Offset: 0x00034CB0
		protected ECPublicBcpgKey(DerObjectIdentifier oid, ECPoint point)
		{
			this.point = new BigInteger(1, point.GetEncoded());
			this.oid = oid;
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x00035CDC File Offset: 0x00034CDC
		protected ECPublicBcpgKey(DerObjectIdentifier oid, BigInteger encodedPoint)
		{
			this.point = encodedPoint;
			this.oid = oid;
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x00035D00 File Offset: 0x00034D00
		public string Format
		{
			get
			{
				return "PGP";
			}
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x00035D14 File Offset: 0x00034D14
		public override byte[] GetEncoded()
		{
			byte[] array;
			try
			{
				array = base.GetEncoded();
			}
			catch (IOException)
			{
				array = null;
			}
			return array;
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x00035D4C File Offset: 0x00034D4C
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			byte[] encoded = this.oid.GetEncoded();
			bcpgOut.Write(encoded, 1, encoded.Length - 1);
			MPInteger mpinteger = new MPInteger(this.point);
			bcpgOut.WriteObject(mpinteger);
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000DAD RID: 3501 RVA: 0x00035D88 File Offset: 0x00034D88
		public virtual BigInteger EncodedPoint
		{
			get
			{
				return this.point;
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000DAE RID: 3502 RVA: 0x00035D9C File Offset: 0x00034D9C
		public virtual DerObjectIdentifier CurveOid
		{
			get
			{
				return this.oid;
			}
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x00035DB0 File Offset: 0x00034DB0
		protected static byte[] ReadBytesOfEncodedLength(BcpgInputStream bcpgIn)
		{
			int num = bcpgIn.ReadByte();
			if (num == 0 || num == 255)
			{
				throw new IOException("future extensions not yet implemented.");
			}
			byte[] array = new byte[num + 2];
			bcpgIn.ReadFully(array, 2, array.Length - 2);
			array[0] = 6;
			array[1] = (byte)num;
			return array;
		}

		// Token: 0x0400083D RID: 2109
		internal DerObjectIdentifier oid;

		// Token: 0x0400083E RID: 2110
		internal BigInteger point;
	}
}
