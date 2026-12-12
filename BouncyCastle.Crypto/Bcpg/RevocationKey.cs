using System;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000211 RID: 529
	public class RevocationKey : SignatureSubpacket
	{
		// Token: 0x06000D28 RID: 3368 RVA: 0x0003381C File Offset: 0x0003281C
		public RevocationKey(bool isCritical, bool isLongLength, byte[] data)
			: base(SignatureSubpacketTag.RevocationKey, isCritical, isLongLength, data)
		{
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x00033834 File Offset: 0x00032834
		public RevocationKey(bool isCritical, RevocationKeyTag signatureClass, PublicKeyAlgorithmTag keyAlgorithm, byte[] fingerprint)
			: base(SignatureSubpacketTag.RevocationKey, isCritical, false, RevocationKey.CreateData(signatureClass, keyAlgorithm, fingerprint))
		{
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x00033854 File Offset: 0x00032854
		private static byte[] CreateData(RevocationKeyTag signatureClass, PublicKeyAlgorithmTag keyAlgorithm, byte[] fingerprint)
		{
			byte[] array = new byte[2 + fingerprint.Length];
			array[0] = (byte)signatureClass;
			array[1] = (byte)keyAlgorithm;
			Array.Copy(fingerprint, 0, array, 2, fingerprint.Length);
			return array;
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000D2B RID: 3371 RVA: 0x00033884 File Offset: 0x00032884
		public virtual RevocationKeyTag SignatureClass
		{
			get
			{
				return (RevocationKeyTag)base.GetData()[0];
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x0003389C File Offset: 0x0003289C
		public virtual PublicKeyAlgorithmTag Algorithm
		{
			get
			{
				return (PublicKeyAlgorithmTag)base.GetData()[1];
			}
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x000338B4 File Offset: 0x000328B4
		public virtual byte[] GetFingerprint()
		{
			byte[] data = base.GetData();
			byte[] array = new byte[data.Length - 2];
			Array.Copy(data, 2, array, 0, array.Length);
			return array;
		}
	}
}
