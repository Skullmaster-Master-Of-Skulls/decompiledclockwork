using System;
using System.Collections.Generic;
using System.Spatial;

namespace Microsoft.Data.Spatial
{
	/// <summary>
	/// Semantically validate a GeoData
	/// </summary>
	/// <remarks>
	/// Grammar, states, and actions:
	/// <![CDATA[
	///     <Document> := SetSRID <Geometry> { Finish }
	///     <Geometry> := (Begin_Point <Point> | ... | Begin_FullGlobe (: verify depth = 1 :) <FullGlobe>)
	///     <Point> := [ BeginFigure 1 EndFigure ] 2 End
	///     <LineString> := [ BeginFigure 1 { LineTo } EndFigure (: verify 2+ points :) ] 2 End
	///     <Polygon> := { BeginFigure 1 { LineTo } EndFigure (: verify 4+ points and closed :) } End
	///     <MultiPoint> := { { SetSRID } Begin_Point <Point> } End
	///     <MultiLineString> := { { SetSRID } Begin_LineString <LineString> } End
	///     <MultiPolygon> := { { SetSRID } Begin_Polygon <Polygon> } End
	///     <GeometryCollection> := { { SetSRID } <Geometry> } End
	///     <FullGlobe> := End
	///     <CircularString> := [ BeginFigure 1 { AddCircularArc } EndFigure ] 2 End
	///     <CompoundCurve> := [ BeginFigure 1 { LineTo | AddCircularArc } EndFigure ] | <StructuredCompoundCurve> 2 End
	///     <StructuredCompoundCurve> := <StructuredCompoundCurveStart> { <StructuredCompoundCurvePart> } EndFigure
	///     <StructuredCompoundCurveStart> := AddSegmentLine 0 BeginFigure { LineTo } | AddSegmentArc 0 BeginFigure { AddCircularArc }
	///     <StructuredCompoundCurvePart> := AddSegmentLine { LineTo } | AddSegmentArc { AddCircularArc }
	///     <CurvePolygon> := { <CurvePolygonImplicitRing> | <CurvePolygonSimpleRing> | <CurvePolygonCompoundCurveRing> EndFigure (: verify closed and three distinct :)} End
	///     <CurvePolygonImplicitRing> := BeginFigure 1 { LineTo | AddCircularArc }
	///     <CurvePolygonSimpleRing> := StartSimpleRing 0 <CurvePolygonImplicitRing>
	///     <CurvePolygonCompoundCurveRing> := <CurvePolygonCompoundCurveRingStart> { <CurvePolygonCompoundCurveRingPart> }
	///     <CurvePolygonCompoundCurveRingStart> := AddSegmentLine 0 BeginFigure { LineTo } | AddSegmentArc 0 BeginFigure { AddCircularArc }
	///     <CurvePolygonCompoundCurveRingPart> := AddSegmentLine { LineTo } | AddSegmentArc { AddCircularArc }    
	/// ]]>
	/// </remarks>
	// Token: 0x02000069 RID: 105
	internal class SpatialValidatorImplementation : SpatialPipeline
	{
		/// <summary>
		/// Gets the draw geography.
		/// </summary>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060002AD RID: 685 RVA: 0x00007A1F File Offset: 0x00005C1F
		public override GeographyPipeline GeographyPipeline
		{
			get
			{
				return this.geographyValidatorInstance.GeographyPipeline;
			}
		}

		/// <summary>
		/// Gets the draw geometry.
		/// </summary>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060002AE RID: 686 RVA: 0x00007A2C File Offset: 0x00005C2C
		public override GeometryPipeline GeometryPipeline
		{
			get
			{
				return this.geometryValidatorInstance.GeometryPipeline;
			}
		}

		/// <summary>
		/// Max value for Longitude
		/// </summary>
		/// <remarks>
		/// ~263 radians converted to degrees
		/// </remarks>
		// Token: 0x040000B7 RID: 183
		internal const double MaxLongitude = 15069.0;

		/// <summary>
		/// Max value for latitude
		/// </summary>
		// Token: 0x040000B8 RID: 184
		internal const double MaxLatitude = 90.0;

		/// <summary>
		/// The DrawBoth derived instance of the geography Validator that is nested in this class
		/// </summary>
		// Token: 0x040000B9 RID: 185
		private readonly SpatialValidatorImplementation.NestedValidator geographyValidatorInstance = new SpatialValidatorImplementation.NestedValidator();

		/// <summary>
		/// The DrawBoth derived instance of the geometry Validator that is nested in this class
		/// </summary>
		// Token: 0x040000BA RID: 186
		private readonly SpatialValidatorImplementation.NestedValidator geometryValidatorInstance = new SpatialValidatorImplementation.NestedValidator();

		/// <summary>
		/// this is the actual validator, and derived from DrawBoth
		/// while the real SpatialValidator derives from DrawSpatial.
		/// We simple create an instance of this nested class and pass back
		/// the DrawGeometry, and DrawGeography when the outter classes DataSpatial
		/// properties are accessed.
		/// </summary>
		// Token: 0x0200006A RID: 106
		private class NestedValidator : DrawBoth
		{
			/// <summary>
			/// Constructs a new SpatialValidatorImplementation segment
			/// </summary>
			// Token: 0x060002B0 RID: 688 RVA: 0x00007A57 File Offset: 0x00005C57
			public NestedValidator()
			{
				this.InitializeObject();
			}

			/// <summary>
			/// Implemented by a subclass to handle the setting of a coordinate system
			/// </summary>
			/// <param name="coordinateSystem">the new coordinate system</param>
			/// <returns>the coordinate system to be passed down the pipeline</returns>
			// Token: 0x060002B1 RID: 689 RVA: 0x00007A74 File Offset: 0x00005C74
			protected override CoordinateSystem OnSetCoordinateSystem(CoordinateSystem coordinateSystem)
			{
				SpatialValidatorImplementation.NestedValidator.ValidatorState validatorState = this.stack.Peek();
				this.Execute(SpatialValidatorImplementation.NestedValidator.PipelineCall.SetCoordinateSystem);
				if (validatorState == SpatialValidatorImplementation.NestedValidator.CoordinateSystem)
				{
					this.validationCoordinateSystem = coordinateSystem;
				}
				else if (this.validationCoordinateSystem != coordinateSystem)
				{
					throw new FormatException(Strings.Validator_SridMismatch);
				}
				return coordinateSystem;
			}

			/// <summary>
			/// Implemented by a subclass to handle the start of drawing a Geography figure
			/// </summary>
			/// <param name="shape">the  shape to draw</param>
			/// <returns>the SpatialType to be passed down the pipeline</returns>
			// Token: 0x060002B2 RID: 690 RVA: 0x00007ABA File Offset: 0x00005CBA
			protected override SpatialType OnBeginGeography(SpatialType shape)
			{
				if (this.depth > 0 && !this.processingGeography)
				{
					throw new FormatException(Strings.Validator_UnexpectedGeometry);
				}
				this.processingGeography = true;
				this.BeginShape(shape);
				return shape;
			}

