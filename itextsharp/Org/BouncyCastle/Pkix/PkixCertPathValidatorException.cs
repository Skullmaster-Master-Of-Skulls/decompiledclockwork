using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Pkix
{
	/// An exception indicating one of a variety of problems encountered when 
	/// validating a certification path. <br />
	/// <br />
	/// A <code>CertPathValidatorException</code> provides support for wrapping
	/// exceptions. The {@link #getCause getCause} method returns the throwable, 
	/// if any, that caused this exception to be thrown. <br />
	/// <br />
	/// A <code>CertPathValidatorException</code> may also include the 
	/// certification path that was being validated when the exception was thrown 
	/// and the index of the certificate in the certification path that caused the 
	/// exception to be thrown. Use the {@link #getCertPath getCertPath} and
	/// {@link #getIndex getIndex} methods to retrieve this information.<br />
	/// <br />
	/// <b>Concurrent Access</b><br />
	/// <br />
	/// Unless otherwise specified, the methods defined in this class are not
	/// thread-safe. Multiple threads that need to access a single
	/// object concurrently should synchronize amongst themselves and
	/// provide the necessary locking. Multiple threads each manipulating
	/// separate objects need not synchronize.
	///
	/// @see CertPathValidator
	// Token: 0x020001DC RID: 476
	public class PkixCertPathValidatorException : GeneralSecurityException
	{
		// Token: 0x060012C7 RID: 4807 RVA: 0x0006B39A File Offset: 0x0006A39A
		public PkixCertPathValidatorException()
		{
		}

		/// <summary>
		/// Creates a <code>PkixCertPathValidatorException</code> with the given detail
		/// message. A detail message is a <code>String</code> that describes this
		/// particular exception. 
		/// </summary>
		/// <param name="message">the detail message</param>
		// Token: 0x060012C8 RID: 4808 RVA: 0x0006B3A9 File Offset: 0x0006A3A9
		public PkixCertPathValidatorException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Creates a <code>PkixCertPathValidatorException</code> with the specified
		/// detail message and cause.
		/// </summary>
		/// <param name="message">the detail message</param>
		/// <param name="cause">the cause (which is saved for later retrieval by the
		/// {@link #getCause getCause()} method). (A <code>null</code>
		/// value is permitted, and indicates that the cause is
		/// nonexistent or unknown.)</param>
		// Token: 0x060012C9 RID: 4809 RVA: 0x0006B3B9 File Offset: 0x0006A3B9
		public PkixCertPathValidatorException(string message, Exception cause)
			: base(message)
		{
			this.cause = cause;
		}

		/// <summary>
		/// Creates a <code>PkixCertPathValidatorException</code> with the specified
		/// detail message, cause, certification path, and index.
		/// </summary>
		/// <param name="message">the detail message (or <code>null</code> if none)</param>
		/// <param name="cause">the cause (or <code>null</code> if none)</param>
		/// <param name="certPath">the certification path that was in the process of being
		/// validated when the error was encountered</param>
		/// <param name="index">the index of the certificate in the certification path that</param>																																																																																   * 
		// Token: 0x060012CA RID: 4810 RVA: 0x0006B3D0 File Offset: 0x0006A3D0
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

		/// <summary>
		/// Returns the detail message for this <code>CertPathValidatorException</code>.
		/// </summary>
		/// <returns>the detail message, or <code>null</code> if neither the message nor cause were specified</returns>
		// Token: 0x17000378 RID: 888
		// (get) Token: 0x060012CB RID: 4811 RVA: 0x0006B438 File Offset: 0x0006A438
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

		/// Returns the certification path that was being validated when the
		/// exception was thrown.
		///
		/// @return the <code>CertPath</code> that was being validated when the
		///         exception was thrown (or <code>null</code> if not specified)
		// Token: 0x17000379 RID: 889
		// (get) Token: 0x060012CC RID: 4812 RVA: 0x0006B466 File Offset: 0x0006A466
		public PkixCertPath CertPath
		{
			get
			{
				return this.certPath;
			}
		}

		/// Returns the index of the certificate in the certification path that
		/// caused the exception to be thrown. Note that the list of certificates in
		/// a <code>CertPath</code> is zero based. If no index has been set, -1 is
		/// returned.
		///
		/// @return the index that has been set, or -1 if none has been set
		// Token: 0x1700037A RID: 890
		// (get) Token: 0x060012CD RID: 4813 RVA: 0x0006B46E File Offset: 0x0006A46E
		public int Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x04000D49 RID: 3401
		private Exception cause;

		// Token: 0x04000D4A RID: 3402
		private PkixCertPath certPath;

		// Token: 0x04000D4B RID: 3403
		private int index = -1;
	}
}
