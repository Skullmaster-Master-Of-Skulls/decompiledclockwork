using System;
using System.Globalization;
using System.Security.Principal;
using System.Xml;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x02000107 RID: 263
	public sealed class AccessCheckRule
	{
		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060008A2 RID: 2210 RVA: 0x00024C8C File Offset: 0x00023C8C
		public bool IsAllowRule
		{
			get
			{
				return this.isAllowRule;
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060008A3 RID: 2211 RVA: 0x00024C94 File Offset: 0x00023C94
		public string User
		{
			get
			{
				return this.user;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060008A4 RID: 2212 RVA: 0x00024C9C File Offset: 0x00023C9C
		public string Role
		{
			get
			{
				return this.role;
			}
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00024CA4 File Offset: 0x00023CA4
		public AccessCheckRule()
			: this(true)
		{
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x00024CAD File Offset: 0x00023CAD
		public AccessCheckRule(bool isAllowRule)
			: this(isAllowRule, null)
		{
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x00024CB7 File Offset: 0x00023CB7
		public AccessCheckRule(bool isAllowRule, string user)
			: this(isAllowRule, user, null)
		{
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x00024CC2 File Offset: 0x00023CC2
		public AccessCheckRule(bool isAllowRule, string user, string role)
		{
			this.isAllowRule = isAllowRule;
			this.user = user;
			this.role = role;
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00024CE0 File Offset: 0x00023CE0
		public bool TryCheckAccess(IPrincipal principal, out bool accessCheckResult)
		{
			if (principal == null)
			{
				throw new ArgumentNullException("principal");
			}
			bool flag = this.IsRuleMatching(principal);
			accessCheckResult = flag && this.isAllowRule;
			return flag;
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x00024D14 File Offset: 0x00023D14
		private bool IsRuleMatching(IPrincipal principal)
		{
			bool flag = false;
			string text = ((principal.Identity == null) ? null : principal.Identity.Name);
			if (this.user == "*" || string.Compare(this.user, text, StringComparison.OrdinalIgnoreCase) == 0)
			{
				flag = true;
			}
			else if (this.role != null && principal.IsInRole(this.role))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00024D78 File Offset: 0x00023D78
		internal void WriteXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			if (this.isAllowRule)
			{
				writer.WriteStartElement("allow");
			}
			else
			{
				writer.WriteStartElement("deny");
			}
			if (this.user != null)
			{
				PolicyAssertion.WriteAttribute<string>(writer, "user", this.user);
			}
			if (this.role != null)
			{
				PolicyAssertion.WriteAttribute<string>(writer, "role", this.role);
			}
			writer.WriteEndElement();
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00024DEC File Offset: 0x00023DEC
		internal void ReadXml(XmlReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (reader.Name == "allow")
			{
				this.isAllowRule = true;
			}
			else
			{
				if (!(reader.Name == "deny"))
				{
					throw new FormatException(string.Format(CultureInfo.CurrentCulture, "'allow' or 'deny' element was expected, but the '{0}' element was found.", new object[] { reader.Name }));
				}
				this.isAllowRule = false;
			}
			PolicyAssertion.TryGetAttribute<string>(reader, "user", ref this.user);
			PolicyAssertion.TryGetAttribute<string>(reader, "role", ref this.role);
			bool isEmptyElement = reader.IsEmptyElement;
			reader.ReadStartElement();
			if (!isEmptyElement)
			{
				reader.ReadEndElement();
			}
		}

		// Token: 0x04000659 RID: 1625
		private bool isAllowRule;

		// Token: 0x0400065A RID: 1626
		private string user;

		// Token: 0x0400065B RID: 1627
		private string role;
	}
}
