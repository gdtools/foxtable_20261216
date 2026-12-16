using System;
using System.Drawing;
using C1.C1Word;
using C1.C1Word.Objects;

namespace Foxtable
{
	// Token: 0x02000465 RID: 1125
	public class WordCreator : C1WordDocument
	{
		// Token: 0x06004B5E RID: 19294 RVA: 0x001FC2B4 File Offset: 0x001FA4B4
		public new void Save(string Filename)
		{
			string parentPath = OO_00oOO.FileSys.GetParentPath(Filename);
			if (!OO_00oOO.FileSys.DirectoryExists(parentPath))
			{
				OO_00oOO.FileSys.CreateDirectory(parentPath);
			}
			base.Save(Filename);
		}

		// Token: 0x06004B5F RID: 19295 RVA: 0x001FC2EC File Offset: 0x001FA4EC
		public new void DrawLine(Pen pen, PointF pt1, PointF pt2)
		{
			if ((pt1.X < pt2.X && pt1.Y > pt2.Y) || (pt2.X < pt1.X && pt2.Y > pt1.Y))
			{
				PointF[] points = new PointF[]
				{
					pt1,
					pt2,
					pt1,
					pt2
				};
				base.DrawPolyline(pen, points);
				return;
			}
			base.DrawLine(pen, pt1, pt2);
		}

		// Token: 0x06004B60 RID: 19296 RVA: 0x001FC374 File Offset: 0x001FA574
		public new void DrawLine(Pen pen, float x1, float y1, float x2, float y2)
		{
			if ((x1 < x2 && y1 > y2) || (x2 < x1 && y2 > y1))
			{
				PointF pt = new PointF(x1, y1);
				PointF pt2 = new PointF(x2, y2);
				this.DrawLine(pen, pt, pt2);
				return;
			}
			base.DrawLine(pen, x1, y1, x2, y2);
		}

		// Token: 0x06004B61 RID: 19297 RVA: 0x001FC3C0 File Offset: 0x001FA5C0
		public void NewPage()
		{
			base.Add(new RtfSection
			{
				AutoNewPage = true
			});
		}

		// Token: 0x170010A3 RID: 4259
		// (get) Token: 0x06004B62 RID: 19298 RVA: 0x001FC3E1 File Offset: 0x001FA5E1
		public RtfColumnCollection Columns
		{
			get
			{
				return base.MainSection.Columns;
			}
		}

		// Token: 0x170010A4 RID: 4260
		// (get) Token: 0x06004B63 RID: 19299 RVA: 0x001FC3EE File Offset: 0x001FA5EE
		public RtfHeader Header
		{
			get
			{
				return base.MainSection.Header;
			}
		}

		// Token: 0x170010A5 RID: 4261
		// (get) Token: 0x06004B64 RID: 19300 RVA: 0x001FC3FB File Offset: 0x001FA5FB
		public RtfFooter Footer
		{
			get
			{
				return base.MainSection.Footer;
			}
		}

		// Token: 0x170010A6 RID: 4262
		// (get) Token: 0x06004B65 RID: 19301 RVA: 0x001FC408 File Offset: 0x001FA608
		// (set) Token: 0x06004B66 RID: 19302 RVA: 0x001FC415 File Offset: 0x001FA615
		public new SizeF PageSize
		{
			get
			{
				return base.MainSection.PageSize;
			}
			set
			{
				base.MainSection.PageSize = value;
			}
		}
	}
}
