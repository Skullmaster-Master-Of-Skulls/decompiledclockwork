using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata
{
	/// <summary>Customizes SOAP generation and processing for a field. This class cannot be inherited.</summary>
	// Token: 0x020007AC RID: 1964
	[AttributeUsage(AttributeTargets.Field)]
	[ComVisible(true)]
	public sealed class SoapFieldAttribute : SoapAttribute
	{
		/// <summary>Returns a value indicating whether the current attribute contains interop XML element values.</summary>
		/// <returns>
		///   <see langword="true" /> if the current attribute contains interop XML element values; otherwise, <see langword="false" />.</returns>
		// Token: 0x060055E2 RID: 21986 RVA: 0x001301A4 File Offset: 0x0012E3A4
		public bool IsInteropXmlElement()
		{
			return (this._explicitlySet & SoapFieldAttribute.ExplicitlySet.XmlElementName) > SoapFieldAttribute.ExplicitlySet.None;
		}

		/// <summary>Gets or sets the XML element name of the field contained in the <see cref="T:System.Runtime.Remoting.Metadata.SoapFieldAttribute" /> attribute.</summary>
		/// <returns>The XML element name of the field contained in this attribute.</returns>
		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x060055E3 RID: 21987 RVA: 0x001301B1 File Offset: 0x0012E3B1
		// (set) Token: 0x060055E4 RID: 21988 RVA: 0x001301DF File Offset: 0x0012E3DF
		public string XmlElementName
		{
			get
			{
				if (this._xmlElementName == null && this.ReflectInfo != null)
				{
					this._xmlElementName = ((FieldInfo)this.ReflectInfo).Name;
				}
				return this._xmlElementName;
			}
			set
			{
				this._xmlElementName = value;
				this._explicitlySet |= SoapFieldAttribute.ExplicitlySet.XmlElementName;
			}
		}

		/// <summary>Gets or sets the order of the current field attribute.</summary>
		/// <returns>The order of the current field attribute.</returns>
		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x060055E5 RID: 21989 RVA: 0x001301F6 File Offset: 0x0012E3F6
		// (set) Token: 0x060055E6 RID: 21990 RVA: 0x001301FE File Offset: 0x0012E3FE
		public int Order
		{
			get
			{
				return this._order;
			}
			set
			{
				this._order = value;
			}
		}

		// Token: 0x04002725 RID: 10021
		private SoapFieldAttribute.ExplicitlySet _explicitlySet;

		// Token: 0x04002726 RID: 10022
		private string _xmlElementName;

		// Token: 0x04002727 RID: 10023
		private int _order;

		// Token: 0x02000C39 RID: 3129
		[Flags]
		[Serializable]
		private enum ExplicitlySet
		{
			// Token: 0x040036FF RID: 14079
			None = 0,
			// Token: 0x04003700 RID: 14080
			XmlElementName = 1
		}
	}
}
