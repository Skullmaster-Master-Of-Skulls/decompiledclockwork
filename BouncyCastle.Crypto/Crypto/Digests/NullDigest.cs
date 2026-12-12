using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020002C5 RID: 709
	public class NullDigest : IDigest
	{
		// Token: 0x1700039F RID: 927
		// (get) Token: 0x060011BB RID: 4539 RVA: 0x00049564 File Offset: 0x00048564
		public string AlgorithmName
		{
			get
			{
				return "NULL";
			}
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x00049578 File Offset: 0x00048578
		public int GetByteLength()
		{
			return 0;
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x00049588 File Offset: 0x00048588
		public int GetDigestSize()
		{
			return (int)this.bOut.Length;
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x000495A4 File Offset: 0x000485A4
		public void Update(byte b)
		{
			this.bOut.WriteByte(b);
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x000495C0 File Offset: 0x000485C0
		public void BlockUpdate(byte[] inBytes, int inOff, int len)
		{
			this.bOut.Write(inBytes, inOff, len);
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x000495DC File Offset: 0x000485DC
		public int DoFinal(byte[] outBytes, int outOff)
		{
			byte[] array = this.bOut.ToArray();
			array.CopyTo(outBytes, outOff);
			this.Reset();
			return array.Length;
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x00049608 File Offset: 0x00048608
		public void Reset()
		{
			this.bOut.SetLength(0L);
		}

		// Token: 0x04000B1C RID: 2844
		private readonly MemoryStream bOut = new MemoryStream();
	}
}
