using System;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Entity.Spatial
{
	/// <summary>
	/// A provider-independent service API for geospatial (Geometry/Geography) type support.
	/// </summary>
	// Token: 0x0200071D RID: 1821
	public abstract class DbSpatialDataReader
	{
		/// <summary>
		/// When implemented in derived types, reads an instance of <see cref="T:System.Data.Entity.Spatial.DbGeography" /> from the column at the specified column ordinal.
		/// </summary>
		/// <returns>The instance of DbGeography at the specified column value</returns>
		/// <param name="ordinal">The ordinal of the column that contains the geography value</param>
		// Token: 0x06004A0B RID: 18955
		public abstract DbGeography GetGeography(int ordinal);

		/// <summary>
		/// Asynchronously reads an instance of <see cref="T:System.Data.Entity.Spatial.DbGeography" /> from the column at the specified column ordinal.
		/// </summary>
		/// <remarks>
		/// Providers should override with an appropriate implementation.
		/// The default implementation invokes the synchronous <see cref="M:System.Data.Entity.Spatial.DbSpatialDataReader.GetGeography(System.Int32)" /> method and returns
		/// a completed task, blocking the calling thread.
		/// </remarks>
		/// <param name="ordinal"> The ordinal of the column that contains the geography value. </param>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the instance of <see cref="T:System.Data.Entity.Spatial.DbGeography" /> at the specified column value.
		/// </returns>
		// Token: 0x06004A0C RID: 18956 RVA: 0x00160420 File Offset: 0x0015E620
		[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Exception provided in the returned task.")]
		public virtual Task<DbGeography> GetGeographyAsync(int ordinal, CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return TaskHelper.FromCancellation<DbGeography>();
			}
			Task<DbGeography> task;
			try
			{
				task = Task.FromResult<DbGeography>(this.GetGeography(ordinal));
			}
			catch (Exception ex)
			{
				task = TaskHelper.FromException<DbGeography>(ex);
			}
			return task;
		}

		/// <summary>
		/// When implemented in derived types, reads an instance of <see cref="T:System.Data.Entity.Spatial.DbGeometry" /> from the column at the specified column ordinal.
		/// </summary>
		/// <returns>The instance of DbGeometry at the specified column value</returns>
		/// <param name="ordinal">The ordinal of the data record column that contains the provider-specific geometry data</param>
		// Token: 0x06004A0D RID: 18957
		public abstract DbGeometry GetGeometry(int ordinal);

		/// <summary>
		/// Asynchronously reads an instance of <see cref="T:System.Data.Entity.Spatial.DbGeometry" /> from the column at the specified column ordinal.
		/// </summary>
		/// <remarks>
		/// Providers should override with an appropriate implementation.
		/// The default implementation invokes the synchronous <see cref="M:System.Data.Entity.Spatial.DbSpatialDataReader.GetGeometry(System.Int32)" /> method and returns
		/// a completed task, blocking the calling thread.
		/// </remarks>
		/// <param name="ordinal"> The ordinal of the data record column that contains the provider-specific geometry data. </param>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the instance of <see cref="T:System.Data.Entity.Spatial.DbGeometry" /> at the specified column value.
		/// </returns>
		// Token: 0x06004A0E RID: 18958 RVA: 0x00160468 File Offset: 0x0015E668
		[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Exception provided in the returned task.")]
		public virtual Task<DbGeometry> GetGeometryAsync(int ordinal, CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return TaskHelper.FromCancellation<DbGeometry>();
			}
			Task<DbGeometry> task;
			try
			{
				task = Task.FromResult<DbGeometry>(this.GetGeometry(ordinal));
			}
			catch (Exception ex)
			{
				task = TaskHelper.FromException<DbGeometry>(ex);
			}
			return task;
		}

		/// <summary>
		/// Returns whether the column at the specified column ordinal is of geography type
		/// </summary>
		/// <param name="ordinal">The column ordinal.</param>
		/// <returns>
		/// <c>true</c> if the column at the specified column ordinal is of geography type;
		/// <c>false</c> otherwise.
		/// </returns>
		// Token: 0x06004A0F RID: 18959
		public abstract bool IsGeographyColumn(int ordinal);

		/// <summary>
		/// Returns whether the column at the specified column ordinal is of geometry type
		/// </summary>
		/// <param name="ordinal">The column ordinal.</param>
		/// <returns>
		/// <c>true</c> if the column at the specified column ordinal is of geometry type;
		/// <c>false</c> otherwise.
		/// </returns>
		// Token: 0x06004A10 RID: 18960
		public abstract bool IsGeometryColumn(int ordinal);
	}
}
