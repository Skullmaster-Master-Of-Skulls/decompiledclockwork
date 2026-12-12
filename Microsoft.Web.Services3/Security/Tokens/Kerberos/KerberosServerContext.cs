using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;

namespace Microsoft.Web.Services3.Security.Tokens.Kerberos
{
	// Token: 0x0200024A RID: 586
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public sealed class KerberosServerContext : KerberosContext
	{
		// Token: 0x06001180 RID: 4480 RVA: 0x0004D1F8 File Offset: 0x0004C1F8
		public KerberosServerContext()
			: this(false, ImpersonationLevel.Identification)
		{
		}

		// Token: 0x06001181 RID: 4481 RVA: 0x0004D204 File Offset: 0x0004C204
		public KerberosServerContext(bool requireMutualAuthentication, ImpersonationLevel level)
		{
			base.Credential = new KerberosCredential(CredentialUse.SECPKG_CRED_INBOUND);
			AscReq ascReq = AscReq.ASC_REQ_ALLOCATE_MEMORY;
			switch (level)
			{
			case ImpersonationLevel.Identification:
				ascReq |= AscReq.ASC_REQ_IDENTIFY;
				break;
			case ImpersonationLevel.Delegation:
				ascReq |= AscReq.ASC_REQ_DELEGATE;
				break;
			}
			if (requireMutualAuthentication)
			{
				ascReq |= AscReq.ASC_REQ_MUTUAL_AUTH;
			}
			this._flags = (uint)ascReq;
		}

		// Token: 0x06001182 RID: 4482 RVA: 0x0004D264 File Offset: 0x0004C264
		public byte[] AcceptContext(byte[] inToken)
		{
			if (inToken == null || inToken.Length == 0)
			{
				throw new ArgumentNullException("inToken");
			}
			if (!this.ContinueNeeded)
			{
				throw new InvalidOperationException();
			}
			IntPtr intPtr = IntPtr.Zero;
			KerberosInputBuffer kerberosInputBuffer = null;
			KerberosOutputBuffer kerberosOutputBuffer = null;
			byte[] array = null;
			try
			{
				if (base.Context == IntPtr.Zero)
				{
					intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(SecHandle)));
				}
				kerberosInputBuffer = new KerberosInputBuffer(inToken);
				uint num = 0U;
				kerberosOutputBuffer = new KerberosOutputBuffer();
				uint num2 = 0U;
				base.Expiry.LowPart = 0U;
				base.Expiry.HighPart = 0;
				uint num3 = NativeMethods.AcceptSecurityContext(base.Credential.CredentialHandle, base.Context, kerberosInputBuffer.Buffer, this._flags, num, (base.Context == IntPtr.Zero) ? intPtr : base.Context, kerberosOutputBuffer.Buffer, ref num2, base.Expiry);
				if (num3 == 0U)
				{
					this._continueNeeded = false;
					if ((num2 & 524288U) > 0U)
					{
						this._impersonationLevel = ImpersonationLevel.Identification;
					}
					else if ((num2 & 1U) > 0U)
					{
						this._impersonationLevel = ImpersonationLevel.Delegation;
					}
					else
					{
						this._impersonationLevel = ImpersonationLevel.Impersonation;
					}
					this._requireMutualAuthentication = (num2 & 2U) > 0U;
				}
				else if (num3 != 590610U)
				{
					throw new SecurityException(Utility.GetStatusMessage("AcceptSecurityContext", num3));
				}
				if (base.Context == IntPtr.Zero)
				{
					base.Context = intPtr;
					intPtr = IntPtr.Zero;
				}
				array = kerberosOutputBuffer.Token;
			}
			finally
			{
				if (kerberosOutputBuffer != null)
				{
					kerberosOutputBuffer.Dispose();
				}
				if (kerberosInputBuffer != null)
				{
					kerberosInputBuffer.Dispose();
				}
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
			GC.KeepAlive(this);
			return array;
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06001183 RID: 4483 RVA: 0x0004D414 File Offset: 0x0004C414
		public override bool ContinueNeeded
		{
			get
			{
				return this._continueNeeded;
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06001184 RID: 4484 RVA: 0x0004D41C File Offset: 0x0004C41C
		public override ImpersonationLevel ImpersonationLevel
		{
			get
			{
				if (this.ContinueNeeded)
				{
					throw new InvalidOperationException(SR.GetString("WSE1400"));
				}
				return this._impersonationLevel;
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x0004D43C File Offset: 0x0004C43C
		public override bool RequireMutualAuthentication
		{
			get
			{
				if (this.ContinueNeeded)
				{
					throw new InvalidOperationException(SR.GetString("WSE1400"));
				}
				return this._requireMutualAuthentication;
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06001186 RID: 4486 RVA: 0x0004D45C File Offset: 0x0004C45C
		public override WindowsPrincipal WindowsPrincipal
		{
			get
			{
				if (this.ContinueNeeded)
				{
					throw new InvalidOperationException(SR.GetString("WSE1400"));
				}
				if (this._windowsPrincipal == null)
				{
					IntPtr zero = IntPtr.Zero;
					try
					{
						uint num = NativeMethods.QuerySecurityContextToken(base.Context, ref zero);
						if (num != 0U)
						{
							throw new SecurityException(Utility.GetStatusMessage("QuerySecurityContextToken", num));
						}
						this._windowsPrincipal = new WindowsPrincipal(new WindowsIdentity(zero, "Kerberos", WindowsAccountType.Normal, true));
					}
					finally
					{
						if (zero != IntPtr.Zero)
						{
							NativeMethods.CloseHandle(zero);
						}
					}
					GC.KeepAlive(this);
				}
				return this._windowsPrincipal;
			}
		}

		// Token: 0x040009DB RID: 2523
		private ImpersonationLevel _impersonationLevel;

		// Token: 0x040009DC RID: 2524
		private WindowsPrincipal _windowsPrincipal;

		// Token: 0x040009DD RID: 2525
		private bool _continueNeeded = true;

		// Token: 0x040009DE RID: 2526
		private bool _requireMutualAuthentication;

		// Token: 0x040009DF RID: 2527
		private uint _flags;
	}
}
