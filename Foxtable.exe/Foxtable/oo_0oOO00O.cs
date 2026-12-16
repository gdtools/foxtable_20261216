using System;
using C1.FlexMap;
using C1.Win.Interop;

namespace Foxtable
{
	// Token: 0x0200013F RID: 319
	internal abstract class oo_0oOO00O : IMapProjection
	{
		// Token: 0x06000FB2 RID: 4018 RVA: 0x000786A0 File Offset: 0x000768A0
		public virtual bool <<EMPTY_NAME>>()
		{
			return false;
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x000786A3 File Offset: 0x000768A3
		public virtual bool <<EMPTY_NAME>>()
		{
			return false;
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x000786A8 File Offset: 0x000768A8
		public virtual Point <<EMPTY_NAME>>(Point A_0)
		{
			double x = A_0.X;
			double y = A_0.Y;
			double a_ = x * 0.017453292519943295;
			double a_2 = y * 0.017453292519943295;
			Point point = this.oo0O_.0OO_O_.(a_, a_2);
			double x2 = point.X / 6.2831853071795862 + 0.5;
			double y2 = -point.Y / 6.2831853071795862 + 0.5;
			return new Point(x2, y2);
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x00078728 File Offset: 0x00076928
		public virtual Point <<EMPTY_NAME>>(Point A_0)
		{
			double a_ = (A_0.X - 0.5) * 6.2831853071795862;
			double a_2 = -(A_0.Y - 0.5) * 6.2831853071795862;
			Point point = this.ooO.O00oo.(a_, a_2);
			double x = point.X;
			double y = point.Y;
			return new Point(x * 57.295779513082323, y * 57.295779513082323);
		}

		// Token: 0x06000FB6 RID: 4022
		protected abstract Point <<EMPTY_NAME>>(double A_0, double A_1);

		// Token: 0x06000FB7 RID: 4023
		protected abstract Point <<EMPTY_NAME>>(double A_0, double A_1);

		// Token: 0x0400063D RID: 1597
		public const double <<EMPTY_NAME>> = 0.017453292519943295;

		// Token: 0x0400063E RID: 1598
		public const double <<EMPTY_NAME>> = 57.295779513082323;

		// Token: 0x0400063F RID: 1599
		public const double <<EMPTY_NAME>> = 6.2831853071795862;

		// Token: 0x04000640 RID: 1600
		public const double <<EMPTY_NAME>> = 6.2831853071795862;
	}
}
