using System;
using System.Collections.Generic;
using System.Spatial;
using System.Xml;

namespace Microsoft.Data.Spatial
{
	/// <summary>
	/// Gml Writer
	/// </summary>
	// Token: 0x02000046 RID: 70
	internal sealed class GmlWriter : DrawBoth
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="writer">The Xml Writer to output to</param>
		// Token: 0x060001C8 RID: 456 RVA: 0x000052B2 File Offset: 0x000034B2
		public GmlWriter(XmlWriter writer)
		{
			this.writer = writer;
			this.OnReset();
		}

		/// <summary>
		/// Begin drawing a spatial object
		/// </summary>
		/// <param name="type">The spatial type of the object</param>
		/// <returns>The type to be passed down the pipeline</returns>
		// Token: 0x060001C9 RID: 457 RVA: 0x000052C7 File Offset: 0x000034C7
		protected override SpatialType OnBeginGeography(SpatialType type)
		{
			this.BeginGeo(type);
			return type;
		}

		/// <summary>
		/// Draw a point in the specified coordinate
		/// </summary>
		/// <param name="position">Next position</param>
		/// <returns>The position to be passed down the pipeline</returns>
		// Token: 0x060001CA RID: 458 RVA: 0x000052D1 File Offset: 0x000034D1
		protected override GeographyPosition OnLineTo(GeographyPosition position)
		{
			this.WritePoint(position.Latitude, position.Longitude, position.Z, position.M);
			return position;
		}

		/// <summary>
		/// Ends the current spatial object
		/// </summary>
		// Token: 0x060001CB RID: 459 RVA: 0x000052F2 File Offset: 0x000034F2
		protected override void OnEndGeography()
		{
			this.EndGeo();
		}

		/// <summary>
		/// Begin drawing a spatial object
		/// </summary>
		/// <param name="type">The spatial type of the object</param>
		/// <returns>The type to be passed down the pipeline</returns>
		// Token: 0x060001CC RID: 460 RVA: 0x000052FA File Offset: 0x000034FA
		protected override SpatialType OnBeginGeometry(SpatialType type)
		{
			this.BeginGeo(type);
			return type;
		}

		/// <summary>
		/// Draw a point in the specified coordinate
		/// </summary>
		/// <param name="position">Next position</param>
		/// <returns>The position to be passed down the pipeline</returns>
		// Token: 0x060001CD RID: 461 RVA: 0x00005304 File Offset: 0x00003504
		protected override GeometryPosition OnLineTo(GeometryPosition position)
		{
			this.WritePoint(position.X, position.Y, position.Z, position.M);
			return position;
		}

		/// <summary>
		/// Ends the current spatial object
		/// </summary>
		// Token: 0x060001CE RID: 462 RVA: 0x00005325 File Offset: 0x00003525
		protected override void OnEndGeometry()
		{
			this.EndGeo();
		}

		/// <summary>
		/// Set the coordinate system
		/// </summary>
		/// <param name="coordinateSystem">The CoordinateSystem</param>
		/// <returns>The coordinateSystem to be passed down the pipeline</returns>
		// Token: 0x060001CF RID: 463 RVA: 0x0000532D File Offset: 0x0000352D
		protected override CoordinateSystem OnSetCoordinateSystem(CoordinateSystem coordinateSystem)
		{
			this.currentCoordinateSystem = coordinateSystem;
			return coordinateSystem;
		}

		/// <summary>
		/// Begin drawing a figure
		/// </summary>
		/// <param name="position">Next position</param>
		/// <returns>The position to be passed down the pipeline</returns>
		// Token: 0x060001D0 RID: 464 RVA: 0x00005337 File Offset: 0x00003537
		protected override GeographyPosition OnBeginFigure(GeographyPosition position)
		{
			this.BeginFigure(position.Latitude, position.Longitude, position.Z, position.M);
			return position;
		}

		/// <summary>
		/// Begin drawing a figure
		/// </summary>
		/// <param name="position">Next position</param>
		/// <returns>The position to be passed down the pipeline</returns>
		// Token: 0x060001D1 RID: 465 RVA: 0x00005358 File Offset: 0x00003558
		protected override GeometryPosition OnBeginFigure(GeometryPosition position)
		{
			this.BeginFigure(position.X, position.Y, position.Z, position.M);
			return position;
		}

