using System;
using System.Globalization;

namespace System.Xml.Schema
{
	// Token: 0x020001E8 RID: 488
	internal class TypedObject
	{
		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x0600206A RID: 8298 RVA: 0x000B2022 File Offset: 0x000B0222
		public int Dim
		{
			get
			{
				return this.dim;
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x0600206B RID: 8299 RVA: 0x000B202A File Offset: 0x000B022A
		public bool IsList
		{
			get
			{
				return this.isList;
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x0600206C RID: 8300 RVA: 0x000B2032 File Offset: 0x000B0232
		public bool IsDecimal
		{
			get
			{
				return this.dstruct.IsDecimal;
			}
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x0600206D RID: 8301 RVA: 0x000B203F File Offset: 0x000B023F
		public decimal[] Dvalue
		{
			get
			{
				return this.dstruct.Dvalue;
			}
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x0600206E RID: 8302 RVA: 0x000B204C File Offset: 0x000B024C
		// (set) Token: 0x0600206F RID: 8303 RVA: 0x000B2054 File Offset: 0x000B0254
		public object Value
		{
			get
			{
				return this.ovalue;
			}
			set
			{
				this.ovalue = value;
			}
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06002070 RID: 8304 RVA: 0x000B205D File Offset: 0x000B025D
		// (set) Token: 0x06002071 RID: 8305 RVA: 0x000B2065 File Offset: 0x000B0265
		public XmlSchemaDatatype Type
		{
			get
			{
				return this.xsdtype;
			}
			set
			{
				this.xsdtype = value;
			}
		}

		// Token: 0x06002072 RID: 8306 RVA: 0x000B2070 File Offset: 0x000B0270
		public TypedObject(object obj, string svalue, XmlSchemaDatatype xsdtype)
		{
			this.ovalue = obj;
			this.svalue = svalue;
			this.xsdtype = xsdtype;
			if (xsdtype.Variety == XmlSchemaDatatypeVariety.List || xsdtype is Datatype_base64Binary || xsdtype is Datatype_hexBinary)
			{
				this.isList = true;
				this.dim = ((Array)obj).Length;
			}
		}

		// Token: 0x06002073 RID: 8307 RVA: 0x000B20D0 File Offset: 0x000B02D0
		public override string ToString()
		{
			return this.svalue;
		}

		// Token: 0x06002074 RID: 8308 RVA: 0x000B20D8 File Offset: 0x000B02D8
		public void SetDecimal()
		{
			if (this.dstruct != null)
			{
				return;
			}
			XmlTypeCode typeCode = this.xsdtype.TypeCode;
			if (typeCode == XmlTypeCode.Decimal || typeCode - XmlTypeCode.Integer <= 12)
			{
				if (this.isList)
				{
					this.dstruct = new TypedObject.DecimalStruct(this.dim);
					for (int i = 0; i < this.dim; i++)
					{
						this.dstruct.Dvalue[i] = Convert.ToDecimal(((Array)this.ovalue).GetValue(i), NumberFormatInfo.InvariantInfo);
					}
				}
				else
				{
					this.dstruct = new TypedObject.DecimalStruct();
					this.dstruct.Dvalue[0] = Convert.ToDecimal(this.ovalue, NumberFormatInfo.InvariantInfo);
				}
				this.dstruct.IsDecimal = true;
				return;
			}
			if (this.isList)
			{
				this.dstruct = new TypedObject.DecimalStruct(this.dim);
				return;
			}
			this.dstruct = new TypedObject.DecimalStruct();
		}

		// Token: 0x06002075 RID: 8309 RVA: 0x000B21C0 File Offset: 0x000B03C0
		private bool ListDValueEquals(TypedObject other)
		{
			for (int i = 0; i < this.Dim; i++)
			{
				if (this.Dvalue[i] != other.Dvalue[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x000B2200 File Offset: 0x000B0400
		public bool Equals(TypedObject other)
		{
			if (this.Dim != other.Dim)
			{
				return false;
			}
			if (this.Type != other.Type)
			{
				if (!this.Type.IsComparable(other.Type))
				{
					return false;
				}
				other.SetDecimal();
				this.SetDecimal();
				if (this.IsDecimal && other.IsDecimal)
				{
					return this.ListDValueEquals(other);
				}
			}
			if (this.IsList)
			{
				if (other.IsList)
				{
					return this.Type.Compare(this.Value, other.Value) == 0;
				}
				Array array = this.Value as Array;
				XmlAtomicValue[] array2 = array as XmlAtomicValue[];
				if (array2 != null)
				{
					return array2.Length == 1 && array2.GetValue(0).Equals(other.Value);
				}
				return array.Length == 1 && array.GetValue(0).Equals(other.Value);
			}
			else
			{
				if (!other.IsList)
				{
					return this.Value.Equals(other.Value);
				}
				Array array3 = other.Value as Array;
				XmlAtomicValue[] array4 = array3 as XmlAtomicValue[];
				if (array4 != null)
				{
					return array4.Length == 1 && array4.GetValue(0).Equals(this.Value);
				}
				return array3.Length == 1 && array3.GetValue(0).Equals(this.Value);
			}
		}

		// Token: 0x04000DA4 RID: 3492
		private TypedObject.DecimalStruct dstruct;

		// Token: 0x04000DA5 RID: 3493
		private object ovalue;

		// Token: 0x04000DA6 RID: 3494
		private string svalue;

		// Token: 0x04000DA7 RID: 3495
		private XmlSchemaDatatype xsdtype;

		// Token: 0x04000DA8 RID: 3496
		private int dim = 1;

		// Token: 0x04000DA9 RID: 3497
		private bool isList;

		// Token: 0x0200048C RID: 1164
		private class DecimalStruct
		{
			// Token: 0x17000A67 RID: 2663
			// (get) Token: 0x0600311A RID: 12570 RVA: 0x0011E08D File Offset: 0x0011C28D
			// (set) Token: 0x0600311B RID: 12571 RVA: 0x0011E095 File Offset: 0x0011C295
			public bool IsDecimal
			{
				get
				{
					return this.isDecimal;
				}
				set
				{
					this.isDecimal = value;
				}
			}

			// Token: 0x17000A68 RID: 2664
			// (get) Token: 0x0600311C RID: 12572 RVA: 0x0011E09E File Offset: 0x0011C29E
			public decimal[] Dvalue
			{
				get
				{
					return this.dvalue;
				}
			}

			// Token: 0x0600311D RID: 12573 RVA: 0x0011E0A6 File Offset: 0x0011C2A6
			public DecimalStruct()
			{
				this.dvalue = new decimal[1];
			}

			// Token: 0x0600311E RID: 12574 RVA: 0x0011E0BA File Offset: 0x0011C2BA
			public DecimalStruct(int dim)
			{
				this.dvalue = new decimal[dim];
			}

			// Token: 0x04001E11 RID: 7697
			private bool isDecimal;

			// Token: 0x04001E12 RID: 7698
			private decimal[] dvalue;
		}
	}
}
