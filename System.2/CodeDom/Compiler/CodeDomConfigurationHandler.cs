using System;
using System.Configuration;
using System.Xml;

namespace System.CodeDom.Compiler
{
	// Token: 0x0200066C RID: 1644
	internal class CodeDomConfigurationHandler : IConfigurationSectionHandler
	{
		// Token: 0x06003B86 RID: 15238 RVA: 0x000F6098 File Offset: 0x000F4298
		internal CodeDomConfigurationHandler()
		{
		}

		// Token: 0x06003B87 RID: 15239 RVA: 0x000F60A0 File Offset: 0x000F42A0
		public virtual object Create(object inheritedObject, object configContextObj, XmlNode node)
		{
			return CodeDomCompilationConfiguration.SectionHandler.CreateStatic(inheritedObject, node);
		}
	}
}
