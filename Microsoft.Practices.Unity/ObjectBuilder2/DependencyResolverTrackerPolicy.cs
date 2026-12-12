using System;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Implementation of <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverTrackerPolicy" />.
	/// </summary>
	// Token: 0x0200006C RID: 108
	public class DependencyResolverTrackerPolicy : IDependencyResolverTrackerPolicy, IBuilderPolicy
	{
		/// <summary>
		/// Add a new resolver to track by key.
		/// </summary>
		/// <param name="key">Key that was used to add the resolver to the policy set.</param>
		// Token: 0x060001C4 RID: 452 RVA: 0x00006934 File Offset: 0x00004B34
		public void AddResolverKey(object key)
		{
			lock (this.keys)
			{
				this.keys.Add(key);
			}
		}

		/// <summary>
		/// Remove the currently tracked resolvers from the given policy list.
		/// </summary>
		/// <param name="policies">Policy list to remove the resolvers from.</param>
		// Token: 0x060001C5 RID: 453 RVA: 0x0000697C File Offset: 0x00004B7C
		public void RemoveResolvers(IPolicyList policies)
		{
			List<object> list = new List<object>();
			lock (this.keys)
			{
				list.AddRange(this.keys);
				this.keys.Clear();
			}
			foreach (object obj in list)
			{
				policies.Clear<IDependencyResolverPolicy>(obj);
			}
		}

		/// <summary>
		/// Get an instance that implements <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverTrackerPolicy" />,
		/// either the current one in the policy set or creating a new one if it doesn't
		/// exist.
		/// </summary>
		/// <param name="policies">Policy list to look up from.</param>
		/// <param name="buildKey">Build key to track.</param>
		/// <returns>The resolver tracker.</returns>
		// Token: 0x060001C6 RID: 454 RVA: 0x00006A14 File Offset: 0x00004C14
		public static IDependencyResolverTrackerPolicy GetTracker(IPolicyList policies, object buildKey)
		{
			IDependencyResolverTrackerPolicy dependencyResolverTrackerPolicy = policies.Get<IDependencyResolverTrackerPolicy>(buildKey);
			if (dependencyResolverTrackerPolicy == null)
			{
				dependencyResolverTrackerPolicy = new DependencyResolverTrackerPolicy();
				policies.Set(dependencyResolverTrackerPolicy, buildKey);
			}
			return dependencyResolverTrackerPolicy;
		}

		/// <summary>
		/// Add a key to be tracked to the current tracker.
		/// </summary>
		/// <param name="policies">Policy list containing the resolvers and trackers.</param>
		/// <param name="buildKey">Build key for the resolvers being tracked.</param>
		/// <param name="resolverKey">Key for the resolver.</param>
		// Token: 0x060001C7 RID: 455 RVA: 0x00006A3C File Offset: 0x00004C3C
		public static void TrackKey(IPolicyList policies, object buildKey, object resolverKey)
		{
			IDependencyResolverTrackerPolicy tracker = DependencyResolverTrackerPolicy.GetTracker(policies, buildKey);
			tracker.AddResolverKey(resolverKey);
		}

		/// <summary>
		/// Remove the resolvers for the given build key.
		/// </summary>
		/// <param name="policies">Policy list containing the build key.</param>
		/// <param name="buildKey">Build key.</param>
		// Token: 0x060001C8 RID: 456 RVA: 0x00006A58 File Offset: 0x00004C58
		public static void RemoveResolvers(IPolicyList policies, object buildKey)
		{
			IDependencyResolverTrackerPolicy dependencyResolverTrackerPolicy = policies.Get<IDependencyResolverTrackerPolicy>(buildKey);
			if (dependencyResolverTrackerPolicy != null)
			{
				dependencyResolverTrackerPolicy.RemoveResolvers(policies);
			}
		}

		// Token: 0x04000069 RID: 105
		private List<object> keys = new List<object>();
	}
}
