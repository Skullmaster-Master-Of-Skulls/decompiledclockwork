using System;

namespace System.ComponentModel
{
	/// <summary>Specifies the filter string and filter type to use for a toolbox item.</summary>
	// Token: 0x020005AE RID: 1454
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
	[Serializable]
	public sealed class ToolboxItemFilterAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.ToolboxItemFilterAttribute" /> class using the specified filter string.</summary>
		/// <param name="filterString">The filter string for the toolbox item.</param>
		// Token: 0x06003619 RID: 13849 RVA: 0x000EBE77 File Offset: 0x000EA077
		public ToolboxItemFilterAttribute(string filterString)
			: this(filterString, ToolboxItemFilterType.Allow)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.ToolboxItemFilterAttribute" /> class using the specified filter string and type.</summary>
		/// <param name="filterString">The filter string for the toolbox item.</param>
		/// <param name="filterType">A <see cref="T:System.ComponentModel.ToolboxItemFilterType" /> indicating the type of the filter.</param>
		// Token: 0x0600361A RID: 13850 RVA: 0x000EBE81 File Offset: 0x000EA081
		public ToolboxItemFilterAttribute(string filterString, ToolboxItemFilterType filterType)
		{
			if (filterString == null)
			{
				filterString = string.Empty;
			}
			this.filterString = filterString;
			this.filterType = filterType;
		}

		/// <summary>Gets the filter string for the toolbox item.</summary>
		/// <returns>The filter string for the toolbox item.</returns>
		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x0600361B RID: 13851 RVA: 0x000EBEA1 File Offset: 0x000EA0A1
		public string FilterString
		{
			get
			{
				return this.filterString;
			}
		}

		/// <summary>Gets the type of the filter.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.ToolboxItemFilterType" /> that indicates the type of the filter.</returns>
		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x0600361C RID: 13852 RVA: 0x000EBEA9 File Offset: 0x000EA0A9
		public ToolboxItemFilterType FilterType
		{
			get
			{
				return this.filterType;
			}
		}

		/// <summary>Gets the type ID for the attribute.</summary>
		/// <returns>The type ID for this attribute. All <see cref="T:System.ComponentModel.ToolboxItemFilterAttribute" /> objects with the same filter string return the same type ID.</returns>
		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x0600361D RID: 13853 RVA: 0x000EBEB1 File Offset: 0x000EA0B1
		public override object TypeId
		{
			get
			{
				if (this.typeId == null)
				{
					this.typeId = base.GetType().FullName + this.filterString;
				}
				return this.typeId;
			}
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> to compare with this instance or a null reference (<see langword="Nothing" /> in Visual Basic).</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> equals the type and value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600361E RID: 13854 RVA: 0x000EBEE0 File Offset: 0x000EA0E0
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ToolboxItemFilterAttribute toolboxItemFilterAttribute = obj as ToolboxItemFilterAttribute;
			return toolboxItemFilterAttribute != null && toolboxItemFilterAttribute.FilterType.Equals(this.FilterType) && toolboxItemFilterAttribute.FilterString.Equals(this.FilterString);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x0600361F RID: 13855 RVA: 0x000EBF31 File Offset: 0x000EA131
		public override int GetHashCode()
		{
			return this.filterString.GetHashCode();
		}

		/// <summary>Indicates whether the specified object has a matching filter string.</summary>
		/// <param name="obj">The object to test for a matching filter string.</param>
		/// <returns>
		///   <see langword="true" /> if the specified object has a matching filter string; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003620 RID: 13856 RVA: 0x000EBF40 File Offset: 0x000EA140
		public override bool Match(object obj)
		{
			ToolboxItemFilterAttribute toolboxItemFilterAttribute = obj as ToolboxItemFilterAttribute;
			return toolboxItemFilterAttribute != null && toolboxItemFilterAttribute.FilterString.Equals(this.FilterString);
		}

		/// <summary>Returns a string that represents the current object.</summary>
		/// <returns>A string that represents the current object.</returns>
		// Token: 0x06003621 RID: 13857 RVA: 0x000EBF6F File Offset: 0x000EA16F
		public override string ToString()
		{
			return this.filterString + "," + Enum.GetName(typeof(ToolboxItemFilterType), this.filterType);
		}

		// Token: 0x04002A7D RID: 10877
		private ToolboxItemFilterType filterType;

		// Token: 0x04002A7E RID: 10878
		private string filterString;

		// Token: 0x04002A7F RID: 10879
		private string typeId;
	}
}
