using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Query.SemanticAst;
using Microsoft.Data.OData.Query.SyntacticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Encapsulates the state of metadata binding.
	/// TODO : finish moving fields from MetadataBinder here and see if anything can be removed.
	/// </summary>
	// Token: 0x0200000B RID: 11
	internal sealed class BindingState
	{
		/// <summary>
		/// Constructs a <see cref="T:Microsoft.Data.OData.Query.BindingState" /> with the given <paramref name="configuration" />.
		/// </summary>
		/// <param name="configuration">The configuration used for binding.</param>
		// Token: 0x0600002F RID: 47 RVA: 0x00002909 File Offset: 0x00000B09
		internal BindingState(ODataUriParserConfiguration configuration)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataUriParserConfiguration>(configuration, "configuration");
			this.configuration = configuration;
		}

		/// <summary>
		/// The model used for binding.
		/// </summary>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000030 RID: 48 RVA: 0x0000292E File Offset: 0x00000B2E
		internal IEdmModel Model
		{
			get
			{
				return this.configuration.Model;
			}
		}

		/// <summary>
		/// The configuration used for binding.
		/// </summary>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000031 RID: 49 RVA: 0x0000293B File Offset: 0x00000B3B
		internal ODataUriParserConfiguration Configuration
		{
			get
			{
				return this.configuration;
			}
		}

		/// <summary>
		/// If there is a  $filter or $orderby, then this member holds the reference to the parameter node for the 
		/// implicit parameter ($it) for all expressions.
		/// </summary>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002943 File Offset: 0x00000B43
		// (set) Token: 0x06000033 RID: 51 RVA: 0x0000294B File Offset: 0x00000B4B
		internal RangeVariable ImplicitRangeVariable
		{
			get
			{
				return this.implicitRangeVariable;
			}
			set
			{
				this.implicitRangeVariable = value;
			}
		}

		/// <summary>
		/// The dictionary used to store mappings between Any visitor and corresponding segment paths
		/// </summary>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002954 File Offset: 0x00000B54
		internal Stack<RangeVariable> RangeVariables
		{
			get
			{
				return this.rangeVariables;
			}
		}

		/// <summary>
		/// Collection of query option tokens associated with the currect query being processed.
		/// If a given query option is bound it should be removed from this collection.
		/// </summary>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000035 RID: 53 RVA: 0x0000295C File Offset: 0x00000B5C
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00002964 File Offset: 0x00000B64
		internal List<CustomQueryOptionToken> QueryOptions
		{
			get
			{
				return this.queryOptions;
			}
			set
			{
				this.queryOptions = value;
			}
		}

		/// <summary>
		/// The configuration used for binding.
		/// </summary>
		// Token: 0x0400000E RID: 14
		private readonly ODataUriParserConfiguration configuration;

		/// <summary>
		/// The dictionary used to store mappings between Any visitor and corresponding segment paths
		/// </summary>
		// Token: 0x0400000F RID: 15
		private readonly Stack<RangeVariable> rangeVariables = new Stack<RangeVariable>();

		/// <summary>
		/// If there is a  $filter or $orderby, then this member holds the reference to the parameter node for the 
		/// implicit parameter ($it) for all expressions.
		/// </summary>
		// Token: 0x04000010 RID: 16
		private RangeVariable implicitRangeVariable;

		/// <summary>
		/// Collection of query option tokens associated with the currect query being processed.
		/// If a given query option is bound it should be removed from this collection.
		/// </summary>
		// Token: 0x04000011 RID: 17
		private List<CustomQueryOptionToken> queryOptions;
	}
}