		/// <summary>
		/// Ends the current figure
		/// </summary>
		// Token: 0x060001D2 RID: 466 RVA: 0x00005379 File Offset: 0x00003579
		protected override void OnEndFigure()
		{
			if (this.parentStack.Peek() == SpatialType.Polygon)
			{
				this.writer.WriteEndElement();
				this.writer.WriteEndElement();
			}
		}

		/// <summary>
		/// Setup the pipeline for reuse
		/// </summary>
		// Token: 0x060001D3 RID: 467 RVA: 0x0000539F File Offset: 0x0000359F
		protected override void OnReset()
		{
			this.parentStack = new Stack<SpatialType>();
			this.coordinateSystemWritten = false;
			this.currentCoordinateSystem = null;
			this.figureWritten = false;
			this.shouldWriteContainerWrapper = false;
		}

		/// <summary>
		/// Begin a figure
		/// </summary>
		/// <param name="x">The first coordinate</param>
		/// <param name="y">The second coordinate</param>
		/// <param name="z">The optional third coordinate</param>
		/// <param name="m">The optional fourth coordinate</param>
		// Token: 0x060001D4 RID: 468 RVA: 0x000053C8 File Offset: 0x000035C8
		private void BeginFigure(double x, double y, double? z, double? m)
		{
			if (this.parentStack.Peek() == SpatialType.Polygon)
			{
				this.WriteStartElement(this.figureWritten ? "interior" : "exterior");
				this.WriteStartElement("LinearRing");
			}
			this.figureWritten = true;
			this.WritePoint(x, y, z, m);
		}

		/// <summary>
		/// Begin drawing a spatial object
		/// </summary>
		/// <param name="type">The spatial type of the object</param>
		// Token: 0x060001D5 RID: 469 RVA: 0x0000541C File Offset: 0x0000361C
		private void BeginGeo(SpatialType type)
		{
			if (this.shouldWriteContainerWrapper)
			{
				switch (this.parentStack.Peek())
				{
				case SpatialType.MultiPoint:
					this.WriteStartElement("pointMembers");
					break;
				case SpatialType.MultiLineString:
					this.WriteStartElement("curveMembers");
					break;
				case SpatialType.MultiPolygon:
					this.WriteStartElement("surfaceMembers");
					break;
				case SpatialType.Collection:
					this.WriteStartElement("geometryMembers");
					break;
				}
				this.shouldWriteContainerWrapper = false;
			}
			this.figureWritten = false;
			this.parentStack.Push(type);
			switch (type)
			{
			case SpatialType.Point:
				this.WriteStartElement("Point");
				goto IL_015A;
			case SpatialType.LineString:
				this.WriteStartElement("LineString");
				goto IL_015A;
			case SpatialType.Polygon:
				this.WriteStartElement("Polygon");
				goto IL_015A;
			case SpatialType.MultiPoint:
				this.shouldWriteContainerWrapper = true;
				this.WriteStartElement("MultiPoint");
				goto IL_015A;
			case SpatialType.MultiLineString:
				this.shouldWriteContainerWrapper = true;
				this.WriteStartElement("MultiCurve");
				goto IL_015A;
			case SpatialType.MultiPolygon:
				this.shouldWriteContainerWrapper = true;
				this.WriteStartElement("MultiSurface");
				goto IL_015A;
			case SpatialType.Collection:
				this.shouldWriteContainerWrapper = true;
				this.WriteStartElement("MultiGeometry");
				goto IL_015A;
			case SpatialType.FullGlobe:
				this.writer.WriteStartElement("FullGlobe", "http://schemas.microsoft.com/sqlserver/2011/geography");
				goto IL_015A;
			}
			throw new NotSupportedException(Strings.Validator_InvalidType(type));
			IL_015A:
			this.WriteCoordinateSystem();
		}

		/// <summary>
		/// Write the element with namespaces
		/// </summary>
		/// <param name="elementName">The element name</param>
		// Token: 0x060001D6 RID: 470 RVA: 0x00005589 File Offset: 0x00003789
		private void WriteStartElement(string elementName)
		{
			this.writer.WriteStartElement("gml", elementName, "http://www.opengis.net/gml");
		}

