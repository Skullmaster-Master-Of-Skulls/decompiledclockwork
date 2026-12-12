using System;
using System.Collections.Generic;
using System.Spatial;
using System.Xml;

namespace Microsoft.Data.Spatial
{
	/// <summary>
	/// Gml Reader
	/// </summary>
	// Token: 0x02000064 RID: 100
	internal class GmlReader : SpatialReader<XmlReader>
	{
		/// <summary>
		/// Creates a reader that that will send messages to the destination during read.
		/// </summary>
		/// <param name="destination">The instance to message to during read.</param>
		// Token: 0x0600027E RID: 638 RVA: 0x00006DF0 File Offset: 0x00004FF0
		public GmlReader(SpatialPipeline destination)
			: base(destination)
		{
		}

		/// <summary>
		/// Parses some serialized format that represents a geography value, passing the result down the pipeline.
		/// </summary>
		/// <param name="input">The XmlReader instance to read from.</param>
		// Token: 0x0600027F RID: 639 RVA: 0x00006DF9 File Offset: 0x00004FF9
		protected override void ReadGeographyImplementation(XmlReader input)
		{
			new GmlReader.Parser(input, new TypeWashedToGeographyLatLongPipeline(base.Destination)).Read();
		}

		/// <summary>
		/// Parses some serialized format that represents a geometry value, passing the result down the pipeline.
		/// </summary>
		/// <param name="input">The XmlReader instance to read from.</param>
		// Token: 0x06000280 RID: 640 RVA: 0x00006E11 File Offset: 0x00005011
		protected override void ReadGeometryImplementation(XmlReader input)
		{
			new GmlReader.Parser(input, new TypeWashedToGeometryPipeline(base.Destination)).Read();
		}

		/// <summary>
		/// This class parses the xml and calls the pipeline based on what is parsed
		/// </summary>
		// Token: 0x02000065 RID: 101
		private class Parser
		{
			/// <summary>
			/// Constructor
			/// </summary>
			/// <param name="reader">Input Reader</param>
			/// <param name="pipeline">Output pipeline</param>
			// Token: 0x06000281 RID: 641 RVA: 0x00006E2C File Offset: 0x0000502C
			internal Parser(XmlReader reader, TypeWashedPipeline pipeline)
			{
				this.reader = reader;
				this.pipeline = pipeline;
				XmlNameTable nameTable = this.reader.NameTable;
				this.gmlNamespace = nameTable.Add("http://www.opengis.net/gml");
				this.fullGlobeNamespace = nameTable.Add("http://schemas.microsoft.com/sqlserver/2011/geography");
			}

			/// <summary>
			/// Read
			/// </summary>
			// Token: 0x06000282 RID: 642 RVA: 0x00006E7B File Offset: 0x0000507B
			public void Read()
			{
				this.ParseGmlGeometry(true);
			}

			/// <summary>
			/// Parses the top level element in the document
			/// </summary>
			/// <param name="readCoordinateSystem">Whether coordinte system is expected</param>
			// Token: 0x06000283 RID: 643 RVA: 0x00006E84 File Offset: 0x00005084
			private void ParseGmlGeometry(bool readCoordinateSystem)
			{
				if (!this.reader.IsStartElement())
				{
					throw new FormatException(Strings.GmlReader_ExpectReaderAtElement);
				}
				if (object.ReferenceEquals(this.reader.NamespaceURI, this.gmlNamespace))
				{
					this.ReadAttributes(readCoordinateSystem);
					string localName;
					switch (localName = this.reader.LocalName)
					{
					case "Point":
						this.ParseGmlPointShape();
						return;
					case "LineString":
						this.ParseGmlLineStringShape();
						return;
					case "Polygon":
						this.ParseGmlPolygonShape();
						return;
					case "MultiPoint":
						this.ParseGmlMultiPointShape();
						return;
					case "MultiCurve":
						this.ParseGmlMultiCurveShape();
						return;
					case "MultiSurface":
						this.ParseGmlMultiSurfaceShape();
						return;
					case "MultiGeometry":
						this.ParseGmlMultiGeometryShape();
						return;
					}
					throw new FormatException(Strings.GmlReader_InvalidSpatialType(this.reader.LocalName));
				}
				if (object.ReferenceEquals(this.reader.NamespaceURI, this.fullGlobeNamespace) && this.reader.LocalName.Equals("FullGlobe"))
				{
					this.ReadAttributes(readCoordinateSystem);
					this.ParseGmlFullGlobeElement();
					return;
				}
				throw new FormatException(Strings.GmlReader_ExpectReaderAtElement);
			}

