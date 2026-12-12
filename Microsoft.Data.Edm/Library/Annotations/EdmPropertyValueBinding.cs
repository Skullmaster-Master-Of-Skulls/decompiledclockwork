using System;
using Microsoft.Data.Edm.Annotations;
using Microsoft.Data.Edm.Expressions;

namespace Microsoft.Data.Edm.Library.Annotations
{
	/// <summary>
	/// Represents a property binding specified as part of an EDM type annotation.
	/// </summary>
	// Token: 0x0200017C RID: 380
	public class EdmPropertyValueBinding : EdmElement, IEdmPropertyValueBinding, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Annotations.EdmPropertyValueBinding" /> class.
		/// </summary>
		/// <param name="boundProperty">Property that is given a value by the annotation.</param>
		/// <param name="value">Expression producing the value of the annotation.</param>
		// Token: 0x0600086C RID: 2156 RVA: 0x00017D99 File Offset: 0x00015F99
		public EdmPropertyValueBinding(IEdmProperty boundProperty, IEdmExpression value)
		{
			EdmUtil.CheckArgumentNull<IEdmProperty>(boundProperty, "boundProperty");
			EdmUtil.CheckArgumentNull<IEdmExpression>(value, "value");
			this.boundProperty = boundProperty;
			this.value = value;
		}

		/// <summary>
		/// Gets the property that is given a value by the annotation.
		/// </summary>
		// Token: 0x17000379 RID: 889
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x00017DC7 File Offset: 0x00015FC7
		public IEdmProperty BoundProperty
		{
			get
			{
				return this.boundProperty;
			}
		}

		/// <summary>
		/// Gets the expression producing the value of the annotation.
		/// </summary>
		// Token: 0x1700037A RID: 890
		// (get) Token: 0x0600086E RID: 2158 RVA: 0x00017DCF File Offset: 0x00015FCF
		public IEdmExpression Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x04000432 RID: 1074
		private readonly IEdmProperty boundProperty;

		// Token: 0x04000433 RID: 1075
		private readonly IEdmExpression value;
	}
}
