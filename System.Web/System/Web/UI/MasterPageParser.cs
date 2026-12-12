using System;
using System.Collections;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x020002C5 RID: 709
	internal sealed class MasterPageParser : UserControlParser
	{
		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06001FFD RID: 8189 RVA: 0x00065BC0 File Offset: 0x00063DC0
		internal override Type DefaultBaseType
		{
			get
			{
				return typeof(MasterPage);
			}
		}

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06001FFE RID: 8190 RVA: 0x00054CBE File Offset: 0x00052EBE
		internal override string DefaultDirectiveName
		{
			get
			{
				return "master";
			}
		}

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06001FFF RID: 8191 RVA: 0x00065BCC File Offset: 0x00063DCC
		internal override Type DefaultFileLevelBuilderType
		{
			get
			{
				return typeof(FileLevelMasterPageControlBuilder);
			}
		}

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06002000 RID: 8192 RVA: 0x00065BD8 File Offset: 0x00063DD8
		internal Type MasterPageType
		{
			get
			{
				return this._masterPageType;
			}
		}

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06002001 RID: 8193 RVA: 0x00065BE0 File Offset: 0x00063DE0
		internal CaseInsensitiveStringSet PlaceHolderList
		{
			get
			{
				if (this._placeHolderList == null)
				{
					this._placeHolderList = new CaseInsensitiveStringSet();
				}
				return this._placeHolderList;
			}
		}

		// Token: 0x06002002 RID: 8194 RVA: 0x00006164 File Offset: 0x00004364
		internal override void ApplyBaseType()
		{
		}

		// Token: 0x06002003 RID: 8195 RVA: 0x00065BFB File Offset: 0x00063DFB
		internal override RootBuilder CreateDefaultFileLevelBuilder()
		{
			return new FileLevelMasterPageControlBuilder();
		}

		// Token: 0x06002004 RID: 8196 RVA: 0x00065C04 File Offset: 0x00063E04
		internal override void ProcessDirective(string directiveName, IDictionary directive)
		{
			if (StringUtil.EqualsIgnoreCase(directiveName, "masterType"))
			{
				if (this._masterPageType != null)
				{
					base.ProcessError(SR.GetString("Only_one_directive_allowed", new object[] { directiveName }));
					return;
				}
				this._masterPageType = base.GetDirectiveType(directive, directiveName);
				Util.CheckAssignableType(typeof(MasterPage), this._masterPageType);
				return;
			}
			else
			{
				if (StringUtil.EqualsIgnoreCase(directiveName, "outputcache"))
				{
					base.ProcessError(SR.GetString("Directive_not_allowed", new object[] { directiveName }));
					return;
				}
				base.ProcessDirective(directiveName, directive);
				return;
			}
		}

		// Token: 0x06002005 RID: 8197 RVA: 0x00065C9C File Offset: 0x00063E9C
		internal override bool ProcessMainDirectiveAttribute(string deviceName, string name, string value, IDictionary parseData)
		{
			if (!(name == "masterpagefile"))
			{
				if (!(name == "outputcaching"))
				{
					return base.ProcessMainDirectiveAttribute(deviceName, name, value, parseData);
				}
				base.ProcessError(SR.GetString("Attr_not_supported_in_directive", new object[] { name, this.DefaultDirectiveName }));
				return false;
			}
			else
			{
				if (base.IsExpressionBuilderValue(value))
				{
					return false;
				}
				if (value.Length > 0)
				{
					Type referencedType = base.GetReferencedType(value);
					Util.CheckAssignableType(typeof(MasterPage), referencedType);
				}
				return false;
			}
		}

		// Token: 0x04001AC5 RID: 6853
		internal new const string defaultDirectiveName = "master";

		// Token: 0x04001AC6 RID: 6854
		private Type _masterPageType;

		// Token: 0x04001AC7 RID: 6855
		private CaseInsensitiveStringSet _placeHolderList;
	}
}
