using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity.Core.Common.CommandTrees.Internal;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>Represents the invocation of a database function. </summary>
	// Token: 0x02000113 RID: 275
	public sealed class DbFunctionCommandTree : DbCommandTree
	{
		/// <summary>
		/// Constructs a new DbFunctionCommandTree that uses the specified metadata workspace, data space and function metadata
		/// </summary>
		/// <param name="metadata"> The metadata workspace that the command tree should use. </param>
		/// <param name="dataSpace"> The logical 'space' that metadata in the expressions used in this command tree must belong to. </param>
		/// <param name="edmFunction">The <see cref="T:System.Data.Entity.Core.Metadata.Edm.EdmFunction" /> that represents the function that is being invoked.</param>
		/// <param name="resultType">The expected result type for the function’s first result set.</param>
		/// <param name="parameters">The function's parameters.</param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="metadata" />, <paramref name="dataSpace" /> or <paramref name="edmFunction" /> is null
		/// </exception>
		/// <exception cref="T:System.ArgumentException">
		/// <paramref name="dataSpace" /> does not represent a valid data space or <paramref name="edmFunction" />
		/// is a composable function
		/// </exception>
		// Token: 0x0600072A RID: 1834 RVA: 0x00026E44 File Offset: 0x00025044
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public DbFunctionCommandTree(MetadataWorkspace metadata, DataSpace dataSpace, EdmFunction edmFunction, TypeUsage resultType, IEnumerable<KeyValuePair<string, TypeUsage>> parameters)
			: base(metadata, dataSpace, true)
		{
			Check.NotNull<EdmFunction>(edmFunction, "edmFunction");
			this._edmFunction = edmFunction;
			this._resultType = resultType;
			List<string> list = new List<string>();
			List<TypeUsage> list2 = new List<TypeUsage>();
			if (parameters != null)
			{
				foreach (KeyValuePair<string, TypeUsage> keyValuePair in parameters)
				{
					list.Add(keyValuePair.Key);
					list2.Add(keyValuePair.Value);
				}
			}
			this._parameterNames = new ReadOnlyCollection<string>(list);
			this._parameterTypes = new ReadOnlyCollection<TypeUsage>(list2);
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.Core.Metadata.Edm.EdmFunction" /> that represents the function that is being invoked.
		/// </summary>
		/// <returns>
		/// The <see cref="T:System.Data.Entity.Core.Metadata.Edm.EdmFunction" /> that represents the function that is being invoked.
		/// </returns>
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x00026EEC File Offset: 0x000250EC
		public EdmFunction EdmFunction
		{
			get
			{
				return this._edmFunction;
			}
		}

		/// <summary>Gets the expected result type for the function’s first result set.</summary>
		/// <returns>The expected result type for the function’s first result set.</returns>
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x00026EF4 File Offset: 0x000250F4
		public TypeUsage ResultType
		{
			get
			{
				return this._resultType;
			}
		}

		/// <summary>Gets or sets the command tree kind.</summary>
		/// <returns>The command tree kind.</returns>
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x00026EFC File Offset: 0x000250FC
		public override DbCommandTreeKind CommandTreeKind
		{
			get
			{
				return DbCommandTreeKind.Function;
			}
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00027028 File Offset: 0x00025228
		internal override IEnumerable<KeyValuePair<string, TypeUsage>> GetParameters()
		{
			for (int idx = 0; idx < this._parameterNames.Count; idx++)
			{
				yield return new KeyValuePair<string, TypeUsage>(this._parameterNames[idx], this._parameterTypes[idx]);
			}
			yield break;
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00027045 File Offset: 0x00025245
		internal override void DumpStructure(ExpressionDumper dumper)
		{
			if (this.EdmFunction != null)
			{
				dumper.Dump(this.EdmFunction);
			}
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x0002705B File Offset: 0x0002525B
		internal override string PrintTree(ExpressionPrinter printer)
		{
			return printer.Print(this);
		}

		// Token: 0x04000246 RID: 582
		private readonly EdmFunction _edmFunction;

		// Token: 0x04000247 RID: 583
		private readonly TypeUsage _resultType;

		// Token: 0x04000248 RID: 584
		private readonly ReadOnlyCollection<string> _parameterNames;

		// Token: 0x04000249 RID: 585
		private readonly ReadOnlyCollection<TypeUsage> _parameterTypes;
	}
}
