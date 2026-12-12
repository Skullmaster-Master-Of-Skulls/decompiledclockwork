using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides a description of the sort operation applied to a data source.</summary>
	// Token: 0x02000586 RID: 1414
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class ListSortDescription
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.ListSortDescription" /> class with the specified property description and direction.</summary>
		/// <param name="property">The <see cref="T:System.ComponentModel.PropertyDescriptor" /> that describes the property by which the data source is sorted.</param>
		/// <param name="direction">One of the <see cref="T:System.ComponentModel.ListSortDescription" /> values.</param>
		// Token: 0x06003421 RID: 13345 RVA: 0x000E4294 File Offset: 0x000E2494
		public ListSortDescription(PropertyDescriptor property, ListSortDirection direction)
		{
			this.property = property;
			this.sortDirection = direction;
		}

		/// <summary>Gets or sets the abstract description of a class property associated with this <see cref="T:System.ComponentModel.ListSortDescription" /></summary>
		/// <returns>The <see cref="T:System.ComponentModel.PropertyDescriptor" /> associated with this <see cref="T:System.ComponentModel.ListSortDescription" />.</returns>
		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x06003422 RID: 13346 RVA: 0x000E42AA File Offset: 0x000E24AA
		// (set) Token: 0x06003423 RID: 13347 RVA: 0x000E42B2 File Offset: 0x000E24B2
		public PropertyDescriptor PropertyDescriptor
		{
			get
			{
				return this.property;
			}
			set
			{
				this.property = value;
			}
		}

		/// <summary>Gets or sets the direction of the sort operation associated with this <see cref="T:System.ComponentModel.ListSortDescription" />.</summary>
		/// <returns>One of the <see cref="T:System.ComponentModel.ListSortDirection" /> values.</returns>
		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x06003424 RID: 13348 RVA: 0x000E42BB File Offset: 0x000E24BB
		// (set) Token: 0x06003425 RID: 13349 RVA: 0x000E42C3 File Offset: 0x000E24C3
		public ListSortDirection SortDirection
		{
			get
			{
				return this.sortDirection;
			}
			set
			{
				this.sortDirection = value;
			}
		}

		// Token: 0x040029C9 RID: 10697
		private PropertyDescriptor property;

		// Token: 0x040029CA RID: 10698
		private ListSortDirection sortDirection;
	}
}
