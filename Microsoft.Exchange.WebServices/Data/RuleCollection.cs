using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of rules.
	/// </summary>
	// Token: 0x02000094 RID: 148
	public sealed class RuleCollection : ComplexProperty, IEnumerable<Rule>, IEnumerable, IJsonCollectionDeserializer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.RuleCollection" /> class.
		/// </summary>
		// Token: 0x060006B3 RID: 1715 RVA: 0x00016DF7 File Offset: 0x00015DF7
		internal RuleCollection()
		{
			this.rules = new List<Rule>();
		}

		/// <summary>
		/// Gets a value indicating whether an Outlook rule blob exists in the user's
		/// mailbox. To update rules with EWS when the Outlook rule blob exists, call
		/// SetInboxRules passing true as the value of the removeOutlookBlob parameter.
		/// </summary>
		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x00016E0A File Offset: 0x00015E0A
		// (set) Token: 0x060006B5 RID: 1717 RVA: 0x00016E12 File Offset: 0x00015E12
		public bool OutlookRuleBlobExists
		{
			get
			{
				return this.outlookRuleBlobExists;
			}
			internal set
			{
				this.outlookRuleBlobExists = value;
			}
		}

		/// <summary>
		/// Gets the number of rules in this collection.
		/// </summary>
		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00016E1B File Offset: 0x00015E1B
		public int Count
		{
			get
			{
				return this.rules.Count;
			}
		}

		/// <summary>
		/// Gets the rule at the specified index in the collection.
		/// </summary>
		/// <param name="index">The index of the rule to get.</param>
		/// <returns>The rule at the specified index.</returns>
		// Token: 0x17000177 RID: 375
		public Rule this[int index]
		{
			get
			{
				if (index < 0 || index >= this.rules.Count)
				{
					throw new ArgumentOutOfRangeException("Index");
				}
				return this.rules[index];
			}
		}

		/// <summary>
		/// Tries to read element from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <returns>True if element was read.</returns>
		// Token: 0x060006B8 RID: 1720 RVA: 0x00016E54 File Offset: 0x00015E54
		internal override bool TryReadElementFromXml(EwsServiceXmlReader reader)
		{
			if (reader.IsStartElement(XmlNamespace.Types, "Rule"))
			{
				Rule rule = new Rule();
				rule.LoadFromXml(reader, "Rule");
				this.rules.Add(rule);
				return true;
			}
			return false;
		}

		/// <summary>
		/// Loads from json collection.
		/// </summary>
		/// <param name="jsonCollection">The json collection.</param>
		/// <param name="service">The service.</param>
		// Token: 0x060006B9 RID: 1721 RVA: 0x00016E90 File Offset: 0x00015E90
		void IJsonCollectionDeserializer.CreateFromJsonCollection(object[] jsonCollection, ExchangeService service)
		{
			foreach (object obj in jsonCollection)
			{
				JsonObject jsonObject = obj as JsonObject;
				if (jsonObject != null)
				{
					Rule rule = new Rule();
					rule.LoadFromJson(jsonObject, service);
					this.rules.Add(rule);
				}
			}
		}

		/// <summary>
		/// Loads from json collection to update the existing collection element.
		/// </summary>
		/// <param name="jsonCollection">The json collection.</param>
		/// <param name="service">The service.</param>
		// Token: 0x060006BA RID: 1722 RVA: 0x00016EDA File Offset: 0x00015EDA
		void IJsonCollectionDeserializer.UpdateFromJsonCollection(object[] jsonCollection, ExchangeService service)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Get an enumerator for the collection
		/// </summary>
		/// <returns>Enumerator</returns>
		// Token: 0x060006BB RID: 1723 RVA: 0x00016EE1 File Offset: 0x00015EE1
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		/// <summary>
		/// Get an enumerator for the collection
		/// </summary>
		/// <returns>Enumerator</returns>
		// Token: 0x060006BC RID: 1724 RVA: 0x00016EE9 File Offset: 0x00015EE9
		public IEnumerator<Rule> GetEnumerator()
		{
			return this.rules.GetEnumerator();
		}

		/// <summary>
		/// The OutlookRuleBlobExists flag.
		/// </summary>
		// Token: 0x04000226 RID: 550
		private bool outlookRuleBlobExists;

		/// <summary>
		/// The rules in the rule collection.
		/// </summary>
		// Token: 0x04000227 RID: 551
		private List<Rule> rules;
	}
}
