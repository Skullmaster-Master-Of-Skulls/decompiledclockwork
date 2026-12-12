using System;
using System.Collections;
using System.Security.Authentication.ExtendedProtection;
using System.Security.Permissions;
using System.Text;

namespace System.Net.Mail
{
	// Token: 0x0200028D RID: 653
	internal class SmtpLoginAuthenticationModule : ISmtpAuthenticationModule
	{
		// Token: 0x0600185D RID: 6237 RVA: 0x0007BF57 File Offset: 0x0007A157
		internal SmtpLoginAuthenticationModule()
		{
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x0007BF6C File Offset: 0x0007A16C
		[EnvironmentPermission(SecurityAction.Assert, Unrestricted = true)]
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public Authorization Authenticate(string challenge, NetworkCredential credential, object sessionCookie, string spn, ChannelBinding channelBindingToken)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Web, this, "Authenticate", null);
			}
			Authorization authorization;
			try
			{
				Hashtable hashtable = this.sessions;
				lock (hashtable)
				{
					NetworkCredential networkCredential = this.sessions[sessionCookie] as NetworkCredential;
					if (networkCredential == null)
					{
						if (credential == null || credential is SystemNetworkCredential)
						{
							authorization = null;
						}
						else
						{
							this.sessions[sessionCookie] = credential;
							string text = credential.UserName;
							string domain = credential.Domain;
							if (domain != null && domain.Length > 0)
							{
								text = domain + "\\" + text;
							}
							authorization = new Authorization(Convert.ToBase64String(Encoding.UTF8.GetBytes(text)), false);
						}
					}
					else
					{
						this.sessions.Remove(sessionCookie);
						authorization = new Authorization(Convert.ToBase64String(Encoding.UTF8.GetBytes(networkCredential.Password)), true);
					}
				}
			}
			finally
			{
				if (Logging.On)
				{
					Logging.Exit(Logging.Web, this, "Authenticate", null);
				}
			}
			return authorization;
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x0600185F RID: 6239 RVA: 0x0007C08C File Offset: 0x0007A28C
		public string AuthenticationType
		{
			get
			{
				return "login";
			}
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x0007C093 File Offset: 0x0007A293
		public void CloseContext(object sessionCookie)
		{
		}

		// Token: 0x04001843 RID: 6211
		private Hashtable sessions = new Hashtable();
	}
}
