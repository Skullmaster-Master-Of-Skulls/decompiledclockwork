using System;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Contains information about a single data-binding expression in an ASP.NET server control, which allows rapid-application development (RAD) designers, such as Microsoft Visual Studio, to create data-binding expressions at design time. This class cannot be inherited.</summary>
	// Token: 0x0200026E RID: 622
	public sealed class DataBinding
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.DataBinding" /> class.</summary>
		/// <param name="propertyName">The property to bind data to. </param>
		/// <param name="propertyType">The .NET Framework type of the property to bind data to. </param>
		/// <param name="expression">The data-binding expression to be evaluated. </param>
		// Token: 0x06001D9E RID: 7582 RVA: 0x0006030F File Offset: 0x0005E50F
		public DataBinding(string propertyName, Type propertyType, string expression)
		{
			this.propertyName = propertyName;
			this.propertyType = propertyType;
			this.expression = expression;
		}

		/// <summary>Gets or sets the data-binding expression to be evaluated.</summary>
		/// <returns>The data-binding expression to be evaluated.</returns>
		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06001D9F RID: 7583 RVA: 0x0006032C File Offset: 0x0005E52C
		// (set) Token: 0x06001DA0 RID: 7584 RVA: 0x00060334 File Offset: 0x0005E534
		public string Expression
		{
			get
			{
				return this.expression;
			}
			set
			{
				this.expression = value;
			}
		}

		/// <summary>Gets the name of the ASP.NET server control property to bind data to.</summary>
		/// <returns>The property to bind data to.</returns>
		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06001DA1 RID: 7585 RVA: 0x0006033D File Offset: 0x0005E53D
		public string PropertyName
		{
			get
			{
				return this.propertyName;
			}
		}

		/// <summary>Gets the .NET Framework type of the data-bound ASP.NET server control property.</summary>
		/// <returns>The .NET Framework type of the data-bound property.</returns>
		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x06001DA2 RID: 7586 RVA: 0x00060345 File Offset: 0x0005E545
		public Type PropertyType
		{
			get
			{
				return this.propertyType;
			}
		}

		/// <summary>Retrieves the hash code for an instance of the <see cref="T:System.Web.UI.DataBinding" /> object.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06001DA3 RID: 7587 RVA: 0x0006034D File Offset: 0x0005E54D
		public override int GetHashCode()
		{
			return this.propertyName.ToLower(CultureInfo.InvariantCulture).GetHashCode();
		}

		/// <summary>Determines whether the specified object is the same instance of the <see cref="T:System.Web.UI.DataBinding" /> class as the current object.</summary>
		/// <param name="obj">The object to compare against the current <see cref="T:System.Web.UI.DataBinding" />. </param>
		/// <returns>
		///     <see langword="true" /> if the data-binding property names match; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001DA4 RID: 7588 RVA: 0x00060364 File Offset: 0x0005E564
		public override bool Equals(object obj)
		{
			if (obj != null && obj is DataBinding)
			{
				DataBinding dataBinding = (DataBinding)obj;
				return StringUtil.EqualsIgnoreCase(this.propertyName, dataBinding.PropertyName);
			}
			return false;
		}

		// Token: 0x0400195E RID: 6494
		private string propertyName;

		// Token: 0x0400195F RID: 6495
		private Type propertyType;

		// Token: 0x04001960 RID: 6496
		private string expression;
	}
}
