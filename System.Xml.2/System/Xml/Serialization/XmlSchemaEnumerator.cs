using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	/// <summary>Enables iteration over a collection of <see cref="T:System.Xml.Schema.XmlSchema" /> objects. </summary>
	// Token: 0x020001A6 RID: 422
	public class XmlSchemaEnumerator : IEnumerator<XmlSchema>, IDisposable, IEnumerator
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSchemaEnumerator" /> class. </summary>
		/// <param name="list">The <see cref="T:System.Xml.Serialization.XmlSchemas" /> object you want to iterate over.</param>
		// Token: 0x06001C1D RID: 7197 RVA: 0x00083B5F File Offset: 0x00081D5F
		public XmlSchemaEnumerator(XmlSchemas list)
		{
			this.list = list;
			this.idx = -1;
			this.end = list.Count - 1;
		}

		/// <summary>Releases all resources used by the <see cref="T:System.Xml.Serialization.XmlSchemaEnumerator" />.</summary>
		// Token: 0x06001C1E RID: 7198 RVA: 0x00083B83 File Offset: 0x00081D83
		public void Dispose()
		{
		}

		/// <summary>Advances the enumerator to the next item in the collection.</summary>
		/// <returns>
		///     <see langword="true" /> if the move is successful; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001C1F RID: 7199 RVA: 0x00083B85 File Offset: 0x00081D85
		public bool MoveNext()
		{
			if (this.idx >= this.end)
			{
				return false;
			}
			this.idx++;
			return true;
		}

		/// <summary>Gets the current element in the collection.</summary>
		/// <returns>The current <see cref="T:System.Xml.Schema.XmlSchema" /> object in the collection.</returns>
		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06001C20 RID: 7200 RVA: 0x00083BA6 File Offset: 0x00081DA6
		public XmlSchema Current
		{
			get
			{
				return this.list[this.idx];
			}
		}

		/// <summary>Gets the current element in the collection of <see cref="T:System.Xml.Schema.XmlSchema" /> objects.</summary>
		/// <returns>The current element in the collection of <see cref="T:System.Xml.Schema.XmlSchema" /> objects.</returns>
		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06001C21 RID: 7201 RVA: 0x00083BB9 File Offset: 0x00081DB9
		object IEnumerator.Current
		{
			get
			{
				return this.list[this.idx];
			}
		}

		/// <summary>Sets the enumerator to its initial position, which is before the first element in the collection of <see cref="T:System.Xml.Schema.XmlSchema" /> objects.</summary>
		// Token: 0x06001C22 RID: 7202 RVA: 0x00083BCC File Offset: 0x00081DCC
		void IEnumerator.Reset()
		{
			this.idx = -1;
		}

		// Token: 0x04000C3A RID: 3130
		private XmlSchemas list;

		// Token: 0x04000C3B RID: 3131
		private int idx;

		// Token: 0x04000C3C RID: 3132
		private int end;
	}
}
