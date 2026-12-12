using System;
using System.Collections;
using System.ComponentModel;

namespace System.Web.UI
{
	/// <summary>Specifies whether the property to which the attribute is applied supports device filtering. This class cannot be inherited.</summary>
	// Token: 0x0200028A RID: 650
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
	public sealed class FilterableAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.FilterableAttribute" /> class.</summary>
		/// <param name="filterable">
		///       <see langword="true" /> to indicate that the property to which the attribute is applied supports device filtering; otherwise, <see langword="false" />.</param>
		// Token: 0x06001E9A RID: 7834 RVA: 0x00061F65 File Offset: 0x00060165
		public FilterableAttribute(bool filterable)
		{
			this._filterable = filterable;
		}

		/// <summary>Gets a value indicating whether the property to which the <see cref="T:System.Web.UI.FilterableAttribute" /> attribute is applied supports device filtering.</summary>
		/// <returns>
		///     <see langword="true" /> to indicate that the property to which the attribute is applied supports device filtering; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06001E9B RID: 7835 RVA: 0x00061F74 File Offset: 0x00060174
		public bool Filterable
		{
			get
			{
				return this._filterable;
			}
		}

		/// <summary>Determines whether the current instance of the <see cref="T:System.Web.UI.FilterableAttribute" /> class is equal to the specified object.</summary>
		/// <param name="obj">The <see cref="T:System.Object" /> to compare with this instance.</param>
		/// <returns>
		///     <see langword="true" /> if the object contained in the <paramref name="obj" /> parameter is equal to the current instance of the <see cref="T:System.Web.UI.FilterableAttribute" /> object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001E9C RID: 7836 RVA: 0x00061F7C File Offset: 0x0006017C
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			FilterableAttribute filterableAttribute = obj as FilterableAttribute;
			return filterableAttribute != null && filterableAttribute.Filterable == this._filterable;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06001E9D RID: 7837 RVA: 0x00061FA9 File Offset: 0x000601A9
		public override int GetHashCode()
		{
			return this._filterable.GetHashCode();
		}

		/// <summary>Determines whether the current instance of the <see cref="T:System.Web.UI.FilterableAttribute" /> class is equal to the <see cref="F:System.Web.UI.FilterableAttribute.Default" /> attribute.</summary>
		/// <returns>
		///     <see langword="true" /> if the current instance of <see cref="T:System.Web.UI.FilterableAttribute" /> is equal to <see cref="F:System.Web.UI.FilterableAttribute.Default" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001E9E RID: 7838 RVA: 0x00061FB6 File Offset: 0x000601B6
		public override bool IsDefaultAttribute()
		{
			return this.Equals(FilterableAttribute.Default);
		}

		/// <summary>Determines whether the specified <see cref="T:System.Object" /> supports device filtering.</summary>
		/// <param name="instance">The <see cref="T:System.Object" /> to test.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Object" /> contained in the <paramref name="instance" /> parameter supports device filtering; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="instance" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001E9F RID: 7839 RVA: 0x00061FC3 File Offset: 0x000601C3
		public static bool IsObjectFilterable(object instance)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			return FilterableAttribute.IsTypeFilterable(instance.GetType());
		}

		/// <summary>Determines whether a property supports device filtering.</summary>
		/// <param name="propertyDescriptor">A <see cref="T:System.ComponentModel.PropertyDescriptor" /> that contains the properties of the property to test.</param>
		/// <returns>
		///     <see langword="true" /> if the property represented by the <see cref="T:System.ComponentModel.PropertyDescriptor" /> object contained in the <paramref name="propertyDescriptor" /> parameter supports device filtering; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001EA0 RID: 7840 RVA: 0x00061FE0 File Offset: 0x000601E0
		public static bool IsPropertyFilterable(PropertyDescriptor propertyDescriptor)
		{
			FilterableAttribute filterableAttribute = (FilterableAttribute)propertyDescriptor.Attributes[typeof(FilterableAttribute)];
			return filterableAttribute == null || filterableAttribute.Filterable;
		}

		/// <summary>Determines whether the specified data type supports device filtering.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> that represents the data type to test.</param>
		/// <returns>
		///     <see langword="true" /> if the data type contained in the <paramref name="type" /> parameter supports device filtering; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="type" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001EA1 RID: 7841 RVA: 0x00062014 File Offset: 0x00060214
		public static bool IsTypeFilterable(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			object obj = FilterableAttribute._filterableTypes[type];
			if (obj != null)
			{
				return (bool)obj;
			}
			AttributeCollection attributes = TypeDescriptor.GetAttributes(type);
			FilterableAttribute filterableAttribute = (FilterableAttribute)attributes[typeof(FilterableAttribute)];
			obj = filterableAttribute != null && filterableAttribute.Filterable;
			FilterableAttribute._filterableTypes[type] = obj;
			return (bool)obj;
		}

		/// <summary>Represents a predefined <see cref="T:System.Web.UI.FilterableAttribute" /> object that indicates that a property supports device filtering. This field is read-only.</summary>
		// Token: 0x0400199F RID: 6559
		public static readonly FilterableAttribute Yes = new FilterableAttribute(true);

		/// <summary>Represents a predefined <see cref="T:System.Web.UI.FilterableAttribute" /> object that indicates that a property does not support device filtering. This field is read-only.</summary>
		// Token: 0x040019A0 RID: 6560
		public static readonly FilterableAttribute No = new FilterableAttribute(false);

		/// <summary>Represents a predefined <see cref="T:System.Web.UI.FilterableAttribute" /> object with default property settings. This field is read-only.</summary>
		// Token: 0x040019A1 RID: 6561
		public static readonly FilterableAttribute Default = FilterableAttribute.Yes;

		// Token: 0x040019A2 RID: 6562
		private bool _filterable;

		// Token: 0x040019A3 RID: 6563
		private static Hashtable _filterableTypes = Hashtable.Synchronized(new Hashtable());
	}
}
