using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.Adapters;
using System.Xml;

namespace System.Web.Configuration
{
	// Token: 0x020006A8 RID: 1704
	internal class BrowserDefinition
	{
		// Token: 0x0600529D RID: 21149 RVA: 0x0012292C File Offset: 0x00120B2C
		internal static string MakeValidTypeNameFromString(string s)
		{
			if (s == null)
			{
				return s;
			}
			s = s.ToLower(CultureInfo.InvariantCulture);
			StringBuilder stringBuilder = new StringBuilder();
			int i = 0;
			while (i < s.Length)
			{
				if (i != 0)
				{
					goto IL_0064;
				}
				if (char.IsDigit(s[0]))
				{
					stringBuilder.Append("N");
					goto IL_0064;
				}
				if (!char.IsLetter(s[0]))
				{
					goto IL_0064;
				}
				stringBuilder.Append(s.Substring(0, 1).ToUpper(CultureInfo.InvariantCulture));
				IL_0096:
				i++;
				continue;
				IL_0064:
				if (char.IsLetterOrDigit(s[i]) || s[i] == '_')
				{
					stringBuilder.Append(s[i]);
					goto IL_0096;
				}
				stringBuilder.Append('A');
				goto IL_0096;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600529E RID: 21150 RVA: 0x001229E5 File Offset: 0x00120BE5
		internal BrowserDefinition(XmlNode node)
			: this(node, false)
		{
		}

		// Token: 0x0600529F RID: 21151 RVA: 0x001229F0 File Offset: 0x00120BF0
		internal BrowserDefinition(XmlNode node, bool isDefaultBrowser)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			this._capabilities = new NameValueCollection();
			this._idHeaderChecks = new ArrayList();
			this._idCapabilityChecks = new ArrayList();
			this._captureHeaderChecks = new ArrayList();
			this._captureCapabilityChecks = new ArrayList();
			this._adapters = new AdapterDictionary();
			this._browsers = new BrowserDefinitionCollection();
			this._gateways = new BrowserDefinitionCollection();
			this._refBrowsers = new BrowserDefinitionCollection();
			this._refGateways = new BrowserDefinitionCollection();
			this._node = node;
			this._isDefaultBrowser = isDefaultBrowser;
			string text = null;
			HandlerBase.GetAndRemoveNonEmptyStringAttribute(node, "id", ref this._id);
			HandlerBase.GetAndRemoveNonEmptyStringAttribute(node, "refID", ref text);
			if (text != null && this._id != null)
			{
				throw new ConfigurationErrorsException(SR.GetString("Browser_mutually_exclusive_attributes", new object[] { "id", "refID" }), node);
			}
			if (this._id != null)
			{
				if (!CodeGenerator.IsValidLanguageIndependentIdentifier(this._id))
				{
					throw new ConfigurationErrorsException(SR.GetString("Browser_InvalidID", new object[] { "id", this._id }), node);
				}
			}
			else if (text == null)
			{
				if (this is GatewayDefinition)
				{
					throw new ConfigurationErrorsException(SR.GetString("Browser_attributes_required", new object[] { "gateway", "refID", "id" }), node);
				}
				throw new ConfigurationErrorsException(SR.GetString("Browser_attributes_required", new object[] { "browser", "refID", "id" }), node);
			}
			else
			{
				if (!CodeGenerator.IsValidLanguageIndependentIdentifier(text))
				{
					throw new ConfigurationErrorsException(SR.GetString("Browser_InvalidID", new object[] { "refID", text }), node);
				}
				this._parentID = text;
				this._isRefID = true;
				this._id = text;
				if (this is GatewayDefinition)
				{
					this._name = "refgatewayid$";
				}
				else
				{
					this._name = "refbrowserid$";
				}
				string text2 = null;
				HandlerBase.GetAndRemoveNonEmptyStringAttribute(node, "parentID", ref text2);
				if (text2 != null && text2.Length != 0)
				{
					throw new ConfigurationErrorsException(SR.GetString("Browser_mutually_exclusive_attributes", new object[] { "parentID", "refID" }), node);
				}
			}
			this._name = BrowserDefinition.MakeValidTypeNameFromString(this._id + this._name);
			if (!this._isRefID)
			{
				if (!"Default".Equals(this._id))
				{
					HandlerBase.GetAndRemoveNonEmptyStringAttribute(node, "parentID", ref this._parentID);
				}
				else
				{
					HandlerBase.GetAndRemoveNonEmptyStringAttribute(node, "parentID", ref this._parentID);
					if (this._parentID != null)
					{
						throw new ConfigurationErrorsException(SR.GetString("Browser_parentID_applied_to_default"), node);
					}
				}
			}
			this._parentName = BrowserDefinition.MakeValidTypeNameFromString(this._parentID);
			if (this._id.IndexOf(" ", StringComparison.Ordinal) != -1)
			{
				throw new ConfigurationErrorsException(SR.GetString("Space_attribute", new object[] { "id " + this._id }), node);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					string name = xmlNode.Name;
					if (!(name == "identification"))
					{
						if (!(name == "capture"))
						{
							if (!(name == "capabilities"))
							{
								if (!(name == "controlAdapters"))
								{
									if (!(name == "sampleHeaders"))
									{
										throw new ConfigurationErrorsException(SR.GetString("Browser_invalid_element", new object[] { xmlNode.Name }), node);
									}
								}
								else
								{
									this.ProcessControlAdaptersNode(xmlNode);
								}
							}
							else
							{
								this.ProcessCapabilitiesNode(xmlNode);
							}
						}
						else
						{
							this.ProcessCaptureNode(xmlNode, BrowserCapsElementType.Capture);
						}
					}
					else
					{
						if (this._isRefID)
						{
							throw new ConfigurationErrorsException(SR.GetString("Browser_refid_prohibits_identification"), node);
						}
						this.ProcessIdentificationNode(xmlNode, BrowserCapsElementType.Identification);
					}
				}
			}
		}