			/// <summary>
			/// Implemented by a subclass to handle the end of drawing a Geography figure
			/// </summary>
			// Token: 0x060002B3 RID: 691 RVA: 0x00007AE7 File Offset: 0x00005CE7
			protected override void OnEndGeography()
			{
				this.Execute(SpatialValidatorImplementation.NestedValidator.PipelineCall.End);
				if (!this.processingGeography)
				{
					throw new FormatException(Strings.Validator_UnexpectedGeometry);
				}
				this.depth--;
			}

			/// <summary>
			/// Implemented by a subclass to handle the start of drawing a Geometry figure
			/// </summary>
			/// <param name="shape">the  shape to draw</param>
			/// <returns>the SpatialType to be passed down the pipeline</returns>
			// Token: 0x060002B4 RID: 692 RVA: 0x00007B12 File Offset: 0x00005D12
			protected override SpatialType OnBeginGeometry(SpatialType shape)
			{
				if (this.depth > 0 && this.processingGeography)
				{
					throw new FormatException(Strings.Validator_UnexpectedGeography);
				}
				this.processingGeography = false;
				this.BeginShape(shape);
				return shape;
			}

			/// <summary>
			/// Implemented by a subclass to handle the end of drawing a Geometry figure
			/// </summary>
			// Token: 0x060002B5 RID: 693 RVA: 0x00007B3F File Offset: 0x00005D3F
			protected override void OnEndGeometry()
			{
				this.Execute(SpatialValidatorImplementation.NestedValidator.PipelineCall.End);
				if (this.processingGeography)
				{
					throw new FormatException(Strings.Validator_UnexpectedGeography);
				}
				this.depth--;
			}

			/// <summary>
			/// Implemented by a subclass to handle the start of a figure
			/// </summary>
			/// <param name="position">Next position</param>
			/// <returns>The position to be passed down the pipeline</returns>
			// Token: 0x060002B6 RID: 694 RVA: 0x00007B6A File Offset: 0x00005D6A
			protected override GeographyPosition OnBeginFigure(GeographyPosition position)
			{
				this.BeginFigure(new Action<double, double, double?, double?>(SpatialValidatorImplementation.NestedValidator.ValidateGeographyPosition), position.Latitude, position.Longitude, position.Z, position.M);
				return position;
			}

			/// <summary>
			/// Implemented by a subclass to handle the start of a figure
			/// </summary>
			/// <param name="position">Next position</param>
			/// <returns>The position to be passed down the pipeline</returns>
			// Token: 0x060002B7 RID: 695 RVA: 0x00007B97 File Offset: 0x00005D97
			protected override GeometryPosition OnBeginFigure(GeometryPosition position)
			{
				this.BeginFigure(new Action<double, double, double?, double?>(SpatialValidatorImplementation.NestedValidator.ValidateGeometryPosition), position.X, position.Y, position.Z, position.M);
				return position;
			}

			/// <summary>
			/// Implemented by a subclass to handle the end of a figure
			/// </summary>
			// Token: 0x060002B8 RID: 696 RVA: 0x00007BC4 File Offset: 0x00005DC4
			protected override void OnEndFigure()
			{
				this.Execute(SpatialValidatorImplementation.NestedValidator.PipelineCall.EndFigure);
			}

			/// <summary>
			/// Implemented by a subclass to return to its initial state
			/// </summary>
			// Token: 0x060002B9 RID: 697 RVA: 0x00007BCE File Offset: 0x00005DCE
			protected override void OnReset()
			{
				this.InitializeObject();
			}

			/// <summary>
			/// Implemented by a subclass to handle the addition of a waypoint to a Geography figure
			/// </summary>
			/// <param name="position">Next position</param>
			/// <returns>the GeographyPosition to be passed down the pipeline</returns>
			// Token: 0x060002BA RID: 698 RVA: 0x00007BD8 File Offset: 0x00005DD8
			protected override GeographyPosition OnLineTo(GeographyPosition position)
			{
				if (this.processingGeography)
				{
					SpatialValidatorImplementation.NestedValidator.ValidateGeographyPosition(position.Latitude, position.Longitude, position.Z, position.M);
				}
				this.AddControlPoint(position.Latitude, position.Longitude);
				if (!this.processingGeography)
				{
					throw new FormatException(Strings.Validator_UnexpectedGeometry);
				}
				return position;
			}

			/// <summary>
			/// Implemented by a subclass to handle the addition of a waypoint to a Geometry figure
			/// </summary>
			/// <param name="position">Next position</param>
			/// <returns>the GeometryPosition to be passed down the pipeline</returns>
			// Token: 0x060002BB RID: 699 RVA: 0x00007C30 File Offset: 0x00005E30
			protected override GeometryPosition OnLineTo(GeometryPosition position)
			{
				if (!this.processingGeography)
				{
					SpatialValidatorImplementation.NestedValidator.ValidateGeometryPosition(position.X, position.Y, position.Z, position.M);
				}
				this.AddControlPoint(position.X, position.Y);
				if (this.processingGeography)
				{
					throw new FormatException(Strings.Validator_UnexpectedGeography);
				}
				return position;
			}

			/// <summary>
			/// Test whether a double is finite
			/// </summary>
			/// <param name="value">The double value</param>
			/// <returns>True if the input double is not NaN or INF</returns>
			// Token: 0x060002BC RID: 700 RVA: 0x00007C88 File Offset: 0x00005E88
			private static bool IsFinite(double value)
			{
				return !double.IsNaN(value) && !double.IsInfinity(value);
			}

			/// <summary>
			/// Test whether a point is in valid format
			/// </summary>
			/// <param name="first">The first coordinate</param>
			/// <param name="second">The second coordinate</param>
			/// <param name="z">The z coordinate</param>
			/// <param name="m">The m coordinate</param>
			/// <returns>Whether the input coordinate is valid</returns>
			// Token: 0x060002BD RID: 701 RVA: 0x00007CA0 File Offset: 0x00005EA0
			private static bool IsPointValid(double first, double second, double? z, double? m)
			{
				return SpatialValidatorImplementation.NestedValidator.IsFinite(first) && SpatialValidatorImplementation.NestedValidator.IsFinite(second) && (z == null || SpatialValidatorImplementation.NestedValidator.IsFinite(z.Value)) && (m == null || SpatialValidatorImplementation.NestedValidator.IsFinite(m.Value));
			}

			/// <summary>
			/// Validate one position
			/// </summary>
			/// <param name="first">the first two dimensional co-ordinate</param>
			/// <param name="second">the second two dimensional co-ordinate</param>
			/// <param name="z">the altitude</param>
			/// <param name="m">the measure</param>
			// Token: 0x060002BE RID: 702 RVA: 0x00007CED File Offset: 0x00005EED
			private static void ValidateOnePosition(double first, double second, double? z, double? m)
			{
				if (!SpatialValidatorImplementation.NestedValidator.IsPointValid(first, second, z, m))
				{
					throw new FormatException(Strings.Validator_InvalidPointCoordinate(first, second, z, m));
				}
			}

