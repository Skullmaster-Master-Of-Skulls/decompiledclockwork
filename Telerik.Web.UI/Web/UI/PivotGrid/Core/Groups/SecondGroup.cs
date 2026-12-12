using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Telerik.Web.UI.PivotGrid.Core.Groups
{
	/// <summary>
	/// Used for <see cref="P:Telerik.Web.UI.PivotGrid.Core.IGroup.Name" /> values of <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroup" />s that are grouping by <see cref="T:System.DateTime" />.
	/// The <see cref="T:Telerik.Web.UI.PivotGrid.Core.Groups.SecondGroup" /> contains the items with <see cref="T:System.DateTime" /> values with the same <see cref="P:Telerik.Web.UI.PivotGrid.Core.Groups.SecondGroup.Second" />.
	/// </summary>
	// Token: 0x020006CD RID: 1741
	public struct SecondGroup : IComparable, IComparable<SecondGroup>, IEquatable<SecondGroup>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.PivotGrid.Core.Groups.SecondGroup" /> struct.
		/// </summary>
		/// <param name="second">The second which this SecondGroup will represents.</param>
		// Token: 0x06003E7C RID: 15996 RVA: 0x000C7BC3 File Offset: 0x000C5DC3
		public SecondGroup(int second)
		{
			this = default(SecondGroup);
			this.Second = second;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.PivotGrid.Core.Groups.SecondGroup" /> struct.
		/// </summary>
		/// <param name="second">The second which this SecondGroup will represents.</param>
		/// <param name="culture">The culture.</param>
		// Token: 0x06003E7D RID: 15997 RVA: 0x000C7BD3 File Offset: 0x000C5DD3
		public SecondGroup(int second, CultureInfo culture)
		{
			this = new SecondGroup(second);
			this.culture = culture;
		}

		/// <summary>
		/// Gets the Second this <see cref="T:Telerik.Web.UI.PivotGrid.Core.Groups.SecondGroup" /> represents.
		/// </summary>
		// Token: 0x17001470 RID: 5232
		// (get) Token: 0x06003E7E RID: 15998 RVA: 0x000C7BE3 File Offset: 0x000C5DE3
		// (set) Token: 0x06003E7F RID: 15999 RVA: 0x000C7BEB File Offset: 0x000C5DEB
		public int Second { get; set; }

		/// <inheritdoc />
		// Token: 0x06003E80 RID: 16000 RVA: 0x000C7BF4 File Offset: 0x000C5DF4
		public override string ToString()
		{
			CultureInfo cultureInfo = this.culture ?? CultureInfo.InvariantCulture;
			return this.Second.ToString(cultureInfo.NumberFormat);
		}

		/// <inheritdoc />
		// Token: 0x06003E81 RID: 16001 RVA: 0x000C7C25 File Offset: 0x000C5E25
		public override int GetHashCode()
		{
			return this.Second;
		}

		/// <inheritdoc />
		// Token: 0x06003E82 RID: 16002 RVA: 0x000C7C2D File Offset: 0x000C5E2D
		[SuppressMessage("Microsoft.Usage", "CA2231:OverloadOperatorEqualsOnOverridingValueTypeEquals", Justification = "Design choice.")]
		public override bool Equals(object obj)
		{
			return obj is SecondGroup && this.Equals((SecondGroup)obj);
		}

		/// <inheritdoc />
		// Token: 0x06003E83 RID: 16003 RVA: 0x000C7C45 File Offset: 0x000C5E45
		public bool Equals(SecondGroup other)
		{
			return this.Second == other.Second;
		}

		/// <inheritdoc />
		// Token: 0x06003E84 RID: 16004 RVA: 0x000C7C56 File Offset: 0x000C5E56
		public int CompareTo(object obj)
		{
			if (obj is SecondGroup)
			{
				return this.CompareTo((SecondGroup)obj);
			}
			throw new ArgumentException("Can not compare.", "obj");
		}

		/// <inheritdoc />
		// Token: 0x06003E85 RID: 16005 RVA: 0x000C7C7C File Offset: 0x000C5E7C
		public int CompareTo(SecondGroup other)
		{
			return this.Second.CompareTo(other.Second);
		}

		/// <summary>
		/// Determines whether one specified <see cref="T:Telerik.Web.UI.PivotGrid.Core.Groups.SecondGroup" /> is less than another specified <see cref="T:Telerik.Web.UI.PivotGrid.Core.Groups.SecondGroup" />.
		/// </summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>true if <paramref name="left" /> is less than <paramref name="right" />; otherwise, false.</returns>
		// Token: 0x06003E86 RID: 16006 RVA: 0x000C7C9E File Offset: 0x000C5E9E
		public static bool operator <(SecondGroup left, SecondGroup right)
		{
			return left.CompareTo(right) < 0;
		}

		/// <summary>
		/// Determines whether one specified <see cref="T:Telerik.Web.UI.PivotGrid.Core.Groups.SecondGroup" /> is greater than another specified <see cref="T:Telerik.Web.UI.PivotGrid.Core.Groups.SecondGroup" />.
		/// </summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>true if <paramref name="left" /> is greater than <paramref name="right" />; otherwise, false.</returns>
		// Token: 0x06003E87 RID: 16007 RVA: 0x000C7CAB File Offset: 0x000C5EAB
		public static bool operator >(SecondGroup left, SecondGroup right)
		{
			return left.CompareTo(right) > 0;
		}

		/// <summary>
		/// Determines whether one specified <see cref="T:Telerik.Web.UI.PivotGrid.Core.Groups.SecondGroup" /> is less than or equal to another specified <see cref="T:Telerik.Web.UI.PivotGrid.Core.Groups.SecondGroup" />.
		/// </summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>true if <paramref name="left" /> is less than or equal to <paramref name="right" />; otherwise, false.</returns>
		// Token: 0x06003E88 RID: 16008 RVA: 0x000C7CB8 File Offset: 0x000C5EB8
		public static bool operator <=(SecondGroup left, SecondGroup right)
		{
			return left.CompareTo(right) <= 0;
		}

		/// <summary>
		/// Determines whether one specified <see cref="T:Telerik.Web.UI.PivotGrid.Core.Groups.SecondGroup" /> is greater than or equal to another specified <see cref="T:Telerik.Web.UI.PivotGrid.Core.Groups.SecondGroup" />.
		/// </summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>true if <paramref name="left" /> is greater than or equal to <paramref name="right" />; otherwise, false.</returns>
		// Token: 0x06003E89 RID: 16009 RVA: 0x000C7CC8 File Offset: 0x000C5EC8
		public static bool operator >=(SecondGroup left, SecondGroup right)
		{
			return left.CompareTo(right) >= 0;
		}

		/// <summary>
		/// Determines whether two specified instances of <see cref="T:Telerik.Web.UI.PivotGrid.Core.Groups.SecondGroup" /> are equal.
		/// </summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>true if <paramref name="left" /> and <paramref name="right" /> represent the same Second group; otherwise, false.</returns>
		// Token: 0x06003E8A RID: 16010 RVA: 0x000C7CD8 File Offset: 0x000C5ED8
		public static bool operator ==(SecondGroup left, SecondGroup right)
		{
			return left.Equals(right);
		}

		/// <summary>
		/// Determines whether two specified instances of <see cref="T:Telerik.Web.UI.PivotGrid.Core.Groups.SecondGroup" /> are not equal.
		/// </summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>true if <paramref name="left" /> and <paramref name="right" /> do not represent the same second group; otherwise, false.</returns>
		// Token: 0x06003E8B RID: 16011 RVA: 0x000C7CE2 File Offset: 0x000C5EE2
		public static bool operator !=(SecondGroup left, SecondGroup right)
		{
			return !left.Equals(right);
		}

		// Token: 0x040010A6 RID: 4262
		private readonly CultureInfo culture;
	}
}
