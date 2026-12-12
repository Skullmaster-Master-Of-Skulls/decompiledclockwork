using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	/// <summary>Wraps an XML <see langword="ENTITIES" /> attribute.</summary>
	// Token: 0x020007C9 RID: 1993
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapEntities : ISoapXsd
	{
		/// <summary>Gets the XML Schema definition language (XSD) of the current SOAP type.</summary>
		/// <returns>A <see cref="T:System.String" /> that indicates the XSD of the current SOAP type.</returns>
		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x060056CA RID: 22218 RVA: 0x00131E07 File Offset: 0x00130007
		public static string XsdType
		{
			get
			{
				return "ENTITIES";
			}
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the current SOAP type.</summary>
		/// <returns>A <see cref="T:System.String" /> that indicates the XSD of the current SOAP type.</returns>
		// Token: 0x060056CB RID: 22219 RVA: 0x00131E0E File Offset: 0x0013000E
		public string GetXsdType()
		{
			return SoapEntities.XsdType;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapEntities" /> class.</summary>
		// Token: 0x060056CC RID: 22220 RVA: 0x00131E15 File Offset: 0x00130015
		public SoapEntities()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapEntities" /> class with an XML <see langword="ENTITIES" /> attribute.</summary>
		/// <param name="value">A <see cref="T:System.String" /> that contains an XML <see langword="ENTITIES" /> attribute.</param>
		// Token: 0x060056CD RID: 22221 RVA: 0x00131E1D File Offset: 0x0013001D
		public SoapEntities(string value)
		{
			this._value = value;
		}

		/// <summary>Gets or sets an XML <see langword="ENTITIES" /> attribute.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains an XML <see langword="ENTITIES" /> attribute.</returns>
		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x060056CE RID: 22222 RVA: 0x00131E2C File Offset: 0x0013002C
		// (set) Token: 0x060056CF RID: 22223 RVA: 0x00131E34 File Offset: 0x00130034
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

		/// <summary>Returns <see cref="P:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapEntities.Value" /> as a <see cref="T:System.String" />.</summary>
		/// <returns>A <see cref="T:System.String" /> that is obtained from <see cref="P:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapEntities.Value" />.</returns>
		// Token: 0x060056D0 RID: 22224 RVA: 0x00131E3D File Offset: 0x0013003D
		public override string ToString()
		{
			return SoapType.Escape(this._value);
		}

		/// <summary>Converts the specified <see cref="T:System.String" /> into a <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapEntities" /> object.</summary>
		/// <param name="value">The <see langword="String" /> to convert.</param>
		/// <returns>A <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapEntities" /> object that is obtained from <paramref name="value" />.</returns>
		// Token: 0x060056D1 RID: 22225 RVA: 0x00131E4A File Offset: 0x0013004A
		public static SoapEntities Parse(string value)
		{
			return new SoapEntities(value);
		}

		// Token: 0x0400276E RID: 10094
		private string _value;
	}
}
