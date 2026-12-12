using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;

namespace Telerik.Web.UI.ImageEditor
{
	// Token: 0x02000BA2 RID: 2978
	internal class OctreeQuantizer : Quantizer
	{
		/// <summary>
		/// Construct the octree quantizer
		/// </summary>
		/// <remarks>
		/// The Octree quantizer is a two pass algorithm. The initial pass sets up the octree,
		/// the second pass quantizes a color based on the nodes in the tree
		/// </remarks>
		/// <param name="maxColors">The maximum number of colors to return</param>
		/// <param name="maxColorBits">The number of significant bits</param>
		// Token: 0x0600706C RID: 28780 RVA: 0x001A3C78 File Offset: 0x001A1E78
		public OctreeQuantizer(int maxColors, int maxColorBits)
			: base(false)
		{
			if (maxColors > 255)
			{
				throw new ArgumentOutOfRangeException("maxColors", maxColors, "The number of colors should be less than 256");
			}
			if ((maxColorBits < 1) | (maxColorBits > 8))
			{
				throw new ArgumentOutOfRangeException("maxColorBits", maxColorBits, "This should be between 1 and 8");
			}
			this._octree = new OctreeQuantizer.Octree(maxColorBits);
			this._maxColors = maxColors;
		}

		// Token: 0x0600706D RID: 28781 RVA: 0x001A3CDE File Offset: 0x001A1EDE
		protected override void InitialQuantizePixel(Quantizer.Color32 pixel)
		{
			this._octree.AddColor(pixel);
		}

		// Token: 0x0600706E RID: 28782 RVA: 0x001A3CEC File Offset: 0x001A1EEC
		protected override byte QuantizePixel(Quantizer.Color32 pixel)
		{
			byte b = (byte)this._maxColors;
			if (pixel.Alpha > 0)
			{
				b = (byte)this._octree.GetPaletteIndex(pixel);
			}
			return b;
		}

		// Token: 0x0600706F RID: 28783 RVA: 0x001A3D1C File Offset: 0x001A1F1C
		protected override ColorPalette GetPalette(ColorPalette original)
		{
			ArrayList arrayList = this._octree.Palletize(this._maxColors - 1);
			for (int i = 0; i < arrayList.Count; i++)
			{
				Color color = (Color)arrayList[i];
				if (color.ToArgb() == Color.Transparent.ToArgb())
				{
					color = Color.FromArgb(0, 0, 0, 0);
				}
				original.Entries[i] = color;
			}
			for (int j = arrayList.Count; j < this._maxColors; j++)
			{
				original.Entries[j] = Color.FromArgb(255, 0, 0, 0);
			}
			original.Entries[this._maxColors] = Color.FromArgb(0, Color.Transparent);
			return original;
		}

		// Token: 0x04001E46 RID: 7750
		private OctreeQuantizer.Octree _octree;

		// Token: 0x04001E47 RID: 7751
		private int _maxColors;

		// Token: 0x02000BA3 RID: 2979
		private class Octree
		{
			/// <summary>
			/// Construct the octree
			/// </summary>
			/// <param name="maxColorBits">The maximum number of significant bits in the image</param>
			// Token: 0x06007070 RID: 28784 RVA: 0x001A3DE4 File Offset: 0x001A1FE4
			public Octree(int maxColorBits)
			{
				this._maxColorBits = maxColorBits;
				this._leafCount = 0;
				this._reducibleNodes = new OctreeQuantizer.Octree.OctreeNode[9];
				this._root = new OctreeQuantizer.Octree.OctreeNode(0, this._maxColorBits, this);
				this._previousColor = 0;
				this._previousNode = null;
			}