		/// <summary>
		/// Write coordinate system
		/// </summary>
		// Token: 0x060001D7 RID: 471 RVA: 0x000055A4 File Offset: 0x000037A4
		private void WriteCoordinateSystem()
		{
			if (!this.coordinateSystemWritten && this.currentCoordinateSystem != null)
			{
				this.coordinateSystemWritten = true;
				string text = "http://www.opengis.net/def/crs/EPSG/0/" + this.currentCoordinateSystem.Id;
				this.writer.WriteAttributeString("gml", "srsName", "http://www.opengis.net/gml", text);
			}
		}

		/// <summary>
		/// Write a Point
		/// </summary>
		/// <param name="x">The first coordinate</param>
		/// <param name="y">The second coordinate</param>
		/// <param name="z">The optional third coordinate</param>
		/// <param name="m">The optional fourth coordinate</param>
		// Token: 0x060001D8 RID: 472 RVA: 0x000055FC File Offset: 0x000037FC
		private void WritePoint(double x, double y, double? z, double? m)
		{
			this.WriteStartElement("pos");
			this.writer.WriteValue(x);
			this.writer.WriteValue(" ");
			this.writer.WriteValue(y);
			if (z != null)
			{
				this.writer.WriteValue(" ");
				this.writer.WriteValue(z.Value);
				if (m != null)
				{
					this.writer.WriteValue(" ");
					this.writer.WriteValue(m.Value);
				}
			}
			else if (m != null)
			{
				this.writer.WriteValue(" ");
				this.writer.WriteValue(double.NaN);
				this.writer.WriteValue(" ");
				this.writer.WriteValue(m.Value);
			}
			this.writer.WriteEndElement();
		}

		/// <summary>
		/// End Geography/Geometry
		/// </summary>
		// Token: 0x060001D9 RID: 473 RVA: 0x000056F0 File Offset: 0x000038F0
		private void EndGeo()
		{
			switch (this.parentStack.Pop())
			{
			case SpatialType.Point:
				if (!this.figureWritten)
				{
					this.WriteStartElement("pos");
					this.writer.WriteEndElement();
				}
				this.writer.WriteEndElement();
				return;
			case SpatialType.LineString:
				if (!this.figureWritten)
				{
					this.WriteStartElement("posList");
					this.writer.WriteEndElement();
				}
				this.writer.WriteEndElement();
				return;
			case SpatialType.Polygon:
			case SpatialType.FullGlobe:
				this.writer.WriteEndElement();
				break;
			case SpatialType.MultiPoint:
			case SpatialType.MultiLineString:
			case SpatialType.MultiPolygon:
			case SpatialType.Collection:
				if (!this.shouldWriteContainerWrapper)
				{
					this.writer.WriteEndElement();
				}
				this.writer.WriteEndElement();
				this.shouldWriteContainerWrapper = false;
				return;
			case (SpatialType)8:
			case (SpatialType)9:
			case (SpatialType)10:
				break;
			default:
				return;
			}
		}

		/// <summary>
		/// The underlying writer
		/// </summary>
		// Token: 0x04000042 RID: 66
		private XmlWriter writer;

		/// <summary>
		/// Stack of spatial types currently been built
		/// </summary>
		// Token: 0x04000043 RID: 67
		private Stack<SpatialType> parentStack;

		/// <summary>
		/// If an SRID has been written already.
		/// </summary>
		// Token: 0x04000044 RID: 68
		private bool coordinateSystemWritten;

		/// <summary>
		/// The Coordinate System to write
		/// </summary>
		// Token: 0x04000045 RID: 69
		private CoordinateSystem currentCoordinateSystem;

		/// <summary>
		/// Figure has been written to the current spatial type
		/// </summary>
		// Token: 0x04000046 RID: 70
		private bool figureWritten;

		/// <summary>
		/// Whether there are shapes written in the current container
		/// </summary>
		// Token: 0x04000047 RID: 71
		private bool shouldWriteContainerWrapper;
	}
}
