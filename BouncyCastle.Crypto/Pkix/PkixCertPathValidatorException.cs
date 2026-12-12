using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Pkix
{
	// Token: 0x020005E0 RID: 1504
	[Serializable]
	public class PkixCertPathValidatorException : GeneralSecurityException
	{
		// Token: 0x06002F34 RID: 12084 RVA: 0x000FA354 File Offset: 0x000F9354
		public PkixCertPathValidatorException()
		{
		}

		// Token: 0x06002F35 RID: 12085 RVA: 0x000FA370 File Offset: 0x000F9370
		public PkixCertPathValidatorException(string message)
			: base(message)
		{
		}

		// Token: 0x06002F36 RID: 12086 RVA: 0x000FA38C File Offset: 0x000F938C
		public PkixCertPathValidatorException(string message, Exception cause)
			: base(message)
		{
			this.cause = cause;
		}

		// Token: 0x06002F37 RID: 12087 RVA: 0x000FA3B0 File Offset: 0x000F93B0
		public PkixCertPathValidatorException(string message, Exception cause, PkixCertPath certPath, int index)
			: base(message)
		{
			if (certPath == null && index != -1)
			{
				throw new ArgumentNullException("certPath = null and index != -1");
			}
			if (index < -1 || (certPath != null && index >= certPath.Certificates.Count))
			{
				throw new IndexOutOfRangeException(" index < -1 or out of bound of certPath.getCertificates()");
			}
			this.cause = cause;
			this.certPath = certPath;
			this.index = index;
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06002F38 RID: 12088 RVA: 0x000FA418 File Offset: 0x000F9418
		public override string Message
		{
			get
			{
				string message = base.Message;
				if (message != null)
				{
					return message;
				}
				if (this.cause != null)
				{
					return this.cause.Message;
				}
				return null;
			}
		}

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06002F39 RID: 12089 RVA: 0x000FA448 File Offset: 0x000F9448
		public PkixCertPath CertPath
		{
			get
			{
				return this.certPath;
			}
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06002F3A RID: 12090 RVA: 0x000FA45C File Offset: 0x000F945C
		public int Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x0400173F RID: 5951
		private Exception cause;

		// Token: 0x04001740 RID: 5952
		private PkixCertPath certPath;

		// Token: 0x04001741 RID: 5953
		private int index = -1;
	}
}
