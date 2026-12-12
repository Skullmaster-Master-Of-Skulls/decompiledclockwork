using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	/// <summary>Wraps an XML <see langword="ID" /> attribute.</summary>
	// Token: 0x020007CD RID: 1997
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapId : ISoapXsd
	{
		/// <summary>Gets the XML Schema definition language (XSD) of the current SOAP type.</summary>
		/// <returns>A <see cref="T:System.String" /> that indicates the XSD of the current SOAP type.</returns>
		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x060056EA RID: 22250 RVA: 0x00131F33 File Offset: 0x00130133
		public static string XsdType
		{
			get
			{
				return "ID";
			}
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the current SOAP type.</summary>
		/// <returns>A <see cref="T:System.String" /> that indicates the XSD of the current SOAP type.</returns>
		// Token: 0x060056EB RID: 22251 RVA: 0x00131F3A File Offset: 0x0013013A
		public string GetXsdType()
		{
			return SoapId.XsdType;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapId" /> class.</summary>
		// Token: 0x060056EC RID: 22252 RVA: 0x00131F41 File Offset: 0x00130141
		public SoapId()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapId" /> class with an XML <see langword="ID" /> attribute.</summary>
		/// <param name="value">A <see cref="T:System.String" /> that contains an XML <see langword="ID" /> attribute.</param>
		// Token: 0x060056ED RID: 22253 RVA: 0x00131F49 File Offset: 0x00130149
		public SoapId(string value)
		{
			this._value = value;
		}

		/// <summary>Gets or sets an XML <see langword="ID" /> attribute.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains an XML <see langword="ID" /> attribute.</returns>
		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x060056EE RID: 22254 RVA: 0x00131F58 File Offset: 0x00130158
		// (set) Token: 0x060056EF RID: 22255 RVA: 0x00131F60 File Offset: 0x00130160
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

		/// <summary>Returns <see cref="P:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapId.Value" /> as a <see cref="T:System.String" />.</summary>
		/// <returns>A <see cref="T:System.String" /> that is obtained from <see cref="P:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapId.Value" />.</returns>
		// Token: 0x060056F0 RID: 22256 RVA: 0x00131F69 File Offset: 0x00130169
		public override string ToString()
		{
			return SoapType.Escape(this._value);
		}

		/// <summary>Converts the specified <see cref="T:System.String" /> into a <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapId" /> object.</summary>
		/// <param name="value">The <see langword="String" /> to convert.</param>
		/// <returns>A <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapId" /> object that is obtained from <paramref name="value" />.</returns>
		// Token: 0x060056F1 RID: 22257 RVA: 0x00131F76 File Offset: 0x00130176
		public static SoapId Parse(string value)
		{
			return new SoapId(value);
		}

		// Token: 0x04002772 RID: 10098
		private string _value;
	}
}
