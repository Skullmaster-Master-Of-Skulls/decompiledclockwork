using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using Telerik.Charting.Styles;

namespace Telerik.Charting
{
	/// <summary>
	/// Intelligence labels engine. Used to automatically series labels relocation to avoid their overlapping.
	/// </summary>
	// Token: 0x0200170B RID: 5899
	internal class IntelligentEngine
	{
		/// <summary>
		/// Distribute labels
		/// </summary>
		// Token: 0x0600E55D RID: 58717 RVA: 0x0032F144 File Offset: 0x0032D344
		internal static List<SeriesItemLabel> Distribute(List<SeriesItemLabel> labels, RectangleF plotRect, bool verticalOnly)
		{
			int num = 0;
			if (labels.Count > 0)
			{
				while (num++ < labels.Count)
				{
					for (int i = 0; i < labels.Count; i++)
					{
						RectangleF[] array = new RectangleF[labels.Count - 1];
						int num2 = 0;
						for (int j = 0; j < labels.Count; j++)
						{
							if (j != i)
							{
								array[num2++] = labels[j].seriesItemLabelRectangle;
							}
						}
						IntelligentEngine.Distribute(array, labels[i], verticalOnly);
						if (!IntelligentEngine.IsLocateInVisibleArea(labels[i], plotRect))
						{
							labels.RemoveAt(i);
							i--;
						}
					}
				}
			}
			return labels;
		}

		/// <summary>
		/// Distribute labels
		/// </summary>
		// Token: 0x0600E55E RID: 58718 RVA: 0x0032F1F8 File Offset: 0x0032D3F8
		private static void Distribute(RectangleF[] rects, SeriesItemLabel moveLabel, bool verticalOnly)
		{
			PointF? pointF = null;
			RectangleF? rectangleF = null;
			int num = 0;
			long num2 = (long)(rects.Length * rects.Length);
			while (IntelligentEngine.HitTest(rects, moveLabel.seriesItemLabelRectangle, ref pointF, ref rectangleF))
			{
				if (pointF != null && rectangleF != null)
				{
					IntelligentEngine.MoveData moveData = (verticalOnly ? IntelligentEngine.GetMoveDataVerticalyOnly(rectangleF.Value, moveLabel.seriesItemLabelRectangle, pointF.Value) : IntelligentEngine.GetMoveData(rectangleF.Value, moveLabel.seriesItemLabelRectangle, pointF.Value));
					PointF pointF2 = new PointF(moveLabel.seriesItemLabelRectangle.Left, moveLabel.seriesItemLabelRectangle.Top);
					switch (moveData.Direction)
					{
					case IntelligentEngine.Direction.ToLeft:
						pointF2.X -= moveData.Distance;
						break;
					case IntelligentEngine.Direction.ToBottom:
						pointF2.Y += moveData.Distance;
						break;
					case IntelligentEngine.Direction.ToRight:
						pointF2.X += moveData.Distance;
						break;
					case IntelligentEngine.Direction.ToTop:
						pointF2.Y -= moveData.Distance;
						break;
					}
					IntelligentEngine.MoveTo(ref moveLabel.seriesItemLabelRectangle, pointF2);
					if ((long)num++ > num2)
					{
						return;
					}
				}
			}
		}

		/// <summary>
		/// Filters labels
		/// </summary>
		/// <param name="label">Label for checking whether it is in visible part of chart</param>
		/// <param name="area">Visible area</param>
		// Token: 0x0600E55F RID: 58719 RVA: 0x0032F33C File Offset: 0x0032D53C
		internal static bool IsLocateInVisibleArea(SeriesItemLabel label, RectangleF area)
		{
			label.Appearance.Position.X = label.seriesItemLabelRectangle.X;
			label.Appearance.Position.Y = label.seriesItemLabelRectangle.Y;
			Position position = RenderEngine.LocalToGlobal(label);
			RectangleF rectangleF = new RectangleF(position.X, position.Y, label.Appearance.Dimensions.Width.PixelValue, label.Appearance.Dimensions.Height.PixelValue);
			return area.IntersectsWith(rectangleF);
		}

