using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an operation to delete an existing rule.
	/// </summary>
	// Token: 0x0200009B RID: 155
	public sealed class DeleteRuleOperation : RuleOperation
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.DeleteRuleOperation" /> class.
		/// </summary>
		// Token: 0x06000732 RID: 1842 RVA: 0x00018C18 File Offset: 0x00017C18
		public DeleteRuleOperation()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.DeleteRuleOperation" /> class.
		/// </summary>
		/// <param name="ruleId">The Id of the inbox rule to delete.</param>
		// Token: 0x06000733 RID: 1843 RVA: 0x00018C20 File Offset: 0x00017C20
		public DeleteRuleOperation(string ruleId)
		{
			this.ruleId = ruleId;
		}

		/// <summary>
		/// Gets or sets the Id of the rule to delete.
		/// </summary>
		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x00018C2F File Offset: 0x00017C2F
		// (set) Token: 0x06000735 RID: 1845 RVA: 0x00018C37 File Offset: 0x00017C37
		public string RuleId
		{
			get
			{
				return this.ruleId;
			}
			set
			{
				this.SetFieldValue<string>(ref this.ruleId, value);
			}
		}

		/// <summary>
		/// Writes elements to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000736 RID: 1846 RVA: 0x00018C46 File Offset: 0x00017C46
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			writer.WriteElementValue(XmlNamespace.Types, "RuleId", this.RuleId);
		}

		/// <summary>
		/// Serializes the property to a Json value.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x06000737 RID: 1847 RVA: 0x00018C5C File Offset: 0x00017C5C
		internal override object InternalToJson(ExchangeService service)
		{
			return new JsonObject { { "RuleId", this.RuleId } };
		}

		/// <summary>
		///  Validates this instance.
		/// </summary>
		// Token: 0x06000738 RID: 1848 RVA: 0x00018C81 File Offset: 0x00017C81
		internal override void InternalValidate()
		{
			EwsUtilities.ValidateParam(this.ruleId, "RuleId");
		}

		/// <summary>
		/// Gets the Xml element name of the DeleteRuleOperation object.
		/// </summary>
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000739 RID: 1849 RVA: 0x00018C93 File Offset: 0x00017C93
		internal override string XmlElementName
		{
			get
			{
				return "DeleteRuleOperation";
			}
		}

		/// <summary>
		/// Id of the inbox rule to delete.
		/// </summary>
		// Token: 0x0400025D RID: 605
		private string ruleId;
	}
}
