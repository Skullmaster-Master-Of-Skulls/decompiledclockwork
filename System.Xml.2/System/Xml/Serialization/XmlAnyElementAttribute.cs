using System;

namespace System.Xml.Serialization
{
	/// <summary>Specifies that the member (a field that returns an array of <see cref="T:System.Xml.XmlElement" /> or <see cref="T:System.Xml.XmlNode" /> objects) contains objects that represent any XML element that has no corresponding member in the object being serialized or deserialized.</summary>
	// Token: 0x02000185 RID: 389
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true)]
	[__DynamicallyInvokable]
	public class XmlAnyElementAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" /> class.</summary>
		// Token: 0x060019A0 RID: 6560 RVA: 0x0007312E File Offset: 0x0007132E
		[__DynamicallyInvokable]
		public XmlAnyElementAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" /> class and specifies the XML element name generated in the XML document.</summary>
		/// <param name="name">The name of the XML element that the <see cref="T:System.Xml.Serialization.XmlSerializer" /> generates. </param>
		// Token: 0x060019A1 RID: 6561 RVA: 0x0007313D File Offset: 0x0007133D
		[__DynamicallyInvokable]
		public XmlAnyElementAttribute(string name)
		{
			this.name = name;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" /> class and specifies the XML element name generated in the XML document and its XML namespace.</summary>
		/// <param name="name">The name of the XML element that the <see cref="T:System.Xml.Serialization.XmlSerializer" /> generates. </param>
		/// <param name="ns">The XML namespace of the XML element. </param>
		// Token: 0x060019A2 RID: 6562 RVA: 0x00073153 File Offset: 0x00071353
		[__DynamicallyInvokable]
		public XmlAnyElementAttribute(string name, string ns)
		{
			this.name = name;
			this.ns = ns;
			this.nsSpecified = true;
		}

		/// <summary>Gets or sets the XML element name.</summary>
		/// <returns>The name of the XML element.</returns>
		/// <exception cref="T:System.InvalidOperationException">The element name of an array member does not match the element name specified by the <see cref="P:System.Xml.Serialization.XmlAnyElementAttribute.Name" /> property. </exception>
		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x060019A3 RID: 6563 RVA: 0x00073177 File Offset: 0x00071377
		// (set) Token: 0x060019A4 RID: 6564 RVA: 0x0007318D File Offset: 0x0007138D
		[__DynamicallyInvokable]
		public string Name
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.name != null)
				{
					return this.name;
				}
				return string.Empty;
			}
			[__DynamicallyInvokable]
			set
			{
				this.name = value;
			}
		}

		/// <summary>Gets or sets the XML namespace generated in the XML document.</summary>
		/// <returns>An XML namespace.</returns>
		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x060019A5 RID: 6565 RVA: 0x00073196 File Offset: 0x00071396
		// (set) Token: 0x060019A6 RID: 6566 RVA: 0x0007319E File Offset: 0x0007139E
		[__DynamicallyInvokable]
		public string Namespace
		{
			[__DynamicallyInvokable]
			get
			{
				return this.ns;
			}
			[__DynamicallyInvokable]
			set
			{
				this.ns = value;
				this.nsSpecified = true;
			}
		}

		/// <summary>Gets or sets the explicit order in which the elements are serialized or deserialized.</summary>
		/// <returns>The order of the code generation.</returns>
		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x060019A7 RID: 6567 RVA: 0x000731AE File Offset: 0x000713AE
		// (set) Token: 0x060019A8 RID: 6568 RVA: 0x000731B6 File Offset: 0x000713B6
		[__DynamicallyInvokable]
		public int Order
		{
			[__DynamicallyInvokable]
			get
			{
				return this.order;
			}
			[__DynamicallyInvokable]
			set
			{
				if (value < 0)
				{
					throw new ArgumentException(Res.GetString("XmlDisallowNegativeValues"), "Order");
				}
				this.order = value;
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x060019A9 RID: 6569 RVA: 0x000731D8 File Offset: 0x000713D8
		internal bool NamespaceSpecified
		{
			get
			{
				return this.nsSpecified;
			}
		}

		// Token: 0x04000BB1 RID: 2993
		private string name;

		// Token: 0x04000BB2 RID: 2994
		private string ns;

		// Token: 0x04000BB3 RID: 2995
		private int order = -1;

		// Token: 0x04000BB4 RID: 2996
		private bool nsSpecified;
	}
}
