using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Spatial;

namespace Microsoft.Data.Spatial
{
	/// <summary>
	/// The spatial reader that can read from a pre parsed GeoJson payload
	/// </summary>
	// Token: 0x02000010 RID: 16
	internal class GeoJsonObjectReader : SpatialReader<IDictionary<string, object>>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Spatial.GeoJsonObjectReader" /> class.
		/// </summary>
		/// <param name="destination">The pipeline.</param>
		// Token: 0x060000B1 RID: 177 RVA: 0x00002DC2 File Offset: 0x00000FC2
		internal GeoJsonObjectReader(SpatialPipeline destination)
			: base(destination)
		{
		}

		/// <summary>
		/// Parses some serialized format that represents a geography value, passing the result down the pipeline.
		/// </summary>
		/// <param name="input">The jsonObject to read from.</param>
		// Token: 0x060000B2 RID: 178 RVA: 0x00002DCC File Offset: 0x00000FCC
		protected override void ReadGeographyImplementation(IDictionary<string, object> input)
		{
			TypeWashedPipeline typeWashedPipeline = new TypeWashedToGeographyLongLatPipeline(base.Destination);
			new GeoJsonObjectReader.SendToTypeWashedPipeline(typeWashedPipeline).SendToPipeline(input, true);
		}

		/// <summary>
		/// Parses some serialized format that represents a geometry value, passing the result down the pipeline.
		/// </summary>
		/// <param name="input">The jsonObject to read from.</param>
		// Token: 0x060000B3 RID: 179 RVA: 0x00002DF4 File Offset: 0x00000FF4
		protected override void ReadGeometryImplementation(IDictionary<string, object> input)
		{
			TypeWashedPipeline typeWashedPipeline = new TypeWashedToGeometryPipeline(base.Destination);
			new GeoJsonObjectReader.SendToTypeWashedPipeline(typeWashedPipeline).SendToPipeline(input, true);
		}

		/// <summary>
		/// A common way to call Geography and Geometry pipeline apis from the structured Json
		/// </summary>
		// Token: 0x02000011 RID: 17
		private class SendToTypeWashedPipeline
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:Microsoft.Data.Spatial.GeoJsonObjectReader.SendToTypeWashedPipeline" /> class.
			/// </summary>
			/// <param name="pipeline">Spatial pipeline that will receive the pipeline method calls.</param>
			// Token: 0x060000B4 RID: 180 RVA: 0x00002E1A File Offset: 0x0000101A
			internal SendToTypeWashedPipeline(TypeWashedPipeline pipeline)
			{
				this.pipeline = pipeline;
			}

			/// <summary>
			/// Translates a dictionary of parsed GeoJSON members and values into method calls on the spatial pipeline.
			/// </summary>
			/// <param name="members">Dictionary containing GeoJSON members and values.</param>
			/// <param name="requireSetCoordinates">Coordinate System must be set for this pipeline</param>
			// Token: 0x060000B5 RID: 181 RVA: 0x00002E2C File Offset: 0x0000102C
			internal void SendToPipeline(IDictionary<string, object> members, bool requireSetCoordinates)
			{
				SpatialType spatialType = GeoJsonObjectReader.SendToTypeWashedPipeline.GetSpatialType(members);
				int? num;
				if (!GeoJsonObjectReader.SendToTypeWashedPipeline.TryGetCoordinateSystemId(members, out num))
				{
					num = null;
				}
				if (requireSetCoordinates || num != null)
				{
					this.pipeline.SetCoordinateSystem(num);
				}
				string text;
				if (spatialType == SpatialType.Collection)
				{
					text = "geometries";
				}
				else
				{
					text = "coordinates";
				}
				IEnumerable memberValueAsJsonArray = GeoJsonObjectReader.SendToTypeWashedPipeline.GetMemberValueAsJsonArray(members, text);
				this.SendShape(spatialType, memberValueAsJsonArray);
			}

