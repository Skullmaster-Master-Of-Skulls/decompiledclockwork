using System;
using System.Collections;
using System.IO;

namespace System.Web.UI
{
	// Token: 0x02000306 RID: 774
	internal class TagPrefixTagNameToTypeMapper : ITagNameToTypeMapper
	{
		// Token: 0x060023BD RID: 9149 RVA: 0x0007458C File Offset: 0x0007278C
		internal TagPrefixTagNameToTypeMapper(string tagPrefix)
		{
			this._tagPrefix = tagPrefix;
			this._mappers = new ArrayList();
		}

		// Token: 0x060023BE RID: 9150 RVA: 0x000745A6 File Offset: 0x000727A6
		internal void AddNamespaceMapper(NamespaceTagNameToTypeMapper mapper)
		{
			this._mappers.Add(mapper);
		}

		// Token: 0x060023BF RID: 9151 RVA: 0x000745B8 File Offset: 0x000727B8
		Type ITagNameToTypeMapper.GetControlType(string tagName, IDictionary attribs)
		{
			Type type = null;
			Exception ex = null;
			foreach (object obj in this._mappers)
			{
				NamespaceTagNameToTypeMapper namespaceTagNameToTypeMapper = (NamespaceTagNameToTypeMapper)obj;
				Type controlType = ((ITagNameToTypeMapper)namespaceTagNameToTypeMapper).GetControlType(tagName, attribs);
				if (controlType != null)
				{
					if (type == null)
					{
						type = controlType;
					}
					else if (type != controlType)
					{
						throw new HttpParseException(SR.GetString("Ambiguous_server_tag", new object[] { this._tagPrefix + ":" + tagName }), null, namespaceTagNameToTypeMapper.RegisterEntry.VirtualPath, null, namespaceTagNameToTypeMapper.RegisterEntry.Line);
					}
				}
			}
			if (type == null)
			{
				try
				{
					foreach (object obj2 in this._mappers)
					{
						NamespaceTagNameToTypeMapper namespaceTagNameToTypeMapper2 = (NamespaceTagNameToTypeMapper)obj2;
						namespaceTagNameToTypeMapper2.GetControlType(tagName, attribs, true);
					}
				}
				catch (FileNotFoundException ex2)
				{
					ex = ex2;
				}
				catch (FileLoadException ex3)
				{
					ex = ex3;
				}
				catch (BadImageFormatException ex4)
				{
					ex = ex4;
				}
			}
			if (ex != null)
			{
				throw new HttpException(SR.GetString("ControlAdapters_TypeNotFound", new object[] { this._tagPrefix + ":" + tagName }) + " " + ex.Message, ex);
			}
			if (type == null)
			{
				throw new HttpException(SR.GetString("Unknown_server_tag", new object[] { this._tagPrefix + ":" + tagName }));
			}
			return type;
		}

		// Token: 0x04001CC9 RID: 7369
		private string _tagPrefix;

		// Token: 0x04001CCA RID: 7370
		private ArrayList _mappers;
	}
}
