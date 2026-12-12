using System;
using System.Collections;
using System.Configuration;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Xml;

namespace System.Web.Configuration
{
	/// <summary>Assists in reading in the <see langword="&lt;browserCaps&gt;" /> section of a configuration file and creating an instance of the <see cref="T:System.Web.HttpBrowserCapabilities" /> class that contains the capabilities information for the client browser.</summary>
	// Token: 0x020006F4 RID: 1780
	public class HttpCapabilitiesSectionHandler : IConfigurationSectionHandler
	{
		/// <summary>Creates an instance of the <see cref="T:System.Web.HttpBrowserCapabilities" /> class that contains the capabilities information for the client browser.</summary>
		/// <param name="parent">The parent configuration node.</param>
		/// <param name="configurationContext">The configuration context of the current configuration file.</param>
		/// <param name="section">The section of the configuration file that contains the information.</param>
		/// <returns>An instance of <see cref="T:System.Web.HttpBrowserCapabilities" /> that contains the capabilities information for the client browser.</returns>
		// Token: 0x060055F1 RID: 22001 RVA: 0x0012D068 File Offset: 0x0012B268
		public object Create(object parent, object configurationContext, XmlNode section)
		{
			if (!HandlerBase.IsServerConfiguration(configurationContext))
			{
				return null;
			}
			HttpCapabilitiesSectionHandler.ParseState parseState = new HttpCapabilitiesSectionHandler.ParseState();
			parseState.SectionName = section.Name;
			parseState.Evaluator = new HttpCapabilitiesDefaultProvider((HttpCapabilitiesDefaultProvider)parent);
			int num = 0;
			if (parent != null)
			{
				num = ((HttpCapabilitiesDefaultProvider)parent).UserAgentCacheKeyLength;
			}
			HandlerBase.GetAndRemovePositiveIntegerAttribute(section, "userAgentCacheKeyLength", ref num);
			if (num == 0)
			{
				num = 64;
			}
			parseState.Evaluator.UserAgentCacheKeyLength = num;
			string text = null;
			if (parent != null)
			{
				text = ((HttpCapabilitiesDefaultProvider)parent).BrowserCapabilitiesProviderType;
			}
			HandlerBase.GetAndRemoveNonEmptyStringAttribute(section, "provider", ref text);
			parseState.Evaluator.BrowserCapabilitiesProviderType = text;
			HandlerBase.CheckForUnrecognizedAttributes(section);
			ArrayList arrayList = HttpCapabilitiesSectionHandler.RuleListFromElement(parseState, section, true);
			if (arrayList.Count > 0)
			{
				parseState.RuleList.Add(new CapabilitiesSection(2, null, null, arrayList));
			}
			if (parseState.FileList.Count > 0)
			{
				parseState.IsExternalFile = true;
				HttpCapabilitiesSectionHandler.ResolveFiles(parseState, configurationContext);
			}
			parseState.Evaluator.AddRuleList(parseState.RuleList);
			return parseState.Evaluator;
		}

		// Token: 0x060055F2 RID: 22002 RVA: 0x0012D160 File Offset: 0x0012B360
		private static CapabilitiesRule RuleFromElement(HttpCapabilitiesSectionHandler.ParseState parseState, XmlNode element)
		{
			int num;
			if (element.Name == "filter")
			{
				num = 2;
			}
			else if (element.Name == "case")
			{
				num = 3;
			}
			else
			{
				if (element.Name == "use")
				{
					HandlerBase.CheckForNonCommentChildNodes(element);
					string text = HandlerBase.RemoveRequiredAttribute(element, "var");
					string text2 = HandlerBase.RemoveAttribute(element, "as");
					HandlerBase.CheckForUnrecognizedAttributes(element);
					if (text2 == null)
					{
						text2 = string.Empty;
					}
					parseState.Evaluator.AddDependency(text);
					return new CapabilitiesUse(text, text2);
				}
				throw new ConfigurationErrorsException(SR.GetString("Unknown_tag_in_caps_config", new object[] { element.Name }), element);
			}
			string text3 = HandlerBase.RemoveAttribute(element, "match");
			string text4 = HandlerBase.RemoveAttribute(element, "with");
			HandlerBase.CheckForUnrecognizedAttributes(element);
			DelayedRegex delayedRegex;
			CapabilitiesPattern capabilitiesPattern;
			if (text3 == null)
			{
				if (text4 != null)
				{
					throw new ConfigurationErrorsException(SR.GetString("Cannot_specify_test_without_match"), element);
				}
				delayedRegex = null;
				capabilitiesPattern = null;
			}
			else
			{
				try
				{
					delayedRegex = new DelayedRegex(text3);
				}
				catch (Exception ex)
				{
					throw new ConfigurationErrorsException(ex.Message, ex, element);
				}
				if (text4 == null)
				{
					capabilitiesPattern = CapabilitiesPattern.Default;
				}
				else
				{
					capabilitiesPattern = new CapabilitiesPattern(text4);
				}
			}
			ArrayList arrayList = HttpCapabilitiesSectionHandler.RuleListFromElement(parseState, element, false);
			return new CapabilitiesSection(num, delayedRegex, capabilitiesPattern, arrayList);
		}