			/// <summary>
			/// Set the CoordinateSystem
			/// </summary>
			/// <param name="expectSrsName">Should we allow CRS attributes</param>
			// Token: 0x06000284 RID: 644 RVA: 0x0000700C File Offset: 0x0000520C
			private void ReadAttributes(bool expectSrsName)
			{
				bool flag = false;
				this.reader.MoveToContent();
				if (this.reader.MoveToFirstAttribute())
				{
					string localName;
					for (;;)
					{
						if (!this.reader.NamespaceURI.Equals("http://www.w3.org/2000/xmlns/", StringComparison.Ordinal))
						{
							localName = this.reader.LocalName;
							string text;
							if ((text = localName) == null)
							{
								goto IL_011B;
							}
							if (!(text == "axisLabels") && !(text == "uomLabels") && !(text == "count") && !(text == "id"))
							{
								if (!(text == "srsName"))
								{
									goto IL_011B;
								}
								if (!expectSrsName)
								{
									break;
								}
								string value = this.reader.Value;
								if (!value.StartsWith("http://www.opengis.net/def/crs/EPSG/0/", StringComparison.Ordinal))
								{
									goto IL_010B;
								}
								int num = XmlConvert.ToInt32(value.Substring("http://www.opengis.net/def/crs/EPSG/0/".Length));
								this.pipeline.SetCoordinateSystem(new int?(num));
								flag = true;
							}
						}
						if (!this.reader.MoveToNextAttribute())
						{
							goto Block_10;
						}
					}
					this.reader.MoveToElement();
					throw new FormatException(Strings.GmlReader_InvalidAttribute(localName, this.reader.Name));
					IL_010B:
					throw new FormatException(Strings.GmlReader_InvalidSrsName("http://www.opengis.net/def/crs/EPSG/0/"));
					IL_011B:
					this.reader.MoveToElement();
					throw new FormatException(Strings.GmlReader_InvalidAttribute(localName, this.reader.Name));
					Block_10:
					this.reader.MoveToElement();
				}
				if (expectSrsName && !flag)
				{
					this.pipeline.SetCoordinateSystem(null);
				}
			}

			/// <summary>
			/// creates a shape and parses the element.
			/// This is used to parse a top level Point element, as opposed to
			/// a point which is embeded in a linestring or a polygon.
			/// </summary>
			// Token: 0x06000285 RID: 645 RVA: 0x0000718E File Offset: 0x0000538E
			private void ParseGmlPointShape()
			{
				this.pipeline.BeginGeo(SpatialType.Point);
				this.PrepareFigure();
				this.ParseGmlPointElement(true);
				this.EndFigure();
				this.pipeline.EndGeo();
			}

			/// <summary>
			///  creates a shape and parses the element for top level LineString shapes
			/// </summary>
			// Token: 0x06000286 RID: 646 RVA: 0x000071BA File Offset: 0x000053BA
			private void ParseGmlLineStringShape()
			{
				this.pipeline.BeginGeo(SpatialType.LineString);
				this.PrepareFigure();
				this.ParseGmlLineString();
				this.EndFigure();
				this.pipeline.EndGeo();
			}

			/// <summary>
			/// Creates a shape and parses the Polygon element. 
			/// </summary>    
			// Token: 0x06000287 RID: 647 RVA: 0x000071E8 File Offset: 0x000053E8
			private void ParseGmlPolygonShape()
			{
				this.pipeline.BeginGeo(SpatialType.Polygon);
				if (this.ReadStartOrEmptyElement("Polygon"))
				{
					this.ReadSkippableElements();
					if (!this.IsEndElement("Polygon"))
					{
						this.PrepareFigure();
						this.ParseGmlRingElement("exterior");
						this.EndFigure();
						this.ReadSkippableElements();
						while (this.IsStartElement("interior"))
						{
							this.PrepareFigure();
							this.ParseGmlRingElement("interior");
							this.EndFigure();
							this.ReadSkippableElements();
						}
					}
					this.ReadSkippableElements();
					this.ReadEndElement();
				}
				this.pipeline.EndGeo();
			}

