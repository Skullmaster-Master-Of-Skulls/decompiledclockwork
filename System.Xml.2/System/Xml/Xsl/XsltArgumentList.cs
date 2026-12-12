using System;
using System.Collections;

namespace System.Xml.Xsl
{
	/// <summary>Contains a variable number of arguments which are either XSLT parameters or extension objects.</summary>
	// Token: 0x020002D8 RID: 728
	public class XsltArgumentList
	{
		/// <summary>Gets the parameter associated with the namespace qualified name.</summary>
		/// <param name="name">The name of the parameter. <see cref="T:System.Xml.Xsl.XsltArgumentList" /> does not check to ensure the name passed is a valid local name; however, the name cannot be <see langword="null" />. </param>
		/// <param name="namespaceUri">The namespace URI associated with the parameter. </param>
		/// <returns>The parameter object or <see langword="null" /> if one was not found.</returns>
		// Token: 0x06002BB4 RID: 11188 RVA: 0x000E7F5F File Offset: 0x000E615F
		public object GetParam(string name, string namespaceUri)
		{
			return this.parameters[new XmlQualifiedName(name, namespaceUri)];
		}

		/// <summary>Gets the object associated with the given namespace.</summary>
		/// <param name="namespaceUri">The namespace URI of the object. </param>
		/// <returns>The namespace URI object or <see langword="null" /> if one was not found.</returns>
		// Token: 0x06002BB5 RID: 11189 RVA: 0x000E7F73 File Offset: 0x000E6173
		public object GetExtensionObject(string namespaceUri)
		{
			return this.extensions[namespaceUri];
		}

		/// <summary>Adds a parameter to the <see cref="T:System.Xml.Xsl.XsltArgumentList" /> and associates it with the namespace qualified name.</summary>
		/// <param name="name">The name to associate with the parameter. </param>
		/// <param name="namespaceUri">The namespace URI to associate with the parameter. To use the default namespace, specify an empty string. </param>
		/// <param name="parameter">The parameter value or object to add to the list. </param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="namespaceUri" /> is either <see langword="null" /> or http://www.w3.org/1999/XSL/Transform.The <paramref name="name" /> is not a valid name according to the W3C XML specification.The <paramref name="namespaceUri" /> already has a parameter associated with it. </exception>
		// Token: 0x06002BB6 RID: 11190 RVA: 0x000E7F84 File Offset: 0x000E6184
		public void AddParam(string name, string namespaceUri, object parameter)
		{
			XsltArgumentList.CheckArgumentNull(name, "name");
			XsltArgumentList.CheckArgumentNull(namespaceUri, "namespaceUri");
			XsltArgumentList.CheckArgumentNull(parameter, "parameter");
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(name, namespaceUri);
			xmlQualifiedName.Verify();
			this.parameters.Add(xmlQualifiedName, parameter);
		}

		/// <summary>Adds a new object to the <see cref="T:System.Xml.Xsl.XsltArgumentList" /> and associates it with the namespace URI.</summary>
		/// <param name="namespaceUri">The namespace URI to associate with the object. To use the default namespace, specify an empty string. </param>
		/// <param name="extension">The object to add to the list. </param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="namespaceUri" /> is either <see langword="null" /> or http://www.w3.org/1999/XSL/Transform The <paramref name="namespaceUri" /> already has an extension object associated with it. </exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have sufficient permissions to call this method. </exception>
		// Token: 0x06002BB7 RID: 11191 RVA: 0x000E7FCD File Offset: 0x000E61CD
		public void AddExtensionObject(string namespaceUri, object extension)
		{
			XsltArgumentList.CheckArgumentNull(namespaceUri, "namespaceUri");
			XsltArgumentList.CheckArgumentNull(extension, "extension");
			this.extensions.Add(namespaceUri, extension);
		}

		/// <summary>Removes the parameter from the <see cref="T:System.Xml.Xsl.XsltArgumentList" />.</summary>
		/// <param name="name">The name of the parameter to remove. <see cref="T:System.Xml.Xsl.XsltArgumentList" /> does not check to ensure the name passed is a valid local name; however, the name cannot be <see langword="null" />. </param>
		/// <param name="namespaceUri">The namespace URI of the parameter to remove. </param>
		/// <returns>The parameter object or <see langword="null" /> if one was not found.</returns>
		// Token: 0x06002BB8 RID: 11192 RVA: 0x000E7FF4 File Offset: 0x000E61F4
		public object RemoveParam(string name, string namespaceUri)
		{
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(name, namespaceUri);
			object obj = this.parameters[xmlQualifiedName];
			this.parameters.Remove(xmlQualifiedName);
			return obj;
		}

		/// <summary>Removes the object with the namespace URI from the <see cref="T:System.Xml.Xsl.XsltArgumentList" />.</summary>
		/// <param name="namespaceUri">The namespace URI associated with the object to remove. </param>
		/// <returns>The object with the namespace URI or <see langword="null" /> if one was not found.</returns>
		// Token: 0x06002BB9 RID: 11193 RVA: 0x000E8024 File Offset: 0x000E6224
		public object RemoveExtensionObject(string namespaceUri)
		{
			object obj = this.extensions[namespaceUri];
			this.extensions.Remove(namespaceUri);
			return obj;
		}

		/// <summary>Occurs when a message is specified in the style sheet by the xsl:message element. </summary>
		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06002BBA RID: 11194 RVA: 0x000E804B File Offset: 0x000E624B
		// (remove) Token: 0x06002BBB RID: 11195 RVA: 0x000E8064 File Offset: 0x000E6264
		public event XsltMessageEncounteredEventHandler XsltMessageEncountered
		{
			add
			{
				this.xsltMessageEncountered = (XsltMessageEncounteredEventHandler)Delegate.Combine(this.xsltMessageEncountered, value);
			}
			remove
			{
				this.xsltMessageEncountered = (XsltMessageEncounteredEventHandler)Delegate.Remove(this.xsltMessageEncountered, value);
			}
		}

		/// <summary>Removes all parameters and extension objects from the <see cref="T:System.Xml.Xsl.XsltArgumentList" />.</summary>
		// Token: 0x06002BBC RID: 11196 RVA: 0x000E807D File Offset: 0x000E627D
		public void Clear()
		{
			this.parameters.Clear();
			this.extensions.Clear();
			this.xsltMessageEncountered = null;
		}

		// Token: 0x06002BBD RID: 11197 RVA: 0x000E809C File Offset: 0x000E629C
		private static void CheckArgumentNull(object param, string paramName)
		{
			if (param == null)
			{
				throw new ArgumentNullException(paramName);
			}
		}

		// Token: 0x0400132C RID: 4908
		private Hashtable parameters = new Hashtable();

		// Token: 0x0400132D RID: 4909
		private Hashtable extensions = new Hashtable();

		// Token: 0x0400132E RID: 4910
		internal XsltMessageEncounteredEventHandler xsltMessageEncountered;
	}
}
