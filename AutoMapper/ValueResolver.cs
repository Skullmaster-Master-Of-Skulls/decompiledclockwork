using System;

namespace AutoMapper
{
	/// <summary>
	/// Type-safe implementation of <see cref="T:AutoMapper.IValueResolver" />
	/// </summary>
	/// <typeparam name="TSource">Source type</typeparam>
	/// <typeparam name="TDestination">Destination type</typeparam>
	// Token: 0x02000040 RID: 64
	public abstract class ValueResolver<TSource, TDestination> : IValueResolver
	{
		// Token: 0x060002E1 RID: 737 RVA: 0x00007578 File Offset: 0x00005778
		public ResolutionResult Resolve(ResolutionResult source)
		{
			if (source.Value != null && !(source.Value is TSource))
			{
				throw new AutoMapperMappingException(string.Format("Value supplied is of type {0} but expected {1}.\nChange the value resolver source type, or redirect the source value supplied to the value resolver using FromMember.", source.Value.GetType(), typeof(TSource)));
			}
			return source.New(this.ResolveCore((TSource)((object)source.Value)), typeof(TDestination));
		}

		/// <summary>
		/// Implementors override this method to resolve the destination value based on the provided source value
		/// </summary>
		/// <param name="source">Source value</param>
		/// <returns>Destination</returns>
		// Token: 0x060002E2 RID: 738
		protected abstract TDestination ResolveCore(TSource source);
	}
}