			/// <summary>
			/// Creates a shape and parses the MultiPoint element. 
			/// </summary>
			// Token: 0x06000288 RID: 648 RVA: 0x00007281 File Offset: 0x00005481
			private void ParseGmlMultiPointShape()
			{
				this.pipeline.BeginGeo(SpatialType.MultiPoint);
				this.ParseMultiItemElement("MultiPoint", "pointMember", "pointMembers", new Action(this.ParseGmlPointShape));
				this.pipeline.EndGeo();
			}

			/// <summary>
			/// Creates a shape and parses the MultiLineString(Gml MultiCurve) element.
			/// </summary>
			// Token: 0x06000289 RID: 649 RVA: 0x000072BB File Offset: 0x000054BB
			private void ParseGmlMultiCurveShape()
			{
				this.pipeline.BeginGeo(SpatialType.MultiLineString);
				this.ParseMultiItemElement("MultiCurve", "curveMember", "curveMembers", new Action(this.ParseGmlLineStringShape));
				this.pipeline.EndGeo();
			}

			/// <summary>
			/// Creates a shape and parses the MultiPolygon(Gml MultiSurface) element.
			/// </summary>
			// Token: 0x0600028A RID: 650 RVA: 0x000072F5 File Offset: 0x000054F5
			private void ParseGmlMultiSurfaceShape()
			{
				this.pipeline.BeginGeo(SpatialType.MultiPolygon);
				this.ParseMultiItemElement("MultiSurface", "surfaceMember", "surfaceMembers", new Action(this.ParseGmlPolygonShape));
				this.pipeline.EndGeo();
			}

			/// <summary>
			/// Creates a shape and parses the Collection(Gml MultiGeometry) element.
			/// </summary>
			// Token: 0x0600028B RID: 651 RVA: 0x00007338 File Offset: 0x00005538
			private void ParseGmlMultiGeometryShape()
			{
				this.pipeline.BeginGeo(SpatialType.Collection);
				this.ParseMultiItemElement("MultiGeometry", "geometryMember", "geometryMembers", delegate
				{
					this.ParseGmlGeometry(false);
				});
				this.pipeline.EndGeo();
			}

			/// <summary>
			/// Creates a shape and parses the FullGlobe element
			/// </summary>
			// Token: 0x0600028C RID: 652 RVA: 0x00007372 File Offset: 0x00005572
			private void ParseGmlFullGlobeElement()
			{
				this.pipeline.BeginGeo(SpatialType.FullGlobe);
				if (this.ReadStartOrEmptyElement("FullGlobe") && this.IsEndElement("FullGlobe"))
				{
					this.ReadEndElement();
				}
				this.pipeline.EndGeo();
			}

			/// <summary>
			/// Parses a simple point.
			/// </summary>
			/// <param name="allowEmpty">Allow Empty Point</param>
			// Token: 0x0600028D RID: 653 RVA: 0x000073AC File Offset: 0x000055AC
			private void ParseGmlPointElement(bool allowEmpty)
			{
				if (this.ReadStartOrEmptyElement("Point"))
				{
					this.ReadSkippableElements();
					this.ParseGmlPosElement(allowEmpty);
					this.ReadSkippableElements();
					this.ReadEndElement();
				}
			}

			/// <summary>
			/// Parses the GmlLineStringElement.
			/// </summary>
			// Token: 0x0600028E RID: 654 RVA: 0x000073D4 File Offset: 0x000055D4
			private void ParseGmlLineString()
			{
				if (this.ReadStartOrEmptyElement("LineString"))
				{
					this.ReadSkippableElements();
					if (this.IsPosListStart())
					{
						this.ParsePosList(false);
					}
					else
					{
						this.ParseGmlPosListElement(true);
					}
					this.ReadSkippableElements();
					this.ReadEndElement();
				}
			}

			/// <summary>
			/// Parses the GmlExteriorLinearRingElement
			/// </summary>
			/// <param name="ringTag">The type or ring</param>
			// Token: 0x0600028F RID: 655 RVA: 0x0000740D File Offset: 0x0000560D
			private void ParseGmlRingElement(string ringTag)
			{
				if (this.ReadStartOrEmptyElement(ringTag))
				{
					if (!this.IsEndElement(ringTag))
					{
						this.ParseGmlLinearRingElement();
					}
					this.ReadEndElement();
				}
			}

