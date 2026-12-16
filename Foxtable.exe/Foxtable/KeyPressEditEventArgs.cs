using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000307 RID: 775
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class KeyPressEditEventArgs
	{
		// Token: 0x060029FF RID: 10751 RVA: 0x0012BC20 File Offset: 0x00129E20
		public KeyPressEditEventArgs(Table A_0, Row A_1, Col A_2, char A_3, System.Windows.Forms.Control A_4, RecordGrid A_5)
		{
			this.oO00_O_o_.0. = A_0;
			this.oO00_O_o_.0. = A_1;
			this.oO00_O_o_.0. = A_2;
			this.oO00_O_o_.0. = Conversions.ToString(A_3);
			this.oO00_O_o_.0. = A_5;
			if (A_4 != null)
			{
				this.oO00_O_o_.0. = (System.Windows.Forms.TextBox)A_4;
			}
		}

		/// <summary>
		/// 触发事件的Table
		/// </summary>
		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x06002A00 RID: 10752 RVA: 0x0012BC6E File Offset: 0x00129E6E
		public Table Table
		{
			get
			{
				return this.oO00_O_o_.0.;
			}
		}

		/// <summary>
		/// 触发事件的Row
		/// </summary>
		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06002A01 RID: 10753 RVA: 0x0012BC76 File Offset: 0x00129E76
		public Row Row
		{
			get
			{
				return this.oO00_O_o_.0.;
			}
		}

		/// <summary>
		/// 触发事件的Col
		/// </summary>
		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x06002A02 RID: 10754 RVA: 0x0012BC7E File Offset: 0x00129E7E
		public Col Col
		{
			get
			{
				return this.oO00_O_o_.0.;
			}
		}

		/// <summary>
		/// 所输入的字符
		/// </summary>
		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06002A03 RID: 10755 RVA: 0x0012BC86 File Offset: 0x00129E86
		// (set) Token: 0x06002A04 RID: 10756 RVA: 0x0012BC8E File Offset: 0x00129E8E
		public string KeyChar
		{
			get
			{
				return this.oO00_O_o_.0.;
			}
			set
			{
				this.oO00_O_o_.0. = value;
			}
		}

		/// <summary>
		/// 设为True，取消本次字符输入
		/// </summary>
		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06002A05 RID: 10757 RVA: 0x0012BC97 File Offset: 0x00129E97
		// (set) Token: 0x06002A06 RID: 10758 RVA: 0x0012BC9F File Offset: 0x00129E9F
		public bool Cancel
		{
			get
			{
				return this.oO00_O_o_.0.;
			}
			set
			{
				this.oO00_O_o_.0. = value;
			}
		}

		/// <summary>
		/// 返回或设置编辑框中选定的内容
		/// </summary>
		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x06002A07 RID: 10759 RVA: 0x0012BCA8 File Offset: 0x00129EA8
		// (set) Token: 0x06002A08 RID: 10760 RVA: 0x0012BCD2 File Offset: 0x00129ED2
		public string SelectedText
		{
			get
			{
				string result;
				if (this.oO00_O_o_.0. != null)
				{
					result = this.oO00_O_o_.0..SelectedText;
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				if (this.oO00_O_o_.0. != null)
				{
					this.oO00_O_o_.0..SelectedText = value;
				}
			}
		}

		/// <summary>
		/// 返回或设置编辑框中选定内容的长度
		/// </summary>
		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x06002A09 RID: 10761 RVA: 0x0012BCE8 File Offset: 0x00129EE8
		// (set) Token: 0x06002A0A RID: 10762 RVA: 0x0012BD0A File Offset: 0x00129F0A
		public int SelectionLength
		{
			get
			{
				int selectionLength;
				if (this.oO00_O_o_.0. != null)
				{
					selectionLength = this.oO00_O_o_.0..SelectionLength;
				}
				return selectionLength;
			}
			set
			{
				if (this.oO00_O_o_.0. != null)
				{
					this.oO00_O_o_.0..SelectionLength = value;
				}
			}
		}

		/// <summary>
		/// 返回或设置编辑框中选定内容的起始位置(光标位置)
		/// </summary>
		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x06002A0B RID: 10763 RVA: 0x0012BD20 File Offset: 0x00129F20
		// (set) Token: 0x06002A0C RID: 10764 RVA: 0x0012BD42 File Offset: 0x00129F42
		public int SelectionStart
		{
			get
			{
				int selectionStart;
				if (this.oO00_O_o_.0. != null)
				{
					selectionStart = this.oO00_O_o_.0..SelectionStart;
				}
				return selectionStart;
			}
			set
			{
				if (this.oO00_O_o_.0. != null)
				{
					this.oO00_O_o_.0..SelectionStart = value;
				}
			}
		}

		/// <summary>
		/// 返回或设置编辑框中的内容
		/// </summary>
		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x06002A0D RID: 10765 RVA: 0x0012BD58 File Offset: 0x00129F58
		// (set) Token: 0x06002A0E RID: 10766 RVA: 0x0012BD82 File Offset: 0x00129F82
		public string Text
		{
			get
			{
				string result;
				if (this.oO00_O_o_.0. != null)
				{
					result = this.oO00_O_o_.0..Text;
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				if (this.oO00_O_o_.0. != null)
				{
					this.oO00_O_o_.0..Text = value;
				}
			}
		}

		/// <summary>
		/// 如果是在记录窗口编辑，则返回RecordGrid对象
		/// </summary>
		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x06002A0F RID: 10767 RVA: 0x0012BD98 File Offset: 0x00129F98
		public RecordGrid RecordGrid
		{
			get
			{
				return this.oO00_O_o_.0.;
			}
		}

		/// <summary>
		/// 如果Table位于用户窗口中，可通过此属性获取Form对象
		/// </summary>
		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x06002A10 RID: 10768 RVA: 0x0012BDA0 File Offset: 0x00129FA0
		public Foxtable.WinForm.Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x0400115D RID: 4445
		private Table <<EMPTY_NAME>>;

		// Token: 0x0400115E RID: 4446
		private Row <<EMPTY_NAME>>;

		// Token: 0x0400115F RID: 4447
		private Col <<EMPTY_NAME>>;

		// Token: 0x04001160 RID: 4448
		private string <<EMPTY_NAME>>;

		// Token: 0x04001161 RID: 4449
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001162 RID: 4450
		private System.Windows.Forms.TextBox <<EMPTY_NAME>>;

		// Token: 0x04001163 RID: 4451
		private RecordGrid <<EMPTY_NAME>>;
	}
}
