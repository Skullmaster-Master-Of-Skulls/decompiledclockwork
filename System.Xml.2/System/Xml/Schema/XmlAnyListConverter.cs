using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020002CB RID: 715
	internal class XmlAnyListConverter : XmlListConverter
	{
		// Token: 0x06002A5A RID: 10842 RVA: 0x000DC055 File Offset: 0x000DA255
		protected XmlAnyListConverter(XmlBaseConverter atomicConverter)
			: base(atomicConverter)
		{
		}

		// Token: 0x06002A5B RID: 10843 RVA: 0x000DC060 File Offset: 0x000DA260
		public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (!(value is IEnumerable) || value.GetType() == XmlBaseConverter.StringType || value.GetType() == XmlBaseConverter.ByteArrayType)
			{
				value = new object[] { value };
			}
			return this.ChangeListType(value, destinationType, nsResolver);
		}

		// Token: 0x0400121D RID: 4637
		public static readonly XmlValueConverter ItemList = new XmlAnyListConverter((XmlBaseConverter)XmlAnyConverter.Item);

		// Token: 0x0400121E RID: 4638
		public static readonly XmlValueConverter AnyAtomicList = new XmlAnyListConverter((XmlBaseConverter)XmlAnyConverter.AnyAtomic);
	}
}
