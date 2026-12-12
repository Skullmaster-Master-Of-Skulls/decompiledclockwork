using System;
using System.Collections;
using System.Reflection;

namespace System.Web.UI
{
	// Token: 0x02000258 RID: 600
	internal sealed class CollectionBuilder : ControlBuilder
	{
		// Token: 0x06001BA1 RID: 7073 RVA: 0x00057080 File Offset: 0x00055280
		internal CollectionBuilder(bool ignoreUnknownContent)
		{
			this._ignoreUnknownContent = ignoreUnknownContent;
		}

		// Token: 0x06001BA2 RID: 7074 RVA: 0x00057090 File Offset: 0x00055290
		public override void Init(TemplateParser parser, ControlBuilder parentBuilder, Type type, string tagName, string ID, IDictionary attribs)
		{
			base.Init(parser, parentBuilder, type, tagName, ID, attribs);
			PropertyInfo propertyInfo = TargetFrameworkUtil.GetProperty(parentBuilder.ControlType, tagName, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, null, false);
			base.SetControlType(propertyInfo.PropertyType);
			BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public;
			propertyInfo = TargetFrameworkUtil.GetProperty(base.ControlType, "Item", bindingFlags, null, new Type[] { typeof(int) }, false);
			if (propertyInfo == null)
			{
				propertyInfo = TargetFrameworkUtil.GetProperty(base.ControlType, "Item", bindingFlags, null, null, false);
			}
			if (propertyInfo != null)
			{
				this._itemType = propertyInfo.PropertyType;
			}
		}

		// Token: 0x06001BA3 RID: 7075 RVA: 0x00004335 File Offset: 0x00002535
		public override object BuildObject()
		{
			return this;
		}

		// Token: 0x06001BA4 RID: 7076 RVA: 0x00057128 File Offset: 0x00055328
		public override Type GetChildControlType(string tagName, IDictionary attribs)
		{
			Type type = base.Parser.MapStringToType(tagName, attribs);
			if (!(this._itemType != null) || this._itemType.IsAssignableFrom(type))
			{
				return type;
			}
			if (this._ignoreUnknownContent)
			{
				return null;
			}
			string text = string.Empty;
			if (base.ControlType != null)
			{
				text = base.ControlType.FullName;
			}
			else
			{
				text = base.TagName;
			}
			string text2 = "Invalid_collection_item_type";
			object[] array = new string[]
			{
				text,
				this._itemType.FullName,
				tagName,
				type.FullName
			};
			throw new HttpException(SR.GetString(text2, array));
		}

		// Token: 0x06001BA5 RID: 7077 RVA: 0x000571CA File Offset: 0x000553CA
		public override void AppendLiteralString(string s)
		{
			if (this._ignoreUnknownContent)
			{
				return;
			}
			if (!Util.IsWhiteSpaceString(s))
			{
				throw new HttpException(SR.GetString("Literal_content_not_allowed", new object[]
				{
					base.ControlType.FullName,
					s.Trim()
				}));
			}
		}

		// Token: 0x040018C9 RID: 6345
		private Type _itemType;

		// Token: 0x040018CA RID: 6346
		private bool _ignoreUnknownContent;
	}
}