			/// <summary>
			/// Iterates over an object array, verifies that each element in the array is another array, and calls a delgate on the contained array.
			/// </summary>
			/// <param name="array">Array to iterate over.</param>
			/// <param name="send">Delegate to invoke for each element once it has been validated to be an array.</param>
			// Token: 0x060000B6 RID: 182 RVA: 0x00002E8C File Offset: 0x0000108C
			private static void SendArrayOfArray(IEnumerable array, Action<IEnumerable> send)
			{
				foreach (object obj in array)
				{
					IEnumerable enumerable = GeoJsonObjectReader.SendToTypeWashedPipeline.ValueAsJsonArray(obj);
					send(enumerable);
				}
			}

			/// <summary>
			/// Convert an object to a nullable double value.
			/// </summary>
			/// <param name="value">Object to convert.</param>
			/// <returns>If the specified element was null, returns null, otherwise returns the converted double value.</returns>
			// Token: 0x060000B7 RID: 183 RVA: 0x00002EE4 File Offset: 0x000010E4
			private static double? ValueAsNullableDouble(object value)
			{
				if (value != null)
				{
					return new double?(GeoJsonObjectReader.SendToTypeWashedPipeline.ValueAsDouble(value));
				}
				return null;
			}

			/// <summary>
			/// Convert an object to a non-null double value.
			/// </summary>
			/// <param name="value">Object to convert.</param>
			/// <returns>Converted double value.</returns>
			// Token: 0x060000B8 RID: 184 RVA: 0x00002F0C File Offset: 0x0000110C
			private static double ValueAsDouble(object value)
			{
				if (value == null)
				{
					throw new FormatException(Strings.GeoJsonReader_InvalidNullElement);
				}
				if (value is string || value is IDictionary<string, object> || value is IEnumerable || value is bool)
				{
					throw new FormatException(Strings.GeoJsonReader_ExpectedNumeric);
				}
				return Convert.ToDouble(value, CultureInfo.InvariantCulture);
			}

			/// <summary>
			/// Values as json array.
			/// </summary>
			/// <param name="value">The value.</param>
			/// <returns>The value cast as a json array.</returns>
			// Token: 0x060000B9 RID: 185 RVA: 0x00002F60 File Offset: 0x00001160
			private static IEnumerable ValueAsJsonArray(object value)
			{
				if (value == null)
				{
					return null;
				}
				if (value is string)
				{
					throw new FormatException(Strings.GeoJsonReader_ExpectedArray);
				}
				if (value is IDictionary || value is IDictionary<string, object>)
				{
					throw new FormatException(Strings.GeoJsonReader_ExpectedArray);
				}
				IEnumerable enumerable = value as IEnumerable;
				if (enumerable != null)
				{
					return enumerable;
				}
				throw new FormatException(Strings.GeoJsonReader_ExpectedArray);
			}

			/// <summary>
			/// Values as json object.
			/// </summary>
			/// <param name="value">The value.</param>
			/// <returns>The value cast as IDictionary&lt;string, object&gt;</returns>
			// Token: 0x060000BA RID: 186 RVA: 0x00002FB8 File Offset: 0x000011B8
			private static IDictionary<string, object> ValueAsJsonObject(object value)
			{
				if (value == null)
				{
					return null;
				}
				IDictionary<string, object> dictionary = value as IDictionary<string, object>;
				if (dictionary != null)
				{
					return dictionary;
				}
				throw new FormatException(Strings.JsonReaderExtensions_CannotReadValueAsJsonObject(value));
			}

			/// <summary>
			/// Values as string.
			/// </summary>
			/// <param name="propertyName">Name of the property.</param>
			/// <param name="value">The value.</param>
			/// <returns>The value cast as a string.</returns>
			// Token: 0x060000BB RID: 187 RVA: 0x00002FE4 File Offset: 0x000011E4
			private static string ValueAsString(string propertyName, object value)
			{
				if (value == null)
				{
					return null;
				}
				string text = value as string;
				if (text != null)
				{
					return text;
				}
				throw new FormatException(Strings.JsonReaderExtensions_CannotReadPropertyValueAsString(value, propertyName));
			}

