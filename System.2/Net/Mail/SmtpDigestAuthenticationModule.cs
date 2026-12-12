using System;
using System.Collections;
using System.Security.Authentication.ExtendedProtection;
using System.Security.Permissions;

namespace System.Net.Mail
{
	// Token: 0x02000289 RID: 649
	internal class SmtpDigestAuthenticationModule : ISmtpAuthenticationModule
	{
		// Token: 0x06001838 RID: 6200 RVA: 0x0007B8D7 File Offset: 0x00079AD7
		internal SmtpDigestAuthenticationModule()
		{
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x0007B8EC File Offset: 0x00079AEC
		[EnvironmentPermission(SecurityAction.Assert, Unrestricted = true)]
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public Authorization Authenticate(string challenge, NetworkCredential credential, object sessionCookie, string spn, ChannelBinding channelBindingToken)
		{
			Hashtable hashtable = this.sessions;
			Authorization authorization;
			lock (hashtable)
			{
				NTAuthentication ntauthentication = this.sessions[sessionCookie] as NTAuthentication;
				if (ntauthentication == null)
				{
					if (credential == null)
					{
						return null;
					}
					ntauthentication = (this.sessions[sessionCookie] = new NTAuthentication(false, "WDigest", credential, spn, ContextFlags.Connection, channelBindingToken));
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
			return authorization;
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x0600183A RID: 6202 RVA: 0x0007B998 File Offset: 0x00079B98
		public string AuthenticationType
		{
			get
			{
				return "WDigest";
			}
		}

		// Token: 0x0600183B RID: 6203 RVA: 0x0007B99F File Offset: 0x00079B9F
		public void CloseContext(object sessionCookie)
		{
		}

		// Token: 0x0400183E RID: 6206
		private Hashtable sessions = new Hashtable();
	}
}
