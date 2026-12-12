using System;

namespace System.Xml.Serialization
{
	/// <summary>Provides mappings between code entities in .NET Framework Web service methods and the content of Web Services Description Language (WSDL) messages that are defined for SOAP Web services. </summary>
	// Token: 0x020001A0 RID: 416
	public class XmlReflectionMember
	{
		/// <summary>Gets or sets the type of the Web service method member code entity that is represented by this mapping. </summary>
		/// <returns>The <see cref="T:System.Type" /> of the Web service method member code entity that is represented by this mapping.</returns>
		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06001B5D RID: 7005 RVA: 0x0007C29E File Offset: 0x0007A49E
		// (set) Token: 0x06001B5E RID: 7006 RVA: 0x0007C2A6 File Offset: 0x0007A4A6
		public Type MemberType
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		/// <summary>Gets or sets an <see cref="T:System.Xml.Serialization.XmlAttributes" /> with the collection of <see cref="T:System.Xml.Serialization.XmlSerializer" />-related attributes that have been applied to the member code entity. </summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlAttributes" /> that represents XML attributes that have been applied to the member code.</returns>
		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06001B5F RID: 7007 RVA: 0x0007C2AF File Offset: 0x0007A4AF
		// (set) Token: 0x06001B60 RID: 7008 RVA: 0x0007C2B7 File Offset: 0x0007A4B7
		public XmlAttributes XmlAttributes
		{
			get
			{
				return this.xmlAttributes;
			}
			set
			{
				this.xmlAttributes = value;
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Xml.Serialization.SoapAttributes" /> with the collection of SOAP-related attributes that have been applied to the member code entity. </summary>
		/// <returns>A <see cref="T:System.Xml.Serialization.SoapAttributes" /> that contains the objects that represent SOAP attributes applied to the member.</returns>
		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06001B61 RID: 7009 RVA: 0x0007C2C0 File Offset: 0x0007A4C0
		// (set) Token: 0x06001B62 RID: 7010 RVA: 0x0007C2C8 File Offset: 0x0007A4C8
		public SoapAttributes SoapAttributes
		{
			get
			{
				return this.soapAttributes;
			}
			set
			{
				this.soapAttributes = value;
			}
		}

		/// <summary>Gets or sets the name of the Web service method member for this mapping. </summary>
		/// <returns>The name of the Web service method.</returns>
		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06001B63 RID: 7011 RVA: 0x0007C2D1 File Offset: 0x0007A4D1
		// (set) Token: 0x06001B64 RID: 7012 RVA: 0x0007C2E7 File Offset: 0x0007A4E7
		public string MemberName
		{
			get
			{
				if (this.memberName != null)
				{
					return this.memberName;
				}
				return string.Empty;
			}
			set
			{
				this.memberName = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Xml.Serialization.XmlReflectionMember" /> represents a Web service method return value, as opposed to an output parameter. </summary>
		/// <returns>
		///     <see langword="true" />, if the member represents a Web service return value; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06001B65 RID: 7013 RVA: 0x0007C2F0 File Offset: 0x0007A4F0
		// (set) Token: 0x06001B66 RID: 7014 RVA: 0x0007C2F8 File Offset: 0x0007A4F8
		public bool IsReturnValue
		{
			get
			{
				return this.isReturnValue;
			}
			set
			{
				this.isReturnValue = value;
			}
		}

		/// <summary>Gets or sets a value that indicates that the value of the corresponding XML element definition's isNullable attribute is <see langword="false" />.</summary>
		/// <returns>
		///     <see langword="True" /> to override the <see cref="P:System.Xml.Serialization.XmlElementAttribute.IsNullable" /> property; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06001B67 RID: 7015 RVA: 0x0007C301 File Offset: 0x0007A501
		// (set) Token: 0x06001B68 RID: 7016 RVA: 0x0007C309 File Offset: 0x0007A509
		public bool OverrideIsNullable
		{
			get
			{
				return this.overrideIsNullable;
			}
			set
			{
				this.overrideIsNullable = value;
			}
		}

		// Token: 0x04000C1A RID: 3098
		private string memberName;

		// Token: 0x04000C1B RID: 3099
		private Type type;

		// Token: 0x04000C1C RID: 3100
		private XmlAttributes xmlAttributes = new XmlAttributes();

		// Token: 0x04000C1D RID: 3101
		private SoapAttributes soapAttributes = new SoapAttributes();

		// Token: 0x04000C1E RID: 3102
		private bool isReturnValue;

		// Token: 0x04000C1F RID: 3103
		private bool overrideIsNullable;
	}
}
