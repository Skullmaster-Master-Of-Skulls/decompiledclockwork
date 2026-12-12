using System;
using System.Collections;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Used by the ASP.NET <see cref="T:System.Web.UI.TemplateParser" /> class to parse server-side <see langword="&lt;object&gt;" /> tags. This class can not be inherited.</summary>
	// Token: 0x020002CC RID: 716
	public sealed class ObjectTagBuilder : ControlBuilder
	{
		/// <summary>Initializes the object tag builder when the page is parsed.</summary>
		/// <param name="parser">The <see cref="T:System.Web.UI.TemplateParser" /> responsible for parsing the control.</param>
		/// <param name="parentBuilder">The <see cref="T:System.Web.UI.ControlBuilder" /> responsible for building the control.</param>
		/// <param name="type">The <see cref="T:System.Type" /> assigned to the control that the builder will create.</param>
		/// <param name="tagName">The name of the tag to be built. This allows the builder to support multiple tag types.</param>
		/// <param name="id">The <see cref="P:System.Web.UI.Control.ID" /> assigned to the control.</param>
		/// <param name="attribs">The <see cref="T:System.Collections.IDictionary" /> that holds all the specified tag attributes.</param>
		/// <exception cref="T:System.Web.HttpException">The <paramref name="id" /> parameter is <see langword="null" />.- or -The object tag scope is invalid.- or -The <see langword="classid" /> or <see langword="progid" /> attributes are not included or are invalid.</exception>
		// Token: 0x0600204C RID: 8268 RVA: 0x00067A48 File Offset: 0x00065C48
		public override void Init(TemplateParser parser, ControlBuilder parentBuilder, Type type, string tagName, string id, IDictionary attribs)
		{
			if (id == null)
			{
				throw new HttpException(SR.GetString("Object_tag_must_have_id"));
			}
			base.ID = id;
			string text = (string)attribs["scope"];
			if (text == null)
			{
				this._scope = ObjectTagScope.Default;
			}
			else if (StringUtil.EqualsIgnoreCase(text, "page"))
			{
				this._scope = ObjectTagScope.Page;
			}
			else if (StringUtil.EqualsIgnoreCase(text, "session"))
			{
				this._scope = ObjectTagScope.Session;
			}
			else if (StringUtil.EqualsIgnoreCase(text, "application"))
			{
				this._scope = ObjectTagScope.Application;
			}
			else
			{
				if (!StringUtil.EqualsIgnoreCase(text, "appinstance"))
				{
					throw new HttpException(SR.GetString("Invalid_scope", new object[] { text }));
				}
				this._scope = ObjectTagScope.AppInstance;
			}
			Util.GetAndRemoveBooleanAttribute(attribs, "latebinding", ref this._fLateBinding);
			string text2 = (string)attribs["class"];
			if (text2 != null)
			{
				this._type = parser.GetType(text2);
			}
			if (this._type == null)
			{
				text2 = (string)attribs["classid"];
				if (text2 != null)
				{
					Guid guid = new Guid(text2);
					this._type = Type.GetTypeFromCLSID(guid);
					if (this._type == null)
					{
						throw new HttpException(SR.GetString("Invalid_clsid", new object[] { text2 }));
					}
					if (this._fLateBinding || Util.IsLateBoundComClassicType(this._type))
					{
						this._lateBound = true;
						this._clsid = text2;
					}
					else
					{
						parser.AddTypeDependency(this._type);
					}
				}
			}
			if (this._type == null)
			{
				text2 = (string)attribs["progid"];
				if (text2 != null)
				{
					this._type = Type.GetTypeFromProgID(text2);
					if (this._type == null)
					{
						throw new HttpException(SR.GetString("Invalid_progid", new object[] { text2 }));
					}
					if (this._fLateBinding || Util.IsLateBoundComClassicType(this._type))
					{
						this._lateBound = true;
						this._progid = text2;
					}
					else
					{
						parser.AddTypeDependency(this._type);
					}
				}
			}
			if (this._type == null)
			{
				throw new HttpException(SR.GetString("Object_tag_must_have_class_classid_or_progid"));
			}
		}

		/// <summary>Adds builders to the <see cref="T:System.Web.UI.ObjectTagBuilder" /> object for any child controls that belong to the container control.</summary>
		/// <param name="subBuilder">The <see cref="T:System.Web.UI.ControlBuilder" /> assigned to the child control.</param>
		// Token: 0x0600204D RID: 8269 RVA: 0x00006164 File Offset: 0x00004364
		public override void AppendSubBuilder(ControlBuilder subBuilder)
		{
		}

		/// <summary>Adds content, such as text or HTML, to a control.</summary>
		/// <param name="s">The content to add to the control.</param>
		// Token: 0x0600204E RID: 8270 RVA: 0x00006164 File Offset: 0x00004364
		public override void AppendLiteralString(string s)
		{
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x0600204F RID: 8271 RVA: 0x00067C6F File Offset: 0x00065E6F
		internal ObjectTagScope Scope
		{
			get
			{
				return this._scope;
			}
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06002050 RID: 8272 RVA: 0x00067C77 File Offset: 0x00065E77
		internal Type ObjectType
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06002051 RID: 8273 RVA: 0x00067C7F File Offset: 0x00065E7F
		internal bool LateBound
		{
			get
			{
				return this._lateBound;
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06002052 RID: 8274 RVA: 0x00067C87 File Offset: 0x00065E87
		internal Type DeclaredType
		{
			get
			{
				if (!this._lateBound)
				{
					return this.ObjectType;
				}
				return typeof(object);
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06002053 RID: 8275 RVA: 0x00067CA2 File Offset: 0x00065EA2
		internal string Progid
		{
			get
			{
				return this._progid;
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06002054 RID: 8276 RVA: 0x00067CAA File Offset: 0x00065EAA
		internal string Clsid
		{
			get
			{
				return this._clsid;
			}
		}

		// Token: 0x04001B09 RID: 6921
		private ObjectTagScope _scope;

		// Token: 0x04001B0A RID: 6922
		private Type _type;

		// Token: 0x04001B0B RID: 6923
		private bool _lateBound;

		// Token: 0x04001B0C RID: 6924
		private string _progid;

		// Token: 0x04001B0D RID: 6925
		private string _clsid;

		// Token: 0x04001B0E RID: 6926
		private bool _fLateBinding;
	}
}
