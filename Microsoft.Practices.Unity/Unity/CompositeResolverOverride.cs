using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// A <see cref="T:Microsoft.Practices.Unity.ResolverOverride" /> that composites other
	/// ResolverOverride objects. The GetResolver operation then
	/// returns the resolver from the first child override that
	/// matches the current context and request.
	/// </summary>
	// Token: 0x0200000E RID: 14
	[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "Not really a collection, only implement IEnumerable to get convenient initialization syntax.")]
	public class CompositeResolverOverride : ResolverOverride, IEnumerable<ResolverOverride>, IEnumerable
	{
		/// <summary>
		/// Add a new <see cref="T:Microsoft.Practices.Unity.ResolverOverride" /> to the collection
		/// that is checked.
		/// </summary>
		/// <param name="newOverride">item to add.</param>
		// Token: 0x06000023 RID: 35 RVA: 0x000025F9 File Offset: 0x000007F9
		public void Add(ResolverOverride newOverride)
		{
			this.overrides.Add(newOverride);
		}

		/// <summary>
		/// Add a set of <see cref="T:Microsoft.Practices.Unity.ResolverOverride" />s to the collection.
		/// </summary>
		/// <param name="newOverrides">items to add.</param>
		// Token: 0x06000024 RID: 36 RVA: 0x00002607 File Offset: 0x00000807
		public void AddRange(IEnumerable<ResolverOverride> newOverrides)
		{
			this.overrides.AddRange(newOverrides);
		}

		/// <summary>
		/// Returns an enumerator that iterates through a collection.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the collection.
		/// </returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x06000025 RID: 37 RVA: 0x00002615 File Offset: 0x00000815
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		/// <summary>
		/// Returns an enumerator that iterates through the collection.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Collections.Generic.IEnumerator`1" /> that can be used to iterate through the collection.
		/// </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000026 RID: 38 RVA: 0x0000261D File Offset: 0x0000081D
		public IEnumerator<ResolverOverride> GetEnumerator()
		{
			return this.overrides.GetEnumerator();
		}

		/// <summary>
		/// Return a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> that can be used to give a value
		/// for the given desired dependency.
		/// </summary>
		/// <param name="context">Current build context.</param>
		/// <param name="dependencyType">Type of dependency desired.</param>
		/// <returns>a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> object if this override applies, null if not.</returns>
		// Token: 0x06000027 RID: 39 RVA: 0x00002630 File Offset: 0x00000830
		public override IDependencyResolverPolicy GetResolver(IBuilderContext context, Type dependencyType)
		{
			for (int i = this.overrides.Count<ResolverOverride>() - 1; i >= 0; i--)
			{
				IDependencyResolverPolicy resolver = this.overrides[i].GetResolver(context, dependencyType);
				if (resolver != null)
				{
					return resolver;
				}
			}
			return null;
		}

		// Token: 0x04000009 RID: 9
		private readonly List<ResolverOverride> overrides = new List<ResolverOverride>();
	}
}
