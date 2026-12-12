using System;
using Microsoft.Data.Edm.Values;

namespace Microsoft.Data.Edm.Library.Values
{
	/// <summary>
	/// Represents a value of an EDM property.
	/// </summary>
	// Token: 0x020001D9 RID: 473
	public class EdmPropertyValue : IEdmPropertyValue, IEdmDelayedValue
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Values.EdmPropertyValue" /> class with non-initialized <see cref="P:Microsoft.Data.Edm.Library.Values.EdmPropertyValue.Value" /> property.
		/// This constructor allows setting <see cref="P:Microsoft.Data.Edm.Library.Values.EdmPropertyValue.Value" /> property once after <see cref="T:Microsoft.Data.Edm.Library.Values.EdmPropertyValue" /> has been constructed.
		/// </summary>
		/// <param name="name">Name of the property for which this provides a value.</param>
		// Token: 0x06000B43 RID: 2883 RVA: 0x00020DBF File Offset: 0x0001EFBF
		public EdmPropertyValue(string name)
		{
			EdmUtil.CheckArgumentNull<string>(name, "name");
			this.name = name;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Values.EdmPropertyValue" /> class.
		/// This constructor will not allow changing <see cref="P:Microsoft.Data.Edm.Library.Values.EdmPropertyValue.Value" /> property after the EdmPropertyValue instance has been constructed.
		/// </summary>
		/// <param name="name">Name of the property for which this provides a value.</param>
		/// <param name="value">Value of the property.</param>
		// Token: 0x06000B44 RID: 2884 RVA: 0x00020DDA File Offset: 0x0001EFDA
		public EdmPropertyValue(string name, IEdmValue value)
		{
			EdmUtil.CheckArgumentNull<string>(name, "name");
			EdmUtil.CheckArgumentNull<IEdmValue>(value, "value");
			this.name = name;
			this.value = value;
		}

		/// <summary>
		/// Gets the name of the property for which this provides a value.
		/// </summary>
		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000B45 RID: 2885 RVA: 0x00020E08 File Offset: 0x0001F008
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>
		/// Gets or sets the value of the property.
		/// The value can be initialized only once either using the <see cref="M:Microsoft.Data.Edm.Library.Values.EdmPropertyValue.#ctor(System.String,Microsoft.Data.Edm.Values.IEdmValue)" /> constructor or by assigning value directly to this property.
		/// </summary>
		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000B46 RID: 2886 RVA: 0x00020E10 File Offset: 0x0001F010
		// (set) Token: 0x06000B47 RID: 2887 RVA: 0x00020E18 File Offset: 0x0001F018
		public IEdmValue Value
		{
			get
			{
				return this.value;
			}
			set
			{
				EdmUtil.CheckArgumentNull<IEdmValue>(value, "value");
				if (this.value != null)
				{
					throw new InvalidOperationException(Strings.ValueHasAlreadyBeenSet);
				}
				this.value = value;
			}
		}

		// Token: 0x04000549 RID: 1353
		private readonly string name;

		// Token: 0x0400054A RID: 1354
		private IEdmValue value;
	}
}
