using System;
using System.Collections;
using System.ComponentModel.Design;
using System.IO;
using System.Reflection;
using System.Web.Compilation;
using System.Web.Hosting;
using System.Web.UI.Design;

namespace System.Web.UI
{
	// Token: 0x02000305 RID: 773
	internal class NamespaceTagNameToTypeMapper : ITagNameToTypeMapper
	{
		// Token: 0x060023B9 RID: 9145 RVA: 0x000743DB File Offset: 0x000725DB
		internal NamespaceTagNameToTypeMapper(TagNamespaceRegisterEntry nsRegisterEntry, Assembly assembly, TemplateParser parser)
		{
			this._nsRegisterEntry = nsRegisterEntry;
			this._assembly = assembly;
			this._parser = parser;
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x060023BA RID: 9146 RVA: 0x000743F8 File Offset: 0x000725F8
		public TagNamespaceRegisterEntry RegisterEntry
		{
			get
			{
				return this._nsRegisterEntry;
			}
		}

		// Token: 0x060023BB RID: 9147 RVA: 0x00074400 File Offset: 0x00072600
		Type ITagNameToTypeMapper.GetControlType(string tagName, IDictionary attribs)
		{
			return this.GetControlType(tagName, attribs, false);
		}

		// Token: 0x060023BC RID: 9148 RVA: 0x0007440C File Offset: 0x0007260C
		internal Type GetControlType(string tagName, IDictionary attribs, bool throwOnError)
		{
			string @namespace = this._nsRegisterEntry.Namespace;
			string text;
			if (string.IsNullOrEmpty(@namespace))
			{
				text = tagName;
			}
			else
			{
				text = @namespace + "." + tagName;
			}
			if (this._assembly != null)
			{
				Type type = null;
				if (throwOnError)
				{
					try
					{
						return this._assembly.GetType(text, true, true);
					}
					catch (FileNotFoundException)
					{
						throw;
					}
					catch (FileLoadException)
					{
						throw;
					}
					catch (BadImageFormatException)
					{
						throw;
					}
					catch
					{
						return type;
					}
				}
				type = this._assembly.GetType(text, false, true);
				return type;
			}
			if (this._parser.FInDesigner && this._parser.DesignerHost != null)
			{
				if (this._parser.DesignerHost.RootComponent != null)
				{
					WebFormsRootDesigner webFormsRootDesigner = this._parser.DesignerHost.GetDesigner(this._parser.DesignerHost.RootComponent) as WebFormsRootDesigner;
					if (webFormsRootDesigner != null)
					{
						WebFormsReferenceManager referenceManager = webFormsRootDesigner.ReferenceManager;
						if (referenceManager != null)
						{
							Type type2 = referenceManager.GetType(this._nsRegisterEntry.TagPrefix, tagName);
							if (type2 != null)
							{
								return type2;
							}
						}
					}
				}
				ITypeResolutionService typeResolutionService = (ITypeResolutionService)this._parser.DesignerHost.GetService(typeof(ITypeResolutionService));
				if (typeResolutionService != null)
				{
					Type type3 = typeResolutionService.GetType(text, false, true);
					if (type3 != null)
					{
						return type3;
					}
				}
			}
			if (!HostingEnvironment.IsHosted)
			{
				return null;
			}
			return BuildManager.GetTypeFromCodeAssembly(text, true);
		}

		// Token: 0x04001CC6 RID: 7366
		private TagNamespaceRegisterEntry _nsRegisterEntry;

		// Token: 0x04001CC7 RID: 7367
		private Assembly _assembly;

		// Token: 0x04001CC8 RID: 7368
		private TemplateParser _parser;
	}
}
