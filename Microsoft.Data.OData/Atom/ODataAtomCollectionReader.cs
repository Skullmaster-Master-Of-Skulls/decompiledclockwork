using System;
using System.Xml;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// OData collection reader for ATOM format.
	/// </summary>
	// Token: 0x02000227 RID: 551
	internal sealed class ODataAtomCollectionReader : ODataCollectionReaderCore
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomInputContext">The input to read the payload from.</param>
		/// <param name="expectedItemTypeReference">The expected type reference for the items in the collection.</param>
		// Token: 0x06001143 RID: 4419 RVA: 0x00040C6D File Offset: 0x0003EE6D
		internal ODataAtomCollectionReader(ODataAtomInputContext atomInputContext, IEdmTypeReference expectedItemTypeReference)
			: base(atomInputContext, expectedItemTypeReference, null)
		{
			this.atomInputContext = atomInputContext;
			this.atomCollectionDeserializer = new ODataAtomCollectionDeserializer(atomInputContext);
		}

		/// <summary>
		/// Implementation of the collection reader logic when in state 'Start'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.None    - assumes that the Xml reader has not been used yet.
		/// Post-Condition: Any                 - the next node after the collection element node or the empty collection element node.
		/// </remarks>
		// Token: 0x06001144 RID: 4420 RVA: 0x00040C8C File Offset: 0x0003EE8C
		protected override bool ReadAtStartImplementation()
		{
			this.atomCollectionDeserializer.ReadPayloadStart();
			bool flag;
			ODataCollectionStart odataCollectionStart = this.atomCollectionDeserializer.ReadCollectionStart(out flag);
			base.EnterScope(ODataCollectionReaderState.CollectionStart, odataCollectionStart, flag);
			return true;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'CollectionStart'.
		/// </summary>
		/// <returns>true if more nodes can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  Any - the next node after the collection element or the empty collection element node.
		/// Post-Condition: Any - the next node after the end tag of the item or the collection.
		/// </remarks>
		// Token: 0x06001145 RID: 4421 RVA: 0x00040CBC File Offset: 0x0003EEBC
		protected override bool ReadAtCollectionStartImplementation()
		{
			this.atomCollectionDeserializer.SkipToElementInODataNamespace();
			if (this.atomCollectionDeserializer.XmlReader.NodeType == XmlNodeType.EndElement || base.IsCollectionElementEmpty)
			{
				this.atomCollectionDeserializer.ReadCollectionEnd();
				base.ReplaceScope(ODataCollectionReaderState.CollectionEnd, this.Item);
			}
			else
			{
				object obj = this.atomCollectionDeserializer.ReadCollectionItem(base.ExpectedItemTypeReference, base.CollectionValidator);
				base.EnterScope(ODataCollectionReaderState.Value, obj);
			}
			return true;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'Value'.
		/// </summary>
		/// <returns>true if more nodes can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  Any - the next node after the end tag of the item. 
		/// Post-Condition: Any - the next node after the end tag of the item or the collection. 
		/// </remarks>
		// Token: 0x06001146 RID: 4422 RVA: 0x00040D2C File Offset: 0x0003EF2C
		protected override bool ReadAtValueImplementation()
		{
			this.atomCollectionDeserializer.SkipToElementInODataNamespace();
			if (this.atomInputContext.XmlReader.NodeType == XmlNodeType.EndElement)
			{
				this.atomCollectionDeserializer.ReadCollectionEnd();
				base.PopScope(ODataCollectionReaderState.Value);
				base.ReplaceScope(ODataCollectionReaderState.CollectionEnd, this.Item);
			}
			else
			{
				object obj = this.atomCollectionDeserializer.ReadCollectionItem(base.ExpectedItemTypeReference, base.CollectionValidator);
				base.ReplaceScope(ODataCollectionReaderState.Value, obj);
			}
			return true;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'CollectionEnd'.
		/// </summary>
		/// <returns>false since no more nodes can be read from the reader after the collection ends.</returns>
		/// <remarks>
		/// Pre-Condition: Any - the next node after the end tag of the collection element.
		/// Post-Condtion: XmlNodeType.None  - the reader is at the end of the input.
		/// </remarks>
		// Token: 0x06001147 RID: 4423 RVA: 0x00040D9A File Offset: 0x0003EF9A
		protected override bool ReadAtCollectionEndImplementation()
		{
			this.atomCollectionDeserializer.ReadPayloadEnd();
			base.PopScope(ODataCollectionReaderState.CollectionEnd);
			base.ReplaceScope(ODataCollectionReaderState.Completed, null);
			return false;
		}

		/// <summary>The input to read the payload from.</summary>
		// Token: 0x0400065C RID: 1628
		private readonly ODataAtomInputContext atomInputContext;

		/// <summary>The collection deserializer to use to read from the input.</summary>
		// Token: 0x0400065D RID: 1629
		private readonly ODataAtomCollectionDeserializer atomCollectionDeserializer;
	}
}
