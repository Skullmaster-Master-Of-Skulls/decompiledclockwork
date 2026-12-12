using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// A segment representing a call to an action, function, or service operation.
	/// </summary>
	// Token: 0x02000084 RID: 132
	public sealed class OperationSegment : ODataPathSegment
	{
		/// <summary>
		/// Build a segment representing a call to an operation - action, function, or service operation.
		/// </summary>
		/// <param name="operation">A single function import that this segment will represent.</param>
		/// <param name="entitySet">The <see cref="T:Microsoft.Data.Edm.IEdmEntitySet" /> containing the entities that this function returns.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input operation is null.</exception>
		// Token: 0x06000316 RID: 790 RVA: 0x0000B0A4 File Offset: 0x000092A4
		public OperationSegment(IEdmFunctionImport operation, IEdmEntitySet entitySet)
			: this()
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmFunctionImport>(operation, "operation");
			this.operations = new ReadOnlyCollection<IEdmFunctionImport>(new IEdmFunctionImport[] { operation });
			this.entitySet = entitySet;
			this.computedReturnEdmType = ((operation.ReturnType != null) ? operation.ReturnType.Definition : null);
			this.EnsureTypeAndSetAreCompatable();
		}

		/// <summary>
		/// Build a segment representing a call to an operation - action, function, or service operation.
		/// </summary>
		/// <param name="operationsIn">The list of possible FunctionImport overloads for this segment.</param>
		/// <param name="entitySet">The <see cref="T:Microsoft.Data.Edm.IEdmEntitySet" /> containing the entities that this function returns.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input operations is null.</exception>
		// Token: 0x06000317 RID: 791 RVA: 0x0000B134 File Offset: 0x00009334
		public OperationSegment(IEnumerable<IEdmFunctionImport> operationsIn, IEdmEntitySet entitySet)
			: this()
		{
			ExceptionUtils.CheckArgumentNotNull<IEnumerable<IEdmFunctionImport>>(operationsIn, "operationsIn");
			this.operations = new ReadOnlyCollection<IEdmFunctionImport>(operationsIn.ToList<IEdmFunctionImport>());
			ExceptionUtils.CheckArgumentCollectionNotNullOrEmpty<IEdmFunctionImport>(this.operations, "operations");
			IEdmType typeSoFar = ((this.operations.First<IEdmFunctionImport>().ReturnType != null) ? this.operations.First<IEdmFunctionImport>().ReturnType.Definition : null);
			if (typeSoFar == null)
			{
				if (this.operations.Any<IEdmFunctionImport>((IEdmFunctionImport operation) => operation.ReturnType != null))
				{
					typeSoFar = OperationSegment.UnknownSentinel;
				}
			}
			else if (this.operations.Any<IEdmFunctionImport>((IEdmFunctionImport operation) => !typeSoFar.IsEquivalentTo(operation.ReturnType.Definition)))
			{
				typeSoFar = OperationSegment.UnknownSentinel;
			}
			this.computedReturnEdmType = typeSoFar;
			this.entitySet = entitySet;
			this.EnsureTypeAndSetAreCompatable();
		}

		/// <summary>
		/// Creates a segment representing a call to an operation - action, function or service operation.
		/// </summary>
		/// <param name="operationsIn">The list of possible FunctionImport overloads for this segment.</param>
		/// <param name="parameters">The list of parameters supplied to this segment.</param>
		/// <param name="entitySet">The <see cref="T:Microsoft.Data.Edm.IEdmEntitySet" /> containing the entities that this function returns.</param>
		// Token: 0x06000318 RID: 792 RVA: 0x0000B225 File Offset: 0x00009425
		public OperationSegment(IEnumerable<IEdmFunctionImport> operationsIn, IEnumerable<OperationSegmentParameter> parameters, IEdmEntitySet entitySet)
			: this(operationsIn, entitySet)
		{
			this.parameters = new ReadOnlyCollection<OperationSegmentParameter>((parameters == null) ? new List<OperationSegmentParameter>() : parameters.ToList<OperationSegmentParameter>());
		}

		/// <summary>
		/// Creates a segment representing a call to an operation - action, function or service operation.
		/// </summary>
		// Token: 0x06000319 RID: 793 RVA: 0x0000B24A File Offset: 0x0000944A
		private OperationSegment()
		{
			this.parameters = new ReadOnlyCollection<OperationSegmentParameter>(new List<OperationSegmentParameter>());
		}

		/// <summary>
		/// Gets the list of possible FunctionImport overloads for this segment.
		/// </summary>
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600031A RID: 794 RVA: 0x0000B262 File Offset: 0x00009462
		public IEnumerable<IEdmFunctionImport> Operations
		{
			get
			{
				return this.operations.AsEnumerable<IEdmFunctionImport>();
			}
		}

		/// <summary>
		/// Gets the list of parameters for this segment.
		/// </summary>
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600031B RID: 795 RVA: 0x0000B26F File Offset: 0x0000946F
		public IEnumerable<OperationSegmentParameter> Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.IEdmType" /> of this <see cref="T:Microsoft.Data.OData.Query.SemanticAst.OperationSegment" />. 
		/// </summary>
		/// <remarks>
		/// This value will be null for void service operations.
		/// If there are multiple candidate operations with varying return types, then this property will throw.
		/// </remarks>
		/// <exception cref="T:Microsoft.Data.OData.ODataException">Throws if the type is unknown.</exception>
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600031C RID: 796 RVA: 0x0000B277 File Offset: 0x00009477
		public override IEdmType EdmType
		{
			get
			{
				if (object.ReferenceEquals(this.computedReturnEdmType, OperationSegment.UnknownSentinel))
				{
					throw new ODataException(Strings.OperationSegment_ReturnTypeForMultipleOverloads);
				}
				return this.computedReturnEdmType;
			}
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.IEdmEntitySet" /> containing the entities that this function returns.
		/// This will be null if entities are not returned by this operation, or if there is any ambiguity.
		/// </summary>
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600031D RID: 797 RVA: 0x0000B29C File Offset: 0x0000949C
		public IEdmEntitySet EntitySet
		{
			get
			{
				return this.entitySet;
			}
		}

		/// <summary>
		/// Translate a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PathSegmentTranslator`1" />.
		/// </summary>
		/// <typeparam name="T">Type that the translator will return after visiting this token.</typeparam>
		/// <param name="translator">An implementation of the translator interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the translator.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input translator is null.</exception>
		// Token: 0x0600031E RID: 798 RVA: 0x0000B2A4 File Offset: 0x000094A4
		public override T Translate<T>(PathSegmentTranslator<T> translator)
		{
			ExceptionUtils.CheckArgumentNotNull<PathSegmentTranslator<T>>(translator, "translator");
			return translator.Translate(this);
		}

		/// <summary>
		/// Handle a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PathSegmentHandler" />.
		/// </summary>
		/// <param name="handler">An implementation of the handle interface.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input handler is null.</exception>
		// Token: 0x0600031F RID: 799 RVA: 0x0000B2B8 File Offset: 0x000094B8
		public override void Handle(PathSegmentHandler handler)
		{
			ExceptionUtils.CheckArgumentNotNull<PathSegmentHandler>(handler, "translator");
			handler.Handle(this);
		}

		/// <summary>
		/// Check if this segment is equal to another segment.
		/// </summary>
		/// <param name="other">the other segment to check.</param>
		/// <returns>true if the other segment is equal.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input other is null.</exception>
		// Token: 0x06000320 RID: 800 RVA: 0x0000B2CC File Offset: 0x000094CC
		internal override bool Equals(ODataPathSegment other)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataPathSegment>(other, "other");
			OperationSegment operationSegment = other as OperationSegment;
			return operationSegment != null && operationSegment.Operations.SequenceEqual<IEdmFunctionImport>(this.Operations) && operationSegment.EntitySet == this.entitySet;
		}

		/// <summary>
		/// Ensures that the entity set and computed return type make sense.
		/// </summary>
		/// <exception cref="T:Microsoft.Data.OData.ODataException">Throws if the return type computed from the function call is null, or if the return type is not in the same hierarchy as the entity set provided.</exception>
		// Token: 0x06000321 RID: 801 RVA: 0x0000B314 File Offset: 0x00009514
		private void EnsureTypeAndSetAreCompatable()
		{
			if (this.entitySet == null || this.computedReturnEdmType == OperationSegment.UnknownSentinel)
			{
				return;
			}
			if (this.computedReturnEdmType == null)
			{
				throw new ODataException(Strings.OperationSegment_CannotReturnNull);
			}
			IEdmType definition = this.computedReturnEdmType;
			IEdmCollectionType edmCollectionType = this.computedReturnEdmType as IEdmCollectionType;
			if (edmCollectionType != null)
			{
				definition = edmCollectionType.ElementType.Definition;
			}
			if (!this.entitySet.ElementType.IsOrInheritsFrom(definition) && !definition.IsOrInheritsFrom(this.entitySet.ElementType))
			{
				throw new ODataException(Strings.OperationSegment_CannotReturnNull);
			}
		}

		/// <summary>
		/// Sentinel type marking that we could not determine the return type for this segment.
		/// </summary>
		// Token: 0x040000E6 RID: 230
		private static readonly IEdmType UnknownSentinel = new EdmEnumType("Sentinel", "UndeterminableTypeMarker");

		/// <summary>
		/// The list of possible FunctionImport overloads for this segment.
		/// </summary>
		// Token: 0x040000E7 RID: 231
		private readonly ReadOnlyCollection<IEdmFunctionImport> operations;

		/// <summary>
		/// the list of parameters to this operation.
		/// </summary>
		// Token: 0x040000E8 RID: 232
		private readonly ReadOnlyCollection<OperationSegmentParameter> parameters;

		/// <summary>
		/// The <see cref="T:Microsoft.Data.Edm.IEdmEntitySet" /> containing the entities that this function returns.
		/// This will be null if entities are not returned by this operation, or if there is any ambiguity.
		/// </summary>
		// Token: 0x040000E9 RID: 233
		private readonly IEdmEntitySet entitySet;

		/// <summary>
		/// The type of item returned by the operation(s), if known.
		/// </summary>
		// Token: 0x040000EA RID: 234
		private readonly IEdmType computedReturnEdmType;
	}
}
