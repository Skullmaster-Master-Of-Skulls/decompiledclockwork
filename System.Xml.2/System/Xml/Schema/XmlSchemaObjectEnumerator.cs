using System;
using System.Collections;

namespace System.Xml.Schema
{
	/// <summary>Represents the enumerator for the <see cref="T:System.Xml.Schema.XmlSchemaObjectCollection" />.</summary>
	// Token: 0x020002A4 RID: 676
	public class XmlSchemaObjectEnumerator : IEnumerator
	{
		// Token: 0x06002761 RID: 10081 RVA: 0x000CF8B6 File Offset: 0x000CDAB6
		internal XmlSchemaObjectEnumerator(IEnumerator enumerator)
		{
			this.enumerator = enumerator;
		}

		/// <summary>Resets the enumerator to the start of the collection.</summary>
		// Token: 0x06002762 RID: 10082 RVA: 0x000CF8C5 File Offset: 0x000CDAC5
		public void Reset()
		{
			this.enumerator.Reset();
		}

		/// <summary>Moves to the next item in the collection.</summary>
		/// <returns>
		///     <see langword="false" /> at the end of the collection.</returns>
		// Token: 0x06002763 RID: 10083 RVA: 0x000CF8D2 File Offset: 0x000CDAD2
		public bool MoveNext()
		{
			return this.enumerator.MoveNext();
		}

		/// <summary>Gets the current <see cref="T:System.Xml.Schema.XmlSchemaObject" /> in the collection.</summary>
		/// <returns>The current <see cref="T:System.Xml.Schema.XmlSchemaObject" />.</returns>
		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06002764 RID: 10084 RVA: 0x000CF8DF File Offset: 0x000CDADF
		public XmlSchemaObject Current
		{
			get
			{
				return (XmlSchemaObject)this.enumerator.Current;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Schema.XmlSchemaObjectEnumerator.Reset" />.</summary>
		// Token: 0x06002765 RID: 10085 RVA: 0x000CF8F1 File Offset: 0x000CDAF1
		void IEnumerator.Reset()
		{
			this.enumerator.Reset();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Schema.XmlSchemaObjectEnumerator.MoveNext" />.</summary>
		/// <returns>The next <see cref="T:System.Xml.Schema.XmlSchemaObject" />.</returns>
		// Token: 0x06002766 RID: 10086 RVA: 0x000CF8FE File Offset: 0x000CDAFE
		bool IEnumerator.MoveNext()
		{
			return this.enumerator.MoveNext();
		}

		/// <summary>For a description of this member, see <see cref="P:System.Xml.Schema.XmlSchemaObjectEnumerator.Current" />.</summary>
		/// <returns>The current <see cref="T:System.Xml.Schema.XmlSchemaObject" />.</returns>
		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06002767 RID: 10087 RVA: 0x000CF90B File Offset: 0x000CDB0B
		object IEnumerator.Current
		{
			get
			{
				return this.enumerator.Current;
			}
		}

		// Token: 0x04001125 RID: 4389
		private IEnumerator enumerator;
	}
}
