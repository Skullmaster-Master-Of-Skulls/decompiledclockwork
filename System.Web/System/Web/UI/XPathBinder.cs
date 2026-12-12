using System;
using System.Collections;
using System.Xml;
using System.Xml.XPath;

namespace System.Web.UI
{
	/// <summary>Provides support for rapid application development (RAD) designers to parse data-binding expressions that use XPath expressions. This class cannot be inherited.</summary>
	// Token: 0x02000335 RID: 821
	public sealed class XPathBinder
	{
		// Token: 0x06002600 RID: 9728 RVA: 0x000030B5 File Offset: 0x000012B5
		private XPathBinder()
		{
		}

		/// <summary>Evaluates XPath data-binding expressions at run time.</summary>
		/// <param name="container">The <see cref="T:System.Xml.XPath.IXPathNavigable" /> object reference that the expression is evaluated against. This must be a valid object identifier in the page's specified language. </param>
		/// <param name="xPath">The XPath query from <paramref name="container" /> to the property value that is placed in the bound control property. </param>
		/// <returns>An <see cref="T:System.Object" /> that results from the evaluation of the data-binding expression.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="container" /> or <paramref name="xpath" /> parameter is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">The object specified by <paramref name="container" /> is not an <see cref="T:System.Xml.XPath.IXPathNavigable" /> object.</exception>
		// Token: 0x06002601 RID: 9729 RVA: 0x0007D3C8 File Offset: 0x0007B5C8
		public static object Eval(object container, string xPath)
		{
			IXmlNamespaceResolver xmlNamespaceResolver = null;
			return XPathBinder.Eval(container, xPath, xmlNamespaceResolver);
		}

		/// <summary>Evaluates XPath data-binding expressions at run time and formats the result as text to be displayed in the requesting browser, using the <see cref="T:System.Xml.IXmlNamespaceResolver" /> object specified to resolve namespace prefixes in the XPath expression.</summary>
		/// <param name="container">The <see cref="T:System.Xml.XPath.IXPathNavigable" /> object reference that the expression is evaluated against. This must be a valid object identifier in the page's specified language.</param>
		/// <param name="xPath">The XPath query from the <paramref name="container" /> to the property value to be placed in the bound control property.</param>
		/// <param name="resolver">The <see cref="T:System.Xml.IXmlNamespaceResolver" /> object used to resolve namespace prefixes in the XPath expression.</param>
		/// <returns>A <see cref="T:System.Object" /> that results from the evaluation of the data-binding expression.</returns>
		// Token: 0x06002602 RID: 9730 RVA: 0x0007D3E0 File Offset: 0x0007B5E0
		public static object Eval(object container, string xPath, IXmlNamespaceResolver resolver)
		{
			if (container == null)
			{
				throw new ArgumentNullException("container");
			}
			if (string.IsNullOrEmpty(xPath))
			{
				throw new ArgumentNullException("xPath");
			}
			IXPathNavigable ixpathNavigable = container as IXPathNavigable;
			if (ixpathNavigable == null)
			{
				throw new ArgumentException(SR.GetString("XPathBinder_MustBeIXPathNavigable", new object[] { container.GetType().FullName }));
			}
			XPathNavigator xpathNavigator = ixpathNavigable.CreateNavigator();
			object obj = xpathNavigator.Evaluate(xPath, resolver);
			XPathNodeIterator xpathNodeIterator = obj as XPathNodeIterator;
			if (xpathNodeIterator != null)
			{
				if (xpathNodeIterator.MoveNext())
				{
					obj = xpathNodeIterator.Current.Value;
				}
				else
				{
					obj = null;
				}
			}
			return obj;
		}

		/// <summary>Evaluates XPath data-binding expressions at run time and formats the result as text to be displayed in the requesting browser.</summary>
		/// <param name="container">The <see cref="T:System.Xml.XPath.IXPathNavigable" /> object reference that the expression is evaluated against. This must be a valid object identifier in the page's specified language. </param>
		/// <param name="xPath">The XPath query from the <paramref name="container" /> to the property value to be placed in the bound control property. </param>
		/// <param name="format">A .NET Framework format string, similar to those used by <see cref="M:System.String.Format(System.String,System.Object)" />, that converts the <see cref="T:System.Xml.XPath.IXPathNavigable" /> object (which results from the evaluation of the data-binding expression) to a <see cref="T:System.String" /> that can be displayed by the requesting browser. </param>
		/// <returns>A <see cref="T:System.String" /> that results from the evaluation of the data-binding expression and conversion to a string type.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="container" /> or <paramref name="xpath" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The object specified by <paramref name="container" /> is not an <see cref="T:System.Xml.XPath.IXPathNavigable" />.</exception>
		// Token: 0x06002603 RID: 9731 RVA: 0x0007D46F File Offset: 0x0007B66F
		public static string Eval(object container, string xPath, string format)
		{
			return XPathBinder.Eval(container, xPath, format, null);
		}