		// Token: 0x17001775 RID: 6005
		// (get) Token: 0x060052A0 RID: 21152 RVA: 0x00122DFC File Offset: 0x00120FFC
		public bool IsDefaultBrowser
		{
			get
			{
				return this._isDefaultBrowser;
			}
		}

		// Token: 0x17001776 RID: 6006
		// (get) Token: 0x060052A1 RID: 21153 RVA: 0x00122E04 File Offset: 0x00121004
		public BrowserDefinitionCollection Browsers
		{
			get
			{
				return this._browsers;
			}
		}

		// Token: 0x17001777 RID: 6007
		// (get) Token: 0x060052A2 RID: 21154 RVA: 0x00122E0C File Offset: 0x0012100C
		public BrowserDefinitionCollection RefBrowsers
		{
			get
			{
				return this._refBrowsers;
			}
		}

		// Token: 0x17001778 RID: 6008
		// (get) Token: 0x060052A3 RID: 21155 RVA: 0x00122E14 File Offset: 0x00121014
		public BrowserDefinitionCollection RefGateways
		{
			get
			{
				return this._refGateways;
			}
		}

		// Token: 0x17001779 RID: 6009
		// (get) Token: 0x060052A4 RID: 21156 RVA: 0x00122E1C File Offset: 0x0012101C
		public BrowserDefinitionCollection Gateways
		{
			get
			{
				return this._gateways;
			}
		}

		// Token: 0x1700177A RID: 6010
		// (get) Token: 0x060052A5 RID: 21157 RVA: 0x00122E24 File Offset: 0x00121024
		public string ID
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x1700177B RID: 6011
		// (get) Token: 0x060052A6 RID: 21158 RVA: 0x00122E2C File Offset: 0x0012102C
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x1700177C RID: 6012
		// (get) Token: 0x060052A7 RID: 21159 RVA: 0x00122E34 File Offset: 0x00121034
		public string ParentName
		{
			get
			{
				return this._parentName;
			}
		}

		// Token: 0x1700177D RID: 6013
		// (get) Token: 0x060052A8 RID: 21160 RVA: 0x00122E3C File Offset: 0x0012103C
		// (set) Token: 0x060052A9 RID: 21161 RVA: 0x00122E44 File Offset: 0x00121044
		internal bool IsDeviceNode
		{
			get
			{
				return this._isDeviceNode;
			}
			set
			{
				this._isDeviceNode = value;
			}
		}

		// Token: 0x1700177E RID: 6014
		// (get) Token: 0x060052AA RID: 21162 RVA: 0x00122E4D File Offset: 0x0012104D
		// (set) Token: 0x060052AB RID: 21163 RVA: 0x00122E55 File Offset: 0x00121055
		internal int Depth
		{
			get
			{
				return this._depth;
			}
			set
			{
				this._depth = value;
			}
		}

