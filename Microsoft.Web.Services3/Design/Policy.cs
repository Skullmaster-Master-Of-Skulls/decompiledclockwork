using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml;
using Microsoft.Web.Services3.Security;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x02000137 RID: 311
	public class Policy : IPipelineProvider
	{
		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060009FD RID: 2557 RVA: 0x0002AFF6 File Offset: 0x00029FF6
		public Collection<PolicyAssertion> Assertions
		{
			get
			{
				return this.assertions;
			}
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x0002B000 File Offset: 0x0002A000
		public Policy(params PolicyAssertion[] assertions)
		{
			this.assertions = new Collection<PolicyAssertion>();
			if (assertions != null)
			{
				foreach (PolicyAssertion policyAssertion in assertions)
				{
					if (policyAssertion != null)
					{
						this.assertions.Add(policyAssertion);
					}
				}
			}
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x0002B044 File Offset: 0x0002A044
		public static Policy CreateWse2PipelinePolicy()
		{
			return new Wse2PipelinePolicy();
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x0002B04C File Offset: 0x0002A04C
		public Pipeline CreateClientPipeline(PipelineCreationContext context)
		{
			Collection<SoapFilter> collection = new Collection<SoapFilter>();
			Collection<SoapFilter> collection2 = new Collection<SoapFilter>();
			FilterCreationContext filterCreationContext = new FilterCreationContext(context, this);
			for (int i = this.assertions.Count - 1; i >= 0; i--)
			{
				SoapFilter soapFilter = this.assertions[i].CreateClientInputFilter(filterCreationContext);
				if (soapFilter != null)
				{
					collection.Add(soapFilter);
				}
				SoapFilter soapFilter2 = this.assertions[i].CreateClientOutputFilter(filterCreationContext);
				if (soapFilter2 != null)
				{
					collection2.Insert(0, soapFilter2);
				}
			}
			return new Pipeline(collection, collection2);
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x0002B0D0 File Offset: 0x0002A0D0
		public Pipeline CreateServicePipeline(PipelineCreationContext context)
		{
			Collection<SoapFilter> collection = new Collection<SoapFilter>();
			Collection<SoapFilter> collection2 = new Collection<SoapFilter>();
			FilterCreationContext filterCreationContext = new FilterCreationContext(context, this);
			for (int i = this.assertions.Count - 1; i >= 0; i--)
			{
				SoapFilter soapFilter = this.assertions[i].CreateServiceInputFilter(filterCreationContext);
				if (soapFilter != null)
				{
					collection.Add(soapFilter);
				}
				SoapFilter soapFilter2 = this.assertions[i].CreateServiceOutputFilter(filterCreationContext);
				if (soapFilter2 != null)
				{
					collection2.Insert(0, soapFilter2);
				}
			}
			return new Pipeline(collection, collection2);
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x0002B154 File Offset: 0x0002A154
		internal void WriteXml(XmlWriter writer, string policyName)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			writer.WriteStartElement("policy");
			if (policyName != null)
			{
				writer.WriteAttributeString("name", policyName);
			}
			foreach (PolicyAssertion policyAssertion in this.assertions)
			{
				policyAssertion.WriteXml(writer);
			}
			writer.WriteEndElement();
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x0002B1D0 File Offset: 0x0002A1D0
		internal static Policy ReadFrom(XmlReader reader, IDictionary<string, Type> extensions, out string policyName)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (extensions == null)
			{
				throw new ArgumentNullException("extensions");
			}
			policyName = null;
			if (!PolicyAssertion.TryGetAttribute<string>(reader, "name", ref policyName))
			{
				throw new FormatException("The 'policy' element in the policy file must specify the 'name' attribute.");
			}
			Policy policy = new Policy(new PolicyAssertion[0]);
			policy.ReadFrom(reader, extensions);
			return policy;
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x0002B22C File Offset: 0x0002A22C
		private void ReadFrom(XmlReader reader, IDictionary<string, Type> extensions)
		{
			bool isEmptyElement = reader.IsEmptyElement;
			reader.ReadStartElement("policy");
			if (!isEmptyElement)
			{
				while (reader.MoveToContent() == XmlNodeType.Element)
				{
					PolicyAssertion policyAssertion = PolicyAssertion.CreateExtensionInstance<PolicyAssertion>(reader.Name, extensions);
					policyAssertion.ReadXml(reader, extensions);
					this.Assertions.Add(policyAssertion);
				}
				reader.ReadEndElement();
			}
		}

		// Token: 0x040006AF RID: 1711
		private Collection<PolicyAssertion> assertions;
	}
}
