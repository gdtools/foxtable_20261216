using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.Syscmd
{
	/// <summary>
	/// 和折叠模式相关的系统命令
	/// </summary>
	// Token: 0x0200053F RID: 1343
	[o_00__("3720")]
	[StandardModule]
	public sealed class GridTree
	{
		/// <summary>
		/// 增加子行
		/// </summary>
		// Token: 0x06005A35 RID: 23093 RVA: 0x0026259C File Offset: 0x0026079C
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

		/// <summary>
		/// 增加行
		/// </summary>
		// Token: 0x06005A36 RID: 23094 RVA: 0x002625C0 File Offset: 0x002607C0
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

		/// <summary>
		/// 插入行
		/// </summary>
		// Token: 0x06005A37 RID: 23095 RVA: 0x002625FC File Offset: 0x002607FC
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

		/// <summary>
		/// 克隆行
		/// </summary>
		// Token: 0x06005A38 RID: 23096 RVA: 0x00262638 File Offset: 0x00260838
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

		/// <summary>
		/// 上移行
		/// </summary>
		// Token: 0x06005A39 RID: 23097 RVA: 0x00262670 File Offset: 0x00260870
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

		/// <summary>
		/// 下移行
		/// </summary>
		// Token: 0x06005A3A RID: 23098 RVA: 0x002626B0 File Offset: 0x002608B0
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

		/// <summary>
		/// 左移行
		/// </summary>
		// Token: 0x06005A3B RID: 23099 RVA: 0x002626F0 File Offset: 0x002608F0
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

		/// <summary>
		/// 右移行
		/// </summary>
		// Token: 0x06005A3C RID: 23100 RVA: 0x00262714 File Offset: 0x00260914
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

		// Token: 0x06005A3D RID: 23101 RVA: 0x00262738 File Offset: 0x00260938
		internal static bool <<EMPTY_NAME>>()
		{
			return OO_00oOO.CurrentTable.AllowEdit;
		}
	}
}
