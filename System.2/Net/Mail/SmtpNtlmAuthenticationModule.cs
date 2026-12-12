using System;
using System.Collections;
using System.Security.Authentication.ExtendedProtection;
using System.Security.Permissions;

namespace System.Net.Mail
{
	// Token: 0x0200028F RID: 655
	internal class SmtpNtlmAuthenticationModule : ISmtpAuthenticationModule
	{
		// Token: 0x06001866 RID: 6246 RVA: 0x0007C29C File Offset: 0x0007A49C
		internal SmtpNtlmAuthenticationModule()
		{
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x0007C2B0 File Offset: 0x0007A4B0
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
					NTAuthentication ntauthentication = this.sessions[sessionCookie] as NTAuthentication;
					if (ntauthentication == null)
					{
						if (credential == null)
						{
							return null;
						}
						ntauthentication = (this.sessions[sessionCookie] = new NTAuthentication(false, "Ntlm", credential, spn, ContextFlags.Connection, channelBindingToken));
					}
					string outgoingBlob = ntauthentication.GetOutgoingBlob(challenge);
					if (!ntauthentication.IsCompleted)
					{
						authorization = new Authorization(outgoingBlob, false);
					}
					else
					{
						this.sessions.Remove(sessionCookie);
						authorization = new Authorization(outgoingBlob, true);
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

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06001868 RID: 6248 RVA: 0x0007C39C File Offset: 0x0007A59C
		public string AuthenticationType
		{
			get
			{
				return "ntlm";
			}
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x0007C3A3 File Offset: 0x0007A5A3
		public void CloseContext(object sessionCookie)
		{
		}

		// Token: 0x04001845 RID: 6213
		private Hashtable sessions = new Hashtable();
	}
}
