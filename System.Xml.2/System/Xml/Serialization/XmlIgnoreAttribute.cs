using System;

namespace System.Xml.Serialization
{
	/// <summary>Instructs the <see cref="M:System.Xml.Serialization.XmlSerializer.Serialize(System.IO.TextWriter,System.Object)" /> method of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> not to serialize the public field or public read/write property value.</summary>
	// Token: 0x02000195 RID: 405
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue)]
	[__DynamicallyInvokable]
	public class XmlIgnoreAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlIgnoreAttribute" /> class.</summary>
		// Token: 0x06001ADA RID: 6874 RVA: 0x00076E67 File Offset: 0x00075067
		[__DynamicallyInvokable]
		public XmlIgnoreAttribute()
		{
		}
	}
}