		// Token: 0x1700177F RID: 6015
		// (get) Token: 0x060052AC RID: 21164 RVA: 0x00122E5E File Offset: 0x0012105E
		public string ParentID
		{
			get
			{
				return this._parentID;
			}
		}

		// Token: 0x17001780 RID: 6016
		// (get) Token: 0x060052AD RID: 21165 RVA: 0x00122E66 File Offset: 0x00121066
		internal bool IsRefID
		{
			get
			{
				return this._isRefID;
			}
		}

		// Token: 0x17001781 RID: 6017
		// (get) Token: 0x060052AE RID: 21166 RVA: 0x00122E6E File Offset: 0x0012106E
		public NameValueCollection Capabilities
		{
			get
			{
				return this._capabilities;
			}
		}

		// Token: 0x17001782 RID: 6018
		// (get) Token: 0x060052AF RID: 21167 RVA: 0x00122E76 File Offset: 0x00121076
		public ArrayList IdHeaderChecks
		{
			get
			{
				return this._idHeaderChecks;
			}
		}

		// Token: 0x17001783 RID: 6019
		// (get) Token: 0x060052B0 RID: 21168 RVA: 0x00122E7E File Offset: 0x0012107E
		public ArrayList CaptureHeaderChecks
		{
			get
			{
				return this._captureHeaderChecks;
			}
		}

		// Token: 0x17001784 RID: 6020
		// (get) Token: 0x060052B1 RID: 21169 RVA: 0x00122E86 File Offset: 0x00121086
		public ArrayList IdCapabilityChecks
		{
			get
			{
				return this._idCapabilityChecks;
			}
		}

		// Token: 0x17001785 RID: 6021
		// (get) Token: 0x060052B2 RID: 21170 RVA: 0x00122E8E File Offset: 0x0012108E
		public ArrayList CaptureCapabilityChecks
		{
			get
			{
				return this._captureCapabilityChecks;
			}
		}

		// Token: 0x17001786 RID: 6022
		// (get) Token: 0x060052B3 RID: 21171 RVA: 0x00122E96 File Offset: 0x00121096
		public AdapterDictionary Adapters
		{
			get
			{
				return this._adapters;
			}
		}

		// Token: 0x17001787 RID: 6023
		// (get) Token: 0x060052B4 RID: 21172 RVA: 0x00122E9E File Offset: 0x0012109E
		internal XmlNode XmlNode
		{
			get
			{
				return this._node;
			}
		}

		// Token: 0x17001788 RID: 6024
		// (get) Token: 0x060052B5 RID: 21173 RVA: 0x00122EA6 File Offset: 0x001210A6
		public string HtmlTextWriterString
		{
			get
			{
				return this._htmlTextWriterString;
			}
		}

		// Token: 0x060052B6 RID: 21174 RVA: 0x00122EB0 File Offset: 0x001210B0
		private void DisallowNonMatchAttribute(XmlNode node)
		{
			string text = null;
			HandlerBase.GetAndRemoveStringAttribute(node, "nonMatch", ref text);
			if (text != null)
			{
				throw new ConfigurationErrorsException(SR.GetString("Browser_mutually_exclusive_attributes", new object[] { "match", "nonMatch" }), node);
			}
		}

		// Token: 0x060052B7 RID: 21175 RVA: 0x00122EF7 File Offset: 0x001210F7
		private void HandleMissingMatchAndNonMatchError(XmlNode node)
		{
			throw new ConfigurationErrorsException(SR.GetString("Missing_required_attributes", new object[] { "match", "nonMatch", node.Name }), node);
		}

