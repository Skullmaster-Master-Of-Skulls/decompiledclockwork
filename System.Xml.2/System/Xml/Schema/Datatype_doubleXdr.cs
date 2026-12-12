using System;

namespace System.Xml.Schema
{
	// Token: 0x0200023C RID: 572
	internal class Datatype_doubleXdr : Datatype_double
	{
		// Token: 0x06002286 RID: 8838 RVA: 0x000B7C80 File Offset: 0x000B5E80
		public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			double num;
			try
			{
				num = XmlConvert.ToDouble(s);
			}
			catch (Exception ex)
			{
				throw new XmlSchemaException(Res.GetString("Sch_InvalidValue", new object[] { s }), ex);
			}
			if (double.IsInfinity(num) || double.IsNaN(num))
			{
				throw new XmlSchemaException("Sch_InvalidValue", s);
			}
			return num;
		}
	}
}
