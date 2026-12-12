using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	/// <summary>Wraps an XML <see langword="token" /> type.</summary>
	// Token: 0x020007C5 RID: 1989
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapToken : ISoapXsd
	{
		/// <summary>Gets the XML Schema definition language (XSD) of the current SOAP type.</summary>
		/// <returns>A <see cref="T:System.String" /> that indicates the XSD of the current SOAP type.</returns>
		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x060056A9 RID: 22185 RVA: 0x00131BF3 File Offset: 0x0012FDF3
		public static string XsdType
		{
			get
			{
				return "token";
			}
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the current SOAP type.</summary>
		/// <returns>A <see cref="T:System.String" /> that indicates the XSD of the current SOAP type.</returns>
		// Token: 0x060056AA RID: 22186 RVA: 0x00131BFA File Offset: 0x0012FDFA
		public string GetXsdType()
		{
			return SoapToken.XsdType;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapToken" /> class.</summary>
		// Token: 0x060056AB RID: 22187 RVA: 0x00131C01 File Offset: 0x0012FE01
		public SoapToken()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapToken" /> class with an XML <see langword="token" />.</summary>
		/// <param name="value">A <see cref="T:System.String" /> that contains an XML <see langword="token" />.</param>
		/// <exception cref="T:System.Runtime.Remoting.RemotingException">One of the following:  
		///
		/// <paramref name="value" /> contains invalid characters (0xD or 0x9).  
		///
		/// <paramref name="value" /> [0] or <paramref name="value" /> [ <paramref name="value" />.Length - 1] contains white space.  
		///
		/// <paramref name="value" /> contains any spaces.</exception>
		// Token: 0x060056AC RID: 22188 RVA: 0x00131C09 File Offset: 0x0012FE09
		public SoapToken(string value)
		{
			this._value = this.Validate(value);
		}

		/// <summary>Gets or sets an XML <see langword="token" />.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains an XML <see langword="token" />.</returns>
		/// <exception cref="T:System.Runtime.Remoting.RemotingException">One of the following: <paramref name="value" /> contains invalid characters (0xD or 0x9).  
		///
		/// <paramref name="value" /> [0] or <paramref name="value" /> [ <paramref name="value" />.Length - 1] contains white space.  
		///
		/// <paramref name="value" /> contains any spaces.</exception>
		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x060056AD RID: 22189 RVA: 0x00131C1E File Offset: 0x0012FE1E
		// (set) Token: 0x060056AE RID: 22190 RVA: 0x00131C26 File Offset: 0x0012FE26
		public string Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = this.Validate(value);
			}
		}

		/// <summary>Returns <see cref="P:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapToken.Value" /> as a <see cref="T:System.String" />.</summary>
		/// <returns>A <see cref="T:System.String" /> that is obtained from <see cref="P:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapToken.Value" />.</returns>
		// Token: 0x060056AF RID: 22191 RVA: 0x00131C35 File Offset: 0x0012FE35
		public override string ToString()
		{
			return SoapType.Escape(this._value);
		}

		/// <summary>Converts the specified <see cref="T:System.String" /> into a <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapToken" /> object.</summary>
		/// <param name="value">The <see langword="String" /> to convert.</param>
		/// <returns>A <see cref="T:System.Runtime.Remoting.Metadata.W3cXsd2001.SoapToken" /> object that is obtained from <paramref name="value" />.</returns>
		// Token: 0x060056B0 RID: 22192 RVA: 0x00131C42 File Offset: 0x0012FE42
		public static SoapToken Parse(string value)
		{
			return new SoapToken(value);
		}

		// Token: 0x060056B1 RID: 22193 RVA: 0x00131C4C File Offset: 0x0012FE4C
		private string Validate(string value)
		{
			if (value == null || value.Length == 0)
			{
				return value;
			}
			char[] array = new char[] { '\r', '\t' };
			int num = value.LastIndexOfAny(array);
			if (num > -1)
			{
				throw new RemotingException(Environment.GetResourceString("Remoting_SOAPInteropxsdInvalid", new object[] { "xsd:token", value }));
			}
			if (value.Length > 0 && (char.IsWhiteSpace(value[0]) || char.IsWhiteSpace(value[value.Length - 1])))
			{
				throw new RemotingException(Environment.GetResourceString("Remoting_SOAPInteropxsdInvalid", new object[] { "xsd:token", value }));
			}
			num = value.IndexOf("  ");
			if (num > -1)
			{
				throw new RemotingException(Environment.GetResourceString("Remoting_SOAPInteropxsdInvalid", new object[] { "xsd:token", value }));
			}
			return value;
		}

		// Token: 0x0400276A RID: 10090
		private string _value;
	}
}
