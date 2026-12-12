using System;
using System.Collections.Generic;

namespace System.Spatial
{
	/// <summary>Represents the base class for all Spatial Formats.</summary>
	/// <typeparam name="TReaderStream">The type of reader to be read from.</typeparam>
	/// <typeparam name="TWriterStream">The type of reader to be read from.</typeparam>
	// Token: 0x02000034 RID: 52
	public abstract class SpatialFormatter<TReaderStream, TWriterStream>
	{
		/// <summary>Initializes a new instance of the &lt;see cref="T:System.Spatial.SpatialFormatter`2" /&gt; class. </summary>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x06000162 RID: 354 RVA: 0x00004392 File Offset: 0x00002592
		protected SpatialFormatter(SpatialImplementation creator)
		{
			Util.CheckArgumentNull(creator, "creator");
			this.creator = creator;
		}

		/// <summary> Parses the input, and produces the object.</summary>
		/// <returns>The input.</returns>
		/// <param name="input">The input to be parsed.</param>
		/// <typeparam name="TResult">The type of object to produce.</typeparam>
		// Token: 0x06000163 RID: 355 RVA: 0x000043AC File Offset: 0x000025AC
		public TResult Read<TResult>(TReaderStream input) where TResult : class, ISpatial
		{
			KeyValuePair<SpatialPipeline, IShapeProvider> keyValuePair = this.MakeValidatingBuilder();
			IShapeProvider value = keyValuePair.Value;
			this.Read<TResult>(input, keyValuePair.Key);
			if (typeof(Geometry).IsAssignableFrom(typeof(TResult)))
			{
				return (TResult)((object)value.ConstructedGeometry);
			}
			return (TResult)((object)value.ConstructedGeography);
		}

		/// <summary> Parses the input, and produces the object.</summary>
		/// <param name="input">The input to be parsed.</param>
		/// <param name="pipeline">The pipeline to call during reading.</param>
		/// <typeparam name="TResult">The type of object to produce.</typeparam>
		// Token: 0x06000164 RID: 356 RVA: 0x00004408 File Offset: 0x00002608
		public void Read<TResult>(TReaderStream input, SpatialPipeline pipeline) where TResult : class, ISpatial
		{
			if (typeof(Geometry).IsAssignableFrom(typeof(TResult)))
			{
				this.ReadGeometry(input, pipeline);
				return;
			}
			this.ReadGeography(input, pipeline);
		}

		/// <summary> Creates a valid format from the spatial object.</summary>
		/// <param name="spatial">The object that the format is being created for.</param>
		/// <param name="writerStream">The stream to write the formatted object to.</param>
		// Token: 0x06000165 RID: 357 RVA: 0x00004438 File Offset: 0x00002638
		public void Write(ISpatial spatial, TWriterStream writerStream)
		{
			SpatialPipeline spatialPipeline = this.CreateWriter(writerStream);
			spatial.SendTo(spatialPipeline);
		}

		/// <summary> Creates the writerStream. </summary>
		/// <returns>The writerStream that was created.</returns>
		/// <param name="writerStream">The stream that should be written to.</param>
		// Token: 0x06000166 RID: 358
		public abstract SpatialPipeline CreateWriter(TWriterStream writerStream);

		/// <summary> Reads the Geography from the readerStream and call the appropriate pipeline methods.</summary>
		/// <param name="readerStream">The stream to read from.</param>
		/// <param name="pipeline">The pipeline to call based on what is read.</param>
		// Token: 0x06000167 RID: 359
		protected abstract void ReadGeography(TReaderStream readerStream, SpatialPipeline pipeline);

		/// <summary> Reads the Geometry from the readerStream and call the appropriate pipeline methods.</summary>
		/// <param name="readerStream">The stream to read from.</param>
		/// <param name="pipeline">The pipeline to call based on what is read.</param>
		// Token: 0x06000168 RID: 360
		protected abstract void ReadGeometry(TReaderStream readerStream, SpatialPipeline pipeline);

		/// <summary> Creates the builder that will be called by the parser to build the new type. </summary>
		/// <returns>The builder that was created.</returns>
		// Token: 0x06000169 RID: 361 RVA: 0x00004454 File Offset: 0x00002654
		protected KeyValuePair<SpatialPipeline, IShapeProvider> MakeValidatingBuilder()
		{
			SpatialBuilder spatialBuilder = this.creator.CreateBuilder();
			SpatialPipeline spatialPipeline = this.creator.CreateValidator();
			spatialPipeline.ChainTo(spatialBuilder);
			return new KeyValuePair<SpatialPipeline, IShapeProvider>(spatialPipeline, spatialBuilder);
		}

		/// <summary>
		/// The implementation that created this instance.
		/// </summary>
		// Token: 0x0400001E RID: 30
		private readonly SpatialImplementation creator;
	}
}
