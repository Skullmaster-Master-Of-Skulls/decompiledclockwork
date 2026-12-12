using System;

namespace System.Xml.Schema
{
	// Token: 0x0200023E RID: 574
	internal class Datatype_QNameXdr : Datatype_anySimpleType
	{
		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x0600228A RID: 8842 RVA: 0x000B7D58 File Offset: 0x000B5F58
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.QName;
			}
		}

		// Token: 0x0600228B RID: 8843 RVA: 0x000B7D5C File Offset: 0x000B5F5C
		public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			if (s == null || s.Length == 0)
			{
				throw new XmlSchemaException("Sch_EmptyAttributeValue", string.Empty);
			}
			if (nsmgr == null)
			{
				throw new ArgumentNullException("nsmgr");
			}
			object obj;
			try
			{
				string text;
				obj = XmlQualifiedName.Parse(s.Trim(), nsmgr, out text);
			}
			catch (XmlSchemaException ex)
			{
				throw ex;
			}
			catch (Exception ex2)
			{
				throw new XmlSchemaException(Res.GetString("Sch_InvalidValue", new object[] { s }), ex2);
			}
			return obj;
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x0600228C RID: 8844 RVA: 0x000B7DE0 File Offset: 0x000B5FE0
		public override Type ValueType
		{
			get
			{
				return Datatype_QNameXdr.atomicValueType;
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x0600228D RID: 8845 RVA: 0x000B7DE7 File Offset: 0x000B5FE7
		internal override Type ListValueType
		{
			get
			{
				return Datatype_QNameXdr.listValueType;
			}
		}

		// Token: 0x04000EA0 RID: 3744
		private static readonly Type atomicValueType = typeof(XmlQualifiedName);

		// Token: 0x04000EA1 RID: 3745
		private static readonly Type listValueType = typeof(XmlQualifiedName[]);
	}
}