		// Token: 0x060055F3 RID: 22003 RVA: 0x0012D2A8 File Offset: 0x0012B4A8
		private static ArrayList RuleListFromElement(HttpCapabilitiesSectionHandler.ParseState parseState, XmlNode node, bool top)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlNodeType nodeType = xmlNode.NodeType;
				if (nodeType <= XmlNodeType.CDATA)
				{
					if (nodeType == XmlNodeType.Element)
					{
						string name = xmlNode.Name;
						if (!(name == "result"))
						{
							if (!(name == "file"))
							{
								arrayList.Add(HttpCapabilitiesSectionHandler.RuleFromElement(parseState, xmlNode));
							}
							else
							{
								if (parseState.IsExternalFile)
								{
									throw new ConfigurationErrorsException(SR.GetString("File_element_only_valid_in_config"), xmlNode);
								}
								HttpCapabilitiesSectionHandler.ProcessFile(parseState.FileList, xmlNode);
							}
						}
						else
						{
							if (!top)
							{
								throw new ConfigurationErrorsException(SR.GetString("Result_must_be_at_the_top_browser_section"), xmlNode);
							}
							HttpCapabilitiesSectionHandler.ProcessResult(parseState.Evaluator, xmlNode);
						}
						top = false;
						continue;
					}
					if (nodeType - XmlNodeType.Text <= 1)
					{
						top = false;
						HttpCapabilitiesSectionHandler.AppendLines(arrayList, xmlNode.Value, node);
						continue;
					}
				}
				else if (nodeType == XmlNodeType.Comment || nodeType == XmlNodeType.Whitespace)
				{
					continue;
				}
				HandlerBase.ThrowUnrecognizedElement(xmlNode);
			}
			return arrayList;
		}

		// Token: 0x060055F4 RID: 22004 RVA: 0x0012D3D8 File Offset: 0x0012B5D8
		private static void ProcessFile(ArrayList fileList, XmlNode node)
		{
			string text = null;
			XmlNode andRemoveRequiredStringAttribute = HandlerBase.GetAndRemoveRequiredStringAttribute(node, "src", ref text);
			HandlerBase.CheckForUnrecognizedAttributes(node);
			HandlerBase.CheckForNonCommentChildNodes(node);
			fileList.Add(new Pair(text, andRemoveRequiredStringAttribute));
		}

		// Token: 0x060055F5 RID: 22005 RVA: 0x0012D410 File Offset: 0x0012B610
		private static void ProcessResult(HttpCapabilitiesDefaultProvider capabilitiesEvaluator, XmlNode node)
		{
			bool flag = true;
			HandlerBase.GetAndRemoveBooleanAttribute(node, "inherit", ref flag);
			if (!flag)
			{
				capabilitiesEvaluator.ClearParent();
			}
			Type type = null;
			XmlNode xmlNode = HandlerBase.GetAndRemoveTypeAttribute(node, "type", ref type);
			if (xmlNode != null && !type.Equals(capabilitiesEvaluator._resultType))
			{
				HandlerBase.CheckAssignableType(xmlNode, capabilitiesEvaluator._resultType, type);
				capabilitiesEvaluator._resultType = type;
			}
			int num = 0;
			xmlNode = HandlerBase.GetAndRemovePositiveIntegerAttribute(node, "cacheTime", ref num);
			if (xmlNode != null)
			{
				capabilitiesEvaluator.CacheTime = TimeSpan.FromSeconds((double)num);
			}
			HandlerBase.CheckForUnrecognizedAttributes(node);
			HandlerBase.CheckForNonCommentChildNodes(node);
		}

		// Token: 0x060055F6 RID: 22006 RVA: 0x0012D498 File Offset: 0x0012B698
		private static void ResolveFiles(HttpCapabilitiesSectionHandler.ParseState parseState, object configurationContext)
		{
			HttpConfigurationContext httpConfigurationContext = (HttpConfigurationContext)configurationContext;
			string text = null;
			bool flag = false;
			try
			{
				if (httpConfigurationContext.VirtualPath == null)
				{
					flag = true;
					new FileIOPermission(PermissionState.None)
					{
						AllFiles = FileIOPermissionAccess.PathDiscovery
					}.Assert();
				}
				Pair pair = (Pair)parseState.FileList[0];
				XmlNode xmlNode = (XmlNode)pair.Second;
				text = Path.GetDirectoryName(ConfigurationErrorsException.GetFilename(xmlNode));
			}
			finally
			{
				if (flag)
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			foreach (object obj in parseState.FileList)
			{
				Pair pair2 = (Pair)obj;
				string text2 = (string)pair2.First;
				string text3 = Path.Combine(text, text2);
				XmlNode documentElement;
				try
				{
					if (flag)
					{
						InternalSecurityPermissions.FileReadAccess(text3).Assert();
					}
					Exception ex = null;
					try
					{
						HttpConfigurationSystem.AddFileDependency(text3);
					}
					catch (Exception ex2)
					{
						ex = ex2;
					}
					ConfigXmlDocument configXmlDocument = new ConfigXmlDocument();
					try
					{
						configXmlDocument.Load(text3);
						documentElement = configXmlDocument.DocumentElement;
					}
					catch (Exception ex3)
					{
						throw new ConfigurationErrorsException(SR.GetString("Error_loading_XML_file", new object[] { text3, ex3.Message }), ex3, (XmlNode)pair2.Second);
					}
					if (ex != null)
					{
						throw ex;
					}
				}
				finally
				{
					if (flag)
					{
						CodeAccessPermission.RevertAssert();
					}
				}
				if (documentElement.Name != parseState.SectionName)
				{
					throw new ConfigurationErrorsException(SR.GetString("Capability_file_root_element", new object[] { parseState.SectionName }), documentElement);
				}
				HandlerBase.CheckForUnrecognizedAttributes(documentElement);
				ArrayList arrayList = HttpCapabilitiesSectionHandler.RuleListFromElement(parseState, documentElement, true);
				if (arrayList.Count > 0)
				{
					parseState.RuleList.Add(new CapabilitiesSection(2, null, null, arrayList));
				}
			}
		}

		// Token: 0x060055F7 RID: 22007 RVA: 0x0012D6CC File Offset: 0x0012B8CC
		private static void AppendLines(ArrayList setlist, string text, XmlNode node)
		{
			int num = ConfigurationErrorsException.GetLineNumber(node);
			int num2 = 0;
			Match match;
			for (;;)
			{
				if ((match = HttpCapabilitiesSectionHandler.wsRegex.Match(text, num2)).Success)
				{
					num += Util.LineCount(text, num2, match.Index + match.Length);
					num2 = match.Index + match.Length;
				}
				if (num2 == text.Length)
				{
					return;
				}
				if (!(match = HttpCapabilitiesSectionHandler.lineRegex.Match(text, num2)).Success)
				{
					break;
				}
				setlist.Add(new CapabilitiesAssignment(match.Groups["var"].Value, new CapabilitiesPattern(match.Groups["pat"].Value)));
				num += Util.LineCount(text, num2, match.Index + match.Length);
				num2 = match.Index + match.Length;
			}
			match = HttpCapabilitiesSectionHandler.errRegex.Match(text, num2);
			throw new ConfigurationErrorsException(SR.GetString("Problem_reading_caps_config", new object[] { match.ToString() }), ConfigurationErrorsException.GetFilename(node), num);
		}

		// Token: 0x04002DA4 RID: 11684
		private const int _defaultUserAgentCacheKeyLength = 64;

		// Token: 0x04002DA5 RID: 11685
		private static Regex lineRegex = new Regex("\\G(?<var>\\w+)\\s*=\\s*(?:\"(?<pat>[^\"\r\n\\\\]*(?:\\\\.[^\"\r\n\\\\]*)*)\"|(?!\")(?<pat>\\S+))\\s*");

		// Token: 0x04002DA6 RID: 11686
		private static Regex wsRegex = new Regex("\\G\\s*");

		// Token: 0x04002DA7 RID: 11687
		private static Regex errRegex = new Regex("\\G\\S {0,8}");

		// Token: 0x02000A42 RID: 2626
		private class ParseState
		{
			// Token: 0x06006E8A RID: 28298 RVA: 0x00189BCF File Offset: 0x00187DCF
			internal ParseState()
			{
			}

			// Token: 0x04003B05 RID: 15109
			internal string SectionName;

			// Token: 0x04003B06 RID: 15110
			internal HttpCapabilitiesDefaultProvider Evaluator;

			// Token: 0x04003B07 RID: 15111
			internal ArrayList RuleList = new ArrayList();

			// Token: 0x04003B08 RID: 15112
			internal ArrayList FileList = new ArrayList();

			// Token: 0x04003B09 RID: 15113
			internal bool IsExternalFile;
		}
	}
}
