using System;

namespace System.Xml.Serialization
{
	/// <summary>Specifies that the public member value be serialized by the <see cref="T:System.Xml.Serialization.XmlSerializer" /> as an encoded SOAP XML element.</summary>
	// Token: 0x02000172 RID: 370
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue)]
	public class SoapElementAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.SoapElementAttribute" /> class.</summary>
		// Token: 0x060018AB RID: 6315 RVA: 0x0006CA15 File Offset: 0x0006AC15
		public SoapElementAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.SoapElementAttribute" /> class and specifies the name of the XML element.</summary>
		/// <param name="elementName">The XML element name of the serialized member. </param>
		// Token: 0x060018AC RID: 6316 RVA: 0x0006CA1D File Offset: 0x0006AC1D
		public SoapElementAttribute(string elementName)
		{
			this.elementName = elementName;
		}

		/// <summary>Gets or sets the name of the generated XML element.</summary>
		/// <returns>The name of the generated XML element. The default is the member identifier.</returns>
		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x060018AD RID: 6317 RVA: 0x0006CA2C File Offset: 0x0006AC2C
		// (set) Token: 0x060018AE RID: 6318 RVA: 0x0006CA42 File Offset: 0x0006AC42
		public string ElementName
		{
			get
			{
				if (this.elementName != null)
				{
					return this.elementName;
				}
				return string.Empty;
			}
			set
			{
				this.elementName = value;
			}
		}

		/// <summary>Gets or sets the XML Schema definition language (XSD) data type of the generated XML element.</summary>
		/// <returns>One of the XML Schema data types.</returns>
		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x060018AF RID: 6319 RVA: 0x0006CA4B File Offset: 0x0006AC4B
		// (set) Token: 0x060018B0 RID: 6320 RVA: 0x0006CA61 File Offset: 0x0006AC61
		public string DataType
		{
			get
			{
				if (this.dataType != null)
				{
					return this.dataType;
				}
				return string.Empty;
			}
			set
			{
				this.dataType = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Xml.Serialization.XmlSerializer" /> must serialize a member that has the <see langword="xsi:null" /> attribute set to "1".</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Xml.Serialization.XmlSerializer" /> generates the <see langword="xsi:null" /> attribute; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x060018B1 RID: 6321 RVA: 0x0006CA6A File Offset: 0x0006AC6A
		// (set) Token: 0x060018B2 RID: 6322 RVA: 0x0006CA72 File Offset: 0x0006AC72
		public bool IsNullable
		{
			get
			{
				return this.nullable;
			}
			set
			{
				this.nullable = value;
			}
		}

		// Token: 0x04000B4C RID: 2892
		private string elementName;

		// Token: 0x04000B4D RID: 2893
		private string dataType;

		// Token: 0x04000B4E RID: 2894
		private bool nullable;
	}
}
