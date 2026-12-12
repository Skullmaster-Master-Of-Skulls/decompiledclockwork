using System;
using System.Collections;

namespace System.Web.UI
{
	/// <summary>Defines the metadata attribute that Web server controls and their members use to indicate whether their rendering can be affected by themes and control skins. This class cannot be inherited.</summary>
	// Token: 0x02000318 RID: 792
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
	public sealed class ThemeableAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ThemeableAttribute" /> class, using the specified Boolean value to determine whether the attribute represents a type or member that is affected by themes and control skins.</summary>
		/// <param name="themeable">
		///       <see langword="true" /> to initialize the <see cref="T:System.Web.UI.ThemeableAttribute" /> to represent a type or member that can be affected by themes; otherwise, <see langword="false" />.</param>
		// Token: 0x060024FB RID: 9467 RVA: 0x0007A28C File Offset: 0x0007848C
		public ThemeableAttribute(bool themeable)
		{
			this._themeable = themeable;
		}

		/// <summary>Gets a value indicating whether the current control or member of a control can be affected by themes and control skins defined for the Web application.</summary>
		/// <returns>
		///     <see langword="true" /> if the current type or member can be affected by themes; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x060024FC RID: 9468 RVA: 0x0007A29B File Offset: 0x0007849B
		public bool Themeable
		{
			get
			{
				return this._themeable;
			}
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An <see langword="object" /> to compare with this instance, or <see langword="null" />.</param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="obj" /> is the same instance as the current instance, or if the instances are different, but the attribute values are equivalent; otherwise, <see langword="false" />.</returns>
		// Token: 0x060024FD RID: 9469 RVA: 0x0007A2A4 File Offset: 0x000784A4
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ThemeableAttribute themeableAttribute = obj as ThemeableAttribute;
			return themeableAttribute != null && themeableAttribute.Themeable == this._themeable;
		}

		/// <summary>Serves as a hash function for the <see cref="T:System.Web.UI.ThemeableAttribute" /> type. </summary>
		/// <returns>A hash code for the current <see cref="T:System.Web.UI.ThemeableAttribute" />.</returns>
		// Token: 0x060024FE RID: 9470 RVA: 0x0007A2D1 File Offset: 0x000784D1
		public override int GetHashCode()
		{
			return this._themeable.GetHashCode();
		}

		/// <summary>Gets a value indicating whether the current instance is equivalent to a <see cref="F:System.Web.UI.ThemeableAttribute.Default" /> instance of the <see cref="T:System.Web.UI.ThemeableAttribute" /> class.</summary>
		/// <returns>
		///     <see langword="true" /> if the current instance is equivalent to a <see cref="F:System.Web.UI.ThemeableAttribute.Default" /> instance of the class; otherwise, <see langword="false" />.</returns>
		// Token: 0x060024FF RID: 9471 RVA: 0x0007A2DE File Offset: 0x000784DE
		public override bool IsDefaultAttribute()
		{
			return this.Equals(ThemeableAttribute.Default);
		}

		/// <summary>Returns a value indicating whether the object passed to the method supports themes. </summary>
		/// <param name="instance">The object to test for themes support.</param>
		/// <returns>
		///     <see langword="true" /> if the object supports themes and control skins; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="instance" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06002500 RID: 9472 RVA: 0x0007A2EB File Offset: 0x000784EB
		public static bool IsObjectThemeable(object instance)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			return ThemeableAttribute.IsTypeThemeable(instance.GetType());
		}

		/// <summary>Returns a value indicating whether the <see cref="T:System.Type" /> passed to the method supports themes.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> to test for themes support.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Type" /> supports themes and control skins; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="type" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06002501 RID: 9473 RVA: 0x0007A308 File Offset: 0x00078508
		public static bool IsTypeThemeable(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			object obj = ThemeableAttribute._themeableTypes[type];
			if (obj != null)
			{
				return (bool)obj;
			}
			ThemeableAttribute themeableAttribute = Attribute.GetCustomAttribute(type, typeof(ThemeableAttribute)) as ThemeableAttribute;
			obj = themeableAttribute != null && themeableAttribute.Themeable;
			ThemeableAttribute._themeableTypes[type] = obj;
			return (bool)obj;
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.ThemeableAttribute" /> instance used to decorate a type or member that is affected by themes and control skins.</summary>
		// Token: 0x04001D5C RID: 7516
		public static readonly ThemeableAttribute Yes = new ThemeableAttribute(true);

		/// <summary>Gets a <see cref="T:System.Web.UI.ThemeableAttribute" /> instance used to decorate a type or member that is not affected by themes and control skins.</summary>
		// Token: 0x04001D5D RID: 7517
		public static readonly ThemeableAttribute No = new ThemeableAttribute(false);

		/// <summary>Gets a <see cref="T:System.Web.UI.ThemeableAttribute" /> instance that represents the application-defined default value of the attribute.</summary>
		// Token: 0x04001D5E RID: 7518
		public static readonly ThemeableAttribute Default = ThemeableAttribute.Yes;

		// Token: 0x04001D5F RID: 7519
		private bool _themeable;

		// Token: 0x04001D60 RID: 7520
		private static Hashtable _themeableTypes = Hashtable.Synchronized(new Hashtable());
	}
}
