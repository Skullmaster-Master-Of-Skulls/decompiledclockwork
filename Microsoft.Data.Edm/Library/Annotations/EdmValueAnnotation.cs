using System;
using Microsoft.Data.Edm.Annotations;
using Microsoft.Data.Edm.Expressions;

namespace Microsoft.Data.Edm.Library.Annotations
{
	/// <summary>
	/// Represents an EDM value annotation.
	/// </summary>
	// Token: 0x0200017F RID: 383
	public class EdmValueAnnotation : EdmVocabularyAnnotation, IEdmValueAnnotation, IEdmVocabularyAnnotation, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Annotations.EdmValueAnnotation" /> class.
		/// </summary>
		/// <param name="target">Element the annotation applies to.</param>
		/// <param name="term">Term bound by the annotation.</param>
		/// <param name="value">Expression producing the value of the annotation.</param>
		// Token: 0x06000877 RID: 2167 RVA: 0x00017E6A File Offset: 0x0001606A
		public EdmValueAnnotation(IEdmVocabularyAnnotatable target, IEdmTerm term, IEdmExpression value)
			: this(target, term, null, value)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Annotations.EdmValueAnnotation" /> class.
		/// </summary>
		/// <param name="target">Element the annotation applies to.</param>
		/// <param name="term">Term bound by the annotation.</param>
		/// <param name="qualifier">Qualifier used to discriminate between multiple bindings of the same property or type.</param>
		/// <param name="value">Expression producing the value of the annotation.</param>
		// Token: 0x06000878 RID: 2168 RVA: 0x00017E76 File Offset: 0x00016076
		public EdmValueAnnotation(IEdmVocabularyAnnotatable target, IEdmTerm term, string qualifier, IEdmExpression value)
			: base(target, term, qualifier)
		{
			EdmUtil.CheckArgumentNull<IEdmExpression>(value, "value");
			this.value = value;
		}

		/// <summary>
		/// Gets the expression producing the value of the annotation.
		/// </summary>
		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x00017E96 File Offset: 0x00016096
		public IEdmExpression Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x04000438 RID: 1080
		private readonly IEdmExpression value;
	}
}