			/// <summary>
			/// Validate one Geography position
			/// </summary>
			/// <param name="latitude">the latitude</param>
			/// <param name="longitude">the longitude</param>
			/// <param name="z">the altitude</param>
			/// <param name="m">the measure</param>
			// Token: 0x060002BF RID: 703 RVA: 0x00007D1D File Offset: 0x00005F1D
			private static void ValidateGeographyPosition(double latitude, double longitude, double? z, double? m)
			{
				SpatialValidatorImplementation.NestedValidator.ValidateOnePosition(latitude, longitude, z, m);
				if (!SpatialValidatorImplementation.NestedValidator.IsLatitudeValid(latitude))
				{
					throw new FormatException(Strings.Validator_InvalidLatitudeCoordinate(latitude));
				}
				if (!SpatialValidatorImplementation.NestedValidator.IsLongitudeValid(longitude))
				{
					throw new FormatException(Strings.Validator_InvalidLongitudeCoordinate(longitude));
				}
			}

			/// <summary>
			/// Validate one Geography position
			/// </summary>
			/// <param name="x">the x coordinate</param>
			/// <param name="y">the y coordinate</param>
			/// <param name="z">the altitude</param>
			/// <param name="m">the measure</param>
			// Token: 0x060002C0 RID: 704 RVA: 0x00007D5A File Offset: 0x00005F5A
			private static void ValidateGeometryPosition(double x, double y, double? z, double? m)
			{
				SpatialValidatorImplementation.NestedValidator.ValidateOnePosition(x, y, z, m);
			}

			/// <summary>
			/// Test whether a latitude value is within acceptable range
			/// </summary>
			/// <param name="latitude">The latitude value</param>
			/// <returns>True if the latitude value is within range</returns>
			// Token: 0x060002C1 RID: 705 RVA: 0x00007D65 File Offset: 0x00005F65
			private static bool IsLatitudeValid(double latitude)
			{
				return latitude >= -90.0 && latitude <= 90.0;
			}

			/// <summary>
			/// Test whether a longitude value is within acceptable range
			/// </summary>
			/// <param name="longitude">The longitude value</param>
			/// <returns>True if the longitude value is within range</returns>
			// Token: 0x060002C2 RID: 706 RVA: 0x00007D84 File Offset: 0x00005F84
			private static bool IsLongitudeValid(double longitude)
			{
				return longitude >= -15069.0 && longitude <= 15069.0;
			}

			/// <summary>
			/// Validate a Geography polygon
			/// </summary>
			/// <param name="numOfPoints">The number of points in the ring</param>
			/// <param name="initialFirstCoordinate">its first latitude</param>
			/// <param name="initialSecondCoordinate">it first longitued</param>
			/// <param name="mostRecentFirstCoordinate">its last latitude</param>
			/// <param name="mostRecentSecondCoordinate">its last longitude</param>
			// Token: 0x060002C3 RID: 707 RVA: 0x00007DA3 File Offset: 0x00005FA3
			private static void ValidateGeographyPolygon(int numOfPoints, double initialFirstCoordinate, double initialSecondCoordinate, double mostRecentFirstCoordinate, double mostRecentSecondCoordinate)
			{
				if (numOfPoints < 4 || initialFirstCoordinate != mostRecentFirstCoordinate || !SpatialValidatorImplementation.NestedValidator.AreLongitudesEqual(initialSecondCoordinate, mostRecentSecondCoordinate))
				{
					throw new FormatException(Strings.Validator_InvalidPolygonPoints);
				}
			}

			/// <summary>
			/// Validate a Geometry polygon
			/// </summary>
			/// <param name="numOfPoints">The number of points in the ring</param>
			/// <param name="initialFirstCoordinate">its first x</param>
			/// <param name="initialSecondCoordinate">it first y</param>
			/// <param name="mostRecentFirstCoordinate">its last x</param>
			/// <param name="mostRecentSecondCoordinate">its last y</param>
			// Token: 0x060002C4 RID: 708 RVA: 0x00007DC2 File Offset: 0x00005FC2
			private static void ValidateGeometryPolygon(int numOfPoints, double initialFirstCoordinate, double initialSecondCoordinate, double mostRecentFirstCoordinate, double mostRecentSecondCoordinate)
			{
				if (numOfPoints < 4 || initialFirstCoordinate != mostRecentFirstCoordinate || initialSecondCoordinate != mostRecentSecondCoordinate)
				{
					throw new FormatException(Strings.Validator_InvalidPolygonPoints);
				}
			}

			/// <summary>
			/// Test whether two longitude values are equal
			/// </summary>
			/// <param name="left">Left longitude</param>
			/// <param name="right">Right longitude</param>
			/// <returns>True if the two longitudes are equals</returns>
			// Token: 0x060002C5 RID: 709 RVA: 0x00007DDC File Offset: 0x00005FDC
			private static bool AreLongitudesEqual(double left, double right)
			{
				return left == right || (left - right) % 360.0 == 0.0;
			}

			/// <summary>
			/// Begins the figure.
			/// </summary>
			/// <param name="validate">The validate action.</param>
			/// <param name="x">The x.</param>
			/// <param name="y">The y.</param>
			/// <param name="z">The z.</param>
			/// <param name="m">The m.</param>
			// Token: 0x060002C6 RID: 710 RVA: 0x00007DFC File Offset: 0x00005FFC
			private void BeginFigure(Action<double, double, double?, double?> validate, double x, double y, double? z, double? m)
			{
				validate(x, y, z, m);
				this.Execute(SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginFigure);
				this.pointCount = 0;
				this.TrackPosition(x, y);
			}

			/// <summary>
			/// Begin drawing a spatial object
			/// </summary>
			/// <param name="type">The spatial type of the object</param>
			// Token: 0x060002C7 RID: 711 RVA: 0x00007E24 File Offset: 0x00006024
			private void BeginShape(SpatialType type)
			{
				this.depth++;
				switch (type)
				{
				case SpatialType.Point:
					this.Execute(SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginPoint);
					return;
				case SpatialType.LineString:
					this.Execute(SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginLineString);
					return;
				case SpatialType.Polygon:
					this.Execute(SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginPolygon);
					return;
				case SpatialType.MultiPoint:
					this.Execute(SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginMultiPoint);
					return;
				case SpatialType.MultiLineString:
					this.Execute(SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginMultiLineString);
					return;
				case SpatialType.MultiPolygon:
					this.Execute(SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginMultiPolygon);
					return;
				case SpatialType.Collection:
					this.Execute(SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginCollection);
					return;
				case SpatialType.FullGlobe:
					if (!this.processingGeography)
					{
						throw new FormatException(Strings.Validator_InvalidType(type));
					}
					this.Execute(SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginFullGlobe);
					return;
				}
				throw new FormatException(Strings.Validator_InvalidType(type));
			}

			/// <summary>
			///  Add a control point to the current figure.
			/// </summary>
			/// <param name="first">the first coordinate</param>
			/// <param name="second">the second coordinate</param>
			// Token: 0x060002C8 RID: 712 RVA: 0x00007EE1 File Offset: 0x000060E1
			private void AddControlPoint(double first, double second)
			{
				this.Execute(SpatialValidatorImplementation.NestedValidator.PipelineCall.LineTo);
				this.TrackPosition(first, second);
			}

