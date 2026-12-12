using System;

namespace System.Xml.Schema
{
	// Token: 0x0200023D RID: 573
	internal class Datatype_floatXdr : Datatype_float
	{
		// Token: 0x06002288 RID: 8840 RVA: 0x000B7CEC File Offset: 0x000B5EEC
		public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			float num;
			try
			{
				num = XmlConvert.ToSingle(s);
			}
			catch (Exception ex)
			{
				throw new XmlSchemaException(Res.GetString("Sch_InvalidValue", new object[] { s }), ex);
			}
			if (float.IsInfinity(num) || float.IsNaN(num))
			{
				throw new XmlSchemaException("Sch_InvalidValue", s);
			}
			return num;
		}
	}
}
