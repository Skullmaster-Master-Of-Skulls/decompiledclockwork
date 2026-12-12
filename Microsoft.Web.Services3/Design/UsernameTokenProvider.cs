using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x02000146 RID: 326
	public class UsernameTokenProvider : TokenProvider<UsernameToken>
	{
		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x0002C2DB File Offset: 0x0002B2DB
		// (set) Token: 0x06000A47 RID: 2631 RVA: 0x0002C2E3 File Offset: 0x0002B2E3
		public string Username
		{
			get
			{
				return this.username;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.username = value;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x0002C2FA File Offset: 0x0002B2FA
		// (set) Token: 0x06000A49 RID: 2633 RVA: 0x0002C302 File Offset: 0x0002B302
		public string Password
		{
			get
			{
				return this.password;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.password = value;
			}
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x0002C319 File Offset: 0x0002B319
		public UsernameTokenProvider()
		{
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x0002C321 File Offset: 0x0002B321
		public UsernameTokenProvider(string username, string password)
		{
			if (username == null)
			{
				throw new ArgumentNullException("username");
			}
			if (password == null)
			{
				throw new ArgumentNullException("password");
			}
			this.Username = username;
			this.Password = password;
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0002C354 File Offset: 0x0002B354
		public override IEnumerable<KeyValuePair<string, Type>> GetExtensions()
		{
			return new KeyValuePair<string, Type>[]
			{
				new KeyValuePair<string, Type>("username", base.GetType())
			};
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x0002C385 File Offset: 0x0002B385
		public override UsernameToken GetToken()
		{
			return new UsernameToken(this.username, this.password, PasswordOption.SendPlainText);
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x0002C39C File Offset: 0x0002B39C
		public override void WriteXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			writer.WriteStartElement("username");
			writer.WriteAttributeString("username", this.username);
			writer.WriteAttributeString("password", this.password);
			writer.WriteEndElement();
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x0002C3EC File Offset: 0x0002B3EC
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
			bool isEmptyElement = reader.IsEmptyElement;
			PolicyAssertion.TryGetAttribute<string>(reader, "username", ref this.username);
			PolicyAssertion.TryGetAttribute<string>(reader, "password", ref this.password);
			reader.ReadStartElement("username");
			if (!isEmptyElement)
			{
				reader.ReadEndElement();
			}
		}

		// Token: 0x040006BF RID: 1727
		private string username;

		// Token: 0x040006C0 RID: 1728
		private string password;
	}
}