		/// <summary>
		/// Intersection testing
		/// </summary>
		/// <param name="rects">Rectangles for checking whether intersection takes place</param>
		/// <param name="rect">Rectangle to check intersection with other rectangles</param>
		/// <param name="cPoint">Point of rectangle that intersect other rectangle</param>
		/// <param name="cRect">Rectangle that specified rectangle intersects</param>
		/// <returns>True if rectangle intersect specified rectangles</returns>
		// Token: 0x0600E560 RID: 58720 RVA: 0x0032F3CC File Offset: 0x0032D5CC
		private static bool HitTest(RectangleF[] rects, RectangleF rect, ref PointF? cPoint, ref RectangleF? cRect)
		{
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddRectangle(rect);
			foreach (RectangleF rectangleF in rects)
			{
				foreach (PointF pointF in graphicsPath.PathPoints)
				{
					if (rectangleF.Contains(pointF))
					{
						cPoint = new PointF?(pointF);
						cRect = new RectangleF?(rectangleF);
						return true;
					}
				}
			}
			cPoint = null;
			cRect = null;
			return false;
		}

		/// <summary>
		/// Move rect to new location
		/// </summary>
		/// <param name="rect">Rectangle to move</param>
		/// <param name="point">New point location</param>
		// Token: 0x0600E561 RID: 58721 RVA: 0x0032F46C File Offset: 0x0032D66C
		private static void MoveTo(ref RectangleF rect, PointF point)
		{
			rect = new RectangleF(point, rect.Size);
		}

		/// <summary>
		/// Calculates distance between two points
		/// </summary>
		/// <param name="point1">First point</param>
		/// <param name="point2">Second point</param>
		/// <returns>Distance between two points</returns>
		// Token: 0x0600E562 RID: 58722 RVA: 0x0032F480 File Offset: 0x0032D680
		private static float GetDistance(PointF point1, PointF point2)
		{
			return (float)Math.Sqrt(Math.Pow((double)(point2.X - point1.X), 2.0) + Math.Pow((double)(point2.Y - point1.Y), 2.0));
		}

		/// <summary>
		/// Define an object that containes an information about moving required
		/// </summary>
		/// <param name="rect">One label rectangle</param>
		/// <param name="rect2">Second label rectangle</param>
		/// <param name="ipoint">Intersection point</param>
		/// <returns>MoveData object</returns>
		// Token: 0x0600E563 RID: 58723 RVA: 0x0032F4D0 File Offset: 0x0032D6D0
		private static IntelligentEngine.MoveData GetMoveData(RectangleF rect, RectangleF rect2, PointF ipoint)
		{
			PointF pointF = ipoint;
			PointF pointF2 = new PointF(pointF.X, rect.Top);
			PointF pointF3 = new PointF(pointF.X, rect.Bottom);
			PointF pointF4 = new PointF(rect.Left, pointF.Y);
			PointF pointF5 = new PointF(rect.Right, pointF.Y);
			float[] array = new float[]
			{
				IntelligentEngine.GetDistance(pointF, pointF4),
				IntelligentEngine.GetDistance(pointF, pointF3),
				IntelligentEngine.GetDistance(pointF, pointF5),
				IntelligentEngine.GetDistance(pointF, pointF2)
			};
			int valueIndex = IntelligentEngine.GetValueIndex(array);
			IntelligentEngine.MoveData moveData = default(IntelligentEngine.MoveData);
			moveData.Direction = (IntelligentEngine.Direction)valueIndex;
			switch (moveData.Direction)
			{
			case IntelligentEngine.Direction.ToLeft:
			case IntelligentEngine.Direction.ToTop:
				moveData.Distance = (IntelligentEngine.IsVertical(moveData.Direction) ? rect2.Height : rect2.Width) + array[valueIndex];
				break;
			case IntelligentEngine.Direction.ToBottom:
			case IntelligentEngine.Direction.ToRight:
				moveData.Distance = array[valueIndex];
				break;
			}
			moveData.Distance += 1f;
			return moveData;
		}

