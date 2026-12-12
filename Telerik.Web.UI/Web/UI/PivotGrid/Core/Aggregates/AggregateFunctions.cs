using System;

namespace Telerik.Web.UI.PivotGrid.Core.Aggregates
{
	/// <summary>
	/// Describes the supported aggregate functions available for <see cref="T:Telerik.Web.UI.PivotGrid.Core.LocalDataSourceProvider" />.
	/// </summary>
	// Token: 0x02000C48 RID: 3144
	public static class AggregateFunctions
	{
		/// <summary>
		/// Computes the sum.
		/// </summary>
		// Token: 0x170026AB RID: 9899
		// (get) Token: 0x060076E5 RID: 30437 RVA: 0x001B9E34 File Offset: 0x001B8034
		public static AggregateFunction Sum
		{
			get
			{
				return new SumAggregateFunction();
			}
		}

		/// <summary>
		/// Counts items.
		/// </summary>
		// Token: 0x170026AC RID: 9900
		// (get) Token: 0x060076E6 RID: 30438 RVA: 0x001B9E3B File Offset: 0x001B803B
		public static AggregateFunction Count
		{
			get
			{
				return new CountAggregateFunction();
			}
		}

		/// <summary>
		/// Computes the average.
		/// </summary>
		// Token: 0x170026AD RID: 9901
		// (get) Token: 0x060076E7 RID: 30439 RVA: 0x001B9E42 File Offset: 0x001B8042
		public static AggregateFunction Average
		{
			get
			{
				return new AverageAggregateFunction();
			}
		}

		/// <summary>
		/// Computes the maximum.
		/// </summary>
		// Token: 0x170026AE RID: 9902
		// (get) Token: 0x060076E8 RID: 30440 RVA: 0x001B9E49 File Offset: 0x001B8049
		public static AggregateFunction Max
		{
			get
			{
				return new MaxAggregateFunction();
			}
		}

		/// <summary>
		/// Computes the minimum.
		/// </summary>
		// Token: 0x170026AF RID: 9903
		// (get) Token: 0x060076E9 RID: 30441 RVA: 0x001B9E50 File Offset: 0x001B8050
		public static AggregateFunction Min
		{
			get
			{
				return new MinAggregateFunction();
			}
		}

		/// <summary>
		/// Computes the product.
		/// </summary>
		// Token: 0x170026B0 RID: 9904
		// (get) Token: 0x060076EA RID: 30442 RVA: 0x001B9E57 File Offset: 0x001B8057
		public static AggregateFunction Product
		{
			get
			{
				return new ProductAggregateFunction();
			}
		}

		/// <summary>
		/// Estimates the standard deviation of a population based on a sample.
		/// </summary>
		// Token: 0x170026B1 RID: 9905
		// (get) Token: 0x060076EB RID: 30443 RVA: 0x001B9E5E File Offset: 0x001B805E
		public static AggregateFunction StdDev
		{
			get
			{
				return new StdDevAggregateFunction();
			}
		}

		/// <summary>
		/// Estimates the standard deviation of a population based on the entire population.
		/// </summary>
		// Token: 0x170026B2 RID: 9906
		// (get) Token: 0x060076EC RID: 30444 RVA: 0x001B9E65 File Offset: 0x001B8065
		public static AggregateFunction StdDevP
		{
			get
			{
				return new StdDevPAggregateFunction();
			}
		}

		/// <summary>
		/// Estimates the variance based on a sample.
		/// </summary>
		// Token: 0x170026B3 RID: 9907
		// (get) Token: 0x060076ED RID: 30445 RVA: 0x001B9E6C File Offset: 0x001B806C
		public static AggregateFunction Var
		{
			get
			{
				return new VarAggregateFunction();
			}
		}

		/// <summary>
		/// Estimates the variance based on the entire population.
		/// </summary>
		// Token: 0x170026B4 RID: 9908
		// (get) Token: 0x060076EE RID: 30446 RVA: 0x001B9E73 File Offset: 0x001B8073
		public static AggregateFunction VarP
		{
			get
			{
				return new VarPAggregateFunction();
			}
		}
	}
}
