using System;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000E5 RID: 229
	internal interface IXmlDocument : IXmlNode
	{
		// Token: 0x06000C65 RID: 3173
		IXmlNode CreateComment(string text);

		// Token: 0x06000C66 RID: 3174
		IXmlNode CreateTextNode(string text);

		// Token: 0x06000C67 RID: 3175
		IXmlNode CreateCDataSection(string data);

		// Token: 0x06000C68 RID: 3176
		IXmlNode CreateWhitespace(string text);

		// Token: 0x06000C69 RID: 3177
		IXmlNode CreateSignificantWhitespace(string text);

		// Token: 0x06000C6A RID: 3178
		IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone);

		// Token: 0x06000C6B RID: 3179
		IXmlNode CreateXmlDocumentType(string name, string publicId, string systemId, string internalSubset);

		// Token: 0x06000C6C RID: 3180
		IXmlNode CreateProcessingInstruction(string target, string data);

		// Token: 0x06000C6D RID: 3181
		IXmlElement CreateElement(string elementName);

		// Token: 0x06000C6E RID: 3182
		IXmlElement CreateElement(string qualifiedName, string namespaceUri);

		// Token: 0x06000C6F RID: 3183
		IXmlNode CreateAttribute(string name, string value);

		// Token: 0x06000C70 RID: 3184
		IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value);

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000C71 RID: 3185
		IXmlElement DocumentElement { get; }
	}
}
