using System;

namespace System.Xml.Serialization
{
	/// <summary>Specifies that the member (a field that returns an array of <see cref="T:System.Xml.XmlAttribute" /> objects) can contain any XML attributes.</summary>
	// Token: 0x02000184 RID: 388
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = false)]
	[__DynamicallyInvokable]
	public class XmlAnyAttributeAttribute : Attribute
	{
		/// <summary>Constructs a new instance of the <see cref="T:System.Xml.Serialization.XmlAnyAttributeAttribute" /> class.</summary>
		// Token: 0x0600199F RID: 6559 RVA: 0x00073126 File Offset: 0x00071326
		[__DynamicallyInvokable]
		public XmlAnyAttributeAttribute()
		{
		}
	}
}