		/// <summary>
		/// Define an object that containes an information about moving required
		/// </summary>
		/// <param name="rect">One label rectangle</param>
		/// <param name="rect2">Second label rectangle</param>
		/// <param name="ipoint">Intersection point</param>
		/// <returns>MoveData object</returns>
		// Token: 0x0600E564 RID: 58724 RVA: 0x0032F5F4 File Offset: 0x0032D7F4
		private static IntelligentEngine.MoveData GetMoveDataVerticalyOnly(RectangleF rect, RectangleF rect2, PointF ipoint)
		{
			PointF pointF = ipoint;
			PointF pointF2 = new PointF(pointF.X, rect.Top);
			PointF pointF3 = new PointF(pointF.X, rect.Bottom);
			float[] array = new float[]
			{
				IntelligentEngine.GetDistance(pointF, pointF3),
				IntelligentEngine.GetDistance(pointF, pointF2)
			};
			int valueIndex = IntelligentEngine.GetValueIndex(array);
			int num = ((valueIndex == 0) ? 1 : 3);
			IntelligentEngine.MoveData moveData = default(IntelligentEngine.MoveData);
			moveData.Direction = (IntelligentEngine.Direction)num;
			switch (moveData.Direction)
			{
			case IntelligentEngine.Direction.ToBottom:
				moveData.Distance = array[valueIndex];
				break;
			case IntelligentEngine.Direction.ToTop:
				moveData.Distance = (IntelligentEngine.IsVertical(moveData.Direction) ? rect2.Height : rect2.Width) + array[valueIndex];
				break;
			}
			moveData.Distance += 1f;
			return moveData;
		}

		/// <summary>
		/// Define a side in which moving require
		/// </summary>
		/// <param name="dims">Array of distances</param>
		/// <returns>Index for Direction enum</returns>
		// Token: 0x0600E565 RID: 58725 RVA: 0x0032F6D8 File Offset: 0x0032D8D8
		private static int GetValueIndex(float[] dims)
		{
			int num = 0;
			for (int i = 1; i < dims.Length; i++)
			{
				if (dims[i] <= dims[num])
				{
					num = i;
				}
			}
			if (num == 3 && dims[num] == 0f)
			{
				num = 1;
			}
			return num;
		}

		/// <summary>
		/// Check if vertical moving takes place
		/// </summary>
		/// <param name="direction">Direction to move</param>
		/// <returns>True if vertical moving takes place</returns>
		// Token: 0x0600E566 RID: 58726 RVA: 0x0032F710 File Offset: 0x0032D910
		private static bool IsVertical(IntelligentEngine.Direction direction)
		{
			return direction == IntelligentEngine.Direction.ToTop || direction == IntelligentEngine.Direction.ToBottom;
		}

		/// <summary>
		/// Where label should be moved
		/// </summary>
		// Token: 0x0200170C RID: 5900
		private enum Direction
		{
			// Token: 0x04004207 RID: 16903
			ToLeft,
			// Token: 0x04004208 RID: 16904
			ToBottom,
			// Token: 0x04004209 RID: 16905
			ToRight,
			// Token: 0x0400420A RID: 16906
			ToTop
		}

		/// <summary>
		/// Moving related data holder
		/// </summary>
		// Token: 0x0200170D RID: 5901
		private struct MoveData
		{
			/// <summary>
			/// Gets and sets Moving distance
			/// </summary>
			/// <value>Distance for moving</value>
			// Token: 0x170045E5 RID: 17893
			// (get) Token: 0x0600E568 RID: 58728 RVA: 0x0032F724 File Offset: 0x0032D924
			// (set) Token: 0x0600E569 RID: 58729 RVA: 0x0032F72C File Offset: 0x0032D92C
			internal float Distance
			{
				get
				{
					return this.moveDataDistance;
				}
				set
				{
					this.moveDataDistance = value;
				}
			}

			/// <summary>
			/// Gets and sets Moving direction
			/// </summary>
			/// <value>Direction for moving</value>
			// Token: 0x170045E6 RID: 17894
			// (get) Token: 0x0600E56A RID: 58730 RVA: 0x0032F735 File Offset: 0x0032D935
			// (set) Token: 0x0600E56B RID: 58731 RVA: 0x0032F73D File Offset: 0x0032D93D
			internal IntelligentEngine.Direction Direction
			{
				get
				{
					return this.moveDataDirection;
				}
				set
				{
					this.moveDataDirection = value;
				}
			}

			/// <summary>
			/// Distance to move label
			/// </summary>
			// Token: 0x0400420B RID: 16907
			private float moveDataDistance;

			/// <summary>
			/// Direction where to move
			/// </summary>
			// Token: 0x0400420C RID: 16908
			private IntelligentEngine.Direction moveDataDirection;
		}
	}
}
