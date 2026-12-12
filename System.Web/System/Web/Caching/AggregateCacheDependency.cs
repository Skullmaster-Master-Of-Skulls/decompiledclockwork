using System;
using System.Collections;
using System.Text;

namespace System.Web.Caching
{
	/// <summary>Combines multiple dependencies between an item stored in an ASP.NET application's <see cref="T:System.Web.Caching.Cache" /> object and an array of <see cref="T:System.Web.Caching.CacheDependency" /> objects. This class cannot be inherited.</summary>
	// Token: 0x0200087D RID: 2173
	public sealed class AggregateCacheDependency : CacheDependency
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.AggregateCacheDependency" /> class.</summary>
		// Token: 0x0600664B RID: 26187 RVA: 0x00168523 File Offset: 0x00166723
		public AggregateCacheDependency()
		{
			base.FinishInit();
		}

		/// <summary>Adds an array of <see cref="T:System.Web.Caching.CacheDependency" /> objects to the <see cref="T:System.Web.Caching.AggregateCacheDependency" /> object.</summary>
		/// <param name="dependencies">The array of <see cref="T:System.Web.Caching.CacheDependency" />  objects to add. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="dependencies" /> is <see langword="null" />.- or -A <see cref="T:System.Web.Caching.CacheDependency" /> object in <paramref name="dependencies" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">A <see cref="T:System.Web.Caching.CacheDependency" /> object is referenced from more than one <see cref="T:System.Web.Caching.Cache" /> entry.</exception>
		// Token: 0x0600664C RID: 26188 RVA: 0x00168534 File Offset: 0x00166734
		public void Add(params CacheDependency[] dependencies)
		{
			DateTime dateTime = DateTime.MinValue;
			if (dependencies == null)
			{
				throw new ArgumentNullException("dependencies");
			}
			dependencies = (CacheDependency[])dependencies.Clone();
			foreach (CacheDependency cacheDependency in dependencies)
			{
				if (cacheDependency == null)
				{
					throw new ArgumentNullException("dependencies");
				}
				if (!cacheDependency.TakeOwnership())
				{
					throw new InvalidOperationException(SR.GetString("Cache_dependency_used_more_that_once"));
				}
			}
			bool flag = false;
			lock (this)
			{
				if (!this._disposed)
				{
					if (this._dependencies == null)
					{
						this._dependencies = new ArrayList();
					}
					this._dependencies.AddRange(dependencies);
					foreach (CacheDependency cacheDependency2 in dependencies)
					{
						cacheDependency2.SetCacheDependencyChanged(delegate(object sender, EventArgs args)
						{
							this.DependencyChanged(sender, args);
						});
						if (cacheDependency2.UtcLastModified > dateTime)
						{
							dateTime = cacheDependency2.UtcLastModified;
						}
						if (cacheDependency2.HasChanged)
						{
							flag = true;
							break;
						}
					}
				}
			}
			base.SetUtcLastModified(dateTime);
			if (flag)
			{
				base.NotifyDependencyChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x0600664D RID: 26189 RVA: 0x00168660 File Offset: 0x00166860
		protected override void DependencyDispose()
		{
			CacheDependency[] array = null;
			lock (this)
			{
				this._disposed = true;
				if (this._dependencies != null)
				{
					array = (CacheDependency[])this._dependencies.ToArray(typeof(CacheDependency));
					this._dependencies = null;
				}
			}
			if (array != null)
			{
				foreach (CacheDependency cacheDependency in array)
				{
					cacheDependency.DisposeInternal();
				}
			}
		}

		// Token: 0x0600664E RID: 26190 RVA: 0x00168453 File Offset: 0x00166653
		private void DependencyChanged(object sender, EventArgs e)
		{
			base.NotifyDependencyChanged(sender, e);
		}

		/// <summary>Retrieves a unique identifier for the <see cref="T:System.Web.Caching.AggregateCacheDependency" /> object.</summary>
		/// <returns>The unique identifier for the <see cref="T:System.Web.Caching.AggregateCacheDependency" /> object. If one of the associated dependency objects does not have a unique identifier, the <see cref="M:System.Web.Caching.AggregateCacheDependency.GetUniqueID" /> method returns <see langword="null" />.</returns>
		// Token: 0x0600664F RID: 26191 RVA: 0x001686EC File Offset: 0x001668EC
		public override string GetUniqueID()
		{
			StringBuilder stringBuilder = null;
			CacheDependency[] array = null;
			if (this._dependencies == null)
			{
				return null;
			}
			lock (this)
			{
				if (this._dependencies != null)
				{
					array = (CacheDependency[])this._dependencies.ToArray(typeof(CacheDependency));
				}
			}
			if (array != null)
			{
				foreach (CacheDependency cacheDependency in array)
				{
					string uniqueID = cacheDependency.GetUniqueID();
					if (uniqueID == null)
					{
						return null;
					}
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder();
					}
					stringBuilder.Append(uniqueID);
				}
			}
			if (stringBuilder == null)
			{
				return null;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06006650 RID: 26192 RVA: 0x001687A0 File Offset: 0x001669A0
		internal CacheDependency[] GetDependencyArray()
		{
			CacheDependency[] array = null;
			lock (this)
			{
				if (this._dependencies != null)
				{
					array = (CacheDependency[])this._dependencies.ToArray(typeof(CacheDependency));
				}
			}
			return array;
		}

		// Token: 0x06006651 RID: 26193 RVA: 0x001687FC File Offset: 0x001669FC
		internal override bool IsFileDependency()
		{
			CacheDependency[] dependencyArray = this.GetDependencyArray();
			if (dependencyArray == null)
			{
				return false;
			}
			foreach (CacheDependency cacheDependency in dependencyArray)
			{
				if (cacheDependency.GetType() != typeof(CacheDependency) && cacheDependency.GetType() != typeof(AggregateCacheDependency))
				{
					return false;
				}
				if (!cacheDependency.IsFileDependency())
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>Gets the file dependencies.</summary>
		/// <returns>The file dependencies.</returns>
		// Token: 0x06006652 RID: 26194 RVA: 0x0016885C File Offset: 0x00166A5C
		public override string[] GetFileDependencies()
		{
			ArrayList arrayList = null;
			CacheDependency[] dependencyArray = this.GetDependencyArray();
			if (dependencyArray == null)
			{
				return null;
			}
			foreach (CacheDependency cacheDependency in dependencyArray)
			{
				if (cacheDependency.GetType() == typeof(CacheDependency) || cacheDependency.GetType() == typeof(AggregateCacheDependency))
				{
					string[] fileDependencies = cacheDependency.GetFileDependencies();
					if (fileDependencies != null)
					{
						if (arrayList == null)
						{
							arrayList = new ArrayList();
						}
						arrayList.AddRange(fileDependencies);
					}
				}
			}
			if (arrayList != null)
			{
				return (string[])arrayList.ToArray(typeof(string));
			}
			return null;
		}

		// Token: 0x040034B3 RID: 13491
		private ArrayList _dependencies;

		// Token: 0x040034B4 RID: 13492
		private bool _disposed;
	}
}
