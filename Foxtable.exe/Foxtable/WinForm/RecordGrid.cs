using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using C1.Win.C1FlexGrid.Util.BaseControls;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 记录窗口
	/// </summary>
	// Token: 0x02000511 RID: 1297
	[o_00__("2453")]
	[ComVisible(true)]
	public class RecordGrid : Control
	{
		// Token: 0x06005512 RID: 21778 RVA: 0x00259435 File Offset: 0x00257635
		internal RecordGrid(O0_OooO_o__ A_0) : base(A_0, ControlTypeEnum.RecordGrid)
		{
			this.oO.000o_oOO. = A_0;
			A_0.BorderStyle = BorderStyleEnum.Light3D;
		}

		/// <summary>
		/// 重新生成记录窗口
		/// </summary>
		// Token: 0x06005513 RID: 21779 RVA: 0x0025944E File Offset: 0x0025764E
		public void Build()
		{
			this.oO.000o_oOO..oo0.O_oOo.();
		}

		/// <summary>
		/// 返回或设置RecordGrid绑定的Table
		/// </summary>
		// Token: 0x170012F5 RID: 4853
		// (get) Token: 0x06005514 RID: 21780 RVA: 0x0025945B File Offset: 0x0025765B
		// (set) Token: 0x06005515 RID: 21781 RVA: 0x00259468 File Offset: 0x00257668
		public Table Table
		{
			get
			{
				return this.oO.000o_oOO..o0O.0oo0.;
			}
			set
			{
				this.oO.000o_oOO..o0O.0oo0.(null);
				this.oO.000o_oOO..o0O.0oo0. = value;
			}
		}

		// Token: 0x170012F6 RID: 4854
		// (get) Token: 0x06005516 RID: 21782 RVA: 0x00259482 File Offset: 0x00257682
		// (set) Token: 0x06005517 RID: 21783 RVA: 0x00259494 File Offset: 0x00257694
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string TableName
		{
			get
			{
				return this.oO.000o_oOO..o0O.0oo0..Name;
			}
			set
			{
				this.oO.000o_oOO..o0O.0oo0..Clear();
				this.oO.000o_oOO..o0O.0oo0.(null);
				this.oO.000o_oOO..o0O.0oo0. = OO_00oOO.Tables[value];
			}
		}

		/// <summary>
		/// 返回或设置RecordGrid显示的列
		/// </summary>
		// Token: 0x170012F7 RID: 4855
		// (get) Token: 0x06005518 RID: 21784 RVA: 0x002594C8 File Offset: 0x002576C8
		// (set) Token: 0x06005519 RID: 21785 RVA: 0x002594E4 File Offset: 0x002576E4
		public string Columns
		{
			get
			{
				return string.Join("|", this.oO.000o_oOO..o0O.0oo0..ToArray());
			}
			set
			{
				this.oO.000o_oOO..o0O.0oo0..Clear();
				this.oO.000o_oOO..o0O.0oo0..AddRange(value.Split(new char[]
				{
					'|'
				}));
				this.oO.000o_oOO..o0O.0oo0. = true;
			}
		}

		/// <summary>
		/// 打开下拉列表或者下拉窗口，只有正在编辑的列设置了列表项目或下拉窗口，此方法才有效
		/// </summary>
		// Token: 0x0600551A RID: 21786 RVA: 0x00259523 File Offset: 0x00257723
		public void OpenDropDown()
		{
			this.oO.000o_oOO..OoO_O00o_0._.();
		}

		/// <summary>
		/// 关闭下拉窗口
		/// </summary>
		// Token: 0x0600551B RID: 21787 RVA: 0x00259530 File Offset: 0x00257730
		public void CloseDropDown()
		{
			this.oO.000o_oOO..Oo_0___.o_.();
		}

		/// <summary>
		/// 下拉窗口是否已经打开
		/// </summary>
		// Token: 0x170012F8 RID: 4856
		// (get) Token: 0x0600551C RID: 21788 RVA: 0x0025953D File Offset: 0x0025773D
		public bool DroppedDown
		{
			get
			{
				return this.oO.000o_oOO..o0_.0ooo_.();
			}
		}

		/// <summary>
		/// 返回底层控件
		/// </summary>
		// Token: 0x170012F9 RID: 4857
		// (get) Token: 0x0600551D RID: 21789 RVA: 0x0025954A File Offset: 0x0025774A
		internal O0_OooO_o__ BaseGrid
		{
			get
			{
				return this.oO.000o_oOO.;
			}
		}

		/// <summary>
		/// 刷新
		/// </summary>
		// Token: 0x0600551E RID: 21790 RVA: 0x00259552 File Offset: 0x00257752
		public new void Refresh()
		{
			this.oO.000o_oOO..oO0oo._O.();
		}

		// Token: 0x040022BF RID: 8895
		private O0_OooO_o__ <<EMPTY_NAME>>;
	}
}
