using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	/// <summary>Wraps an XML <see langword="NOTATION" /> attribute type.</summary>
	// Token: 0x020007C3 RID: 1987
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapNotation : ISoapXsd
	{
		/// <summary>Gets the XML Schema definition language (XSD) of the current SOAP type.</summary>
		/// <returns>A <see cref="T:System.String" /> that indicates the XSD of the current SOAP type.</returns>
		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x06005698 RID: 22168 RVA: 0x00131AF9 File Offset: 0x0012FCF9
		public static string XsdType
		{
			get
			{
				return "NOTATION";
			}
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the current SOAP type.</summary>
		/// <returns>A <see cref="T:System.String" /> that indicates the XSD of the current SOAP type.</returns>
		// Token: 0x06005699 RID: 22169 RVA: 0x00131B00 File Offset: 0x0012FD00
		public string GetXsdType()
		{
			return SoapNotation.XsdType;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapNotation" /> class.</summary>
		// Token: 0x0600569A RID: 22170 RVA: 0x00131B07 File Offset: 0x0012FD07
		public SoapNotation()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapNotation" /> class with an XML <see langword="NOTATION" /> attribute.</summary>
		/// <param name="value">A <see cref="T:System.String" /> that contains an XML <see langword="NOTATION" /> attribute.</param>
		// Token: 0x0600569B RID: 22171 RVA: 0x00131B0F File Offset: 0x0012FD0F
		public SoapNotation(string value)
		{
			this._value = value;
		}

		/// <summary>Gets or sets an XML <see langword="NOTATION" /> attribute.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains an XML <see langword="NOTATION" /> attribute.</returns>
		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x0600569C RID: 22172 RVA: 0x00131B1E File Offset: 0x0012FD1E
		// (set) Token: 0x0600569D RID: 22173 RVA: 0x00131B26 File Offset: 0x0012FD26
		public string Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		/// <summary>Returns <see cref="P:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapNotation.Value" /> as a <see cref="T:System.String" />.</summary>
		/// <returns>A <see cref="T:System.String" /> that is obtained from <see cref="P:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapNotation.Value" />.</returns>
		// Token: 0x0600569E RID: 22174 RVA: 0x00131B2F File Offset: 0x0012FD2F
		public override string ToString()
		{
			return this._value;
		}

		/// <summary>Converts the specified <see cref="T:System.String" /> into a <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapNotation" /> object.</summary>
		/// <param name="value">The <see langword="String" /> to convert.</param>
		/// <returns>A <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapNotation" /> object that is obtained from <paramref name="value" />.</returns>
		// Token: 0x0600569F RID: 22175 RVA: 0x00131B37 File Offset: 0x0012FD37
		public static SoapNotation Parse(string value)
		{
			return new SoapNotation(value);
		}

		// Token: 0x04002768 RID: 10088
		private string _value;
	}
}
