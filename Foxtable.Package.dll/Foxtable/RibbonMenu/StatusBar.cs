using System;
using System.Drawing;
using System.Windows.Forms;
using C1.Win.C1Ribbon;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000037 RID: 55
	public class StatusBar
	{
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00004F22 File Offset: 0x00003122
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x00004F29 File Offset: 0x00003129
		public static string DefaultMessage
		{
			get
			{
				return StatusBar.oOoo.oO__OO_O.;
			}
			set
			{
				if (Operators.CompareString(StatusBar.Message1, StatusBar.oOoo.oO__OO_O., true) == 0)
				{
					StatusBar.Message1 = value;
				}
				StatusBar.oOoo.oO__OO_O. = value;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x00004F49 File Offset: 0x00003149
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x00004F5C File Offset: 0x0000315C
		public static string Message1
		{
			get
			{
				return Main.O0.oOO00..oO00_.O.().Text;
			}
			set
			{
				if (Operators.CompareString(value, "", true) > 0)
				{
					Main.O0.oOO00..oO00_.O.().Text = value;
				}
				else
				{
					Main.O0.oOO00..oO00_.O.().Text = StatusBar.DefaultMessage;
				}
				Main.O0.oOO00..oO00_.O.().Enabled = Main.O0.oOO00..oO00_.O.().Enabled;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x00004FBC File Offset: 0x000031BC
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x00004FCD File Offset: 0x000031CD
		public static string Message2
		{
			get
			{
				return Main.O0.oOO00..oO_0.O00O_.().Text;
			}
			set
			{
				Main.O0.oOO00..oO_0.O00O_.().Text = value;
				Main.O0.oOO00..oO_0.O00O_.().Enabled = Main.O0.oOO00..oO_0.O00O_.().Enabled;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x00004FFD File Offset: 0x000031FD
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x00005010 File Offset: 0x00003210
		public static string Message3
		{
			get
			{
				return Main.O0.oOO00..Oo.OO___O_.().Text;
			}
			set
			{
				C1StatusBar c1StatusBar = Main.O0.oOO00..oO00_.O.();
				if (Operators.CompareString(value, "", true) > 0)
				{
					Graphics graphics = c1StatusBar.CreateGraphics();
					double a = (double)graphics.MeasureString(value, c1StatusBar.Font).Width;
					c1StatusBar.RightPaneWidth = (int)Math.Round((Math.Ceiling(a) + 10.0) * (double)graphics.DpiX / 96.0);
				}
				else
				{
					c1StatusBar.RightPaneWidth = Math.Min(c1StatusBar.RightPaneWidth, 350);
				}
				Main.O0.oOO00..Oo.OO___O_.().Text = value;
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x000050AD File Offset: 0x000032AD
		public static void Refresh()
		{
			Application.DoEvents();
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x000050B4 File Offset: 0x000032B4
		public static void Reset()
		{
			StatusBar.Message1 = "";
			StatusBar.Message2 = "";
			StatusBar.Message3 = "";
			StatusBar.ProgressBar.Visible = false;
			StatusBar.ProgressBar.Value = 0;
			StatusBar.ProgressBar.Minimum = 0;
			StatusBar.ProgressBar.Maximum = 100;
		}

		// Token: 0x0400005A RID: 90
		private static string <<EMPTY_NAME>> = "就绪";

		// Token: 0x02000038 RID: 56
		public class ProgressBar
		{
			// Token: 0x170000CD RID: 205
			// (get) Token: 0x060001DB RID: 475 RVA: 0x000050F5 File Offset: 0x000032F5
			// (set) Token: 0x060001DC RID: 476 RVA: 0x00005106 File Offset: 0x00003306
			public static bool Visible
			{
				get
				{
					return Main.O0.oOO00..oO00_.O.().Visible;
				}
				set
				{
					Main.O0.oOO00..oO00_.O.().Visible = value;
				}
			}

			// Token: 0x170000CE RID: 206
			// (get) Token: 0x060001DD RID: 477 RVA: 0x00005118 File Offset: 0x00003318
			// (set) Token: 0x060001DE RID: 478 RVA: 0x00005129 File Offset: 0x00003329
			public static int Value
			{
				get
				{
					return Main.O0.oOO00..oO00_.O.().Value;
				}
				set
				{
					Main.O0.oOO00..oO00_.O.().Value = Math.Min(Math.Max(value, Main.O0.oOO00..oO00_.O.().Minimum), Main.O0.oOO00..oO00_.O.().Maximum);
				}
			}

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x060001DF RID: 479 RVA: 0x00005163 File Offset: 0x00003363
			// (set) Token: 0x060001E0 RID: 480 RVA: 0x00005174 File Offset: 0x00003374
			public static int Minimum
			{
				get
				{
					return Main.O0.oOO00..oO00_.O.().Minimum;
				}
				set
				{
					Main.O0.oOO00..oO00_.O.().Minimum = value;
				}
			}

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x060001E1 RID: 481 RVA: 0x00005186 File Offset: 0x00003386
			// (set) Token: 0x060001E2 RID: 482 RVA: 0x00005197 File Offset: 0x00003397
			public static int Maximum
			{
				get
				{
					return Main.O0.oOO00..oO00_.O.().Maximum;
				}
				set
				{
					Main.O0.oOO00..oO00_.O.().Maximum = value;
				}
			}
		}
	}
}
