using System;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of conversation items.
	/// </summary>
	// Token: 0x02000049 RID: 73
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class ConversationNodeCollection : ComplexPropertyCollection<ConversationNode>, IJsonCollectionDeserializer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ConversationNodeCollection" /> class.
		/// </summary>
		/// <param name="propertySet">The property set.</param>
		// Token: 0x06000345 RID: 837 RVA: 0x0000C81E File Offset: 0x0000B81E
		internal ConversationNodeCollection(PropertySet propertySet)
		{
			this.propertySet = propertySet;
		}

		/// <summary>
		/// Creates the complex property.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <returns>ConversationItem.</returns>
		// Token: 0x06000346 RID: 838 RVA: 0x0000C82D File Offset: 0x0000B82D
		internal override ConversationNode CreateComplexProperty(string xmlElementName)
		{
			return new ConversationNode(this.propertySet);
		}

		/// <summary>
		/// Creates the default complex property.
		/// </summary>
		/// <returns>ConversationItem.</returns>
		// Token: 0x06000347 RID: 839 RVA: 0x0000C83A File Offset: 0x0000B83A
		internal override ConversationNode CreateDefaultComplexProperty()
		{
			return new ConversationNode(this.propertySet);
		}

		/// <summary>
		/// Gets the name of the collection item XML element.
		/// </summary>
		/// <param name="complexProperty">The complex property.</param>
		/// <returns>XML element name.</returns>
		// Token: 0x06000348 RID: 840 RVA: 0x0000C847 File Offset: 0x0000B847
		internal override string GetCollectionItemXmlElementName(ConversationNode complexProperty)
		{
			return complexProperty.GetXmlElementName();
		}

		/// <summary>
		/// Loads from json collection.
		/// </summary>
		/// <param name="jsonCollection">The json collection.</param>
		/// <param name="service">The service.</param>
		// Token: 0x06000349 RID: 841 RVA: 0x0000C850 File Offset: 0x0000B850
		void IJsonCollectionDeserializer.CreateFromJsonCollection(object[] jsonCollection, ExchangeService service)
		{
			foreach (object obj in jsonCollection)
			{
				JsonObject jsonObject = obj as JsonObject;
				if (jsonObject != null)
				{
					ConversationNode conversationNode = new ConversationNode(this.propertySet);
					conversationNode.LoadFromJson(jsonObject, service);
					base.InternalAdd(conversationNode);
				}
			}
		}

		/// <summary>
		/// Loads from json collection to update the existing collection element.
		/// </summary>
		/// <param name="jsonCollection">The json collection.</param>
		/// <param name="service">The service.</param>
		// Token: 0x0600034A RID: 842 RVA: 0x0000C89B File Offset: 0x0000B89B
		void IJsonCollectionDeserializer.UpdateFromJsonCollection(object[] jsonCollection, ExchangeService service)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04000169 RID: 361
		private PropertySet propertySet;
	}
}
