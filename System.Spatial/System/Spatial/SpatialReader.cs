using System;

namespace System.Spatial
{
	/// <summary>
	/// Reader to be used by spatial formats
	/// </summary>
	/// <typeparam name="TSource">The type of source that the reader operates on.</typeparam>
	// Token: 0x0200000F RID: 15
	internal abstract class SpatialReader<TSource>
	{
		/// <summary>
		/// Creates a reader
		/// </summary>
		/// <param name="destination">the instance of the pipeline that the reader will message while it is reading.</param>
		// Token: 0x060000A9 RID: 169 RVA: 0x00002CD3 File Offset: 0x00000ED3
		protected SpatialReader(SpatialPipeline destination)
		{
			Util.CheckArgumentNull(destination, "destination");
			this.Destination = destination;
		}

		/// <summary>
		/// The pipeline that is messaged while the reader is reading.
		/// </summary>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00002CED File Offset: 0x00000EED
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00002CF5 File Offset: 0x00000EF5
		protected SpatialPipeline Destination { get; set; }

		/// <summary>
		///   Parses some serialized format that represents one or more Geography spatial values, passing the first one down the pipeline.
		/// </summary>
		/// <exception cref="T:System.Spatial.ParseErrorException">Throws if the input is not valid. In that case, guarantees that it will not pass anything down the pipeline, or will clear the pipeline by passing down a Reset.</exception>
		/// <param name="input">The input string</param>
		// Token: 0x060000AC RID: 172 RVA: 0x00002D00 File Offset: 0x00000F00
		public void ReadGeography(TSource input)
		{
			Util.CheckArgumentNull(input, "input");
			try
			{
				this.ReadGeographyImplementation(input);
			}
			catch (Exception ex)
			{
				if (Util.IsCatchableExceptionType(ex))
				{
					throw new ParseErrorException(ex.Message, ex);
				}
				throw;
			}
		}

		/// <summary>
		///   Parses some serialized format that represents one or more Geometry spatial values, passing the first one down the pipeline.
		/// </summary>
		/// <exception cref="T:System.Spatial.ParseErrorException">Throws if the input is not valid. In that case, guarantees that it will not pass anything down the pipeline, or will clear the pipeline by passing down a Reset.</exception>
		/// <param name="input">The input string</param>
		// Token: 0x060000AD RID: 173 RVA: 0x00002D50 File Offset: 0x00000F50
		public void ReadGeometry(TSource input)
		{
			Util.CheckArgumentNull(input, "input");
			try
			{
				this.ReadGeometryImplementation(input);
			}
			catch (Exception ex)
			{
				if (Util.IsCatchableExceptionType(ex))
				{
					throw new ParseErrorException(ex.Message, ex);
				}
				throw;
			}
		}

		/// <summary>
		/// Sets the reader and underlying Destination back to a clean
		/// starting state after an exception
		/// </summary>
		// Token: 0x060000AE RID: 174 RVA: 0x00002DA0 File Offset: 0x00000FA0
		public virtual void Reset()
		{
			this.Destination.Reset();
			this.Destination.Reset();
		}

		/// <summary>
		///   Parses some serialized format that represents one or more Geometry spatial values, passing the first one down the pipeline.
		/// </summary>
		/// <exception cref="T:System.Spatial.ParseErrorException">Throws if the input is not valid. In that case, guarantees that it will not pass anything down the pipeline, or will clear the pipeline by passing down a Reset.</exception>
		/// <param name="input">The input string</param>
		// Token: 0x060000AF RID: 175
		protected abstract void ReadGeometryImplementation(TSource input);

		/// <summary>
		///   Parses some serialized format that represents one or more Geography spatial values, passing the first one down the pipeline.
		/// </summary>
		/// <exception cref="T:System.Spatial.ParseErrorException">Throws if the input is not valid. In that case, guarantees that it will not pass anything down the pipeline, or will clear the pipeline by passing down a Reset.</exception>
		/// <param name="input">The input string</param>
		// Token: 0x060000B0 RID: 176
		protected abstract void ReadGeographyImplementation(TSource input);
	}
}
