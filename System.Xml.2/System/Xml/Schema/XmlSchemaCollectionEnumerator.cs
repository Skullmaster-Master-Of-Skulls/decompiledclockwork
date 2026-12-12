using System;
using System.Collections;

namespace System.Xml.Schema
{
	/// <summary>Supports a simple iteration over a collection. This class cannot be inherited. </summary>
	// Token: 0x02000277 RID: 631
	public sealed class XmlSchemaCollectionEnumerator : IEnumerator
	{
		// Token: 0x060025F7 RID: 9719 RVA: 0x000CD91A File Offset: 0x000CBB1A
		internal XmlSchemaCollectionEnumerator(Hashtable collection)
		{
			this.enumerator = collection.GetEnumerator();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Schema.XmlSchemaCollectionEnumerator.System#Collections#IEnumerator#Reset" />.</summary>
		// Token: 0x060025F8 RID: 9720 RVA: 0x000CD92E File Offset: 0x000CBB2E
		void IEnumerator.Reset()
		{
			this.enumerator.Reset();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Schema.XmlSchemaCollectionEnumerator.MoveNext" />.</summary>
		/// <returns>Returns the next node.</returns>
		// Token: 0x060025F9 RID: 9721 RVA: 0x000CD93B File Offset: 0x000CBB3B
		bool IEnumerator.MoveNext()
		{
			return this.enumerator.MoveNext();
		}

		/// <summary>Advances the enumerator to the next schema in the collection.</summary>
		/// <returns>
		///     <see langword="true" /> if the move was successful; <see langword="false" /> if the enumerator has passed the end of the collection.</returns>
		// Token: 0x060025FA RID: 9722 RVA: 0x000CD948 File Offset: 0x000CBB48
		public bool MoveNext()
		{
			return this.enumerator.MoveNext();
		}

		/// <summary>For a description of this member, see <see cref="P:System.Xml.Schema.XmlSchemaCollectionEnumerator.Current" />.</summary>
		/// <returns>Returns the current node.</returns>
		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x060025FB RID: 9723 RVA: 0x000CD955 File Offset: 0x000CBB55
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		/// <summary>Gets the current <see cref="T:System.Xml.Schema.XmlSchema" /> in the collection.</summary>
		/// <returns>The current <see langword="XmlSchema" /> in the collection.</returns>
		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x060025FC RID: 9724 RVA: 0x000CD960 File Offset: 0x000CBB60
		public XmlSchema Current
		{
			get
			{
				XmlSchemaCollectionNode xmlSchemaCollectionNode = (XmlSchemaCollectionNode)this.enumerator.Value;
				if (xmlSchemaCollectionNode != null)
				{
					return xmlSchemaCollectionNode.Schema;
				}
				return null;
			}
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x060025FD RID: 9725 RVA: 0x000CD98C File Offset: 0x000CBB8C
		internal XmlSchemaCollectionNode CurrentNode
		{
			get
			{
				return (XmlSchemaCollectionNode)this.enumerator.Value;
			}
		}

		// Token: 0x04001094 RID: 4244
		private IDictionaryEnumerator enumerator;
	}
}
