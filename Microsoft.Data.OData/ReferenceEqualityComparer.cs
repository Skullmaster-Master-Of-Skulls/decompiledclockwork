using System;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Use this class to compare objects by reference in collections such as 
	/// dictionary or hashsets.
	/// </summary>
	/// <typeparam name="T">Type of objects to compare.</typeparam>
	/// <remarks>
	/// Typically accessed statically as eg 
	/// ReferenceEqualityComparer&lt;Expression&gt;.Instance.
	/// </remarks>
	// Token: 0x0200027B RID: 635
	internal sealed class ReferenceEqualityComparer<T> : IEqualityComparer<T> where T : class
	{
		/// <summary>
		/// Initializes a new ReferenceEqualityComparer instance.
		/// </summary>
		// Token: 0x060014F5 RID: 5365 RVA: 0x0004E270 File Offset: 0x0004C470
		private ReferenceEqualityComparer()
		{
		}

		/// <summary>
		/// Returns a singleton instance for this comparer type.
		/// </summary>
		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x060014F6 RID: 5366 RVA: 0x0004E278 File Offset: 0x0004C478
		internal static ReferenceEqualityComparer<T> Instance
		{
			get
			{
				if (ReferenceEqualityComparer<T>.instance == null)
				{
					ReferenceEqualityComparer<T> referenceEqualityComparer = new ReferenceEqualityComparer<T>();
					Interlocked.CompareExchange<ReferenceEqualityComparer<T>>(ref ReferenceEqualityComparer<T>.instance, referenceEqualityComparer, null);
				}
				return ReferenceEqualityComparer<T>.instance;
			}
		}

		/// <summary>
		/// Determines whether two objects are the same.
		/// </summary>
		/// <param name="x">First object to compare.</param>
		/// <param name="y">Second object to compare.</param>
		/// <returns>true if both are the same; false otherwise.</returns>
		// Token: 0x060014F7 RID: 5367 RVA: 0x0004E2A4 File Offset: 0x0004C4A4
		public bool Equals(T x, T y)
		{
			return object.ReferenceEquals(x, y);
		}

		/// <summary>
		/// Serves as hashing function for collections.
		/// </summary>
		/// <param name="obj">Object to hash.</param>
		/// <returns>
		/// Hash code for the object; shouldn't change through the lifetime 
		/// of <paramref name="obj" />.
		/// </returns>
		// Token: 0x060014F8 RID: 5368 RVA: 0x0004E2B7 File Offset: 0x0004C4B7
		public int GetHashCode(T obj)
		{
			if (obj != null)
			{
				return obj.GetHashCode();
			}
			return 0;
		}

		/// <summary>
		/// Single instance per 'T' for comparison.
		/// </summary>
		// Token: 0x0400079D RID: 1949
		private static ReferenceEqualityComparer<T> instance;
	}
}
