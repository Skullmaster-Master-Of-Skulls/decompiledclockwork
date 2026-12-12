using System;
using System.Collections;

namespace System.Web.UI
{
	/// <summary>Supports the page parser in defining the behavior for how content is parsed.</summary>
	// Token: 0x020002F5 RID: 757
	public class RootBuilder : TemplateBuilder
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.RootBuilder" /> class. </summary>
		// Token: 0x06002311 RID: 8977 RVA: 0x00054F43 File Offset: 0x00053143
		public RootBuilder()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.RootBuilder" /> class with the specified template parser.</summary>
		/// <param name="parser">The object to use to parse files.</param>
		// Token: 0x06002312 RID: 8978 RVA: 0x00054F43 File Offset: 0x00053143
		public RootBuilder(TemplateParser parser)
		{
		}

		/// <summary>Gets a collection of the objects to persist that were built by the root builder.</summary>
		/// <returns>A <see cref="T:System.Collections.Hashtable" /> object that contains the objects that were built by the root builder.</returns>
		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x06002313 RID: 8979 RVA: 0x00072194 File Offset: 0x00070394
		public IDictionary BuiltObjects
		{
			get
			{
				if (this._builtObjects == null)
				{
					this._builtObjects = new Hashtable(RootBuilder.ReferenceKeyComparer.Default);
				}
				return this._builtObjects;
			}
		}

		/// <summary>Provides a way to modify the <see cref="T:System.CodeDom.CodeCompileUnit" /> object after code generation is finished.</summary>
		// Token: 0x06002314 RID: 8980 RVA: 0x00006164 File Offset: 0x00004364
		protected internal virtual void OnCodeGenerationComplete()
		{
		}

		// Token: 0x06002315 RID: 8981 RVA: 0x000721B4 File Offset: 0x000703B4
		internal void SetTypeMapper(MainTagNameToTypeMapper typeMapper)
		{
			this._typeMapper = typeMapper;
		}

		/// <summary>Returns the control type of any parsed child controls.</summary>
		/// <param name="tagName">The tag name of the child control.</param>
		/// <param name="attribs">The <see cref="T:System.Collections.IDictionary" /> object that holds all the specified tag attributes.</param>
		/// <returns>The type of the child control.</returns>
		// Token: 0x06002316 RID: 8982 RVA: 0x000721C0 File Offset: 0x000703C0
		public override Type GetChildControlType(string tagName, IDictionary attribs)
		{
			return this._typeMapper.GetControlType(tagName, attribs, true);
		}

		// Token: 0x06002317 RID: 8983 RVA: 0x000721DD File Offset: 0x000703DD
		internal override void PrepareNoCompilePageSupport()
		{
			base.PrepareNoCompilePageSupport();
			this._typeMapper = null;
		}

		// Token: 0x04001C99 RID: 7321
		private MainTagNameToTypeMapper _typeMapper;

		// Token: 0x04001C9A RID: 7322
		private IDictionary _builtObjects;

		// Token: 0x02000983 RID: 2435
		private class ReferenceKeyComparer : IComparer, IEqualityComparer
		{
			// Token: 0x06006A3B RID: 27195 RVA: 0x0017B630 File Offset: 0x00179830
			bool IEqualityComparer.Equals(object x, object y)
			{
				return x == y;
			}

			// Token: 0x06006A3C RID: 27196 RVA: 0x0017B636 File Offset: 0x00179836
			int IEqualityComparer.GetHashCode(object obj)
			{
				return obj.GetHashCode();
			}

			// Token: 0x06006A3D RID: 27197 RVA: 0x0017B63E File Offset: 0x0017983E
			int IComparer.Compare(object x, object y)
			{
				if (x == y)
				{
					return 0;
				}
				if (x == null)
				{
					return -1;
				}
				return 1;
			}

			// Token: 0x040038B3 RID: 14515
			internal static readonly RootBuilder.ReferenceKeyComparer Default = new RootBuilder.ReferenceKeyComparer();
		}
	}
}
