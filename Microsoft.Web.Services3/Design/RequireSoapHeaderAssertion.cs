using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Web.Services3.Security;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x02000138 RID: 312
	public class RequireSoapHeaderAssertion : PolicyAssertion
	{
		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000A05 RID: 2565 RVA: 0x0002B280 File Offset: 0x0002A280
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000A06 RID: 2566 RVA: 0x0002B288 File Offset: 0x0002A288
		public string Namespace
		{
			get
			{
				return this.ns;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000A07 RID: 2567 RVA: 0x0002B290 File Offset: 0x0002A290
		public string Actor
		{
			get
			{
				return this.actor;
			}
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x0002B298 File Offset: 0x0002A298
		public RequireSoapHeaderAssertion()
		{
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x0002B2A0 File Offset: 0x0002A2A0
		public RequireSoapHeaderAssertion(string name, string ns)
			: this(name, ns, null)
		{
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x0002B2AB File Offset: 0x0002A2AB
		public RequireSoapHeaderAssertion(string name, string ns, string actor)
		{
			this.name = name;
			this.ns = ns;
			this.actor = actor;
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x0002B2C8 File Offset: 0x0002A2C8
		public override SoapFilter CreateClientInputFilter(FilterCreationContext context)
		{
			return null;
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x0002B2CB File Offset: 0x0002A2CB
		public override SoapFilter CreateClientOutputFilter(FilterCreationContext context)
		{
			return null;
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x0002B2CE File Offset: 0x0002A2CE
		public override SoapFilter CreateServiceInputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return new RequireSoapHeaderAssertion.RequireSoapHeaderFilter(this);
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x0002B2E4 File Offset: 0x0002A2E4
		public override SoapFilter CreateServiceOutputFilter(FilterCreationContext context)
		{
			return null;
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x0002B2E8 File Offset: 0x0002A2E8
		public override IEnumerable<KeyValuePair<string, Type>> GetExtensions()
		{
			return new KeyValuePair<string, Type>[]
			{
				new KeyValuePair<string, Type>("requireSoapHeader", base.GetType())
			};
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x0002B31C File Offset: 0x0002A31C
		public override void WriteXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			writer.WriteStartElement("requireSoapHeader");
			if (this.name != null)
			{
				PolicyAssertion.WriteAttribute<string>(writer, "name", this.name);
			}
			if (this.ns != null)
			{
				PolicyAssertion.WriteAttribute<string>(writer, "namespace", this.ns);
			}
			if (this.actor.Length != 0 && this.actor != null)
			{
				PolicyAssertion.WriteAttribute<string>(writer, "actor", this.actor);
			}
			writer.WriteEndElement();
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x0002B3A0 File Offset: 0x0002A3A0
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
			PolicyAssertion.TryGetAttribute<string>(reader, "actor", ref this.actor);
			PolicyAssertion.TryGetAttribute<string>(reader, "name", ref this.name);
			PolicyAssertion.TryGetAttribute<string>(reader, "namespace", ref this.ns);
			if (this.name == null || this.ns == null)
			{
				throw new FormatException("RequireSoapHeader assertion requires 'name' and 'namespace' attributes to be specified.");
			}
			bool isEmptyElement = reader.IsEmptyElement;
			reader.ReadStartElement("requireSoapHeader");
			if (!isEmptyElement)
			{
				reader.ReadEndElement();
			}
		}

		// Token: 0x040006B0 RID: 1712
		private string name;

		// Token: 0x040006B1 RID: 1713
		private string ns;

		// Token: 0x040006B2 RID: 1714
		private string actor;

		// Token: 0x02000139 RID: 313
		protected class RequireSoapHeaderFilter : SoapFilter
		{
			// Token: 0x06000A12 RID: 2578 RVA: 0x0002B438 File Offset: 0x0002A438
			public RequireSoapHeaderFilter(RequireSoapHeaderAssertion assertion)
			{
				if (assertion == null)
				{
					throw new ArgumentNullException("assertion");
				}
				if (assertion.Name == null)
				{
					throw new ArgumentNullException("assertion.Name");
				}
				if (assertion.Namespace == null)
				{
					throw new ArgumentNullException("assertion.Namespace");
				}
				this.name = assertion.Name;
				this.ns = assertion.Namespace;
				this.actor = ((assertion.Actor == null) ? string.Empty : assertion.Actor);
			}

			// Token: 0x06000A13 RID: 2579 RVA: 0x0002B4B4 File Offset: 0x0002A4B4
			public override SoapFilterResult ProcessMessage(SoapEnvelope envelope)
			{
				if (envelope == null)
				{
					throw new ArgumentNullException("envelope");
				}
				bool flag = false;
				if (envelope.Header != null)
				{
					for (int i = 0; i < envelope.Header.ChildNodes.Count; i++)
					{
						XmlElement xmlElement = envelope.Header.ChildNodes[i] as XmlElement;
						if (xmlElement != null && xmlElement.NamespaceURI == this.ns && xmlElement.LocalName == this.name && envelope.CurrentSoap.GetActorAttribute(xmlElement) == this.actor)
						{
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					return SoapFilterResult.Continue;
				}
				if (this.actor.Length == 0)
				{
					throw new SecurityFault(string.Format(CultureInfo.InvariantCulture, "Header {0}:{1} for ultimate recipient is required but not present in the message.", new object[] { this.ns, this.name }));
				}
				throw new SecurityFault(string.Format(CultureInfo.InvariantCulture, "Header {0}:{1} for actor '{2}' is required but not present in the message.", new object[] { this.ns, this.name, this.actor }));
			}

			// Token: 0x040006B3 RID: 1715
			private string name;

			// Token: 0x040006B4 RID: 1716
			private string ns;

			// Token: 0x040006B5 RID: 1717
			private string actor;
		}
	}
}
