using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	/// <summary>Wraps an XML <see langword="IDREFS" /> attribute.</summary>
	// Token: 0x020007C8 RID: 1992
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapIdrefs : ISoapXsd
	{
		/// <summary>Gets the XML Schema definition language (XSD) of the current SOAP type.</summary>
		/// <returns>A <see cref="T:System.String" /> that indicates the XSD of the current SOAP type.</returns>
		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x060056C2 RID: 22210 RVA: 0x00131DBC File Offset: 0x0012FFBC
		public static string XsdType
		{
			get
			{
				return "IDREFS";
			}
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the current SOAP type.</summary>
		/// <returns>A <see cref="T:System.String" /> that indicates the XSD of the current SOAP type.</returns>
		// Token: 0x060056C3 RID: 22211 RVA: 0x00131DC3 File Offset: 0x0012FFC3
		public string GetXsdType()
		{
			return SoapIdrefs.XsdType;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapIdrefs" /> class.</summary>
		// Token: 0x060056C4 RID: 22212 RVA: 0x00131DCA File Offset: 0x0012FFCA
		public SoapIdrefs()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapIdrefs" /> class with an XML <see langword="IDREFS" /> attribute.</summary>
		/// <param name="value">A <see cref="T:System.String" /> that contains an XML <see langword="IDREFS" /> attribute.</param>
		// Token: 0x060056C5 RID: 22213 RVA: 0x00131DD2 File Offset: 0x0012FFD2
		public SoapIdrefs(string value)
		{
			this._value = value;
		}

		/// <summary>Gets or sets an XML <see langword="IDREFS" /> attribute.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains an XML <see langword="IDREFS" /> attribute.</returns>
		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x060056C6 RID: 22214 RVA: 0x00131DE1 File Offset: 0x0012FFE1
		// (set) Token: 0x060056C7 RID: 22215 RVA: 0x00131DE9 File Offset: 0x0012FFE9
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

		/// <summary>Returns <see cref="P:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapIdrefs.Value" /> as a <see cref="T:System.String" />.</summary>
		/// <returns>A <see cref="T:System.String" /> that is obtained from <see cref="P:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapIdrefs.Value" />.</returns>
		// Token: 0x060056C8 RID: 22216 RVA: 0x00131DF2 File Offset: 0x0012FFF2
		public override string ToString()
		{
			return SoapType.Escape(this._value);
		}

		/// <summary>Converts the specified <see cref="T:System.String" /> into a <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapIdrefs" /> object.</summary>
		/// <param name="value">The <see langword="String" /> to convert.</param>
		/// <returns>A <see cref="T:System.String" /> that is obtained from <paramref name="value" />.</returns>
		// Token: 0x060056C9 RID: 22217 RVA: 0x00131DFF File Offset: 0x0012FFFF
		public static SoapIdrefs Parse(string value)
		{
			return new SoapIdrefs(value);
		}

		// Token: 0x0400276D RID: 10093
		private string _value;
	}
}
