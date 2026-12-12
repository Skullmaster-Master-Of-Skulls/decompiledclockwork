using System;

namespace System.ComponentModel
{
	/// <summary>Specifies that a list can be used as a data source. A visual designer should use this attribute to determine whether to display a particular list in a data-binding picker. This class cannot be inherited.</summary>
	// Token: 0x02000582 RID: 1410
	[AttributeUsage(AttributeTargets.All)]
	public sealed class ListBindableAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.ListBindableAttribute" /> class using a value to indicate whether the list is bindable.</summary>
		/// <param name="listBindable">
		///   <see langword="true" /> if the list is bindable; otherwise, <see langword="false" />.</param>
		// Token: 0x0600340E RID: 13326 RVA: 0x000E417A File Offset: 0x000E237A
		public ListBindableAttribute(bool listBindable)
		{
			this.listBindable = listBindable;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.ListBindableAttribute" /> class using <see cref="T:System.ComponentModel.BindableSupport" /> to indicate whether the list is bindable.</summary>
		/// <param name="flags">A <see cref="T:System.ComponentModel.BindableSupport" /> that indicates whether the list is bindable.</param>
		// Token: 0x0600340F RID: 13327 RVA: 0x000E4189 File Offset: 0x000E2389
		public ListBindableAttribute(BindableSupport flags)
		{
			this.listBindable = flags > BindableSupport.No;
			this.isDefault = flags == BindableSupport.Default;
		}

		/// <summary>Gets whether the list is bindable.</summary>
		/// <returns>
		///   <see langword="true" /> if the list is bindable; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x06003410 RID: 13328 RVA: 0x000E41A5 File Offset: 0x000E23A5
		public bool ListBindable
		{
			get
			{
				return this.listBindable;
			}
		}

		/// <summary>Returns whether the object passed is equal to this <see cref="T:System.ComponentModel.ListBindableAttribute" />.</summary>
		/// <param name="obj">The object to test equality with.</param>
		/// <returns>
		///   <see langword="true" /> if the object passed is equal to this <see cref="T:System.ComponentModel.ListBindableAttribute" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003411 RID: 13329 RVA: 0x000E41B0 File Offset: 0x000E23B0
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ListBindableAttribute listBindableAttribute = obj as ListBindableAttribute;
			return listBindableAttribute != null && listBindableAttribute.ListBindable == this.listBindable;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A hash code for the current <see cref="T:System.ComponentModel.ListBindableAttribute" />.</returns>
		// Token: 0x06003412 RID: 13330 RVA: 0x000E41DD File Offset: 0x000E23DD
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>Returns whether <see cref="P:System.ComponentModel.ListBindableAttribute.ListBindable" /> is set to the default value.</summary>
		/// <returns>
		///   <see langword="true" /> if <see cref="P:System.ComponentModel.ListBindableAttribute.ListBindable" /> is set to the default value; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003413 RID: 13331 RVA: 0x000E41E5 File Offset: 0x000E23E5
		public override bool IsDefaultAttribute()
		{
			return this.Equals(ListBindableAttribute.Default) || this.isDefault;
		}

		/// <summary>Specifies that the list is bindable. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x040029B7 RID: 10679
		public static readonly ListBindableAttribute Yes = new ListBindableAttribute(true);

		/// <summary>Specifies that the list is not bindable. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x040029B8 RID: 10680
		public static readonly ListBindableAttribute No = new ListBindableAttribute(false);

		/// <summary>Represents the default value for <see cref="T:System.ComponentModel.ListBindableAttribute" />.</summary>
		// Token: 0x040029B9 RID: 10681
		public static readonly ListBindableAttribute Default = ListBindableAttribute.Yes;

		// Token: 0x040029BA RID: 10682
		private bool listBindable;

		// Token: 0x040029BB RID: 10683
		private bool isDefault;
	}
}