			/// <summary>
			/// Tracks the position.
			/// </summary>
			/// <param name="first">The first.</param>
			/// <param name="second">The second.</param>
			// Token: 0x060002C9 RID: 713 RVA: 0x00007EF3 File Offset: 0x000060F3
			private void TrackPosition(double first, double second)
			{
				if (this.pointCount == 0)
				{
					this.initialFirstCoordinate = first;
					this.initialSecondCoordinate = second;
				}
				this.mostRecentFirstCoordinate = first;
				this.mostRecentSecondCoordinate = second;
				this.pointCount++;
			}

			/// <summary>
			/// Transit into a new state
			/// </summary>
			/// <param name="transition">The state to transit into</param>
			// Token: 0x060002CA RID: 714 RVA: 0x00007F28 File Offset: 0x00006128
			private void Execute(SpatialValidatorImplementation.NestedValidator.PipelineCall transition)
			{
				SpatialValidatorImplementation.NestedValidator.ValidatorState validatorState = this.stack.Peek();
				validatorState.ValidateTransition(transition, this);
			}

			/// <summary>
			///  initialize the object to a fresh clean smelling state
			/// </summary>
			// Token: 0x060002CB RID: 715 RVA: 0x00007F4C File Offset: 0x0000614C
			private void InitializeObject()
			{
				this.depth = 0;
				this.initialFirstCoordinate = 0.0;
				this.initialSecondCoordinate = 0.0;
				this.mostRecentFirstCoordinate = 0.0;
				this.mostRecentSecondCoordinate = 0.0;
				this.pointCount = 0;
				this.validationCoordinateSystem = null;
				this.ringCount = 0;
				this.stack.Clear();
				this.stack.Push(SpatialValidatorImplementation.NestedValidator.CoordinateSystem);
			}

			/// <summary>
			/// Push a new state onto the stack
			/// </summary>
			/// <param name="state">The new state</param>
			// Token: 0x060002CC RID: 716 RVA: 0x00007FCC File Offset: 0x000061CC
			private void Call(SpatialValidatorImplementation.NestedValidator.ValidatorState state)
			{
				if (this.stack.Count > 28)
				{
					throw new FormatException(Strings.Validator_NestingOverflow(28));
				}
				this.stack.Push(state);
			}

			/// <summary>
			/// Pop a state from the stack
			/// </summary>
			// Token: 0x060002CD RID: 717 RVA: 0x00007FFB File Offset: 0x000061FB
			private void Return()
			{
				this.stack.Pop();
			}

			/// <summary>
			/// Replace the current state on the stack with the new state
			/// </summary>
			/// <param name="state">The new state</param>
			// Token: 0x060002CE RID: 718 RVA: 0x00008009 File Offset: 0x00006209
			private void Jump(SpatialValidatorImplementation.NestedValidator.ValidatorState state)
			{
				this.stack.Pop();
				this.stack.Push(state);
			}

			/// <summary>
			/// Geometry Functional Specification 3.2.3.4
			/// Max Geometry Collection Depth
			/// </summary>
			// Token: 0x040000BB RID: 187
			private const int MaxGeometryCollectionDepth = 28;

			/// <summary>
			/// Set coordinate system
			/// </summary>
			// Token: 0x040000BC RID: 188
			private static readonly SpatialValidatorImplementation.NestedValidator.ValidatorState CoordinateSystem = new SpatialValidatorImplementation.NestedValidator.SetCoordinateSystemState();

			/// <summary>
			/// BeginGeo
			/// </summary>
			// Token: 0x040000BD RID: 189
			private static readonly SpatialValidatorImplementation.NestedValidator.ValidatorState BeginSpatial = new SpatialValidatorImplementation.NestedValidator.BeginGeoState();

			/// <summary>
			/// Starting a point
			/// </summary>
			// Token: 0x040000BE RID: 190
			private static readonly SpatialValidatorImplementation.NestedValidator.ValidatorState PointStart = new SpatialValidatorImplementation.NestedValidator.PointStartState();

			/// <summary>
			/// Building a point
			/// </summary>
			// Token: 0x040000BF RID: 191
			private static readonly SpatialValidatorImplementation.NestedValidator.ValidatorState PointBuilding = new SpatialValidatorImplementation.NestedValidator.PointBuildingState();

			/// <summary>
			/// Ending a point
			/// </summary>
			// Token: 0x040000C0 RID: 192
			private static readonly SpatialValidatorImplementation.NestedValidator.ValidatorState PointEnd = new SpatialValidatorImplementation.NestedValidator.PointEndState();

			/// <summary>
			/// Starting a LineString
			/// </summary>
			// Token: 0x040000C1 RID: 193
			private static readonly SpatialValidatorImplementation.NestedValidator.ValidatorState LineStringStart = new SpatialValidatorImplementation.NestedValidator.LineStringStartState();

			/// <summary>
			/// Building a LineString
			/// </summary>
			// Token: 0x040000C2 RID: 194
			private static readonly SpatialValidatorImplementation.NestedValidator.ValidatorState LineStringBuilding = new SpatialValidatorImplementation.NestedValidator.LineStringBuildingState();

			/// <summary>
			/// Ending a LineString
			/// </summary>
			// Token: 0x040000C3 RID: 195
			private static readonly SpatialValidatorImplementation.NestedValidator.ValidatorState LineStringEnd = new SpatialValidatorImplementation.NestedValidator.LineStringEndState();

			/// <summary>
			/// Starting a Polygon
			/// </summary>
			// Token: 0x040000C4 RID: 196
			private static readonly SpatialValidatorImplementation.NestedValidator.ValidatorState PolygonStart = new SpatialValidatorImplementation.NestedValidator.PolygonStartState();

			/// <summary>
			/// Building a Polygon
			/// </summary>
			// Token: 0x040000C5 RID: 197
			private static readonly SpatialValidatorImplementation.NestedValidator.ValidatorState PolygonBuilding = new SpatialValidatorImplementation.NestedValidator.PolygonBuildingState();

			/// <summary>
			/// Starting a MultiPoint
			/// </summary>
			// Token: 0x040000C6 RID: 198
			private static readonly SpatialValidatorImplementation.NestedValidator.ValidatorState MultiPoint = new SpatialValidatorImplementation.NestedValidator.MultiPointState();

			/// <summary>
			/// Starting a LineString
			/// </summary>
			// Token: 0x040000C7 RID: 199
			private static readonly SpatialValidatorImplementation.NestedValidator.ValidatorState MultiLineString = new SpatialValidatorImplementation.NestedValidator.MultiLineStringState();

			/// <summary>
			/// Starting a MultiPolygon
			/// </summary>
			// Token: 0x040000C8 RID: 200
			private static readonly SpatialValidatorImplementation.NestedValidator.ValidatorState MultiPolygon = new SpatialValidatorImplementation.NestedValidator.MultiPolygonState();

