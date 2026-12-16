using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002FC RID: 764
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("0662")]
	public class BeforeShowContextMenuEventArgs
	{
		// Token: 0x0600299C RID: 10652 RVA: 0x0012B1E4 File Offset: 0x001293E4
		public BeforeShowContextMenuEventArgs(Table A_0, HitTypeEnum A_1)
		{
			this.o_.Oo_. = A_0;
			this.oO_O_O.0. = A_1;
		}

		/// <summary>
		/// 触发事件的Table
		/// </summary>
		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x0600299D RID: 10653 RVA: 0x0012B1FA File Offset: 0x001293FA
		public Table Table
		{
			get
			{
				return this.o_.Oo_.;
			}
		}

		/// <summary>
		/// 返回右击区域的类型
		/// </summary>
		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x0600299E RID: 10654 RVA: 0x0012B202 File Offset: 0x00129402
		public HitTypeEnum HitType
		{
			get
			{
				return this.oO_O_O.0.;
			}
		}

		/// <summary>
		/// 设为True，取消显示快捷菜单
		/// </summary>
		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x0600299F RID: 10655 RVA: 0x0012B20A File Offset: 0x0012940A
		// (set) Token: 0x060029A0 RID: 10656 RVA: 0x0012B212 File Offset: 0x00129412
		public bool Cancel
		{
			get
			{
				return this.oO_O_O.0.;
			}
			set
			{
				this.oO_O_O.0. = value;
			}
		}

		/// <summary>
		/// 设置即将显示的快捷菜单，如果不设置，将显示默认的菜单
		/// </summary>
		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x060029A1 RID: 10657 RVA: 0x0012B21B File Offset: 0x0012941B
		// (set) Token: 0x060029A2 RID: 10658 RVA: 0x0012B223 File Offset: 0x00129423
		public ContextMenu ContextMenu
		{
			get
			{
				return this.oO_O_O.0.;
			}
			set
			{
				this.oO_O_O.0. = value;
			}
		}

		/// <summary>
		/// 如果Table位于用户窗口中，可通过此属性获取Form对象
		/// </summary>
		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x060029A3 RID: 10659 RVA: 0x0012B22C File Offset: 0x0012942C
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x0400112F RID: 4399
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001130 RID: 4400
		private HitTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04001131 RID: 4401
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001132 RID: 4402
		private ContextMenu <<EMPTY_NAME>>;
	}
}
