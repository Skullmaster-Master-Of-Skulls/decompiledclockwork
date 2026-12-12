using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// The semantic representation of a segment in a path.
	/// </summary>
	// Token: 0x02000048 RID: 72
	public abstract class ODataPathSegment : ODataAnnotatable
	{
		/// <summary>
		/// Creates a new Segment and copies values from another Segment.
		/// </summary>
		/// <param name="other">Segment to copy values from.</param>
		// Token: 0x060001D2 RID: 466 RVA: 0x00007877 File Offset: 0x00005A77
		internal ODataPathSegment(ODataPathSegment other)
		{
			this.CopyValuesFrom(other);
		}

		/// <summary>
		/// Creates a new Segment.
		/// </summary>
		// Token: 0x060001D3 RID: 467 RVA: 0x00007886 File Offset: 0x00005A86
		protected ODataPathSegment()
		{
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.IEdmType" /> of this <see cref="T:Microsoft.Data.OData.Query.SemanticAst.ODataPathSegment" />.
		/// </summary>
		/// <remarks>This property can be null. Not all segments have a Type, such as a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.BatchSegment" />.</remarks>
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001D4 RID: 468
		public abstract IEdmType EdmType { get; }

		/// <summary>Returns the identifier for this segment i.e. string part without the keys.</summary>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000788E File Offset: 0x00005A8E
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x00007896 File Offset: 0x00005A96
		internal string Identifier
		{
			get
			{
				return this.identifier;
			}
			set
			{
				this.identifier = value;
			}
		}

		/// <summary>Whether the segment targets a single result or not.</summary>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000789F File Offset: 0x00005A9F
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x000078A7 File Offset: 0x00005AA7
		internal bool SingleResult
		{
			get
			{
				return this.singleResult;
			}
			set
			{
				this.singleResult = value;
			}
		}

		/// <summary>The entity set targetted by this segment. Can be null.</summary>
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x000078B0 File Offset: 0x00005AB0
		// (set) Token: 0x060001DA RID: 474 RVA: 0x000078B8 File Offset: 0x00005AB8
		internal IEdmEntitySet TargetEdmEntitySet
		{
			get
			{
				return this.targetEdmEntitySet;
			}
			set
			{
				this.targetEdmEntitySet = value;
			}
		}

		/// <summary>The type targetted by this segment. Can be null.</summary>
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001DB RID: 475 RVA: 0x000078C1 File Offset: 0x00005AC1
		// (set) Token: 0x060001DC RID: 476 RVA: 0x000078C9 File Offset: 0x00005AC9
		internal IEdmType TargetEdmType
		{
			get
			{
				return this.targetEdmType;
			}
			set
			{
				this.targetEdmType = value;
			}
		}

		/// <summary>The kind of resource targeted by this segment.</summary>
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001DD RID: 477 RVA: 0x000078D2 File Offset: 0x00005AD2
		// (set) Token: 0x060001DE RID: 478 RVA: 0x000078DA File Offset: 0x00005ADA
		internal RequestTargetKind TargetKind
		{
			get
			{
				return this.targetKind;
			}
			set
			{
				this.targetKind = value;
			}
		}

		/// <summary>
		/// Translate a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.ODataPathSegment" /> using an implemntation of<see cref="T:Microsoft.Data.OData.Query.SemanticAst.PathSegmentTranslator`1" />.
		/// </summary>
		/// <typeparam name="T">Type that the translator will return after visiting this token.</typeparam>
		/// <param name="translator">An implementation of the translator interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the translator.</returns>
		// Token: 0x060001DF RID: 479
		public abstract T Translate<T>(PathSegmentTranslator<T> translator);

		/// <summary>
		/// Handle a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.ODataPathSegment" /> using an implementation of a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PathSegmentHandler" />.
		/// </summary>
		/// <param name="handler">An implementation of the handler interface.</param>
		// Token: 0x060001E0 RID: 480
		public abstract void Handle(PathSegmentHandler handler);

		/// <summary>
		/// Check if this segment is equal to another segment.
		/// </summary>
		/// <param name="other">the other segment to check</param>
		/// <returns>true if the segments are equal.</returns>
		// Token: 0x060001E1 RID: 481 RVA: 0x000078E3 File Offset: 0x00005AE3
		internal virtual bool Equals(ODataPathSegment other)
		{
			return object.ReferenceEquals(this, other);
		}

		/// <summary>
		/// Copies over all the values of the internal-only properties from one segment to another.
		/// </summary>
		/// <param name="other">Ther segment to copy from.</param>
		// Token: 0x060001E2 RID: 482 RVA: 0x000078EC File Offset: 0x00005AEC
		internal void CopyValuesFrom(ODataPathSegment other)
		{
			this.Identifier = other.Identifier;
			this.SingleResult = other.SingleResult;
			this.TargetEdmEntitySet = other.TargetEdmEntitySet;
			this.TargetKind = other.TargetKind;
			this.TargetEdmType = other.TargetEdmType;
		}

		/// <summary>Returns the identifier for this segment i.e. string part without the keys.</summary>
		// Token: 0x0400007B RID: 123
		private string identifier;

		/// <summary>Indicates whether this segment targets a single result or not.</summary>
		// Token: 0x0400007C RID: 124
		private bool singleResult;

		/// <summary>The entity set targetted by this segment. Can be null.</summary>
		// Token: 0x0400007D RID: 125
		private IEdmEntitySet targetEdmEntitySet;

		/// <summary>The type targetted by this segment. Can be null.</summary>
		// Token: 0x0400007E RID: 126
		private IEdmType targetEdmType;

		/// <summary>The kind of resource targeted by this segment.</summary>
		// Token: 0x0400007F RID: 127
		private RequestTargetKind targetKind;
	}
}