			/// <summary>
			/// Starting a Collection
			/// </summary>
			// Token: 0x040000C9 RID: 201
			private static readonly SpatialValidatorImplementation.NestedValidator.ValidatorState Collection = new SpatialValidatorImplementation.NestedValidator.CollectionState();

			/// <summary>
			/// Starting a FullGlobe
			/// </summary>
			// Token: 0x040000CA RID: 202
			private static readonly SpatialValidatorImplementation.NestedValidator.ValidatorState FullGlobe = new SpatialValidatorImplementation.NestedValidator.FullGlobeState();

			/// <summary>
			/// States
			/// </summary>
			// Token: 0x040000CB RID: 203
			private readonly Stack<SpatialValidatorImplementation.NestedValidator.ValidatorState> stack = new Stack<SpatialValidatorImplementation.NestedValidator.ValidatorState>(16);

			/// <summary>
			/// CoordinateSystem
			/// </summary>
			// Token: 0x040000CC RID: 204
			private CoordinateSystem validationCoordinateSystem;

			/// <summary>
			/// Number of rings in a polygon
			/// </summary>
			// Token: 0x040000CD RID: 205
			private int ringCount;

			/// <summary>
			/// First point's X coordinate
			/// </summary>
			// Token: 0x040000CE RID: 206
			private double initialFirstCoordinate;

			/// <summary>
			/// First point's Y coordinate
			/// </summary>
			// Token: 0x040000CF RID: 207
			private double initialSecondCoordinate;

			/// <summary>
			/// Last point's X coordinate
			/// </summary>
			// Token: 0x040000D0 RID: 208
			private double mostRecentFirstCoordinate;

			/// <summary>
			/// Last point's Y coordinate
			/// </summary>
			// Token: 0x040000D1 RID: 209
			private double mostRecentSecondCoordinate;

			/// <summary>
			/// we are validating a geography stream
			/// </summary>
			// Token: 0x040000D2 RID: 210
			private bool processingGeography;

			/// <summary>
			/// Number of points in the GeoData
			/// </summary>
			// Token: 0x040000D3 RID: 211
			private int pointCount;

			/// <summary>
			/// Stack depth
			/// </summary>
			// Token: 0x040000D4 RID: 212
			private int depth;

			/// <summary>
			/// Calls to the pipeline interface Represented as state transition
			/// </summary>
			// Token: 0x0200006B RID: 107
			private enum PipelineCall
			{
				/// <summary>
				/// Set CoordinateSystem
				/// </summary>
				// Token: 0x040000D6 RID: 214
				SetCoordinateSystem,
				/// <summary>
				/// BeginGeo()
				/// </summary>
				/// <remarks>fake transition, just for exception</remarks>
				// Token: 0x040000D7 RID: 215
				Begin,
				/// <summary>
				/// BeginGeo(point)
				/// </summary>
				// Token: 0x040000D8 RID: 216
				BeginPoint,
				/// <summary>
				/// BeginGeo(LineString)
				/// </summary>
				// Token: 0x040000D9 RID: 217
				BeginLineString,
				/// <summary>
				/// BeginGeo(Polygon)
				/// </summary>
				// Token: 0x040000DA RID: 218
				BeginPolygon,
				/// <summary>
				/// BeginGeo(MultiPoint)
				/// </summary>
				// Token: 0x040000DB RID: 219
				BeginMultiPoint,
				/// <summary>
				/// BeginGeo(MultiLineString)
				/// </summary>
				// Token: 0x040000DC RID: 220
				BeginMultiLineString,
				/// <summary>
				/// BeginGeo(MultiPolygon)
				/// </summary>
				// Token: 0x040000DD RID: 221
				BeginMultiPolygon,
				/// <summary>
				/// BeginGeo(Collection)
				/// </summary>
				// Token: 0x040000DE RID: 222
				BeginCollection,
				/// <summary>
				/// BeginGeo(FullGlobe)
				/// </summary>
				// Token: 0x040000DF RID: 223
				BeginFullGlobe,
				/// <summary>
				/// BeginFigure
				/// </summary>
				// Token: 0x040000E0 RID: 224
				BeginFigure,
				/// <summary>
				/// LineTo
				/// </summary>
				// Token: 0x040000E1 RID: 225
				LineTo,
				/// <summary>
				/// EndFigure
				/// </summary>
				// Token: 0x040000E2 RID: 226
				EndFigure,
				/// <summary>
				/// EndGeo
				/// </summary>
				// Token: 0x040000E3 RID: 227
				End
			}

			/// <summary>
			/// SpatialValidatorImplementation State
			/// </summary>
			// Token: 0x0200006C RID: 108
			private abstract class ValidatorState
			{
				/// <summary>
				/// Validate a call to the pipeline interface (a state transition)
				/// </summary>
				/// <param name="transition">The transition</param>
				/// <param name="validator">The validator instance</param>
				// Token: 0x060002D0 RID: 720
				internal abstract void ValidateTransition(SpatialValidatorImplementation.NestedValidator.PipelineCall transition, SpatialValidatorImplementation.NestedValidator validator);

				/// <summary>
				/// Throw an incorrect state exception
				/// </summary>
				/// <param name="transition">The expected state</param>
				/// <param name="actual">The actual state</param>
				// Token: 0x060002D1 RID: 721 RVA: 0x000080C7 File Offset: 0x000062C7
				protected static void ThrowExpected(SpatialValidatorImplementation.NestedValidator.PipelineCall transition, SpatialValidatorImplementation.NestedValidator.PipelineCall actual)
				{
					throw new FormatException(Strings.Validator_UnexpectedCall(transition, actual));
				}

				/// <summary>
				/// Throw an incorrect state exception
				/// </summary>
				/// <param name="transition1">The expected state1</param>
				/// <param name="transition2">The expected state2</param>
				/// <param name="actual">The actual state</param>
				// Token: 0x060002D2 RID: 722 RVA: 0x000080DF File Offset: 0x000062DF
				protected static void ThrowExpected(SpatialValidatorImplementation.NestedValidator.PipelineCall transition1, SpatialValidatorImplementation.NestedValidator.PipelineCall transition2, SpatialValidatorImplementation.NestedValidator.PipelineCall actual)
				{
					throw new FormatException(Strings.Validator_UnexpectedCall2(transition1, transition2, actual));
				}

				/// <summary>
				/// Throw an incorrect state exception
				/// </summary>
				/// <param name="transition1">The expected state1</param>
				/// <param name="transition2">The expected state2</param>
				/// <param name="transition3">The expected state3</param>
				/// <param name="actual">The actual state</param>
				// Token: 0x060002D3 RID: 723 RVA: 0x000080FD File Offset: 0x000062FD
				protected static void ThrowExpected(SpatialValidatorImplementation.NestedValidator.PipelineCall transition1, SpatialValidatorImplementation.NestedValidator.PipelineCall transition2, SpatialValidatorImplementation.NestedValidator.PipelineCall transition3, SpatialValidatorImplementation.NestedValidator.PipelineCall actual)
				{
					throw new FormatException(Strings.Validator_UnexpectedCall2(transition1 + ", " + transition2, transition3, actual));
				}
			}