			/// <summary>
			/// Add a given color value to the octree
			/// </summary>
			/// <param name="pixel"></param>
			// Token: 0x06007071 RID: 28785 RVA: 0x001A3E34 File Offset: 0x001A2034
			public void AddColor(Quantizer.Color32 pixel)
			{
				if (this._previousColor != pixel.ARGB)
				{
					this._previousColor = pixel.ARGB;
					this._root.AddColor(pixel, this._maxColorBits, 0, this);
					return;
				}
				if (this._previousNode == null)
				{
					this._previousColor = pixel.ARGB;
					this._root.AddColor(pixel, this._maxColorBits, 0, this);
					return;
				}
				this._previousNode.Increment(pixel);
			}

			/// <summary>
			/// Reduce the depth of the tree
			/// </summary>
			// Token: 0x06007072 RID: 28786 RVA: 0x001A3EA8 File Offset: 0x001A20A8
			public void Reduce()
			{
				int num = this._maxColorBits - 1;
				while (num > 0 && this._reducibleNodes[num] == null)
				{
					num--;
				}
				OctreeQuantizer.Octree.OctreeNode octreeNode = this._reducibleNodes[num];
				this._reducibleNodes[num] = octreeNode.NextReducible;
				this._leafCount -= octreeNode.Reduce();
				this._previousNode = null;
			}

			/// <summary>
			/// Get/Set the number of leaves in the tree
			/// </summary>
			// Token: 0x170024C6 RID: 9414
			// (get) Token: 0x06007073 RID: 28787 RVA: 0x001A3F03 File Offset: 0x001A2103
			// (set) Token: 0x06007074 RID: 28788 RVA: 0x001A3F0B File Offset: 0x001A210B
			public int Leaves
			{
				get
				{
					return this._leafCount;
				}
				set
				{
					this._leafCount = value;
				}
			}

			/// <summary>
			/// Return the array of reducible nodes
			/// </summary>
			// Token: 0x06007075 RID: 28789 RVA: 0x001A3F14 File Offset: 0x001A2114
			protected OctreeQuantizer.Octree.OctreeNode[] ReducibleNodes()
			{
				return this._reducibleNodes;
			}

			/// <summary>
			/// Keep track of the previous node that was quantized
			/// </summary>
			/// <param name="node">The node last quantized</param>
			// Token: 0x06007076 RID: 28790 RVA: 0x001A3F1C File Offset: 0x001A211C
			protected void TrackPrevious(OctreeQuantizer.Octree.OctreeNode node)
			{
				this._previousNode = node;
			}

			/// <summary>
			/// Convert the nodes in the octree to a palette with a maximum of colorCount colors
			/// </summary>
			/// <param name="colorCount">The maximum number of colors</param>
			/// <returns>An arraylist with the palettized colors</returns>
			// Token: 0x06007077 RID: 28791 RVA: 0x001A3F28 File Offset: 0x001A2128
			public ArrayList Palletize(int colorCount)
			{
				while (this.Leaves > colorCount)
				{
					this.Reduce();
				}
				ArrayList arrayList = new ArrayList(this.Leaves);
				int num = 0;
				this._root.ConstructPalette(arrayList, ref num);
				return arrayList;
			}

			/// <summary>
			/// Get the palette index for the passed color
			/// </summary>
			/// <param name="pixel"></param>
			/// <returns></returns>
			// Token: 0x06007078 RID: 28792 RVA: 0x001A3F63 File Offset: 0x001A2163
			public int GetPaletteIndex(Quantizer.Color32 pixel)
			{
				return this._root.GetPaletteIndex(pixel, 0);
			}

			/// <summary>
			/// Mask used when getting the appropriate pixels for a given node
			/// </summary>
			// Token: 0x04001E48 RID: 7752
			private static int[] mask = new int[] { 128, 64, 32, 16, 8, 4, 2, 1 };

			/// <summary>
			/// The root of the octree
			/// </summary>
			// Token: 0x04001E49 RID: 7753
			private OctreeQuantizer.Octree.OctreeNode _root;

			/// <summary>
			/// Number of leaves in the tree
			/// </summary>
			// Token: 0x04001E4A RID: 7754
			private int _leafCount;