			/// <summary>
			/// ParseGmlLinearRingElement parses the GmlLinearRingElement
			/// </summary>
			// Token: 0x06000290 RID: 656 RVA: 0x00007430 File Offset: 0x00005630
			private void ParseGmlLinearRingElement()
			{
				if (this.ReadStartOrEmptyElement("LinearRing"))
				{
					if (this.IsEndElement("LinearRing"))
					{
						throw new FormatException(Strings.GmlReader_EmptyRingsNotAllowed);
					}
					if (this.IsPosListStart())
					{
						this.ParsePosList(false);
					}
					else
					{
						this.ParseGmlPosListElement(false);
					}
					this.ReadEndElement();
				}
			}

			/// <summary>
			/// Common function for all item collections, since they are all parsed exactly the same way
			/// </summary>
			/// <param name="header">The wrapping header tag</param>
			/// <param name="member">The member tag</param>
			/// <param name="members">The members tag</param>
			/// <param name="parseItem">Parser for individual items</param>
			// Token: 0x06000291 RID: 657 RVA: 0x00007480 File Offset: 0x00005680
			private void ParseMultiItemElement(string header, string member, string members, Action parseItem)
			{
				if (this.ReadStartOrEmptyElement(header))
				{
					this.ReadSkippableElements();
					if (!this.IsEndElement(header))
					{
						while (this.IsStartElement(member))
						{
							if (this.ReadStartOrEmptyElement(member) && !this.IsEndElement(member))
							{
								parseItem();
								this.ReadEndElement();
								this.ReadSkippableElements();
							}
						}
						if (this.IsStartElement(members) && this.ReadStartOrEmptyElement(members))
						{
							while (this.reader.IsStartElement())
							{
								parseItem();
							}
							this.ReadEndElement();
						}
					}
					this.ReadSkippableElements();
					this.ReadEndElement();
				}
			}

			/// <summary>
			/// parses a pos element, which eventually is used in most other top level elements.
			/// This represents a single point location with either two or zero coordinates.
			/// </summary>
			/// <param name="allowEmpty">Allow empty pos</param>
			// Token: 0x06000292 RID: 658 RVA: 0x00007510 File Offset: 0x00005710
			private void ParseGmlPosElement(bool allowEmpty)
			{
				this.ReadAttributes(false);
				if (this.ReadStartOrEmptyElement("pos"))
				{
					double[] array = this.ReadContentAsDoubleArray();
					if (array.Length != 0)
					{
						if (array.Length < 2)
						{
							throw new FormatException(Strings.GmlReader_PosNeedTwoNumbers);
						}
						this.AddPoint(array[0], array[1], (array.Length > 2) ? new double?(array[2]) : null, (array.Length > 3) ? new double?(array[3]) : null);
					}
					else if (!allowEmpty)
					{
						throw new FormatException(Strings.GmlReader_PosNeedTwoNumbers);
					}
					this.ReadEndElement();
					return;
				}
				if (!allowEmpty)
				{
					throw new FormatException(Strings.GmlReader_PosNeedTwoNumbers);
				}
			}

			/// <summary>
			/// Parses a sequence of 1 or more pos and pointProperty elements
			/// </summary>
			/// <param name="allowEmpty">Allow Empty Point</param>
			// Token: 0x06000293 RID: 659 RVA: 0x000075B1 File Offset: 0x000057B1
			private void ParsePosList(bool allowEmpty)
			{
				do
				{
					if (this.IsStartElement("pos"))
					{
						this.ParseGmlPosElement(allowEmpty);
					}
					else
					{
						this.ParseGmlPointPropertyElement(allowEmpty);
					}
				}
				while (this.IsPosListStart());
			}

			/// <summary>
			/// Parses a simple pointProperty.
			/// </summary>
			/// <param name="allowEmpty">Allow empty point</param>
			// Token: 0x06000294 RID: 660 RVA: 0x000075D8 File Offset: 0x000057D8
			private void ParseGmlPointPropertyElement(bool allowEmpty)
			{
				if (this.ReadStartOrEmptyElement("pointProperty"))
				{
					this.ParseGmlPointElement(allowEmpty);
					this.ReadEndElement();
				}
			}