			/// <summary>
			/// SetCoordinateSystem State
			/// Validator is currently waiting for a SetCoordinateSystemCall
			/// </summary>
			// Token: 0x0200006D RID: 109
			private class SetCoordinateSystemState : SpatialValidatorImplementation.NestedValidator.ValidatorState
			{
				/// <summary>
				/// Validate a call to the pipeline interface (a state transition)
				/// </summary>
				/// <param name="transition">The transition</param>
				/// <param name="validator">The validator instance</param>
				// Token: 0x060002D5 RID: 725 RVA: 0x00008134 File Offset: 0x00006334
				internal override void ValidateTransition(SpatialValidatorImplementation.NestedValidator.PipelineCall transition, SpatialValidatorImplementation.NestedValidator validator)
				{
					if (transition == SpatialValidatorImplementation.NestedValidator.PipelineCall.SetCoordinateSystem)
					{
						validator.Call(SpatialValidatorImplementation.NestedValidator.BeginSpatial);
						return;
					}
					SpatialValidatorImplementation.NestedValidator.ValidatorState.ThrowExpected(SpatialValidatorImplementation.NestedValidator.PipelineCall.SetCoordinateSystem, transition);
				}
			}

			/// <summary>
			/// Beginning a GeoData
			/// Validator is currently waiting for a BeginGeo() call
			/// </summary>
			// Token: 0x0200006E RID: 110
			private class BeginGeoState : SpatialValidatorImplementation.NestedValidator.ValidatorState
			{
				/// <summary>
				/// Validate a call to the pipeline interface (a state transition)
				/// </summary>
				/// <param name="transition">The transition</param>
				/// <param name="validator">The validator instance</param>
				// Token: 0x060002D7 RID: 727 RVA: 0x00008164 File Offset: 0x00006364
				internal override void ValidateTransition(SpatialValidatorImplementation.NestedValidator.PipelineCall transition, SpatialValidatorImplementation.NestedValidator validator)
				{
					switch (transition)
					{
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginPoint:
						validator.Jump(SpatialValidatorImplementation.NestedValidator.PointStart);
						return;
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginLineString:
						validator.Jump(SpatialValidatorImplementation.NestedValidator.LineStringStart);
						return;
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginPolygon:
						validator.Jump(SpatialValidatorImplementation.NestedValidator.PolygonStart);
						return;
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginMultiPoint:
						validator.Jump(SpatialValidatorImplementation.NestedValidator.MultiPoint);
						return;
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginMultiLineString:
						validator.Jump(SpatialValidatorImplementation.NestedValidator.MultiLineString);
						return;
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginMultiPolygon:
						validator.Jump(SpatialValidatorImplementation.NestedValidator.MultiPolygon);
						return;
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginCollection:
						validator.Jump(SpatialValidatorImplementation.NestedValidator.Collection);
						return;
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginFullGlobe:
						if (validator.depth != 1)
						{
							throw new FormatException(Strings.Validator_FullGlobeInCollection);
						}
						validator.Jump(SpatialValidatorImplementation.NestedValidator.FullGlobe);
						return;
					default:
						SpatialValidatorImplementation.NestedValidator.ValidatorState.ThrowExpected(SpatialValidatorImplementation.NestedValidator.PipelineCall.Begin, transition);
						return;
					}
				}
			}

			/// <summary>
			/// Point Start State
			/// After BeginGeo(Point), waiting for BeginFigure() or EndGeo()
			/// </summary>
			// Token: 0x0200006F RID: 111
			private class PointStartState : SpatialValidatorImplementation.NestedValidator.ValidatorState
			{
				/// <summary>
				/// Validate a call to the pipeline interface (a state transition)
				/// </summary>
				/// <param name="transition">The transition</param>
				/// <param name="validator">The validator instance</param>
				// Token: 0x060002D9 RID: 729 RVA: 0x00008220 File Offset: 0x00006420
				internal override void ValidateTransition(SpatialValidatorImplementation.NestedValidator.PipelineCall transition, SpatialValidatorImplementation.NestedValidator validator)
				{
					if (transition == SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginFigure)
					{
						validator.Jump(SpatialValidatorImplementation.NestedValidator.PointBuilding);
						return;
					}
					if (transition != SpatialValidatorImplementation.NestedValidator.PipelineCall.End)
					{
						SpatialValidatorImplementation.NestedValidator.ValidatorState.ThrowExpected(SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginFigure, SpatialValidatorImplementation.NestedValidator.PipelineCall.End, transition);
						return;
					}
					validator.Return();
				}
			}

			/// <summary>
			/// Point Building State
			/// After BeginFigure(), waiting for EndFigure() immediately
			/// </summary>
			// Token: 0x02000070 RID: 112
			private class PointBuildingState : SpatialValidatorImplementation.NestedValidator.ValidatorState
			{
				/// <summary>
				/// Validate a call to the pipeline interface (a state transition)
				/// </summary>
				/// <param name="transition">The transition</param>
				/// <param name="validator">The validator instance</param>
				// Token: 0x060002DB RID: 731 RVA: 0x00008260 File Offset: 0x00006460
				internal override void ValidateTransition(SpatialValidatorImplementation.NestedValidator.PipelineCall transition, SpatialValidatorImplementation.NestedValidator validator)
				{
					switch (transition)
					{
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.LineTo:
						if (validator.pointCount != 0)
						{
							SpatialValidatorImplementation.NestedValidator.ValidatorState.ThrowExpected(SpatialValidatorImplementation.NestedValidator.PipelineCall.EndFigure, transition);
						}
						return;
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.EndFigure:
						if (validator.pointCount == 0)
						{
							SpatialValidatorImplementation.NestedValidator.ValidatorState.ThrowExpected(SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginFigure, transition);
						}
						validator.Jump(SpatialValidatorImplementation.NestedValidator.PointEnd);
						return;
					default:
						SpatialValidatorImplementation.NestedValidator.ValidatorState.ThrowExpected(SpatialValidatorImplementation.NestedValidator.PipelineCall.EndFigure, transition);
						return;
					}
				}
			}

			/// <summary>
			/// Point End State
			/// After EndFigure() for a point, waiting for EndGeo()
			/// </summary>
			// Token: 0x02000071 RID: 113
			private class PointEndState : SpatialValidatorImplementation.NestedValidator.ValidatorState
			{
				/// <summary>
				/// Validate a call to the pipeline interface (a state transition)
				/// </summary>
				/// <param name="transition">The transition</param>
				/// <param name="validator">The validator instance</param>
				// Token: 0x060002DD RID: 733 RVA: 0x000082C0 File Offset: 0x000064C0
				internal override void ValidateTransition(SpatialValidatorImplementation.NestedValidator.PipelineCall transition, SpatialValidatorImplementation.NestedValidator validator)
				{
					if (transition == SpatialValidatorImplementation.NestedValidator.PipelineCall.End)
					{
						validator.Return();
						return;
					}
					SpatialValidatorImplementation.NestedValidator.ValidatorState.ThrowExpected(SpatialValidatorImplementation.NestedValidator.PipelineCall.End, transition);
				}
			}

