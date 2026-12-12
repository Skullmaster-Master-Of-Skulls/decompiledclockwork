using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;

namespace Microsoft.Web.Services3.Security.Tokens.Kerberos
{
	// Token: 0x02000246 RID: 582
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public sealed class KerberosClientContext : KerberosContext
	{
		// Token: 0x0600116F RID: 4463 RVA: 0x0004CBE2 File Offset: 0x0004BBE2
		public KerberosClientContext(string targetPrincipalName)
			: this(targetPrincipalName, false, ImpersonationLevel.Identification)
		{
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x0004CBF0 File Offset: 0x0004BBF0
		public KerberosClientContext(string targetPrincipalName, bool requireMutualAuthentication, ImpersonationLevel level)
		{
			base.Credential = new KerberosCredential(CredentialUse.SECPKG_CRED_OUTBOUND);
			this._targetPrincipalName = targetPrincipalName;
			IscReq iscReq = (IscReq)284;
			switch (level)
			{
			case ImpersonationLevel.Impersonation:
				goto IL_004A;
			case ImpersonationLevel.Delegation:
				iscReq |= IscReq.ISC_REQ_DELEGATE;
				goto IL_004A;
			}
			iscReq |= IscReq.ISC_REQ_IDENTIFY;
			IL_004A:
			if (requireMutualAuthentication)
			{
				iscReq |= IscReq.ISC_REQ_MUTUAL_AUTH;
			}
			this._flags = (uint)iscReq;
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06001171 RID: 4465 RVA: 0x0004CC55 File Offset: 0x0004BC55
		public override bool ContinueNeeded
		{
			get
			{
				return this._continueNeeded;
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06001172 RID: 4466 RVA: 0x0004CC5D File Offset: 0x0004BC5D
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

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06001173 RID: 4467 RVA: 0x0004CC7D File Offset: 0x0004BC7D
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

		// Token: 0x06001174 RID: 4468 RVA: 0x0004CC9D File Offset: 0x0004BC9D
		public byte[] InitializeContext()
		{
			return this.InitializeContext(null);
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x0004CCA8 File Offset: 0x0004BCA8
		public byte[] InitializeContext(byte[] inToken)
		{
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
				uint num = 0U;
				if (inToken != null)
				{
					kerberosInputBuffer = new KerberosInputBuffer(inToken);
				}
				kerberosOutputBuffer = new KerberosOutputBuffer();
				if (base.Context == IntPtr.Zero)
				{
					intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(SecHandle)));
				}
				uint num2 = 0U;
				base.Expiry.LowPart = 0U;
				base.Expiry.HighPart = 0;
				uint num3 = NativeMethods.InitializeSecurityContext(base.Credential.CredentialHandle, base.Context, this._targetPrincipalName, this._flags, 0U, num, (kerberosInputBuffer == null) ? IntPtr.Zero : kerberosInputBuffer.Buffer, 0U, (base.Context == IntPtr.Zero) ? intPtr : base.Context, kerberosOutputBuffer.Buffer, ref num2, base.Expiry);
				if (num3 == 0U)
				{
					this._continueNeeded = false;
					if ((num2 & 131072U) > 0U)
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
					throw new SecurityException(Utility.GetStatusMessage("InitializeSecurityContext", num3));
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
				if (kerberosInputBuffer != null)
				{
					kerberosInputBuffer.Dispose();
				}
				if (kerberosOutputBuffer != null)
				{
					kerberosOutputBuffer.Dispose();
				}
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
			GC.KeepAlive(this);
			return array;
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06001176 RID: 4470 RVA: 0x0004CE58 File Offset: 0x0004BE58
		public override WindowsPrincipal WindowsPrincipal
		{
			get
			{
				if (this._windowsPrincipal == null)
				{
					this._windowsPrincipal = new WindowsPrincipal(WindowsIdentity.GetCurrent());
				}
				return this._windowsPrincipal;
			}
		}

		// Token: 0x040009D0 RID: 2512
		private string _targetPrincipalName;

		// Token: 0x040009D1 RID: 2513
		private ImpersonationLevel _impersonationLevel;

		// Token: 0x040009D2 RID: 2514
		private WindowsPrincipal _windowsPrincipal;

		// Token: 0x040009D3 RID: 2515
		private bool _continueNeeded = true;

		// Token: 0x040009D4 RID: 2516
		private uint _flags;

		// Token: 0x040009D5 RID: 2517
		private bool _requireMutualAuthentication;
	}
}
