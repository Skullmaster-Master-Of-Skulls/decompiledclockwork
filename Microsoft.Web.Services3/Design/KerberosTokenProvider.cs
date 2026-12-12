using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x02000125 RID: 293
	public class KerberosTokenProvider : TokenProvider<KerberosToken>
	{
		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x00027DBC File Offset: 0x00026DBC
		// (set) Token: 0x06000979 RID: 2425 RVA: 0x00027DC4 File Offset: 0x00026DC4
		public string TargetPrincipal
		{
			get
			{
				return this.targetPrincipal;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.targetPrincipal = value;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x00027DDB File Offset: 0x00026DDB
		// (set) Token: 0x0600097B RID: 2427 RVA: 0x00027DE3 File Offset: 0x00026DE3
		public ImpersonationLevel ImpersonationLevel
		{
			get
			{
				return this.impersonationLevel;
			}
			set
			{
				if (!ImpersonationLevelHelper.IsDefined(value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.impersonationLevel = value;
			}
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x00027DFF File Offset: 0x00026DFF
		public KerberosTokenProvider()
			: this("host/localhost")
		{
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x00027E0C File Offset: 0x00026E0C
		public KerberosTokenProvider(string targetPrincipal)
			: this(targetPrincipal, ImpersonationLevel.Identification)
		{
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x00027E16 File Offset: 0x00026E16
		public KerberosTokenProvider(string targetPrincipal, ImpersonationLevel impersonationLevel)
		{
			this.ImpersonationLevel = impersonationLevel;
			this.targetPrincipal = targetPrincipal;
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x00027E2C File Offset: 0x00026E2C
		public override KerberosToken GetToken()
		{
			return new KerberosToken(this.targetPrincipal, this.impersonationLevel);
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x00027E40 File Offset: 0x00026E40
		public override IEnumerable<KeyValuePair<string, Type>> GetExtensions()
		{
			return new KeyValuePair<string, Type>[]
			{
				new KeyValuePair<string, Type>("kerberos", base.GetType())
			};
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x00027E74 File Offset: 0x00026E74
		public override void WriteXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			writer.WriteStartElement("kerberos");
			writer.WriteAttributeString("targetPrincipal", this.targetPrincipal);
			writer.WriteAttributeString("impersonationLevel", this.impersonationLevel.ToString());
			writer.WriteEndElement();
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x00027ECC File Offset: 0x00026ECC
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
			PolicyAssertion.TryGetAttribute<string>(reader, "targetPrincipal", ref this.targetPrincipal);
			PolicyAssertion.TryGetAttribute<ImpersonationLevel>(reader, "impersonationLevel", ref this.impersonationLevel);
			reader.ReadStartElement("kerberos");
			if (!isEmptyElement)
			{
				reader.ReadEndElement();
			}
		}

		// Token: 0x04000693 RID: 1683
		private string targetPrincipal;

		// Token: 0x04000694 RID: 1684
		private ImpersonationLevel impersonationLevel;
	}
}