		// Token: 0x060052B8 RID: 21176 RVA: 0x00122F28 File Offset: 0x00121128
		internal void ProcessIdentificationNode(XmlNode node, BrowserCapsElementType elementType)
		{
			string text = null;
			string text2 = null;
			bool flag = true;
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				text = string.Empty;
				bool flag2 = false;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					string name = xmlNode.Name;
					if (!(name == "userAgent"))
					{
						if (!(name == "header"))
						{
							if (!(name == "capability"))
							{
								throw new ConfigurationErrorsException(SR.GetString("Config_invalid_element", new object[] { xmlNode.ToString() }), xmlNode);
							}
							flag = false;
							HandlerBase.GetAndRemoveRequiredNonEmptyStringAttribute(xmlNode, "name", ref text2);
							HandlerBase.GetAndRemoveNonEmptyStringAttribute(xmlNode, "match", ref text);
							if (string.IsNullOrEmpty(text))
							{
								HandlerBase.GetAndRemoveNonEmptyStringAttribute(xmlNode, "nonMatch", ref text);
								if (string.IsNullOrEmpty(text))
								{
									this.HandleMissingMatchAndNonMatchError(xmlNode);
								}
								flag2 = true;
							}
							this._idCapabilityChecks.Add(new CheckPair(text2, text, flag2));
							if (!flag2)
							{
								this.DisallowNonMatchAttribute(xmlNode);
							}
						}
						else
						{
							flag = false;
							HandlerBase.GetAndRemoveRequiredNonEmptyStringAttribute(xmlNode, "name", ref text2);
							HandlerBase.GetAndRemoveNonEmptyStringAttribute(xmlNode, "match", ref text);
							if (string.IsNullOrEmpty(text))
							{
								HandlerBase.GetAndRemoveNonEmptyStringAttribute(xmlNode, "nonMatch", ref text);
								if (string.IsNullOrEmpty(text))
								{
									this.HandleMissingMatchAndNonMatchError(xmlNode);
								}
								flag2 = true;
							}
							this._idHeaderChecks.Add(new CheckPair(text2, text, flag2));
							if (!flag2)
							{
								this.DisallowNonMatchAttribute(xmlNode);
							}
						}
					}
					else
					{
						flag = false;
						HandlerBase.GetAndRemoveNonEmptyStringAttribute(xmlNode, "match", ref text);
						if (string.IsNullOrEmpty(text))
						{
							HandlerBase.GetAndRemoveNonEmptyStringAttribute(xmlNode, "nonMatch", ref text);
							if (string.IsNullOrEmpty(text))
							{
								this.HandleMissingMatchAndNonMatchError(xmlNode);
							}
							flag2 = true;
						}
						this._idHeaderChecks.Add(new CheckPair("User-Agent", text, flag2));
						if (!flag2)
						{
							this.DisallowNonMatchAttribute(xmlNode);
						}
					}
				}
			}
			if (flag)
			{
				throw new ConfigurationErrorsException(SR.GetString("Browser_empty_identification"), node);
			}
		}

		// Token: 0x060052B9 RID: 21177 RVA: 0x00123160 File Offset: 0x00121360
		internal void ProcessCaptureNode(XmlNode node, BrowserCapsElementType elementType)
		{
			string text = null;
			string text2 = null;
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					string name = xmlNode.Name;
					if (!(name == "userAgent"))
					{
						if (!(name == "header"))
						{
							if (!(name == "capability"))
							{
								throw new ConfigurationErrorsException(SR.GetString("Config_invalid_element", new object[] { xmlNode.ToString() }), xmlNode);
							}
							HandlerBase.GetAndRemoveRequiredNonEmptyStringAttribute(xmlNode, "name", ref text2);
							HandlerBase.GetAndRemoveRequiredNonEmptyStringAttribute(xmlNode, "match", ref text);
							this._captureCapabilityChecks.Add(new CheckPair(text2, text));
						}
						else
						{
							HandlerBase.GetAndRemoveRequiredNonEmptyStringAttribute(xmlNode, "name", ref text2);
							HandlerBase.GetAndRemoveRequiredNonEmptyStringAttribute(xmlNode, "match", ref text);
							this._captureHeaderChecks.Add(new CheckPair(text2, text));
						}
					}
					else
					{
						HandlerBase.GetAndRemoveRequiredNonEmptyStringAttribute(xmlNode, "match", ref text);
						this._captureHeaderChecks.Add(new CheckPair("User-Agent", text));
					}
				}
			}
		}

		// Token: 0x060052BA RID: 21178 RVA: 0x001232BC File Offset: 0x001214BC
		internal void ProcessCapabilitiesNode(XmlNode node)
		{
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					if (xmlNode.Name != "capability")
					{
						throw new ConfigurationErrorsException(SR.GetString("Config_base_unrecognized_element"), xmlNode);
					}
					string text = null;
					string text2 = null;
					HandlerBase.GetAndRemoveRequiredNonEmptyStringAttribute(xmlNode, "name", ref text);
					HandlerBase.GetAndRemoveRequiredStringAttribute(xmlNode, "value", ref text2);
					this._capabilities[text] = text2;
				}
			}
		}

		// Token: 0x060052BB RID: 21179 RVA: 0x0012336C File Offset: 0x0012156C
		internal void ProcessControlAdaptersNode(XmlNode node)
		{
			HandlerBase.GetAndRemoveStringAttribute(node, "markupTextWriterType", ref this._htmlTextWriterString);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					if (xmlNode.Name != "adapter")
					{
						throw new ConfigurationErrorsException(SR.GetString("Config_base_unrecognized_element"), xmlNode);
					}
					XmlAttributeCollection attributes = xmlNode.Attributes;
					string text = null;
					string text2 = null;
					HandlerBase.GetAndRemoveRequiredNonEmptyStringAttribute(xmlNode, "controlType", ref text);
					HandlerBase.GetAndRemoveRequiredStringAttribute(xmlNode, "adapterType", ref text2);
					Type type = BrowserDefinition.CheckType(text, typeof(Control), xmlNode);
					text = type.AssemblyQualifiedName;
					if (!string.IsNullOrEmpty(text2))
					{
						BrowserDefinition.CheckType(text2, typeof(ControlAdapter), xmlNode);
					}
					this._adapters[text] = text2;
				}
			}
		}

		// Token: 0x060052BC RID: 21180 RVA: 0x00123478 File Offset: 0x00121678
		private static Type CheckType(string typeName, Type baseType, XmlNode child)
		{
			Type type = ConfigUtil.GetType(typeName, child, true);
			if (!baseType.IsAssignableFrom(type))
			{
				throw new ConfigurationErrorsException(SR.GetString("Type_doesnt_inherit_from_type", new object[] { typeName, baseType.FullName }), child);
			}
			if (!HttpRuntime.IsTypeAllowedInConfig(type))
			{
				throw new ConfigurationErrorsException(SR.GetString("Type_from_untrusted_assembly", new object[] { typeName }), child);
			}
			return type;
		}

		// Token: 0x060052BD RID: 21181 RVA: 0x001234E0 File Offset: 0x001216E0
		internal void MergeWithDefinition(BrowserDefinition definition)
		{
			foreach (object obj in definition.Capabilities.Keys)
			{
				string text = (string)obj;
				this._capabilities[text] = definition.Capabilities[text];
			}
			foreach (object obj2 in definition.Adapters.Keys)
			{
				string text2 = (string)obj2;
				this._adapters[text2] = definition.Adapters[text2];
			}
			this._htmlTextWriterString = definition.HtmlTextWriterString;
		}

		// Token: 0x04002B56 RID: 11094
		private ArrayList _idHeaderChecks;

		// Token: 0x04002B57 RID: 11095
		private ArrayList _idCapabilityChecks;

		// Token: 0x04002B58 RID: 11096
		private ArrayList _captureHeaderChecks;

		// Token: 0x04002B59 RID: 11097
		private ArrayList _captureCapabilityChecks;

		// Token: 0x04002B5A RID: 11098
		private AdapterDictionary _adapters;

		// Token: 0x04002B5B RID: 11099
		private string _id;

		// Token: 0x04002B5C RID: 11100
		private string _parentID;

		// Token: 0x04002B5D RID: 11101
		private string _name;

		// Token: 0x04002B5E RID: 11102
		private string _parentName;

		// Token: 0x04002B5F RID: 11103
		private NameValueCollection _capabilities;

		// Token: 0x04002B60 RID: 11104
		private BrowserDefinitionCollection _browsers;

		// Token: 0x04002B61 RID: 11105
		private BrowserDefinitionCollection _gateways;

		// Token: 0x04002B62 RID: 11106
		private BrowserDefinitionCollection _refBrowsers;

		// Token: 0x04002B63 RID: 11107
		private BrowserDefinitionCollection _refGateways;

		// Token: 0x04002B64 RID: 11108
		private XmlNode _node;

		// Token: 0x04002B65 RID: 11109
		private bool _isRefID;

		// Token: 0x04002B66 RID: 11110
		private bool _isDeviceNode;

		// Token: 0x04002B67 RID: 11111
		private bool _isDefaultBrowser;

		// Token: 0x04002B68 RID: 11112
		private string _htmlTextWriterString;

		// Token: 0x04002B69 RID: 11113
		private int _depth;
	}
}
