using System;
using System.Collections.Generic;
using System.Configuration;
using System.Xml;

namespace System.Data
{
	// Token: 0x02000099 RID: 153
	internal sealed class AllowedTypesSectionHandler : IConfigurationSectionHandler
	{
		// Token: 0x060007D8 RID: 2008 RVA: 0x000567E4 File Offset: 0x00055BE4
		public object Create(object parent, object configContext, XmlNode section)
		{
			XmlAttribute xmlAttribute = section.Attributes["auditOnly"];
			bool flag;
			bool.TryParse((xmlAttribute != null) ? xmlAttribute.Value : null, out flag);
			HashSet<string> hashSet = new HashSet<string>();
			foreach (object obj in section.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode != null && xmlNode.Attributes != null)
				{
					string name = xmlNode.Name;
					XmlAttribute xmlAttribute2 = xmlNode.Attributes["type"];
					string text = ((xmlAttribute2 == null) ? null : xmlAttribute2.Value);
					if (name == "add")
					{
						hashSet.Add(text);
					}
					else if (name == "remove")
					{
						hashSet.Remove(text);
					}
					else
					{
						if (!(name == "clear"))
						{
							throw ExceptionBuilder.ConfigElementNotAllowed(xmlNode);
						}
						hashSet.Clear();
					}
				}
			}
			return new AllowedTypesSectionHandler.Data
			{
				AuditMode = flag,
				AllowedTypes = hashSet
			};
		}

		// Token: 0x02000345 RID: 837
		internal sealed class Data
		{
			// Token: 0x04001EAA RID: 7850
			internal bool AuditMode;

			// Token: 0x04001EAB RID: 7851
			internal IEnumerable<string> AllowedTypes = new List<string>();
		}
	}
}