			/// <summary>
			/// parses a GmlPosListElement.
			/// </summary>
			/// <param name="allowEmpty">Alow empty posList</param>        
			// Token: 0x06000295 RID: 661 RVA: 0x000075F4 File Offset: 0x000057F4
			private void ParseGmlPosListElement(bool allowEmpty)
			{
				if (this.ReadStartOrEmptyElement("posList"))
				{
					if (!this.IsEndElement("posList"))
					{
						double[] array = this.ReadContentAsDoubleArray();
						if (array.Length == 0)
						{
							throw new FormatException(Strings.GmlReader_PosListNeedsEvenCount);
						}
						if (array.Length % 2 != 0)
						{
							throw new FormatException(Strings.GmlReader_PosListNeedsEvenCount);
						}
						for (int i = 0; i < array.Length; i += 2)
						{
							this.AddPoint(array[i], array[i + 1], null, null);
						}
					}
					else if (!allowEmpty)
					{
						throw new FormatException(Strings.GmlReader_PosListNeedsEvenCount);
					}
					this.ReadEndElement();
					return;
				}
				if (!allowEmpty)
				{
					throw new FormatException(Strings.GmlReader_PosListNeedsEvenCount);
				}
			}

			/// <summary>
			/// Reads the current content in the xml element as a double array
			/// </summary>
			/// <remarks>
			/// XmlReader.ReadContentAs(typeof(double[])) basically does this but a lot slower, since it will handle a bunch of
			/// different splitters and formats. Here we simply parse it as a string and split in on one separator
			/// </remarks>
			/// <returns>The double array</returns>
			// Token: 0x06000296 RID: 662 RVA: 0x00007698 File Offset: 0x00005898
			private double[] ReadContentAsDoubleArray()
			{
				string[] array = this.reader.ReadContentAsString().Split(GmlReader.Parser.coordinateDelimiter, StringSplitOptions.RemoveEmptyEntries);
				double[] array2 = new double[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array2[i] = XmlConvert.ToDouble(array[i]);
				}
				return array2;
			}

			/// <summary>
			/// Main element reading function.
			/// Returns true if it read a non-empty start element of the given name.
			/// possibilities:
			///     1- current element is not a start element named "element" - throw
			///     2- current element is named "element" but is an empty element - return false
			///     3- current element is named "element" and is not empty - return true
			/// If the funciton returns true, it means that a non-empty element of the given name
			/// was read, so the caller takes responsability to read the corresponding end element.
			/// </summary>
			/// <param name="element">The element name</param>
			/// <returns>Returns true if it read a non-empty start element of the given name.</returns>
			// Token: 0x06000297 RID: 663 RVA: 0x000076E0 File Offset: 0x000058E0
			private bool ReadStartOrEmptyElement(string element)
			{
				bool isEmptyElement = this.reader.IsEmptyElement;
				if (element != "FullGlobe")
				{
					this.reader.ReadStartElement(element, this.gmlNamespace);
				}
				else
				{
					this.reader.ReadStartElement(element, "http://schemas.microsoft.com/sqlserver/2011/geography");
				}
				return !isEmptyElement;
			}

			/// <summary>
			/// Is Start Element
			/// </summary>
			/// <param name="element">Expected Element Tag</param>
			/// <returns>True if reader is at the expected element</returns>
			// Token: 0x06000298 RID: 664 RVA: 0x0000772F File Offset: 0x0000592F
			private bool IsStartElement(string element)
			{
				return this.reader.IsStartElement(element, this.gmlNamespace);
			}

			/// <summary>
			/// Is End Element
			/// </summary>
			/// <param name="element">Expected Element Tag</param>
			/// <returns>True if reader is at the end of the expected element</returns>
			// Token: 0x06000299 RID: 665 RVA: 0x00007743 File Offset: 0x00005943
			private bool IsEndElement(string element)
			{
				this.reader.MoveToContent();
				return this.reader.NodeType == XmlNodeType.EndElement && this.reader.LocalName.Equals(element, StringComparison.Ordinal);
			}

			/// <summary>
			/// Read End Element
			/// </summary>
			// Token: 0x0600029A RID: 666 RVA: 0x00007774 File Offset: 0x00005974
			private void ReadEndElement()
			{
				this.reader.MoveToContent();
				if (this.reader.NodeType != XmlNodeType.EndElement)
				{
					throw new FormatException(Strings.GmlReader_UnexpectedElement(this.reader.Name));
				}
				this.reader.ReadEndElement();
			}