			/// <summary>
			/// Array of reducible nodes
			/// </summary>
			// Token: 0x04001E4B RID: 7755
			private OctreeQuantizer.Octree.OctreeNode[] _reducibleNodes;

			/// <summary>
			/// Maximum number of significant bits in the image
			/// </summary>
			// Token: 0x04001E4C RID: 7756
			private int _maxColorBits;

			/// <summary>
			/// Store the last node quantized
			/// </summary>
			// Token: 0x04001E4D RID: 7757
			private OctreeQuantizer.Octree.OctreeNode _previousNode;

			/// <summary>
			/// Cache the previous color quantized
			/// </summary>
			// Token: 0x04001E4E RID: 7758
			private int _previousColor;

			/// <summary>
			/// Class which encapsulates each node in the tree
			/// </summary>
			// Token: 0x02000BA4 RID: 2980
			protected class OctreeNode
			{
				/// <summary>
				/// Construct the node
				/// </summary>
				/// <param name="level">The level in the tree = 0 - 7</param>
				/// <param name="colorBits">The number of significant color bits in the image</param>
				/// <param name="octree">The tree to which this node belongs</param>
				// Token: 0x0600707A RID: 28794 RVA: 0x001A3FB0 File Offset: 0x001A21B0
				public OctreeNode(int level, int colorBits, OctreeQuantizer.Octree octree)
				{
					this._leaf = level == colorBits;
					this._red = (this._green = (this._blue = 0));
					this._pixelCount = 0;
					if (this._leaf)
					{
						octree.Leaves++;
						this._nextReducible = null;
						this._children = null;
						return;
					}
					OctreeQuantizer.Octree.OctreeNode[] array = octree.ReducibleNodes();
					this._nextReducible = array[level];
					array[level] = this;
					this._children = new OctreeQuantizer.Octree.OctreeNode[8];
				}

				/// <summary>
				/// Add a color into the tree
				/// </summary>
				/// <param name="pixel">The color</param>
				/// <param name="colorBits">The number of significant color bits</param>
				/// <param name="level">The level in the tree</param>
				/// <param name="octree">The tree to which this node belongs</param>
				// Token: 0x0600707B RID: 28795 RVA: 0x001A4034 File Offset: 0x001A2234
				public void AddColor(Quantizer.Color32 pixel, int colorBits, int level, OctreeQuantizer.Octree octree)
				{
					if (this._leaf)
					{
						this.Increment(pixel);
						octree.TrackPrevious(this);
						return;
					}
					checked
					{
						int num = 7 - level;
						int num2 = (((int)pixel.Red & OctreeQuantizer.Octree.mask[level]) >> num - 2) | (((int)pixel.Green & OctreeQuantizer.Octree.mask[level]) >> num - 1) | (((int)pixel.Blue & OctreeQuantizer.Octree.mask[level]) >> num);
						OctreeQuantizer.Octree.OctreeNode octreeNode = this._children[num2];
						if (octreeNode == null)
						{
							octreeNode = new OctreeQuantizer.Octree.OctreeNode(level + 1, colorBits, octree);
							this._children[num2] = octreeNode;
						}
						octreeNode.AddColor(pixel, colorBits, level + 1, octree);
					}
				}

				/// <summary>
				/// Get/Set the next reducible node
				/// </summary>
				// Token: 0x170024C7 RID: 9415
				// (get) Token: 0x0600707C RID: 28796 RVA: 0x001A40CE File Offset: 0x001A22CE
				public OctreeQuantizer.Octree.OctreeNode NextReducible
				{
					get
					{
						return this._nextReducible;
					}
				}

