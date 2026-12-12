using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	/// <summary>Wraps an XML <see langword="Name" /> type.</summary>
	// Token: 0x020007C7 RID: 1991
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapName : ISoapXsd
	{
		/// <summary>Gets the XML Schema definition language (XSD) of the current SOAP type.</summary>
		/// <returns>A <see cref="T:System.String" /> that indicates the XSD of the current SOAP type.</returns>
		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x060056BA RID: 22202 RVA: 0x00131D71 File Offset: 0x0012FF71
		public static string XsdType
		{
			get
			{
				return "Name";
			}
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the current SOAP type.</summary>
		/// <returns>A <see cref="T:System.String" /> that indicates the XSD of the current SOAP type.</returns>
		// Token: 0x060056BB RID: 22203 RVA: 0x00131D78 File Offset: 0x0012FF78
		public string GetXsdType()
		{
			return SoapName.XsdType;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapName" /> class.</summary>
		// Token: 0x060056BC RID: 22204 RVA: 0x00131D7F File Offset: 0x0012FF7F
		public SoapName()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapName" /> class with an XML <see langword="Name" /> type.</summary>
		/// <param name="value">A <see cref="T:System.String" /> that contains an XML <see langword="Name" /> type.</param>
		// Token: 0x060056BD RID: 22205 RVA: 0x00131D87 File Offset: 0x0012FF87
		public SoapName(string value)
		{
			this._value = value;
		}

		/// <summary>Gets or sets an XML <see langword="Name" /> type.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains an XML <see langword="Name" /> type.</returns>
		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x060056BE RID: 22206 RVA: 0x00131D96 File Offset: 0x0012FF96
		// (set) Token: 0x060056BF RID: 22207 RVA: 0x00131D9E File Offset: 0x0012FF9E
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

		/// <summary>Returns <see cref="P:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapName.Value" /> as a <see cref="T:System.String" />.</summary>
		/// <returns>A <see cref="T:System.String" /> that is obtained from <see cref="P:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapName.Value" />.</returns>
		// Token: 0x060056C0 RID: 22208 RVA: 0x00131DA7 File Offset: 0x0012FFA7
		public override string ToString()
		{
			return SoapType.Escape(this._value);
		}

		/// <summary>Converts the specified <see cref="T:System.String" /> into a <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapName" /> object.</summary>
		/// <param name="value">The <see langword="String" /> to convert.</param>
		/// <returns>A <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapName" /> object that is obtained from <paramref name="value" />.</returns>
		// Token: 0x060056C1 RID: 22209 RVA: 0x00131DB4 File Offset: 0x0012FFB4
		public static SoapName Parse(string value)
		{
			return new SoapName(value);
		}

		// Token: 0x0400276C RID: 10092
		private string _value;
	}
}
