using System;
using System.Xml.XPath;

namespace System.Xml.Xsl
{
	/// <summary>Provides an interface to a given function defined in the Extensible Stylesheet Language for Transformations (XSLT) style sheet during runtime execution.</summary>
	// Token: 0x020002D9 RID: 729
	public interface IXsltContextFunction
	{
		/// <summary>Gets the minimum number of arguments for the function. This enables the user to differentiate between overloaded functions.</summary>
		/// <returns>The minimum number of arguments for the function.</returns>
		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06002BBE RID: 11198
		int Minargs { get; }

		/// <summary>Gets the maximum number of arguments for the function. This enables the user to differentiate between overloaded functions.</summary>
		/// <returns>The maximum number of arguments for the function.</returns>
		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x06002BBF RID: 11199
		int Maxargs { get; }

		/// <summary>Gets the <see cref="T:System.Xml.XPath.XPathResultType" /> representing the XPath type returned by the function.</summary>
		/// <returns>An <see cref="T:System.Xml.XPath.XPathResultType" /> representing the XPath type returned by the function </returns>
		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x06002BC0 RID: 11200
		XPathResultType ReturnType { get; }

		/// <summary>Gets the supplied XML Path Language (XPath) types for the function's argument list. This information can be used to discover the signature of the function which allows you to differentiate between overloaded functions.</summary>
		/// <returns>An array of <see cref="T:System.Xml.XPath.XPathResultType" /> representing the types for the function's argument list.</returns>
		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x06002BC1 RID: 11201
		XPathResultType[] ArgTypes { get; }

		/// <summary>Provides the method to invoke the function with the given arguments in the given context.</summary>
		/// <param name="xsltContext">The XSLT context for the function call. </param>
		/// <param name="args">The arguments of the function call. Each argument is an element in the array. </param>
		/// <param name="docContext">The context node for the function call. </param>
		/// <returns>An <see cref="T:System.Object" /> representing the return value of the function.</returns>
		// Token: 0x06002BC2 RID: 11202
		object Invoke(XsltContext xsltContext, object[] args, XPathNavigator docContext);
	}
}