			/// <summary>
			/// Call MoveToContent, then skip a known set of irrelevant elements (gml:name, gml:description)
			/// </summary>
			// Token: 0x0600029B RID: 667 RVA: 0x000077B4 File Offset: 0x000059B4
			private void ReadSkippableElements()
			{
				bool flag = true;
				while (flag)
				{
					this.reader.MoveToContent();
					if (this.reader.NodeType == XmlNodeType.Element && object.ReferenceEquals(this.reader.NamespaceURI, this.gmlNamespace))
					{
						string localName = this.reader.LocalName;
						flag = GmlReader.Parser.skippableElements.ContainsKey(localName);
					}
					else
					{
						flag = false;
					}
					if (flag)
					{
						this.reader.Skip();
					}
				}
			}

			/// <summary>
			/// Is reader at the start of a pos or pointProperty
			/// </summary>
			/// <returns>True if reader is at the expected element</returns>
			// Token: 0x0600029C RID: 668 RVA: 0x00007824 File Offset: 0x00005A24
			private bool IsPosListStart()
			{
				return this.IsStartElement("pos") || this.IsStartElement("pointProperty");
			}

			/// <summary>
			/// Prepare for figure drawing
			/// </summary>
			// Token: 0x0600029D RID: 669 RVA: 0x00007840 File Offset: 0x00005A40
			private void PrepareFigure()
			{
				this.points = 0;
			}

			/// <summary>
			/// Draw a point in the current figure
			/// </summary>
			/// <param name="x">X coordinate</param>
			/// <param name="y">Y coordinate</param>
			/// <param name="z">Z coordinate</param>
			/// <param name="m">M coordinate</param>
			// Token: 0x0600029E RID: 670 RVA: 0x0000784C File Offset: 0x00005A4C
			private void AddPoint(double x, double y, double? z, double? m)
			{
				if (z != null && double.IsNaN(z.Value))
				{
					z = null;
				}
				if (m != null && double.IsNaN(m.Value))
				{
					m = null;
				}
				if (this.points == 0)
				{
					this.pipeline.BeginFigure(x, y, z, m);
				}
				else
				{
					this.pipeline.LineTo(x, y, z, m);
				}
				this.points++;
			}

			/// <summary>
			/// End Current Figure
			/// </summary>
			// Token: 0x0600029F RID: 671 RVA: 0x000078CF File Offset: 0x00005ACF
			private void EndFigure()
			{
				if (this.points > 0)
				{
					this.pipeline.EndFigure();
				}
			}

			/// <summary>
			/// Delimiters used in position arrays. As per Xml spec white space characters is: #x20 | #x9 | #xD | #xA
			/// </summary>
			// Token: 0x04000079 RID: 121
			private static readonly char[] coordinateDelimiter = new char[] { ' ', '\t', '\r', '\n' };

			/// <summary>
			/// List of known gml elements that can be ignored by the parser
			/// </summary>
			// Token: 0x0400007A RID: 122
			private static readonly Dictionary<string, string> skippableElements = new Dictionary<string, string>(StringComparer.Ordinal)
			{
				{ "name", "name" },
				{ "description", "description" },
				{ "metaDataProperty", "metaDataProperty" },
				{ "descriptionReference", "descriptionReference" },
				{ "identifier", "identifier" }
			};

			/// <summary>
			/// Atomized gml namespace
			/// </summary>
			// Token: 0x0400007B RID: 123
			private readonly string gmlNamespace;

			/// <summary>
			/// Atomized Full Globe namespace
			/// </summary>
			// Token: 0x0400007C RID: 124
			private readonly string fullGlobeNamespace;

			/// <summary>
			/// Output pipeline
			/// </summary>
			// Token: 0x0400007D RID: 125
			private readonly TypeWashedPipeline pipeline;

			/// <summary>
			/// Input reader
			/// </summary>
			// Token: 0x0400007E RID: 126
			private readonly XmlReader reader;

			/// <summary>
			/// Number of points in the current figure
			/// </summary>
			// Token: 0x0400007F RID: 127
			private int points;
		}
	}
}