			/// <summary>
			/// LineString Start state
			/// After BeginGeo(LineString), waiting for BeginFigure/EndGeo
			/// </summary>
			// Token: 0x02000072 RID: 114
			private class LineStringStartState : SpatialValidatorImplementation.NestedValidator.ValidatorState
			{
				/// <summary>
				/// Validate a call to the pipeline interface (a state transition)
				/// </summary>
				/// <param name="transition">The transition</param>
				/// <param name="validator">The validator instance</param>
				// Token: 0x060002DF RID: 735 RVA: 0x000082EC File Offset: 0x000064EC
				internal override void ValidateTransition(SpatialValidatorImplementation.NestedValidator.PipelineCall transition, SpatialValidatorImplementation.NestedValidator validator)
				{
					if (transition == SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginFigure)
					{
						validator.Jump(SpatialValidatorImplementation.NestedValidator.LineStringBuilding);
						return;
					}
					if (transition != SpatialValidatorImplementation.NestedValidator.PipelineCall.End)
					{
						SpatialValidatorImplementation.NestedValidator.ValidatorState.ThrowExpected(SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginFigure, SpatialValidatorImplementation.NestedValidator.PipelineCall.End, transition);
						return;
					}
					validator.Return();
				}
			}

			/// <summary>
			/// LineString Building State
			/// After BeginFigure() for a line
			/// Waiting for LineTo/EndFigure
			/// </summary>
			// Token: 0x02000073 RID: 115
			private class LineStringBuildingState : SpatialValidatorImplementation.NestedValidator.ValidatorState
			{
				/// <summary>
				/// Validate a call to the pipeline interface (a state transition)
				/// </summary>
				/// <param name="transition">The transition</param>
				/// <param name="validator">The validator instance</param>
				// Token: 0x060002E1 RID: 737 RVA: 0x0000832C File Offset: 0x0000652C
				internal override void ValidateTransition(SpatialValidatorImplementation.NestedValidator.PipelineCall transition, SpatialValidatorImplementation.NestedValidator validator)
				{
					switch (transition)
					{
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.LineTo:
						return;
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.EndFigure:
						if (validator.pointCount < 2)
						{
							throw new FormatException(Strings.Validator_LineStringNeedsTwoPoints);
						}
						validator.Jump(SpatialValidatorImplementation.NestedValidator.LineStringEnd);
						return;
					default:
						SpatialValidatorImplementation.NestedValidator.ValidatorState.ThrowExpected(SpatialValidatorImplementation.NestedValidator.PipelineCall.LineTo, SpatialValidatorImplementation.NestedValidator.PipelineCall.EndFigure, transition);
						return;
					}
				}
			}

			/// <summary>
			/// LineString End State
			/// After EndFigure() on Line
			/// Waiting for EndGeo
			/// </summary>
			// Token: 0x02000074 RID: 116
			private class LineStringEndState : SpatialValidatorImplementation.NestedValidator.ValidatorState
			{
				/// <summary>
				/// Validate a call to the pipeline interface (a state transition)
				/// </summary>
				/// <param name="transition">The transition</param>
				/// <param name="validator">The validator instance</param>
				// Token: 0x060002E3 RID: 739 RVA: 0x00008384 File Offset: 0x00006584
				internal override void ValidateTransition(SpatialValidatorImplementation.NestedValidator.PipelineCall transition, SpatialValidatorImplementation.NestedValidator validator)
				{
					if (transition == SpatialValidatorImplementation.NestedValidator.PipelineCall.End)
					{
						validator.Return();
						return;
					}
					SpatialValidatorImplementation.NestedValidator.ValidatorState.ThrowExpected(SpatialValidatorImplementation.NestedValidator.PipelineCall.End, transition);
				}
			}

			/// <summary>
			/// PolygonStart State
			/// After polygon started, waiting for Rings to build
			/// </summary>
			// Token: 0x02000075 RID: 117
			private class PolygonStartState : SpatialValidatorImplementation.NestedValidator.ValidatorState
			{
				/// <summary>
				/// Validate a call to the pipeline interface (a state transition)
				/// </summary>
				/// <param name="transition">The transition</param>
				/// <param name="validator">The validator instance</param>
				// Token: 0x060002E5 RID: 741 RVA: 0x000083B0 File Offset: 0x000065B0
				internal override void ValidateTransition(SpatialValidatorImplementation.NestedValidator.PipelineCall transition, SpatialValidatorImplementation.NestedValidator validator)
				{
					if (transition == SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginFigure)
					{
						validator.Jump(SpatialValidatorImplementation.NestedValidator.PolygonBuilding);
						return;
					}
					if (transition != SpatialValidatorImplementation.NestedValidator.PipelineCall.End)
					{
						SpatialValidatorImplementation.NestedValidator.ValidatorState.ThrowExpected(SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginFigure, SpatialValidatorImplementation.NestedValidator.PipelineCall.End, transition);
						return;
					}
					validator.ringCount = 0;
					validator.Return();
				}
			}

			/// <summary>
			/// Polygon Building State
			/// Drawing rings
			/// </summary>
			// Token: 0x02000076 RID: 118
			private class PolygonBuildingState : SpatialValidatorImplementation.NestedValidator.ValidatorState
			{
				/// <summary>
				/// Validate a call to the pipeline interface (a state transition)
				/// </summary>
				/// <param name="transition">The transition</param>
				/// <param name="validator">The validator instance</param>
				// Token: 0x060002E7 RID: 743 RVA: 0x000083F8 File Offset: 0x000065F8
				internal override void ValidateTransition(SpatialValidatorImplementation.NestedValidator.PipelineCall transition, SpatialValidatorImplementation.NestedValidator validator)
				{
					switch (transition)
					{
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.LineTo:
						return;
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.EndFigure:
						validator.ringCount++;
						if (validator.processingGeography)
						{
							SpatialValidatorImplementation.NestedValidator.ValidateGeographyPolygon(validator.pointCount, validator.initialFirstCoordinate, validator.initialSecondCoordinate, validator.mostRecentFirstCoordinate, validator.mostRecentSecondCoordinate);
						}
						else
						{
							SpatialValidatorImplementation.NestedValidator.ValidateGeometryPolygon(validator.pointCount, validator.initialFirstCoordinate, validator.initialSecondCoordinate, validator.mostRecentFirstCoordinate, validator.mostRecentSecondCoordinate);
						}
						validator.Jump(SpatialValidatorImplementation.NestedValidator.PolygonStart);
						return;
					default:
						SpatialValidatorImplementation.NestedValidator.ValidatorState.ThrowExpected(SpatialValidatorImplementation.NestedValidator.PipelineCall.LineTo, SpatialValidatorImplementation.NestedValidator.PipelineCall.EndFigure, transition);
						return;
					}
				}
			}

