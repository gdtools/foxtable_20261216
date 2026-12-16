using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.Syscmd
{
	// Token: 0x0200052C RID: 1324
	[StandardModule]
	[o_00__("3720")]
	public sealed class GridTree
	{
		// Token: 0x0600574B RID: 22347 RVA: 0x002256E4 File Offset: 0x002238E4
		public static void AddChild()
		{
			if (Row.Oo.o_0O_.())
			{
				Table table = OO_00oOO.CurrentTable;
				if (table != null)
				{
					table.OO_o.0.();
				}
			}
		}

		// Token: 0x0600574C RID: 22348 RVA: 0x00225708 File Offset: 0x00223908
		public static void AddSlibing()
		{
			if (Row.Oo.o_0O_.())
			{
				Table table = OO_00oOO.CurrentTable;
				if (table != null)
				{
					if (table.foxGrid.o0O__._O.())
					{
						table.oo00O.o.(false);
						return;
					}
					table.o___O.OO0O__.();
				}
			}
		}

		// Token: 0x0600574D RID: 22349 RVA: 0x00225744 File Offset: 0x00223944
		public static void InsertSlibing()
		{
			if (Row.Oo.o_0O_.())
			{
				Table table = OO_00oOO.CurrentTable;
				if (table != null)
				{
					if (table.foxGrid.o0O__._O.())
					{
						table.oo00O.o.(true);
						return;
					}
					table.OOO.0__o0.();
				}
			}
		}

		// Token: 0x0600574E RID: 22350 RVA: 0x00225780 File Offset: 0x00223980
		public static void Clone()
		{
			if (Row.Oo.o_0O_.())
			{
				Table table = OO_00oOO.CurrentTable;
				if (table != null)
				{
					if (table.foxGrid.o0O__._O.())
					{
						table.Oo_0._oo00oo.();
						return;
					}
					table.OO_.0OOoo0_OOo.();
				}
			}
		}

		// Token: 0x0600574F RID: 22351 RVA: 0x002257B8 File Offset: 0x002239B8
		public static void MoveUp()
		{
			if (GridTree.Ooo_.o_0.())
			{
				Table table = OO_00oOO.CurrentTable;
				if (table != null)
				{
					if (table.GridTreeVisible)
					{
						table.Oo0O0OoO_0o.o_.();
						return;
					}
					if (table.foxGrid.o0O__._O.())
					{
						table.OO_oo0_0.o_o0.();
					}
				}
			}
		}

		// Token: 0x06005750 RID: 22352 RVA: 0x002257F8 File Offset: 0x002239F8
		public static void MoveDown()
		{
			if (GridTree.Ooo_.o_0.())
			{
				Table table = OO_00oOO.CurrentTable;
				if (table != null)
				{
					if (table.GridTreeVisible)
					{
						table.O_0O.00_o_.();
						return;
					}
					if (table.foxGrid.o0O__._O.())
					{
						table.O_oo.0_.();
					}
				}
			}
		}

		// Token: 0x06005751 RID: 22353 RVA: 0x00225838 File Offset: 0x00223A38
		public static void MoveLeft()
		{
			if (GridTree.Ooo_.o_0.())
			{
				Table table = OO_00oOO.CurrentTable;
				if (table != null)
				{
					table.o.OOo_o.();
				}
			}
		}

		// Token: 0x06005752 RID: 22354 RVA: 0x0022585C File Offset: 0x00223A5C
		public static void MoveRight()
		{
			if (GridTree.Ooo_.o_0.())
			{
				Table table = OO_00oOO.CurrentTable;
				if (table != null)
				{
					table.O_oO00.o.();
				}
			}
		}

		// Token: 0x06005753 RID: 22355 RVA: 0x00225880 File Offset: 0x00223A80
		internal static bool <<EMPTY_NAME>>()
		{
			return OO_00oOO.CurrentTable.AllowEdit;
		}
	}
}
