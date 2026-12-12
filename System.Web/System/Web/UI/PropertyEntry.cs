using System;
using System.Reflection;

namespace System.Web.UI
{
	/// <summary>Acts as the base class for all property entry classes.</summary>
	// Token: 0x020002F2 RID: 754
	public abstract class PropertyEntry
	{
		// Token: 0x060022F2 RID: 8946 RVA: 0x000030B5 File Offset: 0x000012B5
		internal PropertyEntry()
		{
		}

		/// <summary>Gets or sets the value pertaining to the filter portion of an expression.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the value of the filter on an expression.</returns>
		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x060022F3 RID: 8947 RVA: 0x00071D6B File Offset: 0x0006FF6B
		// (set) Token: 0x060022F4 RID: 8948 RVA: 0x00071D73 File Offset: 0x0006FF73
		public string Filter
		{
			get
			{
				return this._filter;
			}
			set
			{
				this._filter = value;
			}
		}

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x060022F5 RID: 8949 RVA: 0x00071D7C File Offset: 0x0006FF7C
		// (set) Token: 0x060022F6 RID: 8950 RVA: 0x00071D84 File Offset: 0x0006FF84
		internal int Order
		{
			get
			{
				return this._order;
			}
			set
			{
				this._order = value;
			}
		}

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x060022F7 RID: 8951 RVA: 0x00071D8D File Offset: 0x0006FF8D
		// (set) Token: 0x060022F8 RID: 8952 RVA: 0x00071D95 File Offset: 0x0006FF95
		internal int Index
		{
			get
			{
				return this._index;
			}
			set
			{
				this._index = value;
			}
		}

		/// <summary>Gets or sets an object containing attributes of the property the expression applies to.</summary>
		/// <returns>A <see cref="T:System.Reflection.PropertyInfo" /> containing the attributes of the property.</returns>
		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x060022F9 RID: 8953 RVA: 0x00071D9E File Offset: 0x0006FF9E
		// (set) Token: 0x060022FA RID: 8954 RVA: 0x00071DA6 File Offset: 0x0006FFA6
		public PropertyInfo PropertyInfo
		{
			get
			{
				return this._propertyInfo;
			}
			set
			{
				this._propertyInfo = value;
			}
		}

		/// <summary>Gets or sets the property name that the expression applies to.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the property name.</returns>
		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x060022FB RID: 8955 RVA: 0x00071DAF File Offset: 0x0006FFAF
		// (set) Token: 0x060022FC RID: 8956 RVA: 0x00071DB7 File Offset: 0x0006FFB7
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		/// <summary>Gets or sets the type of the entry.</summary>
		/// <returns>The <see cref="T:System.Type" /> of the entry.</returns>
		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x060022FD RID: 8957 RVA: 0x00071DC0 File Offset: 0x0006FFC0
		// (set) Token: 0x060022FE RID: 8958 RVA: 0x00071DC8 File Offset: 0x0006FFC8
		public Type Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		/// <summary>Gets the type of the class that declares this member.</summary>
		/// <returns>The <see cref="T:System.Type" /> that declares this member.</returns>
		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x060022FF RID: 8959 RVA: 0x00071DD1 File Offset: 0x0006FFD1
		public Type DeclaringType
		{
			get
			{
				if (this._propertyInfo == null)
				{
					return null;
				}
				return this._propertyInfo.DeclaringType;
			}
		}

		// Token: 0x04001C8E RID: 7310
		private string _filter;

		// Token: 0x04001C8F RID: 7311
		private PropertyInfo _propertyInfo;

		// Token: 0x04001C90 RID: 7312
		private string _name;

		// Token: 0x04001C91 RID: 7313
		private Type _type;

		// Token: 0x04001C92 RID: 7314
		private int _index;

		// Token: 0x04001C93 RID: 7315
		private int _order;
	}
}
