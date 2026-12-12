using System;
using System.Text;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x02000350 RID: 848
	public abstract class PbeParametersGenerator
	{
		// Token: 0x0600166B RID: 5739 RVA: 0x00080FC8 File Offset: 0x0007FFC8
		public virtual void Init(byte[] password, byte[] salt, int iterationCount)
		{
			if (password == null)
			{
				throw new ArgumentNullException("password");
			}
			if (salt == null)
			{
				throw new ArgumentNullException("salt");
			}
			this.mPassword = Arrays.Clone(password);
			this.mSalt = Arrays.Clone(salt);
			this.mIterationCount = iterationCount;
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x0600166C RID: 5740 RVA: 0x00081010 File Offset: 0x00080010
		public virtual byte[] Password
		{
			get
			{
				return Arrays.Clone(this.mPassword);
			}
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x00081028 File Offset: 0x00080028
		[Obsolete("Use 'Password' property")]
		public byte[] GetPassword()
		{
			return this.Password;
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x0600166E RID: 5742 RVA: 0x0008103C File Offset: 0x0008003C
		public virtual byte[] Salt
		{
			get
			{
				return Arrays.Clone(this.mSalt);
			}
		}

		// Token: 0x0600166F RID: 5743 RVA: 0x00081054 File Offset: 0x00080054
		[Obsolete("Use 'Salt' property")]
		public byte[] GetSalt()
		{
			return this.Salt;
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06001670 RID: 5744 RVA: 0x00081068 File Offset: 0x00080068
		public virtual int IterationCount
		{
			get
			{
				return this.mIterationCount;
			}
		}

		// Token: 0x06001671 RID: 5745
		[Obsolete("Use version with 'algorithm' parameter")]
		public abstract ICipherParameters GenerateDerivedParameters(int keySize);

		// Token: 0x06001672 RID: 5746
		public abstract ICipherParameters GenerateDerivedParameters(string algorithm, int keySize);

		// Token: 0x06001673 RID: 5747
		[Obsolete("Use version with 'algorithm' parameter")]
		public abstract ICipherParameters GenerateDerivedParameters(int keySize, int ivSize);

		// Token: 0x06001674 RID: 5748
		public abstract ICipherParameters GenerateDerivedParameters(string algorithm, int keySize, int ivSize);

		// Token: 0x06001675 RID: 5749
		public abstract ICipherParameters GenerateDerivedMacParameters(int keySize);

		// Token: 0x06001676 RID: 5750 RVA: 0x0008107C File Offset: 0x0008007C
		public static byte[] Pkcs5PasswordToBytes(char[] password)
		{
			if (password == null)
			{
				return new byte[0];
			}
			return Strings.ToByteArray(password);
		}

		// Token: 0x06001677 RID: 5751 RVA: 0x0008109C File Offset: 0x0008009C
		[Obsolete("Use version taking 'char[]' instead")]
		public static byte[] Pkcs5PasswordToBytes(string password)
		{
			if (password == null)
			{
				return new byte[0];
			}
			return Strings.ToByteArray(password);
		}

		// Token: 0x06001678 RID: 5752 RVA: 0x000810BC File Offset: 0x000800BC
		public static byte[] Pkcs5PasswordToUtf8Bytes(char[] password)
		{
			if (password == null)
			{
				return new byte[0];
			}
			return Encoding.UTF8.GetBytes(password);
		}

		// Token: 0x06001679 RID: 5753 RVA: 0x000810E0 File Offset: 0x000800E0
		[Obsolete("Use version taking 'char[]' instead")]
		public static byte[] Pkcs5PasswordToUtf8Bytes(string password)
		{
			if (password == null)
			{
				return new byte[0];
			}
			return Encoding.UTF8.GetBytes(password);
		}

		// Token: 0x0600167A RID: 5754 RVA: 0x00081104 File Offset: 0x00080104
		public static byte[] Pkcs12PasswordToBytes(char[] password)
		{
			return PbeParametersGenerator.Pkcs12PasswordToBytes(password, false);
		}

		// Token: 0x0600167B RID: 5755 RVA: 0x00081118 File Offset: 0x00080118
		public static byte[] Pkcs12PasswordToBytes(char[] password, bool wrongPkcs12Zero)
		{
			if (password == null || password.Length < 1)
			{
				return new byte[wrongPkcs12Zero ? 2 : 0];
			}
			byte[] array = new byte[(password.Length + 1) * 2];
			Encoding.BigEndianUnicode.GetBytes(password, 0, password.Length, array, 0);
			return array;
		}

		// Token: 0x04000E44 RID: 3652
		protected byte[] mPassword;

		// Token: 0x04000E45 RID: 3653
		protected byte[] mSalt;

		// Token: 0x04000E46 RID: 3654
		protected int mIterationCount;
	}
}