			/// <summary>
			/// Get the type member value from the specified GeoJSON member dictionary.
			/// </summary>
			/// <param name="geoJsonObject">Dictionary containing the GeoJSON members and their values.</param>
			/// <returns>SpatialType for the GeoJSON object.</returns>
			// Token: 0x060000BC RID: 188 RVA: 0x00003010 File Offset: 0x00001210
			private static SpatialType GetSpatialType(IDictionary<string, object> geoJsonObject)
			{
				object obj;
				if (geoJsonObject.TryGetValue("type", out obj))
				{
					return GeoJsonObjectReader.SendToTypeWashedPipeline.ReadTypeName(GeoJsonObjectReader.SendToTypeWashedPipeline.ValueAsString("type", obj));
				}
				throw new FormatException(Strings.GeoJsonReader_MissingRequiredMember("type"));
			}

			/// <summary>
			/// Tries to get a coordinate system id from the geo json object's 'crs' property
			/// </summary>
			/// <param name="geoJsonObject">The geo json object.</param>
			/// <param name="epsgId">The coordinate system id.</param>
			/// <returns>True if the object had a coordinate system</returns>
			// Token: 0x060000BD RID: 189 RVA: 0x0000304C File Offset: 0x0000124C
			private static bool TryGetCoordinateSystemId(IDictionary<string, object> geoJsonObject, out int? epsgId)
			{
				object obj;
				if (!geoJsonObject.TryGetValue("crs", out obj))
				{
					epsgId = null;
					return false;
				}
				IDictionary<string, object> dictionary = GeoJsonObjectReader.SendToTypeWashedPipeline.ValueAsJsonObject(obj);
				epsgId = new int?(GeoJsonObjectReader.SendToTypeWashedPipeline.GetCoordinateSystemIdFromCrs(dictionary));
				return true;
			}

			/// <summary>
			/// Gets the coordinate system ID from a representation of the CRS object
			/// </summary>
			/// <param name="crsJsonObject">The parsed representation of the CRS object.</param>
			/// <returns>The coordinate system ID</returns>
			// Token: 0x060000BE RID: 190 RVA: 0x0000308C File Offset: 0x0000128C
			private static int GetCoordinateSystemIdFromCrs(IDictionary<string, object> crsJsonObject)
			{
				object obj;
				if (!crsJsonObject.TryGetValue("type", out obj))
				{
					throw new FormatException(Strings.GeoJsonReader_MissingRequiredMember("type"));
				}
				string text = GeoJsonObjectReader.SendToTypeWashedPipeline.ValueAsString("type", obj);
				if (!string.Equals(text, "name", StringComparison.Ordinal))
				{
					throw new FormatException(Strings.GeoJsonReader_InvalidCrsType(text));
				}
				object obj2;
				if (!crsJsonObject.TryGetValue("properties", out obj2))
				{
					throw new FormatException(Strings.GeoJsonReader_MissingRequiredMember("properties"));
				}
				IDictionary<string, object> dictionary = GeoJsonObjectReader.SendToTypeWashedPipeline.ValueAsJsonObject(obj2);
				object obj3;
				if (!dictionary.TryGetValue("name", out obj3))
				{
					throw new FormatException(Strings.GeoJsonReader_MissingRequiredMember("name"));
				}
				string text2 = GeoJsonObjectReader.SendToTypeWashedPipeline.ValueAsString("name", obj3);
				int length = "EPSG".Length;
				int num;
				if (text2 == null || !text2.StartsWith("EPSG", StringComparison.Ordinal) || text2.Length == length || text2[length] != ':' || !int.TryParse(text2.Substring(length + 1), out num))
				{
					throw new FormatException(Strings.GeoJsonReader_InvalidCrsName(text2));
				}
				return num;
			}

			/// <summary>
			/// Get the designated member value from the specified GeoJSON member dictionary.
			/// </summary>
			/// <param name="geoJsonObject">Dictionary containing the GeoJSON members and their values.</param>
			/// <param name="memberName">The member's tag name</param>
			/// <returns>Member value for the GeoJSON object.</returns>
			// Token: 0x060000BF RID: 191 RVA: 0x0000318C File Offset: 0x0000138C
			private static IEnumerable GetMemberValueAsJsonArray(IDictionary<string, object> geoJsonObject, string memberName)
			{
				object obj;
				if (geoJsonObject.TryGetValue(memberName, out obj))
				{
					return GeoJsonObjectReader.SendToTypeWashedPipeline.ValueAsJsonArray(obj);
				}
				throw new FormatException(Strings.GeoJsonReader_MissingRequiredMember(memberName));
			}