			/// <summary>
			/// MultiPoint State
			/// Inside a MultiPoint Container
			/// </summary>
			// Token: 0x02000077 RID: 119
			private class MultiPointState : SpatialValidatorImplementation.NestedValidator.ValidatorState
			{
				/// <summary>
				/// Validate a call to the pipeline interface (a state transition)
				/// </summary>
				/// <param name="transition">The transition</param>
				/// <param name="validator">The validator instance</param>
				// Token: 0x060002E9 RID: 745 RVA: 0x00008498 File Offset: 0x00006698
				internal override void ValidateTransition(SpatialValidatorImplementation.NestedValidator.PipelineCall transition, SpatialValidatorImplementation.NestedValidator validator)
				{
					switch (transition)
					{
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.SetCoordinateSystem:
						return;
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.Begin:
						break;
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginPoint:
						validator.Call(SpatialValidatorImplementation.NestedValidator.PointStart);
						return;
					default:
						if (transition == SpatialValidatorImplementation.NestedValidator.PipelineCall.End)
						{
							validator.Return();
							return;
						}
						break;
					}
					SpatialValidatorImplementation.NestedValidator.ValidatorState.ThrowExpected(SpatialValidatorImplementation.NestedValidator.PipelineCall.SetCoordinateSystem, SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginPoint, SpatialValidatorImplementation.NestedValidator.PipelineCall.End, transition);
				}
			}

			/// <summary>
			/// MultiLineString State
			/// Inside a MultiLineString container
			/// </summary>
			// Token: 0x02000078 RID: 120
			private class MultiLineStringState : SpatialValidatorImplementation.NestedValidator.ValidatorState
			{
				/// <summary>
				/// Validate a call to the pipeline interface (a state transition)
				/// </summary>
				/// <param name="transition">The transition</param>
				/// <param name="validator">The validator instance</param>
				// Token: 0x060002EB RID: 747 RVA: 0x000084E8 File Offset: 0x000066E8
				internal override void ValidateTransition(SpatialValidatorImplementation.NestedValidator.PipelineCall transition, SpatialValidatorImplementation.NestedValidator validator)
				{
					if (transition == SpatialValidatorImplementation.NestedValidator.PipelineCall.SetCoordinateSystem)
					{
						return;
					}
					if (transition == SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginLineString)
					{
						validator.Call(SpatialValidatorImplementation.NestedValidator.LineStringStart);
						return;
					}
					if (transition != SpatialValidatorImplementation.NestedValidator.PipelineCall.End)
					{
						SpatialValidatorImplementation.NestedValidator.ValidatorState.ThrowExpected(SpatialValidatorImplementation.NestedValidator.PipelineCall.SetCoordinateSystem, SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginLineString, SpatialValidatorImplementation.NestedValidator.PipelineCall.End, transition);
						return;
					}
					validator.Return();
				}
			}

			/// <summary>
			/// MultiPolygon State
			/// Inside a MultiPolygon container
			/// </summary>
			// Token: 0x02000079 RID: 121
			private class MultiPolygonState : SpatialValidatorImplementation.NestedValidator.ValidatorState
			{
				/// <summary>
				/// Validate a call to the pipeline interface (a state transition)
				/// </summary>
				/// <param name="transition">The transition</param>
				/// <param name="validator">The validator instance</param>
				// Token: 0x060002ED RID: 749 RVA: 0x0000852C File Offset: 0x0000672C
				internal override void ValidateTransition(SpatialValidatorImplementation.NestedValidator.PipelineCall transition, SpatialValidatorImplementation.NestedValidator validator)
				{
					if (transition == SpatialValidatorImplementation.NestedValidator.PipelineCall.SetCoordinateSystem)
					{
						return;
					}
					if (transition == SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginPolygon)
					{
						validator.Call(SpatialValidatorImplementation.NestedValidator.PolygonStart);
						return;
					}
					if (transition != SpatialValidatorImplementation.NestedValidator.PipelineCall.End)
					{
						SpatialValidatorImplementation.NestedValidator.ValidatorState.ThrowExpected(SpatialValidatorImplementation.NestedValidator.PipelineCall.SetCoordinateSystem, SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginPolygon, SpatialValidatorImplementation.NestedValidator.PipelineCall.End, transition);
						return;
					}
					validator.Return();
				}
			}

			/// <summary>
			/// Collection State
			/// Inside a Collection container
			/// </summary>
			// Token: 0x0200007A RID: 122
			private class CollectionState : SpatialValidatorImplementation.NestedValidator.ValidatorState
			{
				/// <summary>
				/// Validate a call to the pipeline interface (a state transition)
				/// </summary>
				/// <param name="transition">The transition</param>
				/// <param name="validator">The validator instance</param>
				// Token: 0x060002EF RID: 751 RVA: 0x00008570 File Offset: 0x00006770
				internal override void ValidateTransition(SpatialValidatorImplementation.NestedValidator.PipelineCall transition, SpatialValidatorImplementation.NestedValidator validator)
				{
					switch (transition)
					{
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.SetCoordinateSystem:
						return;
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginPoint:
						validator.Call(SpatialValidatorImplementation.NestedValidator.PointStart);
						return;
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginLineString:
						validator.Call(SpatialValidatorImplementation.NestedValidator.LineStringStart);
						return;
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginPolygon:
						validator.Call(SpatialValidatorImplementation.NestedValidator.PolygonStart);
						return;
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginMultiPoint:
						validator.Call(SpatialValidatorImplementation.NestedValidator.MultiPoint);
						return;
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginMultiLineString:
						validator.Call(SpatialValidatorImplementation.NestedValidator.MultiLineString);
						return;
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginMultiPolygon:
						validator.Call(SpatialValidatorImplementation.NestedValidator.MultiPolygon);
						return;
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginCollection:
						validator.Call(SpatialValidatorImplementation.NestedValidator.Collection);
						return;
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.BeginFullGlobe:
						throw new FormatException(Strings.Validator_FullGlobeInCollection);
					case SpatialValidatorImplementation.NestedValidator.PipelineCall.End:
						validator.Return();
						return;
					}
					SpatialValidatorImplementation.NestedValidator.ValidatorState.ThrowExpected(SpatialValidatorImplementation.NestedValidator.PipelineCall.SetCoordinateSystem, SpatialValidatorImplementation.NestedValidator.PipelineCall.Begin, SpatialValidatorImplementation.NestedValidator.PipelineCall.End, transition);
				}
			}

			/// <summary>
			/// FullGlobe state
			/// Inside a FullGlobe container
			/// </summary>
			// Token: 0x0200007B RID: 123
			private class FullGlobeState : SpatialValidatorImplementation.NestedValidator.ValidatorState
			{
				/// <summary>
				/// Validate a call to the pipeline interface (a state transition)
				/// </summary>
				/// <param name="transition">The transition</param>
				/// <param name="validator">The validator instance</param>
				// Token: 0x060002F1 RID: 753 RVA: 0x00008638 File Offset: 0x00006838
				internal override void ValidateTransition(SpatialValidatorImplementation.NestedValidator.PipelineCall transition, SpatialValidatorImplementation.NestedValidator validator)
				{
					if (transition == SpatialValidatorImplementation.NestedValidator.PipelineCall.End)
					{
						validator.Return();
						return;
					}
					throw new FormatException(Strings.Validator_FullGlobeCannotHaveElements);
				}
			}
		}
	}
}
