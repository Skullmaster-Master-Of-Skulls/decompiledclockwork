using System;
using System.Collections.Generic;
using System.Reflection;

namespace System.ComponentModel.Design
{
	/// <summary>Provides the base class for types that define a list of items used to create a smart tag panel.</summary>
	// Token: 0x0200019D RID: 413
	public class DesignerActionList
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignerActionList" /> class.</summary>
		/// <param name="component">A component related to the <see cref="T:System.ComponentModel.Design.DesignerActionList" />.</param>
		// Token: 0x06000F32 RID: 3890 RVA: 0x000576CD File Offset: 0x000558CD
		public DesignerActionList(IComponent component)
		{
			this._component = component;
		}

		/// <summary>Gets or sets a value indicating whether the smart tag panel should automatically be displayed when it is created.</summary>
		/// <returns>
		///   <see langword="true" /> if the panel should be shown when the owning component is created; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000F33 RID: 3891 RVA: 0x000576DC File Offset: 0x000558DC
		// (set) Token: 0x06000F34 RID: 3892 RVA: 0x000576E4 File Offset: 0x000558E4
		public virtual bool AutoShow
		{
			get
			{
				return this._autoShow;
			}
			set
			{
				if (this._autoShow != value)
				{
					this._autoShow = value;
				}
			}
		}

		/// <summary>Gets the component related to <see cref="T:System.ComponentModel.Design.DesignerActionList" />.</summary>
		/// <returns>A component related to <see cref="T:System.ComponentModel.Design.DesignerActionList" />.</returns>
		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000F35 RID: 3893 RVA: 0x000576F6 File Offset: 0x000558F6
		public IComponent Component
		{
			get
			{
				return this._component;
			}
		}

		/// <summary>Returns an object that represents a service provided by the component associated with the <see cref="T:System.ComponentModel.Design.DesignerActionList" />.</summary>
		/// <param name="serviceType">A service provided by the <see cref="T:System.ComponentModel.Component" />.</param>
		/// <returns>An <see cref="T:System.Object" /> that represents a service provided by the <see cref="T:System.ComponentModel.Component" />. This value is <see langword="null" /> if the <see cref="T:System.ComponentModel.Component" /> does not provide the specified service.</returns>
		// Token: 0x06000F36 RID: 3894 RVA: 0x000576FE File Offset: 0x000558FE
		public object GetService(Type serviceType)
		{
			if (this._component != null && this._component.Site != null)
			{
				return this._component.Site.GetService(serviceType);
			}
			return null;
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x00057728 File Offset: 0x00055928
		private object GetCustomAttribute(MemberInfo info, Type attributeType)
		{
			object[] customAttributes = info.GetCustomAttributes(attributeType, true);
			if (customAttributes.Length != 0)
			{
				return customAttributes[0];
			}
			return null;
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x00057748 File Offset: 0x00055948
		private void GetMemberDisplayProperties(MemberInfo info, out string displayName, out string description, out string category)
		{
			string text;
			category = (text = "");
			description = (text = text);
			displayName = text;
			DescriptionAttribute descriptionAttribute = this.GetCustomAttribute(info, typeof(DescriptionAttribute)) as DescriptionAttribute;
			if (descriptionAttribute != null)
			{
				description = descriptionAttribute.Description;
			}
			DisplayNameAttribute displayNameAttribute = this.GetCustomAttribute(info, typeof(DisplayNameAttribute)) as DisplayNameAttribute;
			if (displayNameAttribute != null)
			{
				displayName = displayNameAttribute.DisplayName;
			}
			CategoryAttribute categoryAttribute = this.GetCustomAttribute(info, typeof(CategoryAttribute)) as CategoryAttribute;
			if (displayNameAttribute != null)
			{
				category = categoryAttribute.Category;
			}
			if (string.IsNullOrEmpty(displayName))
			{
				displayName = info.Name;
			}
		}

		/// <summary>Returns the collection of <see cref="T:System.ComponentModel.Design.DesignerActionItem" /> objects contained in the list.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.Design.DesignerActionItem" /> array that contains the items in this list.</returns>
		// Token: 0x06000F39 RID: 3897 RVA: 0x000577E0 File Offset: 0x000559E0
		public virtual DesignerActionItemCollection GetSortedActionItems()
		{
			SortedList<string, DesignerActionItem> sortedList = new SortedList<string, DesignerActionItem>();
			IList<MethodInfo> list = Array.AsReadOnly<MethodInfo>(typeof(DesignerActionList).GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod));
			IList<PropertyInfo> list2 = Array.AsReadOnly<PropertyInfo>(typeof(DesignerActionList).GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod));
			MethodInfo[] methods = base.GetType().GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod);
			foreach (MethodInfo methodInfo in methods)
			{
				if (!list.Contains(methodInfo) && methodInfo.GetParameters().Length == 0 && !methodInfo.IsSpecialName)
				{
					string text;
					string text2;
					string text3;
					this.GetMemberDisplayProperties(methodInfo, out text, out text2, out text3);
					sortedList.Add(methodInfo.Name, new DesignerActionMethodItem(this, methodInfo.Name, text, text3, text2));
				}
			}
			PropertyInfo[] properties = base.GetType().GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod);
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (!list2.Contains(propertyInfo))
				{
					string text;
					string text2;
					string text3;
					this.GetMemberDisplayProperties(propertyInfo, out text, out text2, out text3);
					sortedList.Add(text, new DesignerActionPropertyItem(propertyInfo.Name, text, text3, text2));
				}
			}
			DesignerActionItemCollection designerActionItemCollection = new DesignerActionItemCollection();
			foreach (DesignerActionItem designerActionItem in sortedList.Values)
			{
				designerActionItemCollection.Add(designerActionItem);
			}
			return designerActionItemCollection;
		}

		// Token: 0x040008E9 RID: 2281
		private bool _autoShow;

		// Token: 0x040008EA RID: 2282
		private IComponent _component;
	}
}
