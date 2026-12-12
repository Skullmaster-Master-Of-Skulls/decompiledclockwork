using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Xml;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Parses the ToolsFileContent property of RadEditor and initializes the corresponding
	/// collections.
	/// </summary>
	// Token: 0x02001096 RID: 4246
	internal class ToolsFileLoader
	{
		/// <summary>
		/// Initializes the Colors collection from the ToolsFileContent property of RadEditor.
		/// </summary>
		// Token: 0x0600AC96 RID: 44182 RVA: 0x002509E4 File Offset: 0x0024EBE4
		public void LoadColors(EditorColorCollection colors)
		{
			colors.Clear();
			foreach (object obj in this._editor.ToolsFileContent.SelectNodes("root/colors/*"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				EditorColor editorColor = new EditorColor(ColorTranslator.FromHtml(xmlNode.Attributes["value"].Value));
				colors.Add(editorColor);
			}
		}

		/// <summary>
		/// Initializes the ContextMenus collection from the ToolsFileContent property of RadEditor.
		/// </summary>
		// Token: 0x0600AC97 RID: 44183 RVA: 0x00250A74 File Offset: 0x0024EC74
		public void LoadContextMenus(EditorContextMenuCollection contextMenus)
		{
			foreach (object obj in this._editor.ToolsFileContent.SelectNodes("root/contextMenus/*"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				EditorContextMenu editorContextMenu = this.LoadContextMenu(xmlNode);
				if (this._editor.ContextMenus.FindByTagName(editorContextMenu.TagName) == null)
				{
					contextMenus.Add(editorContextMenu);
				}
			}
			foreach (object obj2 in this._editor.DefaultContextMenus)
			{
				EditorContextMenu editorContextMenu2 = (EditorContextMenu)obj2;
				if (this._editor.ContextMenus.FindByTagName(editorContextMenu2.TagName) == null)
				{
					contextMenus.Add(editorContextMenu2);
				}
			}
		}

		/// <summary>
		/// Initializes the CssClasses collection from the ToolsFileContent property of RadEditor.
		/// </summary>
		// Token: 0x0600AC98 RID: 44184 RVA: 0x00250B6C File Offset: 0x0024ED6C
		public void LoadCssClasses(EditorCssClassCollection cssClasses)
		{
			cssClasses.Clear();
			foreach (object obj in this._editor.ToolsFileContent.SelectNodes("root/classes/*"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				EditorCssClass editorCssClass = new EditorCssClass(xmlNode.Attributes["name"].Value, xmlNode.Attributes["value"].Value);
				cssClasses.Add(editorCssClass);
			}
		}

		/// <summary>
		/// Initializes the CssFiles collection from the ToolsFileContent property of RadEditor.
		/// </summary>
		// Token: 0x0600AC99 RID: 44185 RVA: 0x00250C0C File Offset: 0x0024EE0C
		public void LoadCssFiles(EditorCssFileCollection cssFiles)
		{
			cssFiles.Clear();
			foreach (object obj in this._editor.ToolsFileContent.SelectNodes("root/cssFiles/*"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				EditorCssFile editorCssFile = new EditorCssFile(xmlNode.Attributes["name"].Value);
				cssFiles.Add(editorCssFile);
			}
		}

		/// <summary>
		/// Initializes the Links collection from the ToolsFileContent property of RadEditor.
		/// </summary>
		// Token: 0x0600AC9A RID: 44186 RVA: 0x00250C98 File Offset: 0x0024EE98
		public void LoadFontNames(EditorFontCollection fonts)
		{
			fonts.Clear();
			foreach (object obj in this._editor.ToolsFileContent.SelectNodes("root/fontNames/*"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				EditorFont editorFont = new EditorFont(xmlNode.Attributes["name"].Value);
				fonts.Add(editorFont);
			}
		}

		/// <summary>
		/// Initializes the Links collection from the ToolsFileContent property of RadEditor.
		/// </summary>
		// Token: 0x0600AC9B RID: 44187 RVA: 0x00250D24 File Offset: 0x0024EF24
		public void LoadFontSizes(EditorFontSizeCollection fontSizes)
		{
			fontSizes.Clear();
			foreach (object obj in this._editor.ToolsFileContent.SelectNodes("root/fontSizes/*"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				EditorFontSize editorFontSize = new EditorFontSize(xmlNode.InnerText);
				fontSizes.Add(editorFontSize);
			}
		}

		/// <summary>
		/// Initializes the Languages collection from the ToolsFileContent property of RadEditor.
		/// </summary>
		// Token: 0x0600AC9C RID: 44188 RVA: 0x00250DA0 File Offset: 0x0024EFA0
		public void LoadLanguages(SpellCheckerLanguageCollection languages)
		{
			languages.Clear();
			foreach (object obj in this._editor.ToolsFileContent.SelectNodes("root/languages/*"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				SpellCheckerLanguage spellCheckerLanguage = new SpellCheckerLanguage(xmlNode.Attributes["code"].Value, xmlNode.Attributes["title"].Value);
				languages.Add(spellCheckerLanguage);
			}
		}

		/// <summary>
		/// Initializes the Links collection from the ToolsFileContent property of RadEditor.
		/// </summary>
		// Token: 0x0600AC9D RID: 44189 RVA: 0x00250E40 File Offset: 0x0024F040
		public void LoadLinks(EditorLinkCollection links)
		{
			links.Clear();
			foreach (object obj in this._editor.ToolsFileContent.SelectNodes("root/links/*"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				links.Add(this.LoadLink(xmlNode));
			}
		}

		/// <summary>
		/// Initializes the Modules collection from the ToolsFileContent property of RadEditor.
		/// </summary>
		// Token: 0x0600AC9E RID: 44190 RVA: 0x00250EB4 File Offset: 0x0024F0B4
		public void LoadModules(EditorModuleCollection modules)
		{
			modules.Clear();
			foreach (object obj in this._editor.ToolsFileContent.SelectNodes("root/modules/*"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				EditorModule editorModule = new EditorModule();
				foreach (object obj2 in xmlNode.Attributes)
				{
					XmlAttribute xmlAttribute = (XmlAttribute)obj2;
					string text;
					if ((text = xmlAttribute.Name.ToLowerInvariant()) != null)
					{
						if (text == "enabled")
						{
							editorModule.Enabled = ToolsFileLoader.ParseBool(xmlAttribute.Value, true);
							continue;
						}
						if (text == "visible")
						{
							editorModule.Visible = ToolsFileLoader.ParseBool(xmlAttribute.Value, true);
							continue;
						}
						if (text == "name")
						{
							editorModule.Name = xmlAttribute.Value;
							continue;
						}
						if (text == "scriptfile")
						{
							editorModule.ScriptFile = xmlAttribute.Value;
							continue;
						}
					}
					editorModule.Attributes[xmlAttribute.Name] = xmlAttribute.Value;
				}
				modules.Add(editorModule);
			}
		}

		/// <summary>
		/// Initializes the Paragraphs collection from the ToolsFileContent property of RadEditor.
		/// </summary>
		// Token: 0x0600AC9F RID: 44191 RVA: 0x0025103C File Offset: 0x0024F23C
		public void LoadParagraphs(EditorParagraphCollection paragraphs)
		{
			paragraphs.Clear();
			foreach (object obj in this._editor.ToolsFileContent.SelectNodes("root/paragraphs/*"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				EditorParagraph editorParagraph = new EditorParagraph(xmlNode.Attributes["value"].Value, xmlNode.Attributes["name"].Value);
				paragraphs.Add(editorParagraph);
			}
		}

		/// <summary>
		/// Initializes the FormatSets collection from the ToolsFileContent property of RadEditor.
		/// </summary>
		// Token: 0x0600ACA0 RID: 44192 RVA: 0x002510DC File Offset: 0x0024F2DC
		public void LoadFormatSets(EditorFormatSetCollection formatSets)
		{
			formatSets.Clear();
			foreach (object obj in this._editor.ToolsFileContent.SelectNodes("root/formatSets/*"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				EditorFormatSet editorFormatSet = new EditorFormatSet(xmlNode.Attributes["tag"].Value, xmlNode.Attributes["title"].Value);
				foreach (object obj2 in xmlNode.SelectNodes("attributes/item"))
				{
					XmlNode xmlNode2 = (XmlNode)obj2;
					EditorFormatSetAttribute editorFormatSetAttribute = new EditorFormatSetAttribute(xmlNode2.Attributes["name"].Value, xmlNode2.Attributes["value"].Value);
					editorFormatSet.Attributes.Add(editorFormatSetAttribute);
				}
				formatSets.Add(editorFormatSet);
			}
		}

		/// <summary>
		/// Initializes the Links collection from the ToolsFileContent property of RadEditor.
		/// </summary>
		// Token: 0x0600ACA1 RID: 44193 RVA: 0x00251210 File Offset: 0x0024F410
		public void LoadRealFontSizes(EditorRealFontSizeCollection realFontSizes)
		{
			realFontSizes.Clear();
			foreach (object obj in this._editor.ToolsFileContent.SelectNodes("root/realFontSizes/*"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				EditorRealFontSize editorRealFontSize = new EditorRealFontSize(xmlNode.Attributes["value"].Value);
				realFontSizes.Add(editorRealFontSize);
			}
		}

		/// <summary>
		/// Initializes the Snippets collection from the ToolsFileContent property of RadEditor.
		/// </summary>
		// Token: 0x0600ACA2 RID: 44194 RVA: 0x0025129C File Offset: 0x0024F49C
		public void LoadSnippets(EditorSnippetCollection snippets)
		{
			snippets.Clear();
			foreach (object obj in this._editor.ToolsFileContent.SelectNodes("root/snippets/*"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				EditorSnippet editorSnippet = new EditorSnippet(xmlNode.Attributes["name"].Value, xmlNode.InnerText);
				snippets.Add(editorSnippet);
			}
		}

		/// <summary>
		/// Initializes the Symbols collection from the ToolsFileContent property of RadEditor.
		/// </summary>
		// Token: 0x0600ACA3 RID: 44195 RVA: 0x0025132C File Offset: 0x0024F52C
		public void LoadSymbols(EditorSymbolCollection symbols)
		{
			symbols.Clear();
			foreach (object obj in this._editor.ToolsFileContent.SelectNodes("root/symbols/*"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				EditorSymbol editorSymbol = new EditorSymbol(ToolsFileLoader.ParseSymbol(xmlNode.Attributes["value"].Value, ' '));
				symbols.Add(editorSymbol);
			}
		}

		/// <summary>
		/// Initializes the Tools collection from the ToolsFileContent property of RadEditor.
		/// </summary>
		// Token: 0x0600ACA4 RID: 44196 RVA: 0x002513BC File Offset: 0x0024F5BC
		public void LoadTools(EditorToolGroupCollection tools)
		{
			tools.Clear();
			foreach (object obj in this._editor.ToolsFileContent.SelectNodes("root/EditorToolGroup|root/tools"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				tools.Add(this.LoadGroup(xmlNode));
			}
		}

		// Token: 0x0600ACA5 RID: 44197 RVA: 0x00251430 File Offset: 0x0024F630
		public void LoadHeaderTools(EditorHeaderToolCollection headerTools)
		{
			headerTools.Clear();
			XmlNodeList xmlNodeList = this._editor.ToolsFileContent.SelectNodes("root/HeaderTools|root/headertools");
			if (xmlNodeList != null && xmlNodeList.Count > 0)
			{
				XmlNode xmlNode = xmlNodeList.Item(0);
				foreach (object obj in xmlNode)
				{
					XmlNode xmlNode2 = (XmlNode)obj;
					if (xmlNode2.NodeType == XmlNodeType.Element)
					{
						headerTools.Add(this.LoadHeaderTool(xmlNode2));
					}
				}
			}
		}

		// Token: 0x0600ACA6 RID: 44198 RVA: 0x002514C8 File Offset: 0x0024F6C8
		public ToolsFileLoader(RadEditor editor)
		{
			this._editor = editor;
		}

		// Token: 0x0600ACA7 RID: 44199 RVA: 0x002514D8 File Offset: 0x0024F6D8
		private EditorHeaderTool LoadHeaderTool(XmlNode tool)
		{
			string text = string.Empty;
			EditorHeaderToolPosition editorHeaderToolPosition = EditorHeaderToolPosition.Left;
			foreach (object obj in tool.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				string text2;
				if ((text2 = xmlAttribute.Name.ToLowerInvariant()) != null)
				{
					if (!(text2 == "name"))
					{
						if (text2 == "position")
						{
							editorHeaderToolPosition = (EditorHeaderToolPosition)Enum.Parse(typeof(EditorHeaderToolPosition), xmlAttribute.Value, true);
						}
					}
					else
					{
						text = xmlAttribute.Value;
					}
				}
			}
			return new EditorHeaderTool(text, editorHeaderToolPosition);
		}

		// Token: 0x0600ACA8 RID: 44200 RVA: 0x00251590 File Offset: 0x0024F790
		private EditorLink LoadLink(XmlNode linkXml)
		{
			EditorLink editorLink = new EditorLink();
			foreach (object obj in linkXml.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				string text;
				if ((text = xmlAttribute.Name.ToLowerInvariant()) != null)
				{
					if (!(text == "name"))
					{
						if (!(text == "href"))
						{
							if (!(text == "target"))
							{
								if (text == "tooltip")
								{
									editorLink.ToolTip = xmlAttribute.Value;
								}
							}
							else
							{
								editorLink.Target = xmlAttribute.Value;
							}
						}
						else
						{
							editorLink.Href = xmlAttribute.Value;
						}
					}
					else
					{
						editorLink.Name = xmlAttribute.Value;
					}
				}
			}
			foreach (object obj2 in linkXml)
			{
				XmlNode xmlNode = (XmlNode)obj2;
				editorLink.ChildLinks.Add(this.LoadLink(xmlNode));
			}
			return editorLink;
		}

		// Token: 0x0600ACA9 RID: 44201 RVA: 0x002516C8 File Offset: 0x0024F8C8
		private EditorToolGroup LoadGroup(XmlNode groupXml)
		{
			EditorToolGroup editorToolGroup = new EditorToolGroup();
			foreach (object obj in groupXml.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				string text = xmlAttribute.Name.ToLowerInvariant();
				string text2;
				if ((text2 = text) != null)
				{
					if (text2 == "name")
					{
						editorToolGroup.Tag = groupXml.Attributes["name"].Value;
						continue;
					}
					if (text2 == "tab")
					{
						editorToolGroup.Tab = xmlAttribute.Value;
						continue;
					}
				}
				editorToolGroup.Attributes[text] = xmlAttribute.Value;
			}
			foreach (object obj2 in groupXml.SelectNodes("EditorTool|tool|EditorToolStrip"))
			{
				XmlNode xmlNode = (XmlNode)obj2;
				EditorToolBase editorToolBase = this.LoadTool(xmlNode);
				if (editorToolBase != null)
				{
					editorToolGroup.Tools.Add(editorToolBase);
				}
			}
			return editorToolGroup;
		}

		// Token: 0x0600ACAA RID: 44202 RVA: 0x00251800 File Offset: 0x0024FA00
		private EditorContextMenu LoadContextMenu(XmlNode contextMenuXml)
		{
			EditorContextMenu editorContextMenu = new EditorContextMenu();
			if (contextMenuXml.Attributes["forElement"] != null)
			{
				editorContextMenu.TagName = contextMenuXml.Attributes["forElement"].Value;
			}
			else if (contextMenuXml.Attributes["forelement"] != null)
			{
				editorContextMenu.TagName = contextMenuXml.Attributes["forelement"].Value;
			}
			if (contextMenuXml.Attributes["enabled"] != null)
			{
				editorContextMenu.Enabled = ToolsFileLoader.ParseBool(contextMenuXml.Attributes["enabled"].Value, true);
			}
			List<EditorTool> list = this.LoadContextMenuItemsFromNode(contextMenuXml);
			editorContextMenu.Tools.AddRange(list);
			return editorContextMenu;
		}

		// Token: 0x0600ACAB RID: 44203 RVA: 0x002518B8 File Offset: 0x0024FAB8
		private List<EditorTool> LoadContextMenuItemsFromNode(XmlNode toolNode)
		{
			List<EditorTool> list = new List<EditorTool>();
			foreach (object obj in toolNode.SelectNodes("EditorTool|tool"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				EditorTool editorTool = (EditorTool)this.LoadTool(xmlNode);
				if (editorTool != null)
				{
					list.Add(editorTool);
					List<EditorTool> list2 = this.LoadContextMenuItemsFromNode(xmlNode);
					if (list2.Count > 0)
					{
						(editorTool as EditorContextMenuTool).Tools.AddRange(list2);
					}
				}
			}
			return list;
		}

		// Token: 0x0600ACAC RID: 44204 RVA: 0x00251958 File Offset: 0x0024FB58
		private EditorToolBase LoadTool(XmlNode toolXml)
		{
			if (toolXml == null)
			{
				return null;
			}
			XmlNodeList xmlNodeList = toolXml.SelectNodes("EditorTool|tool");
			if (xmlNodeList != null && xmlNodeList.Count > 0 && !this.IsContextMenuTool(toolXml))
			{
				return this.LoadToolStrip(toolXml, xmlNodeList);
			}
			EditorToolType editorToolType = EditorToolType.Button;
			try
			{
				if (toolXml.Attributes["type"] != null)
				{
					editorToolType = (EditorToolType)Enum.Parse(typeof(EditorToolType), toolXml.Attributes["type"].Value, true);
				}
			}
			catch (Exception)
			{
			}
			EditorTool editorTool;
			switch (editorToolType)
			{
			case EditorToolType.DropDown:
			case EditorToolType.SplitButton:
			{
				editorTool = ((EditorToolType.SplitButton == editorToolType) ? new EditorSplitButton() : new EditorDropDown());
				using (IEnumerator enumerator = toolXml.SelectNodes("item").GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						XmlNode xmlNode = (XmlNode)obj;
						string text = ((xmlNode.Attributes["name"] != null) ? xmlNode.Attributes["name"].Value : string.Empty);
						string text2 = ((xmlNode.Attributes["value"] != null) ? xmlNode.Attributes["value"].Value : string.Empty);
						((EditorDropDown)editorTool).Items.Add(text, text2);
					}
					goto IL_0185;
				}
				break;
			}
			}
			editorTool = ((xmlNodeList != null && xmlNodeList.Count > 0 && this.IsContextMenuTool(toolXml)) ? new EditorContextMenuTool() : new EditorTool());
			editorTool.Type = editorToolType;
			IL_0185:
			foreach (object obj2 in toolXml.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj2;
				string text3;
				switch (text3 = xmlAttribute.Name.ToLowerInvariant())
				{
				case "name":
					editorTool.Name = xmlAttribute.Value;
					continue;
				case "enabled":
				case "isenabled":
					editorTool.Enabled = ToolsFileLoader.ParseBool(xmlAttribute.Value, true);
					continue;
				case "shortcut":
					editorTool.ShortCut = xmlAttribute.Value;
					continue;
				case "showicon":
					editorTool.ShowIcon = ToolsFileLoader.ParseBool(xmlAttribute.Value, true);
					continue;
				case "showtext":
					editorTool.ShowText = ToolsFileLoader.ParseBool(xmlAttribute.Value, true);
					continue;
				case "text":
					editorTool.Text = xmlAttribute.Value;
					continue;
				case "type":
					continue;
				case "separator":
					if (ToolsFileLoader.ParseBool(xmlAttribute.Value, false))
					{
						editorTool.Type = EditorToolType.Separator;
						continue;
					}
					continue;
				case "imageurl":
					editorTool.ImageUrl = xmlAttribute.Value;
					continue;
				case "imageurllarge":
					editorTool.ImageUrlLarge = xmlAttribute.Value;
					continue;
				}
				editorTool.Attributes[xmlAttribute.Name.ToLowerInvariant()] = xmlAttribute.Value;
			}
			return editorTool;
		}

		// Token: 0x0600ACAD RID: 44205 RVA: 0x00251D44 File Offset: 0x0024FF44
		private bool IsContextMenuTool(XmlNode toolXml)
		{
			XmlNode xmlNode = toolXml;
			while (xmlNode.Name == "tool")
			{
				xmlNode = xmlNode.ParentNode;
			}
			return xmlNode.Name == "contextMenu";
		}

		// Token: 0x0600ACAE RID: 44206 RVA: 0x00251D80 File Offset: 0x0024FF80
		private EditorToolStrip LoadToolStrip(XmlNode toolXml, XmlNodeList childTools)
		{
			EditorToolStrip editorToolStrip = new EditorToolStrip();
			foreach (object obj in toolXml.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				string text;
				if ((text = xmlAttribute.Name.ToLowerInvariant()) != null && text == "name")
				{
					editorToolStrip.Name = xmlAttribute.Value;
				}
				else
				{
					editorToolStrip.Attributes[xmlAttribute.Name.ToLowerInvariant()] = xmlAttribute.Value;
				}
			}
			foreach (object obj2 in childTools)
			{
				XmlNode xmlNode = (XmlNode)obj2;
				EditorTool editorTool = (EditorTool)this.LoadTool(xmlNode);
				if (editorTool != null)
				{
					editorToolStrip.Tools.Add(editorTool);
				}
			}
			return editorToolStrip;
		}

		// Token: 0x0600ACAF RID: 44207 RVA: 0x00251E88 File Offset: 0x00250088
		private static bool ParseBool(string value, bool defaultValue)
		{
			bool flag;
			if (!bool.TryParse(value, out flag))
			{
				return defaultValue;
			}
			return flag;
		}

		// Token: 0x0600ACB0 RID: 44208 RVA: 0x00251EA4 File Offset: 0x002500A4
		internal static char ParseSymbol(string value, char defaultValue)
		{
			char c = defaultValue;
			if (value.StartsWith("\\u"))
			{
				value = value.Replace("\\u", "");
				int num;
				if (int.TryParse(value, NumberStyles.AllowHexSpecifier, null, out num))
				{
					c = Convert.ToChar(num);
				}
			}
			else
			{
				if (value.Length > 1)
				{
					value = value.Remove(1);
				}
				char.TryParse(value, out c);
			}
			return c;
		}

		// Token: 0x04002DC2 RID: 11714
		private readonly RadEditor _editor;
	}
}
