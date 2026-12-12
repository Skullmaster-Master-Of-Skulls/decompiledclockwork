using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Web.Services3.Configuration;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x02000109 RID: 265
	public abstract class SecurityPolicyAssertion : PolicyAssertion
	{
		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060008B9 RID: 2233 RVA: 0x00025270 File Offset: 0x00024270
		// (set) Token: 0x060008BA RID: 2234 RVA: 0x00025278 File Offset: 0x00024278
		public string ClientActor
		{
			get
			{
				return this.clientActor;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.clientActor = value;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x0002528F File Offset: 0x0002428F
		// (set) Token: 0x060008BC RID: 2236 RVA: 0x00025297 File Offset: 0x00024297
		public string ServiceActor
		{
			get
			{
				return this.serviceActor;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.serviceActor = value;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x000252AE File Offset: 0x000242AE
		// (set) Token: 0x060008BE RID: 2238 RVA: 0x000252B6 File Offset: 0x000242B6
		public int TtlInSeconds
		{
			get
			{
				return this.ttlInSeconds;
			}
			set
			{
				if (value < 0 && value != -1)
				{
					throw new ArgumentOutOfRangeException("TtlInSeconds", SR.GetString("WSE060"));
				}
				this.ttlInSeconds = value;
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x000252DC File Offset: 0x000242DC
		// (set) Token: 0x060008C0 RID: 2240 RVA: 0x000252E4 File Offset: 0x000242E4
		public bool RequireDerivedKeys
		{
			get
			{
				return this.requireDerivedKeys;
			}
			set
			{
				this.requireDerivedKeys = value;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060008C1 RID: 2241 RVA: 0x000252ED File Offset: 0x000242ED
		// (set) Token: 0x060008C2 RID: 2242 RVA: 0x000252F5 File Offset: 0x000242F5
		public bool EstablishSecurityContext
		{
			get
			{
				return this.establishSecurityContext;
			}
			set
			{
				this.establishSecurityContext = value;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060008C3 RID: 2243 RVA: 0x000252FE File Offset: 0x000242FE
		// (set) Token: 0x060008C4 RID: 2244 RVA: 0x00025306 File Offset: 0x00024306
		public bool RenewExpiredSecurityContext
		{
			get
			{
				return this.renewExpiredSecurityContext;
			}
			set
			{
				this.renewExpiredSecurityContext = value;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060008C5 RID: 2245 RVA: 0x0002530F File Offset: 0x0002430F
		// (set) Token: 0x060008C6 RID: 2246 RVA: 0x00025317 File Offset: 0x00024317
		public MessageProtectionOrder MessageProtectionOrder
		{
			get
			{
				return this.messageProtectionOrder;
			}
			set
			{
				if (!MessageProtectionOrderHelper.IsDefined(value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.messageProtectionOrder = value;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x00025333 File Offset: 0x00024333
		// (set) Token: 0x060008C8 RID: 2248 RVA: 0x0002533B File Offset: 0x0002433B
		public bool RequireSignatureConfirmation
		{
			get
			{
				return this.requireSignatureConfirmation;
			}
			set
			{
				this.requireSignatureConfirmation = value;
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060008C9 RID: 2249 RVA: 0x00025344 File Offset: 0x00024344
		public EndpointProtectionRequirements Protection
		{
			get
			{
				return this.protection;
			}
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x0002534C File Offset: 0x0002434C
		protected SecurityPolicyAssertion()
		{
			this.protection = new EndpointProtectionRequirements();
			this.clientActor = string.Empty;
			this.serviceActor = string.Empty;
			this.establishSecurityContext = false;
			this.renewExpiredSecurityContext = true;
			this.ttlInSeconds = WebServicesConfiguration.SecurityConfiguration.DefaultTtlInSeconds;
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x000253A0 File Offset: 0x000243A0
		protected void WriteAttributes(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			PolicyAssertion.WriteAttribute<bool>(writer, "establishSecurityContext", this.establishSecurityContext);
			PolicyAssertion.WriteAttribute<bool>(writer, "renewExpiredSecurityContext", this.renewExpiredSecurityContext);
			PolicyAssertion.WriteAttribute<bool>(writer, "requireSignatureConfirmation", this.requireSignatureConfirmation);
			PolicyAssertion.WriteAttribute<MessageProtectionOrder>(writer, "messageProtectionOrder", this.messageProtectionOrder);
			PolicyAssertion.WriteAttribute<bool>(writer, "requireDerivedKeys", this.requireDerivedKeys);
			if (this.clientActor != null && this.clientActor.Length > 0)
			{
				PolicyAssertion.WriteAttribute<string>(writer, "clientActor", this.clientActor);
			}
			if (this.serviceActor != null && this.serviceActor.Length > 0)
			{
				PolicyAssertion.WriteAttribute<string>(writer, "serviceActor", this.serviceActor);
			}
			PolicyAssertion.WriteAttribute<int>(writer, "ttlInSeconds", this.ttlInSeconds);
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x00025470 File Offset: 0x00024470
		protected void ReadAttributes(XmlReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			PolicyAssertion.TryGetAttribute<bool>(reader, "establishSecurityContext", ref this.establishSecurityContext);
			PolicyAssertion.TryGetAttribute<bool>(reader, "renewExpiredSecurityContext", ref this.renewExpiredSecurityContext);
			PolicyAssertion.TryGetAttribute<bool>(reader, "requireSignatureConfirmation", ref this.requireSignatureConfirmation);
			PolicyAssertion.TryGetAttribute<MessageProtectionOrder>(reader, "messageProtectionOrder", ref this.messageProtectionOrder);
			PolicyAssertion.TryGetAttribute<bool>(reader, "requireDerivedKeys", ref this.requireDerivedKeys);
			PolicyAssertion.TryGetAttribute<string>(reader, "clientActor", ref this.clientActor);
			PolicyAssertion.TryGetAttribute<string>(reader, "serviceActor", ref this.serviceActor);
			PolicyAssertion.TryGetAttribute<int>(reader, "ttlInSeconds", ref this.ttlInSeconds);
			if (this.ttlInSeconds < 0 && this.ttlInSeconds != -1)
			{
				throw new ArgumentOutOfRangeException(SR.GetString("WSE060"), "ttlInSeconds");
			}
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x00025542 File Offset: 0x00024542
		protected void WriteElements(XmlWriter writer)
		{
			this.protection.WriteInnerXml(writer);
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x00025550 File Offset: 0x00024550
		protected void ReadElements(XmlReader reader, IDictionary<string, Type> extensions)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (extensions == null)
			{
				throw new ArgumentNullException("extensions");
			}
			this.protection.ReadInnerXml(reader);
		}

		// Token: 0x0400065C RID: 1628
		private bool establishSecurityContext;

		// Token: 0x0400065D RID: 1629
		private bool renewExpiredSecurityContext;

		// Token: 0x0400065E RID: 1630
		private bool requireSignatureConfirmation;

		// Token: 0x0400065F RID: 1631
		private MessageProtectionOrder messageProtectionOrder;

		// Token: 0x04000660 RID: 1632
		private bool requireDerivedKeys;

		// Token: 0x04000661 RID: 1633
		private EndpointProtectionRequirements protection;

		// Token: 0x04000662 RID: 1634
		private int ttlInSeconds;

		// Token: 0x04000663 RID: 1635
		private string clientActor;

		// Token: 0x04000664 RID: 1636
		private string serviceActor;
	}
}
