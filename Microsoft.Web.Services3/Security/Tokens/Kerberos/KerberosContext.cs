using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;

namespace Microsoft.Web.Services3.Security.Tokens.Kerberos
{
	// Token: 0x02000245 RID: 581
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public abstract class KerberosContext : IDisposable
	{
		// Token: 0x0600115D RID: 4445 RVA: 0x0004C834 File Offset: 0x0004B834
		protected KerberosContext()
		{
			this._tsExpiry = new SECURITY_INTEGER();
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x0004C860 File Offset: 0x0004B860
		~KerberosContext()
		{
			this.Dispose(false);
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x0600115F RID: 4447 RVA: 0x0004C890 File Offset: 0x0004B890
		public virtual string ClientPrincipalName
		{
			get
			{
				if (this.ContinueNeeded)
				{
					throw new InvalidOperationException(SR.GetString("WSE1400"));
				}
				if (this._cname == null)
				{
					this.InitializeNames();
				}
				return this._cname;
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06001160 RID: 4448 RVA: 0x0004C8BE File Offset: 0x0004B8BE
		// (set) Token: 0x06001161 RID: 4449 RVA: 0x0004C8C6 File Offset: 0x0004B8C6
		protected IntPtr Context
		{
			get
			{
				return this._context;
			}
			set
			{
				this._context = value;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06001162 RID: 4450
		public abstract bool ContinueNeeded { get; }

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06001163 RID: 4451 RVA: 0x0004C8CF File Offset: 0x0004B8CF
		// (set) Token: 0x06001164 RID: 4452 RVA: 0x0004C8D7 File Offset: 0x0004B8D7
		internal KerberosCredential Credential
		{
			get
			{
				return this._credential;
			}
			set
			{
				this._credential = value;
			}
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x0004C8E0 File Offset: 0x0004B8E0
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x0004C8EC File Offset: 0x0004B8EC
		private void Dispose(bool disposing)
		{
			if (!this._disposed)
			{
				lock (this)
				{
					if (!this._disposed)
					{
						try
						{
							if (this._context != IntPtr.Zero)
							{
								NativeMethods.DeleteSecurityContext(this._context);
							}
							if (disposing && this._credential != null)
							{
								this._credential.Dispose();
								this._credential = null;
							}
						}
						finally
						{
							if (this._context != IntPtr.Zero)
							{
								Marshal.FreeHGlobal(this._context);
								this._context = IntPtr.Zero;
							}
						}
						this._disposed = true;
						if (disposing)
						{
							GC.SuppressFinalize(this);
						}
					}
				}
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06001167 RID: 4455 RVA: 0x0004C9B0 File Offset: 0x0004B9B0
		internal SECURITY_INTEGER Expiry
		{
			get
			{
				return this._tsExpiry;
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06001168 RID: 4456 RVA: 0x0004C9B8 File Offset: 0x0004B9B8
		public DateTime ExpirationTime
		{
			get
			{
				if (this.ContinueNeeded)
				{
					throw new InvalidOperationException(SR.GetString("WSE1400"));
				}
				if (this._expirationTime == DateTime.MaxValue && this._tsExpiry.HighPart > 0 && this._tsExpiry.LowPart > 0U)
				{
					SECURITY_INTEGER security_INTEGER = new SECURITY_INTEGER();
					security_INTEGER.LowPart = 0U;
					security_INTEGER.HighPart = 0;
					if (NativeMethods.LocalFileTimeToFileTime(this._tsExpiry, security_INTEGER) == 0U)
					{
						throw new SecurityException(Utility.GetWinErrorMessage("LocalFileTimeToFileTime", (uint)Marshal.GetLastWin32Error()));
					}
					this._expirationTime = Utility.TimestampToDateTime(security_INTEGER);
				}
				return this._expirationTime;
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06001169 RID: 4457
		public abstract ImpersonationLevel ImpersonationLevel { get; }

		// Token: 0x0600116A RID: 4458 RVA: 0x0004CA58 File Offset: 0x0004BA58
		private void InitializeNames()
		{
			SecPkgContext_NativeNames secPkgContext_NativeNames = default(SecPkgContext_NativeNames);
			secPkgContext_NativeNames.cname = "";
			secPkgContext_NativeNames.sname = "";
			uint num = NativeMethods.QueryContextAttributes(this._context, SecPkgAttr.SECPKG_ATTR_NATIVE_NAMES, ref secPkgContext_NativeNames);
			if (num != 0U)
			{
				throw new SecurityException(Utility.GetStatusMessage("QueryContextAttributes", num));
			}
			this._cname = secPkgContext_NativeNames.cname;
			this._sname = secPkgContext_NativeNames.sname;
			GC.KeepAlive(this);
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x0600116B RID: 4459
		public abstract bool RequireMutualAuthentication { get; }

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x0600116C RID: 4460 RVA: 0x0004CACC File Offset: 0x0004BACC
		public virtual byte[] SessionKey
		{
			get
			{
				if (this.ContinueNeeded)
				{
					throw new InvalidOperationException(SR.GetString("WSE1400"));
				}
				if (this._sessionKey == null)
				{
					if (Environment.OSVersion.Version.Major == 5 && Environment.OSVersion.Version.Minor == 0)
					{
						throw new InvalidOperationException(SR.GetString("WSE909"));
					}
					SecPkgContext_SessionKey secPkgContext_SessionKey = default(SecPkgContext_SessionKey);
					try
					{
						secPkgContext_SessionKey.SessionKeyLength = 0U;
						secPkgContext_SessionKey.SessionKey = IntPtr.Zero;
						uint num = NativeMethods.QueryContextAttributes(this._context, SecPkgAttr.SECPKG_ATTR_SESSION_KEY, ref secPkgContext_SessionKey);
						if (num != 0U)
						{
							throw new SecurityException(Utility.GetStatusMessage("QueryContextAttributes", num));
						}
						this._sessionKey = Utility.BufferToByteArray(secPkgContext_SessionKey.SessionKey, secPkgContext_SessionKey.SessionKeyLength);
					}
					finally
					{
						NativeMethods.FreeContextBuffer(secPkgContext_SessionKey.SessionKey);
					}
					GC.KeepAlive(this);
				}
				return this._sessionKey;
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x0600116D RID: 4461 RVA: 0x0004CBB4 File Offset: 0x0004BBB4
		public virtual string TargetPrincipalName
		{
			get
			{
				if (this.ContinueNeeded)
				{
					throw new InvalidOperationException(SR.GetString("WSE1400"));
				}
				if (this._sname == null)
				{
					this.InitializeNames();
				}
				return this._sname;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x0600116E RID: 4462
		public abstract WindowsPrincipal WindowsPrincipal { get; }

		// Token: 0x040009C8 RID: 2504
		private IntPtr _context = IntPtr.Zero;

		// Token: 0x040009C9 RID: 2505
		private string _cname;

		// Token: 0x040009CA RID: 2506
		private string _sname;

		// Token: 0x040009CB RID: 2507
		private byte[] _sessionKey;

		// Token: 0x040009CC RID: 2508
		private bool _disposed;

		// Token: 0x040009CD RID: 2509
		private KerberosCredential _credential;

		// Token: 0x040009CE RID: 2510
		private SECURITY_INTEGER _tsExpiry;

		// Token: 0x040009CF RID: 2511
		private DateTime _expirationTime = DateTime.MaxValue;
	}
}