			/// <summary>
			/// This method assumes a non forward only enumerable
			/// </summary>
			/// <param name="enumerable">The enumerable to check</param>
			/// <returns>true if there is at least one element</returns>
			// Token: 0x060000C0 RID: 192 RVA: 0x000031B8 File Offset: 0x000013B8
			private static bool EnumerableAny(IEnumerable enumerable)
			{
				IEnumerator enumerator = enumerable.GetEnumerator();
				return enumerator.MoveNext();
			}

			/// <summary>
			/// Reads GeoJson 'type' value and maps it a valid SpatialType.
			/// </summary>
			/// <param name="typeName">The GeoJson standard type name</param>
			/// <returns>SpatialType corresponding to the GeoJson type name.</returns>
			// Token: 0x060000C1 RID: 193 RVA: 0x000031D4 File Offset: 0x000013D4
			private static SpatialType ReadTypeName(string typeName)
			{
				switch (typeName)
				{
				case "Point":
					return SpatialType.Point;
				case "LineString":
					return SpatialType.LineString;
				case "Polygon":
					return SpatialType.Polygon;
				case "MultiPoint":
					return SpatialType.MultiPoint;
				case "MultiLineString":
					return SpatialType.MultiLineString;
				case "MultiPolygon":
					return SpatialType.MultiPolygon;
				case "GeometryCollection":
					return SpatialType.Collection;
				}
				throw new FormatException(Strings.GeoJsonReader_InvalidTypeName(typeName));
			}

			/// <summary>
			/// Sends a shape to the spatial pipeline.
			/// </summary>
			/// <param name="spatialType">SpatialType of the shape.</param>
			/// <param name="contentMembers">Content member for the shape</param>
			// Token: 0x060000C2 RID: 194 RVA: 0x000032A1 File Offset: 0x000014A1
			private void SendShape(SpatialType spatialType, IEnumerable contentMembers)
			{
				this.pipeline.BeginGeo(spatialType);
				this.SendCoordinates(spatialType, contentMembers);
				this.pipeline.EndGeo();
			}

			/// <summary>
			/// Translates the coordinates member value into method calls on the spatial pipeline.
			/// </summary>
			/// <param name="spatialType">SpatialType of the GeoJSON object.</param>
			/// <param name="contentMembers">Coordinates value of the GeoJSON object, or inner geometries for collection</param>
			// Token: 0x060000C3 RID: 195 RVA: 0x000032C4 File Offset: 0x000014C4
			private void SendCoordinates(SpatialType spatialType, IEnumerable contentMembers)
			{
				if (GeoJsonObjectReader.SendToTypeWashedPipeline.EnumerableAny(contentMembers))
				{
					switch (spatialType)
					{
					case SpatialType.Point:
						this.SendPoint(contentMembers);
						return;
					case SpatialType.LineString:
						this.SendLineString(contentMembers);
						return;
					case SpatialType.Polygon:
						this.SendPolygon(contentMembers);
						return;
					case SpatialType.MultiPoint:
						this.SendMultiShape(SpatialType.Point, contentMembers);
						return;
					case SpatialType.MultiLineString:
						this.SendMultiShape(SpatialType.LineString, contentMembers);
						return;
					case SpatialType.MultiPolygon:
						this.SendMultiShape(SpatialType.Polygon, contentMembers);
						return;
					case SpatialType.Collection:
						foreach (object obj in contentMembers)
						{
							IDictionary<string, object> dictionary = (IDictionary<string, object>)obj;
							this.SendToPipeline(dictionary, false);
						}
						break;
					default:
						return;
					}
				}
			}

			/// <summary>
			/// Translates the coordinates member value of a Point object into method calls on the spatial pipeline.
			/// </summary>
			/// <param name="coordinates">Parsed coordinates array.</param>
			// Token: 0x060000C4 RID: 196 RVA: 0x00003380 File Offset: 0x00001580
			private void SendPoint(IEnumerable coordinates)
			{
				this.SendPosition(coordinates, true);
				this.pipeline.EndFigure();
			}

