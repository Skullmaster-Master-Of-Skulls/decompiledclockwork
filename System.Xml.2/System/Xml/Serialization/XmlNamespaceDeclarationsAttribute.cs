using System;

namespace System.Xml.Serialization
{
	/// <summary>Specifies that the target property, parameter, return value, or class member contains prefixes associated with namespaces that are used within an XML document.</summary>
	// Token: 0x0200019B RID: 411
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = false)]
	[__DynamicallyInvokable]
	public class XmlNamespaceDeclarationsAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlNamespaceDeclarationsAttribute" /> class.</summary>
		// Token: 0x06001B04 RID: 6916 RVA: 0x000771F1 File Offset: 0x000753F1
		[__DynamicallyInvokable]
		public XmlNamespaceDeclarationsAttribute()
		{
		}
	}
}
