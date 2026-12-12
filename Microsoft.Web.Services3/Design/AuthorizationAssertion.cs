using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Principal;
using System.Web.Security;
using System.Xml;
using Microsoft.Web.Services3.Security;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x02000119 RID: 281
	public class AuthorizationAssertion : PolicyAssertion
	{
		// Token: 0x1700020B RID: 523
		// (get) Token: 0x0600093D RID: 2365 RVA: 0x0002717C File Offset: 0x0002617C
		// (set) Token: 0x0600093E RID: 2366 RVA: 0x00027184 File Offset: 0x00026184
		public string RoleProviderName
		{
			get
			{
				return this.roleProviderName;
			}
			set
			{
				this.roleProviderName = value;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x0600093F RID: 2367 RVA: 0x0002718D File Offset: 0x0002618D
		public Collection<AccessCheckRule> Rules
		{
			get
			{
				return this.rules;
			}
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x00027195 File Offset: 0x00026195
		public AuthorizationAssertion()
			: this(null)
		{
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0002719E File Offset: 0x0002619E
		public AuthorizationAssertion(string roleProviderName)
		{
			this.rules = new Collection<AccessCheckRule>();
			this.roleProviderName = roleProviderName;
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x000271B8 File Offset: 0x000261B8
		public override SoapFilter CreateClientInputFilter(FilterCreationContext context)
		{
			return null;
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x000271BB File Offset: 0x000261BB
		public override SoapFilter CreateClientOutputFilter(FilterCreationContext context)
		{
			return null;
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x000271BE File Offset: 0x000261BE
		public override SoapFilter CreateServiceInputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return new AuthorizationAssertion.AuthorizationFilter(this);
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x000271D4 File Offset: 0x000261D4
		public override SoapFilter CreateServiceOutputFilter(FilterCreationContext context)
		{
			return null;
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x000271D8 File Offset: 0x000261D8
		public override IEnumerable<KeyValuePair<string, Type>> GetExtensions()
		{
			return new KeyValuePair<string, Type>[]
			{
				new KeyValuePair<string, Type>("authorization", base.GetType())
			};
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0002720C File Offset: 0x0002620C
		public override void WriteXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			writer.WriteStartElement("authorization");
			if (this.roleProviderName != null)
			{
				PolicyAssertion.WriteAttribute<string>(writer, "roleProviderName", this.roleProviderName);
			}
			foreach (AccessCheckRule accessCheckRule in this.rules)
			{
				accessCheckRule.WriteXml(writer);
			}
			writer.WriteEndElement();
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x00027294 File Offset: 0x00026294
		public override void ReadXml(XmlReader reader, IDictionary<string, Type> extensions)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (extensions == null)
			{
				throw new ArgumentNullException("extensions");
			}
			PolicyAssertion.TryGetAttribute<string>(reader, "roleProviderName", ref this.roleProviderName);
			bool isEmptyElement = reader.IsEmptyElement;
			reader.ReadStartElement("authorization");
			if (!isEmptyElement)
			{
				while (reader.MoveToContent() == XmlNodeType.Element)
				{
					AccessCheckRule accessCheckRule = new AccessCheckRule();
					accessCheckRule.ReadXml(reader);
					this.rules.Add(accessCheckRule);
				}
				reader.ReadEndElement();
			}
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x00027310 File Offset: 0x00026310
		private RoleProvider GetRoleProvider()
		{
			RoleProvider roleProvider;
			if (this.roleProviderName != null)
			{
				if (!Roles.Enabled)
				{
					throw new InvalidOperationException(SR.GetString("WSE2122"));
				}
				roleProvider = Roles.Providers[this.roleProviderName];
				if (roleProvider == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, "Unable to use custom role provider for authorization because the role provider '{0}' is not defined.", new object[] { this.roleProviderName }));
				}
			}
			else
			{
				roleProvider = null;
			}
			return roleProvider;
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0002737C File Offset: 0x0002637C
		private static IPrincipal GetPrincipal(SoapEnvelope envelope, RoleProvider roleProvider)
		{
			CredentialSet ultimateReceiver = envelope.Context.Credentials.UltimateReceiver;
			SecurityToken uniqueClientToken = ultimateReceiver.GetUniqueClientToken();
			if (uniqueClientToken == null)
			{
				throw new InvalidOperationException("Identity token not found. Authorization assertion requires identity token to be supplied by security assertion that runs prior to authorization.");
			}
			IPrincipal principal;
			if (uniqueClientToken.Principal != null)
			{
				principal = uniqueClientToken.Principal;
			}
			else
			{
				principal = new AuthorizationAssertion.RoleProviderPrincipal(uniqueClientToken.Identity, roleProvider);
			}
			return principal;
		}

		// Token: 0x04000686 RID: 1670
		private Collection<AccessCheckRule> rules;

		// Token: 0x04000687 RID: 1671
		private string roleProviderName;

		// Token: 0x0200011A RID: 282
		private class RoleProviderPrincipal : IPrincipal
		{
			// Token: 0x0600094B RID: 2379 RVA: 0x000273CE File Offset: 0x000263CE
			public RoleProviderPrincipal(IIdentity identity, RoleProvider roleProvider)
			{
				if (identity == null)
				{
					throw new ArgumentNullException("identity");
				}
				this.identity = identity;
				this.roleProvider = roleProvider;
			}

			// Token: 0x1700020D RID: 525
			// (get) Token: 0x0600094C RID: 2380 RVA: 0x000273F2 File Offset: 0x000263F2
			public IIdentity Identity
			{
				get
				{
					return this.identity;
				}
			}

			// Token: 0x0600094D RID: 2381 RVA: 0x000273FA File Offset: 0x000263FA
			public bool IsInRole(string role)
			{
				return this.roleProvider != null && this.roleProvider.IsUserInRole(this.identity.Name, role);
			}

			// Token: 0x04000688 RID: 1672
			private IIdentity identity;

			// Token: 0x04000689 RID: 1673
			private RoleProvider roleProvider;
		}

		// Token: 0x0200011B RID: 283
		protected class AuthorizationFilter : SoapFilter
		{
			// Token: 0x0600094E RID: 2382 RVA: 0x0002741D File Offset: 0x0002641D
			public AuthorizationFilter(AuthorizationAssertion assertion)
			{
				this.roleProvider = assertion.GetRoleProvider();
				this.rules = new Collection<AccessCheckRule>(assertion.Rules);
			}

			// Token: 0x0600094F RID: 2383 RVA: 0x00027444 File Offset: 0x00026444
			public override SoapFilterResult ProcessMessage(SoapEnvelope envelope)
			{
				if (envelope == null)
				{
					throw new ArgumentNullException("envelope");
				}
				IPrincipal principal = AuthorizationAssertion.GetPrincipal(envelope, this.roleProvider);
				bool flag = false;
				foreach (AccessCheckRule accessCheckRule in this.rules)
				{
					if (accessCheckRule.TryCheckAccess(principal, out flag))
					{
						break;
					}
				}
				if (!flag)
				{
					throw new SecurityFault(string.Format(CultureInfo.InvariantCulture, "User '{0}' is not authorized to access the service.", new object[] { principal.Identity.Name }));
				}
				return SoapFilterResult.Continue;
			}

			// Token: 0x0400068A RID: 1674
			private RoleProvider roleProvider;

			// Token: 0x0400068B RID: 1675
			private Collection<AccessCheckRule> rules;
		}
	}
}