			/// <summary>
			/// Translates the coordinates member value of a LineString object into method calls on the spatial pipeline.
			/// </summary>
			/// <param name="coordinates">Parsed coordinates array.</param>
			// Token: 0x060000C5 RID: 197 RVA: 0x00003395 File Offset: 0x00001595
			private void SendLineString(IEnumerable coordinates)
			{
				this.SendPositionArray(coordinates);
			}

			/// <summary>
			/// Translates the coordinates member value of a Polygon object into method calls on the spatial pipeline.
			/// </summary>
			/// <param name="coordinates">Parsed coordinates array.</param>
			// Token: 0x060000C6 RID: 198 RVA: 0x000033A7 File Offset: 0x000015A7
			private void SendPolygon(IEnumerable coordinates)
			{
				GeoJsonObjectReader.SendToTypeWashedPipeline.SendArrayOfArray(coordinates, delegate(IEnumerable positionArray)
				{
					this.SendPositionArray(positionArray);
				});
			}

			/// <summary>
			/// Translates the coordinates member value of a MultiPoint, MultiLineString, or MultiPolygon object into method calls on the spatial pipeline.
			/// </summary>
			/// <param name="containedSpatialType">Type of the shape contained in the Multi shape.</param>
			/// <param name="coordinates">Parsed coordinates array.</param>
			// Token: 0x060000C7 RID: 199 RVA: 0x000033D8 File Offset: 0x000015D8
			private void SendMultiShape(SpatialType containedSpatialType, IEnumerable coordinates)
			{
				GeoJsonObjectReader.SendToTypeWashedPipeline.SendArrayOfArray(coordinates, delegate(IEnumerable containedShapeCoordinates)
				{
					this.SendShape(containedSpatialType, containedShapeCoordinates);
				});
			}

			/// <summary>
			/// Translates an array of positions into method calls on the spatial pipeline.
			/// </summary>
			/// <param name="positionArray">List containing the positions.</param>
			// Token: 0x060000C8 RID: 200 RVA: 0x00003438 File Offset: 0x00001638
			private void SendPositionArray(IEnumerable positionArray)
			{
				bool first = true;
				GeoJsonObjectReader.SendToTypeWashedPipeline.SendArrayOfArray(positionArray, delegate(IEnumerable array)
				{
					this.SendPosition(array, first);
					if (first)
					{
						first = false;
					}
				});
				this.pipeline.EndFigure();
			}

			/// <summary>
			/// Translates an individual position into a method call on the spatial pipeline.
			/// </summary>
			/// <param name="positionElements">List containing elements of the position.</param>
			/// <param name="first">True if the position is the first one being written to a figure, otherwise false.</param>
			// Token: 0x060000C9 RID: 201 RVA: 0x00003478 File Offset: 0x00001678
			private void SendPosition(IEnumerable positionElements, bool first)
			{
				int num = 0;
				double num2 = 0.0;
				double num3 = 0.0;
				double? num4 = null;
				double? num5 = null;
				foreach (object obj in positionElements)
				{
					num++;
					switch (num)
					{
					case 1:
						num2 = GeoJsonObjectReader.SendToTypeWashedPipeline.ValueAsDouble(obj);
						break;
					case 2:
						num3 = GeoJsonObjectReader.SendToTypeWashedPipeline.ValueAsDouble(obj);
						break;
					case 3:
						num4 = GeoJsonObjectReader.SendToTypeWashedPipeline.ValueAsNullableDouble(obj);
						break;
					case 4:
						num5 = GeoJsonObjectReader.SendToTypeWashedPipeline.ValueAsNullableDouble(obj);
						break;
					}
				}
				if (num < 2 || num > 4)
				{
					throw new FormatException(Strings.GeoJsonReader_InvalidPosition);
				}
				if (first)
				{
					this.pipeline.BeginFigure(num2, num3, num4, num5);
					return;
				}
				this.pipeline.LineTo(num2, num3, num4, num5);
			}

			/// <summary>
			/// Pipeline to use for the output of the translation of the GeoJSON object into pipeline method calls.
			/// </summary>
			// Token: 0x04000012 RID: 18
			private TypeWashedPipeline pipeline;
		}
	}
}
