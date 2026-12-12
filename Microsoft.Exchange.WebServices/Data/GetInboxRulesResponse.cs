using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the response to a GetInboxRules operation.
	/// </summary>
	// Token: 0x0200016B RID: 363
	internal sealed class GetInboxRulesResponse : ServiceResponse
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.GetInboxRulesResponse" /> class.
		/// </summary>
		// Token: 0x060010B8 RID: 4280 RVA: 0x0003132A File Offset: 0x0003032A
		internal GetInboxRulesResponse()
		{
			this.ruleCollection = new RuleCollection();
		}

		/// <summary>
		/// Reads response elements from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		// Token: 0x060010B9 RID: 4281 RVA: 0x00031340 File Offset: 0x00030340
		internal override void ReadElementsFromXml(EwsServiceXmlReader reader)
		{
			reader.Read();
			this.ruleCollection.OutlookRuleBlobExists = reader.ReadElementValue<bool>(XmlNamespace.Messages, "OutlookRuleBlobExists");
			reader.Read();
			if (reader.IsStartElement(XmlNamespace.NotSpecified, "InboxRules"))
			{
				this.ruleCollection.LoadFromXml(reader, XmlNamespace.NotSpecified, "InboxRules");
			}
		}

		/// <summary>
		/// Gets the rule collection in the response.
		/// </summary>
		// Token: 0x1700037B RID: 891
		// (get) Token: 0x060010BA RID: 4282 RVA: 0x00031390 File Offset: 0x00030390
		internal RuleCollection Rules
		{
			get
			{
				return this.ruleCollection;
			}
		}

		/// <summary>
		/// Rule collection.
		/// </summary>
		// Token: 0x040009C3 RID: 2499
		private RuleCollection ruleCollection;
	}
}
