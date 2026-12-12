using System;

namespace Telerik.Pdf.Gdi.Font
{
	/// <summary>
	///     Class that represents the Horizontal Metrics ('maxp') table.
	/// </summary>
	/// <remarks>
	///     http://www.microsoft.com/typography/otspec/maxp.htm
	/// </remarks>
	// Token: 0x02001624 RID: 5668
	internal class MaximumProfileTable : FontTable
	{
		/// <summary>
		///     Initialises a new instance of the <see cref="T:Telerik.Pdf.Gdi.Font.MaximumProfileTable" />
		///     class.
		/// </summary>
		/// <param name="entry"></param>
		// Token: 0x0600DC74 RID: 56436 RVA: 0x00302E39 File Offset: 0x00301039
		public MaximumProfileTable(DirectoryEntry entry)
			: base("maxp", entry)
		{
		}

		/// <summary>
		///     Gets the number of glyphs
		/// </summary>
		// Token: 0x17004375 RID: 17269
		// (get) Token: 0x0600DC75 RID: 56437 RVA: 0x00302E47 File Offset: 0x00301047
		// (set) Token: 0x0600DC76 RID: 56438 RVA: 0x00302E4F File Offset: 0x0030104F
		public int GlyphCount
		{
			get
			{
				return this.numGlyphs;
			}
			set
			{
				this.numGlyphs = (int)Convert.ToUInt16(value);
			}
		}

		/// <summary>
		///     Reads the contents of the "maxp" table from the supplied stream 
		///     at the current position.
		/// </summary>
		/// <param name="reader"></param>
		// Token: 0x0600DC77 RID: 56439 RVA: 0x00302E60 File Offset: 0x00301060
		protected internal override void Read(FontFileReader reader)
		{
			FontFileStream stream = reader.Stream;
			this.versionNo = stream.ReadFixed();
			this.numGlyphs = stream.ReadUShort();
			if (this.versionNo == 65536)
			{
				this.maxPoints = stream.ReadUShort();
				this.maxContours = stream.ReadUShort();
				this.maxCompositePoints = stream.ReadUShort();
				this.maxCompositeContours = stream.ReadUShort();
				this.maxZones = stream.ReadUShort();
				this.maxTwilightPoints = stream.ReadUShort();
				this.maxStorage = stream.ReadUShort();
				this.maxFunctionDefs = stream.ReadUShort();
				this.maxInstructionDefs = stream.ReadUShort();
				this.maxStackElements = stream.ReadUShort();
				this.maxSizeOfInstructions = stream.ReadUShort();
				this.maxComponentElements = stream.ReadUShort();
				this.maxComponentDepth = stream.ReadUShort();
			}
		}

		// Token: 0x0600DC78 RID: 56440 RVA: 0x00302F38 File Offset: 0x00301138
		protected internal override void Write(FontFileWriter writer)
		{
			FontFileStream stream = writer.Stream;
			stream.WriteFixed(this.versionNo);
			stream.WriteUShort(this.numGlyphs);
			if (this.versionNo == 65536)
			{
				stream.WriteUShort(this.maxPoints);
				stream.WriteUShort(this.maxContours);
				stream.WriteUShort(this.maxCompositePoints);
				stream.WriteUShort(this.maxCompositeContours);
				stream.WriteUShort(this.maxZones);
				stream.WriteUShort(this.maxTwilightPoints);
				stream.WriteUShort(this.maxStorage);
				stream.WriteUShort(this.maxFunctionDefs);
				stream.WriteUShort(this.maxInstructionDefs);
				stream.WriteUShort(this.maxStackElements);
				stream.WriteUShort(this.maxSizeOfInstructions);
				stream.WriteUShort(this.maxComponentElements);
				stream.WriteUShort(this.maxComponentDepth);
			}
		}

		/// <summary>
		///     Table version number
		/// </summary>
		// Token: 0x04003DE4 RID: 15844
		internal int versionNo;

		/// <summary>
		///     The number of glyphs in the font.
		/// </summary>
		// Token: 0x04003DE5 RID: 15845
		internal int numGlyphs;

		/// <summary>
		///     Maximum points in a non-composite glyph. 
		/// </summary>
		// Token: 0x04003DE6 RID: 15846
		internal int maxPoints;

		/// <summary>
		///     Maximum contours in a non-composite glyph.  Only set if 
		///     <i>versionNo</i> is 1.0.
		/// </summary>
		// Token: 0x04003DE7 RID: 15847
		internal int maxContours;

		/// <summary>
		///     Maximum points in a composite glyph.  Only set if 
		///     <i>versionNo</i> is 1.0.
		/// </summary>
		// Token: 0x04003DE8 RID: 15848
		internal int maxCompositePoints;

		/// <summary>
		///     Maximum contours in a composite glyph.  Only set if 
		///     <i>versionNo</i> is 1.0.
		/// </summary>
		// Token: 0x04003DE9 RID: 15849
		internal int maxCompositeContours;

		/// <summary>
		///     1 if instructions do not use the twilight zone (Z0), or 
		///     2 if instructions do use Z0; should be set to 2 in most 
		///     cases.  Only set if <i>versionNo</i> is 1.0.
		/// </summary>
		// Token: 0x04003DEA RID: 15850
		internal int maxZones;

		/// <summary>
		///     Maximum points used in Z0.   Only set if 
		///     <i>versionNo</i> is 1.0.
		/// </summary>
		// Token: 0x04003DEB RID: 15851
		internal int maxTwilightPoints;

		/// <summary>
		///     Number of Storage Area locations.  Only set if 
		///     <i>versionNo</i> is 1.0.
		/// </summary>
		// Token: 0x04003DEC RID: 15852
		internal int maxStorage;

		/// <summary>
		///     Number of FDEFs.   Only set if <i>versionNo</i> is 1.0.
		/// </summary>
		// Token: 0x04003DED RID: 15853
		internal int maxFunctionDefs;

		/// <summary>
		///     Number of IDEFs.   Only set if <i>versionNo</i> is 1.0.
		/// </summary>
		// Token: 0x04003DEE RID: 15854
		internal int maxInstructionDefs;

		/// <summary>
		///     Maximum stack depth2.  Only set if <i>versionNo</i> is 1.0.
		/// </summary>
		// Token: 0x04003DEF RID: 15855
		internal int maxStackElements;

		/// <summary>
		///     Maximum byte count for glyph instructions.  Only set 
		///     if <i>versionNo</i> is 1.0.
		/// </summary>
		// Token: 0x04003DF0 RID: 15856
		internal int maxSizeOfInstructions;

		/// <summary>
		///     Maximum number of components referenced at "top level" 
		///     for any composite glyph.   Only set if 
		///     <i>versionNo</i> is 1.0.
		/// </summary>
		// Token: 0x04003DF1 RID: 15857
		internal int maxComponentElements;

		/// <summary>
		///     Maximum levels of recursion; 1 for simple components. 
		///     Only set if <i>versionNo</i> is 1.0.
		/// </summary>
		// Token: 0x04003DF2 RID: 15858
		internal int maxComponentDepth;
	}
}
