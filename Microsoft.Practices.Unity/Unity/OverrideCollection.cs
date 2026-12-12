using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// Base helper class for creating collections of <see cref="T:Microsoft.Practices.Unity.ResolverOverride" /> objects
	/// for use in passing a bunch of them to the resolve call. This base class provides
	/// the mechanics needed to allow you to use the C# collection initializer syntax.
	/// </summary>
	/// <typeparam name="TOverride">Concrete type of the <see cref="T:Microsoft.Practices.Unity.ResolverOverride" /> this class collects.</typeparam>
	/// <typeparam name="TKey">Key used to create the underlying override object.</typeparam>
	/// <typeparam name="TValue">Value that the override returns.</typeparam>
	// Token: 0x02000012 RID: 18
	[SuppressMessage("Microsoft.Design", "CA1005:AvoidExcessiveParametersOnGenericTypes", Justification = "Considered, it's fine.")]
	public abstract class OverrideCollection<TOverride, TKey, TValue> : ResolverOverride, IEnumerable<TOverride>, IEnumerable where TOverride : ResolverOverride
	{
		/// <summary>
		/// Add a new override to the collection with the given key and value.
		/// </summary>
		/// <param name="key">Key - for example, a parameter or property name.</param>
		/// <param name="value">Value - the value to be returned by the override.</param>
		// Token: 0x06000038 RID: 56 RVA: 0x00002841 File Offset: 0x00000A41
		public void Add(TKey key, TValue value)
		{
			this.overrides.Add(this.MakeOverride(key, value));
		}

		/// <summary>
		/// Return a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> that can be used to give a value
		/// for the given desired dependency.
		/// </summary>
		/// <param name="context">Current build context.</param>
		/// <param name="dependencyType">Type of dependency desired.</param>
		/// <returns>a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> object if this override applies, null if not.</returns>
		// Token: 0x06000039 RID: 57 RVA: 0x0000285B File Offset: 0x00000A5B
		public override IDependencyResolverPolicy GetResolver(IBuilderContext context, Type dependencyType)
		{
			return this.overrides.GetResolver(context, dependencyType);
		}

		/// <summary>
		/// Returns an enumerator that iterates through a collection.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the collection.
		/// </returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x0600003A RID: 58 RVA: 0x0000286A File Offset: 0x00000A6A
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
		// Token: 0x0600003B RID: 59 RVA: 0x000029B0 File Offset: 0x00000BB0
		public IEnumerator<TOverride> GetEnumerator()
		{
			foreach (ResolverOverride o in this.overrides)
			{
				yield return (TOverride)((object)o);
			}
			yield break;
		}

		/// <summary>
		/// When implemented in derived classes, this method is called from the <see cref="M:Microsoft.Practices.Unity.OverrideCollection`3.Add(`1,`2)" />
		/// method to create the actual <see cref="T:Microsoft.Practices.Unity.ResolverOverride" /> objects.
		/// </summary>
		/// <param name="key">Key value to create the resolver.</param>
		/// <param name="value">Value to store in the resolver.</param>
		/// <returns>The created <see cref="T:Microsoft.Practices.Unity.ResolverOverride" />.</returns>
		// Token: 0x0600003C RID: 60
		protected abstract TOverride MakeOverride(TKey key, TValue value);

		// Token: 0x04000010 RID: 16
		private readonly CompositeResolverOverride overrides = new CompositeResolverOverride();
	}
}