		/// <summary>Evaluates XPath data-binding expressions at run time and formats the result as text to be displayed in the requesting browser, using the <see cref="T:System.Xml.IXmlNamespaceResolver" /> object specified to resolve namespace prefixes in the XPath expression..</summary>
		/// <param name="container">The <see cref="T:System.Xml.XPath.IXPathNavigable" /> object reference that the expression is evaluated against. This must be a valid object identifier in the page's specified language.</param>
		/// <param name="xPath">The XPath query from the <paramref name="container" /> to the property value to be placed in the bound control property.</param>
		/// <param name="format">A .NET Framework format string, similar to those used by <see cref="M:System.String.Format(System.String,System.Object)" />, that converts the <see cref="T:System.Xml.XPath.IXPathNavigable" /> object (which results from the evaluation of the data-binding expression) to a <see cref="T:System.String" /> that can be displayed by the requesting browser.</param>
		/// <param name="resolver">The <see cref="T:System.Xml.IXmlNamespaceResolver" /> object used to resolve namespace prefixes in the XPath expression.</param>
		/// <returns>A <see cref="T:System.String" /> that results from the evaluation of the data-binding expression and conversion to a string type.</returns>
		// Token: 0x06002604 RID: 9732 RVA: 0x0007D47C File Offset: 0x0007B67C
		public static string Eval(object container, string xPath, string format, IXmlNamespaceResolver resolver)
		{
			object obj = XPathBinder.Eval(container, xPath, resolver);
			if (obj == null)
			{
				return string.Empty;
			}
			if (string.IsNullOrEmpty(format))
			{
				return obj.ToString();
			}
			return string.Format(format, obj);
		}

		/// <summary>Uses an XPath data-binding expression at run time to return a list of nodes.</summary>
		/// <param name="container">The <see cref="T:System.Xml.XPath.IXPathNavigable" /> object reference that the expression is evaluated against. This must be a valid object identifier in the page's specified language. </param>
		/// <param name="xPath">The XPath query that retrieves a list of nodes. </param>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" /> list of nodes.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="container" /> or <paramref name="xpath" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The object specified by <paramref name="container" /> is not an <see cref="T:System.Xml.XPath.IXPathNavigable" />. </exception>
		/// <exception cref="T:System.InvalidOperationException">The current node of the <see cref="T:System.Xml.XPath.XPathNodeIterator" /> does not have an associated XML node.</exception>
		// Token: 0x06002605 RID: 9733 RVA: 0x0007D4B1 File Offset: 0x0007B6B1
		public static IEnumerable Select(object container, string xPath)
		{
			return XPathBinder.Select(container, xPath, null);
		}

		/// <summary>Uses an XPath data-binding expression at run time to return a list of nodes, using the <see cref="T:System.Xml.IXmlNamespaceResolver" /> object specified to resolve namespace prefixes in the XPath expression.</summary>
		/// <param name="container">The <see cref="T:System.Xml.XPath.IXPathNavigable" /> object reference that the expression is evaluated against. This must be a valid object identifier in the page's specified language.</param>
		/// <param name="xPath">The XPath query that retrieves a list of nodes.</param>
		/// <param name="resolver">The <see cref="T:System.Xml.IXmlNamespaceResolver" /> object used to resolve namespace prefixes in the XPath expression.</param>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" /> list of nodes.</returns>
		// Token: 0x06002606 RID: 9734 RVA: 0x0007D4BC File Offset: 0x0007B6BC
		public static IEnumerable Select(object container, string xPath, IXmlNamespaceResolver resolver)
		{
			if (container == null)
			{
				throw new ArgumentNullException("container");
			}
			if (string.IsNullOrEmpty(xPath))
			{
				throw new ArgumentNullException("xPath");
			}
			ArrayList arrayList = new ArrayList();
			IXPathNavigable ixpathNavigable = container as IXPathNavigable;
			if (ixpathNavigable == null)
			{
				throw new ArgumentException(SR.GetString("XPathBinder_MustBeIXPathNavigable", new object[] { container.GetType().FullName }));
			}
			XPathNavigator xpathNavigator = ixpathNavigable.CreateNavigator();
			XPathNodeIterator xpathNodeIterator = xpathNavigator.Select(xPath, resolver);
			while (xpathNodeIterator.MoveNext())
			{
				XPathNavigator xpathNavigator2 = xpathNodeIterator.Current;
				IHasXmlNode hasXmlNode = xpathNavigator2 as IHasXmlNode;
				if (hasXmlNode == null)
				{
					throw new InvalidOperationException(SR.GetString("XPathBinder_MustHaveXmlNodes"));
				}
				arrayList.Add(hasXmlNode.GetNode());
			}
			return arrayList;
		}
	}
}
