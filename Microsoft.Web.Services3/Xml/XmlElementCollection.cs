using System;
using System.Collections;
using System.Xml;

namespace Microsoft.Web.Services3.Xml
{
	// Token: 0x0200028D RID: 653
	public class XmlElementCollection
	{
		// Token: 0x170004BE RID: 1214
		public XmlElement this[int index]
		{
			get
			{
				return this._elementList[index] as XmlElement;
			}
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x00053E4D File Offset: 0x00052E4D
		public void Add(XmlElement element)
		{
			this._elementList.Add(element);
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x00053E5C File Offset: 0x00052E5C
		public bool Contains(XmlElement element)
		{
			return this._elementList.Contains(element);
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06001307 RID: 4871 RVA: 0x00053E6A File Offset: 0x00052E6A
		public int Count
		{
			get
			{
				return this._elementList.Count;
			}
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x00053E77 File Offset: 0x00052E77
		public IEnumerator GetEnumerator()
		{
			return this._elementList.GetEnumerator();
		}

		// Token: 0x04000B40 RID: 2880
		private ArrayList _elementList = new ArrayList();
	}
}
