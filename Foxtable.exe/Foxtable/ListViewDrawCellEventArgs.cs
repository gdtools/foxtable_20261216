using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020001AA RID: 426
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ListViewDrawCellEventArgs : ControlEventArgs
	{
		// Token: 0x060014EB RID: 5355 RVA: 0x000974EB File Offset: 0x000956EB
		public ListViewDrawCellEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, ListViewRow A_2, ListViewColumn A_3, DrawListViewSubItemEventArgs A_4) : base(A_0, A_1)
		{
			this.OOO0o0o0__O.o. = A_2;
			this.O_OoO.O___. = A_3;
			this.OOO0o0o0__O.o. = A_4;
		}

		/// <summary>
		///  正在绘制的行
		/// </summary>
		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x060014EC RID: 5356 RVA: 0x0009750C File Offset: 0x0009570C
		public ListViewRow Row
		{
			get
			{
				return this.OOO0o0o0__O.o.;
			}
		}

		/// <summary>
		/// 正在绘制的列
		/// </summary>
		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x060014ED RID: 5357 RVA: 0x00097514 File Offset: 0x00095714
		public ListViewColumn Col
		{
			get
			{
				return this.O_OoO.O___.;
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x060014EE RID: 5358 RVA: 0x0009751C File Offset: 0x0009571C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int RowIndex
		{
			get
			{
				return this.OOO0o0o0__O.o..Index;
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x060014EF RID: 5359 RVA: 0x00097529 File Offset: 0x00095729
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int ColIndex
		{
			get
			{
				return this.O_OoO.O___..Index;
			}
		}

		/// <summary>
		/// 用默认的方式绘制单元格的文本内容
		/// </summary>
		// Token: 0x060014F0 RID: 5360 RVA: 0x00097536 File Offset: 0x00095736
		public void DrawText()
		{
			this.OOO0o0o0__O.o..DrawText();
		}

		/// <summary>
		/// 用默认的当时绘制单元格背景
		/// </summary>
		// Token: 0x060014F1 RID: 5361 RVA: 0x00097543 File Offset: 0x00095743
		public void DrawBackground()
		{
			this.OOO0o0o0__O.o..DrawBackground();
		}

		/// <summary>
		/// 是否取消系统默认的绘制单元格动作，此属性默认为True，必须设置为False才能编码绘制单元格
		/// </summary>
		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x060014F2 RID: 5362 RVA: 0x00097550 File Offset: 0x00095750
		// (set) Token: 0x060014F3 RID: 5363 RVA: 0x0009755D File Offset: 0x0009575D
		public bool DrawDefault
		{
			get
			{
				return this.OOO0o0o0__O.o..DrawDefault;
			}
			set
			{
				this.OOO0o0o0__O.o..DrawDefault = value;
			}
		}

		/// <summary>
		/// 返回一个Graphics对象，通过这个对象可以在单元格中绘制图形
		/// </summary>
		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x060014F4 RID: 5364 RVA: 0x0009756B File Offset: 0x0009576B
		public Graphics Graphics
		{
			get
			{
				return this.OOO0o0o0__O.o..Graphics;
			}
		}

		/// <summary>
		/// 要绘制单元格的水平坐标位置，单位为像素
		/// </summary>
		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x060014F5 RID: 5365 RVA: 0x00097578 File Offset: 0x00095778
		public int x
		{
			get
			{
				return this.OOO0o0o0__O.o..Bounds.X;
			}
		}

		/// <summary>
		/// 要绘制单元格的垂直坐标位置，单位为像素
		/// </summary>
		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x060014F6 RID: 5366 RVA: 0x00097598 File Offset: 0x00095798
		public int y
		{
			get
			{
				return this.OOO0o0o0__O.o..Bounds.Y;
			}
		}

		/// <summary>
		/// 要绘制单元格的宽度，单位为像素
		/// </summary>
		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x060014F7 RID: 5367 RVA: 0x000975B8 File Offset: 0x000957B8
		public int Width
		{
			get
			{
				return this.OOO0o0o0__O.o..Bounds.Width;
			}
		}

		/// <summary>
		/// 要绘制单元格的高度，单位为像素
		/// </summary>
		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x060014F8 RID: 5368 RVA: 0x000975D8 File Offset: 0x000957D8
		public int Height
		{
			get
			{
				return this.OOO0o0o0__O.o..Bounds.Height;
			}
		}

		// Token: 0x04000848 RID: 2120
		private ListViewRow <<EMPTY_NAME>>;

		// Token: 0x04000849 RID: 2121
		private ListViewColumn <<EMPTY_NAME>>;

		// Token: 0x0400084A RID: 2122
		private DrawListViewSubItemEventArgs <<EMPTY_NAME>>;
	}
}
