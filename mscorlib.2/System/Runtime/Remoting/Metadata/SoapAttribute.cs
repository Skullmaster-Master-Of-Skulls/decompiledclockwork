using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata
{
	/// <summary>Provides default functionality for all SOAP attributes.</summary>
	// Token: 0x020007AE RID: 1966
	[ComVisible(true)]
	public class SoapAttribute : Attribute
	{
		// Token: 0x060055E9 RID: 21993 RVA: 0x00130217 File Offset: 0x0012E417
		internal void SetReflectInfo(object info)
		{
			this.ReflectInfo = info;
		}

		/// <summary>Gets or sets the XML namespace name.</summary>
		/// <returns>The XML namespace name under which the target of the current attribute is serialized.</returns>
		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x060055EA RID: 21994 RVA: 0x00130220 File Offset: 0x0012E420
		// (set) Token: 0x060055EB RID: 21995 RVA: 0x00130228 File Offset: 0x0012E428
		public virtual string XmlNamespace
		{
			get
			{
				return this.ProtXmlNamespace;
			}
			set
			{
				this.ProtXmlNamespace = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the target of the current attribute will be serialized as an XML attribute instead of an XML field.</summary>
		/// <returns>
		///   <see langword="true" /> if the target object of the current attribute must be serialized as an XML attribute; <see langword="false" /> if the target object must be serialized as a subelement.</returns>
		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x060055EC RID: 21996 RVA: 0x00130231 File Offset: 0x0012E431
		// (set) Token: 0x060055ED RID: 21997 RVA: 0x00130239 File Offset: 0x0012E439
		public virtual bool UseAttribute
		{
			get
			{
				return this._bUseAttribute;
			}
			set
			{
				this._bUseAttribute = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the type must be nested during SOAP serialization.</summary>
		/// <returns>
		///   <see langword="true" /> if the target object must be nested during SOAP serialization; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x060055EE RID: 21998 RVA: 0x00130242 File Offset: 0x0012E442
		// (set) Token: 0x060055EF RID: 21999 RVA: 0x0013024A File Offset: 0x0012E44A
		public virtual bool Embedded
		{
			get
			{
				return this._bEmbedded;
			}
			set
			{
				this._bEmbedded = value;
			}
		}

		/// <summary>The XML namespace to which the target of the current SOAP attribute is serialized.</summary>
		// Token: 0x04002728 RID: 10024
		protected string ProtXmlNamespace;

		// Token: 0x04002729 RID: 10025
		private bool _bUseAttribute;

		// Token: 0x0400272A RID: 10026
		private bool _bEmbedded;

		/// <summary>A reflection object used by attribute classes derived from the <see cref="T:System.Runtime.Remoting.Metadata.SoapAttribute" /> class to set XML serialization information.</summary>
		// Token: 0x0400272B RID: 10027
		protected object ReflectInfo;
	}
}