				/// <summary>
				/// Reduce this node by removing all of its children
				/// </summary>
				/// <returns>The number of leaves removed</returns>
				// Token: 0x0600707D RID: 28797 RVA: 0x001A40D8 File Offset: 0x001A22D8
				public int Reduce()
				{
					this._red = (this._green = (this._blue = 0));
					int num = 0;
					for (int i = 0; i < 8; i++)
					{
						if (this._children[i] != null)
						{
							this._red += this._children[i]._red;
							this._green += this._children[i]._green;
							this._blue += this._children[i]._blue;
							this._pixelCount += this._children[i]._pixelCount;
							num++;
							this._children[i] = null;
						}
					}
					this._leaf = true;
					return num - 1;
				}

				/// <summary>
				/// Traverse the tree, building up the color palette
				/// </summary>
				/// <param name="palette">The palette</param>
				/// <param name="paletteIndex">The current palette index</param>
				// Token: 0x0600707E RID: 28798 RVA: 0x001A419C File Offset: 0x001A239C
				public void ConstructPalette(ArrayList palette, ref int paletteIndex)
				{
					if (this._leaf)
					{
						this._paletteIndex = paletteIndex++;
						palette.Add(Color.FromArgb(this._red / this._pixelCount, this._green / this._pixelCount, this._blue / this._pixelCount));
						return;
					}
					for (int i = 0; i < 8; i++)
					{
						if (this._children[i] != null)
						{
							this._children[i].ConstructPalette(palette, ref paletteIndex);
						}
					}
				}

				/// <summary>
				/// Return the palette index for the passed color
				/// </summary>
				// Token: 0x0600707F RID: 28799 RVA: 0x001A4220 File Offset: 0x001A2420
				public int GetPaletteIndex(Quantizer.Color32 pixel, int level)
				{
					int num = this._paletteIndex;
					checked
					{
						if (!this._leaf)
						{
							int num2 = 7 - level;
							int num3 = (((int)pixel.Red & OctreeQuantizer.Octree.mask[level]) >> num2 - 2) | (((int)pixel.Green & OctreeQuantizer.Octree.mask[level]) >> num2 - 1) | (((int)pixel.Blue & OctreeQuantizer.Octree.mask[level]) >> num2);
							if (this._children[num3] == null)
							{
								throw new ArgumentException("Didn't expect this!");
							}
							num = this._children[num3].GetPaletteIndex(pixel, level + 1);
						}
						return num;
					}
				}

				/// <summary>
				/// Increment the pixel count and add to the color information
				/// </summary>
				// Token: 0x06007080 RID: 28800 RVA: 0x001A42B0 File Offset: 0x001A24B0
				public void Increment(Quantizer.Color32 pixel)
				{
					this._pixelCount++;
					this._red += (int)pixel.Red;
					this._green += (int)pixel.Green;
					this._blue += (int)pixel.Blue;
				}

				/// <summary>
				/// Flag indicating that this is a leaf node
				/// </summary>
				// Token: 0x04001E4F RID: 7759
				private bool _leaf;

				/// <summary>
				/// Number of pixels in this node
				/// </summary>
				// Token: 0x04001E50 RID: 7760
				private int _pixelCount;

				/// <summary>
				/// Red component
				/// </summary>
				// Token: 0x04001E51 RID: 7761
				private int _red;

				/// <summary>
				/// Green Component
				/// </summary>
				// Token: 0x04001E52 RID: 7762
				private int _green;

				/// <summary>
				/// Blue component
				/// </summary>
				// Token: 0x04001E53 RID: 7763
				private int _blue;

				/// <summary>
				/// Pointers to any child nodes
				/// </summary>
				// Token: 0x04001E54 RID: 7764
				private OctreeQuantizer.Octree.OctreeNode[] _children;

				/// <summary>
				/// Pointer to next reducible node
				/// </summary>
				// Token: 0x04001E55 RID: 7765
				private OctreeQuantizer.Octree.OctreeNode _nextReducible;

				/// <summary>
				/// The index of this node in the palette
				/// </summary>
				// Token: 0x04001E56 RID: 7766
				private int _paletteIndex;
			}
		}
	}
}
