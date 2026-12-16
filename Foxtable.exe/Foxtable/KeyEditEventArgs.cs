using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000305 RID: 773
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class KeyEditEventArgs : KeyEventArgs
	{
		// Token: 0x060029EA RID: 10730 RVA: 0x0012BA6C File Offset: 0x00129C6C
		public KeyEditEventArgs(Table A_0, Row A_1, Col A_2, Keys A_3, System.Windows.Forms.Control A_4, RecordGrid A_5) : base(A_3)
		{
			this.oO00_O_o_.0. = A_0;
			this.O.O00oOOo_0oo0. = A_1;
			this.O.O00oOOo_0oo0. = A_2;
			if (A_4 != null)
			{
				this.O.O00oOOo_0oo0. = (System.Windows.Forms.TextBox)A_4;
			}
			this.O.O00oOOo_0oo0. = A_5;
		}

		/// <summary>
		/// 触发事件的Table
		/// </summary>
		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x060029EB RID: 10731 RVA: 0x0012BAAA File Offset: 0x00129CAA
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
		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x060029EC RID: 10732 RVA: 0x0012BAB2 File Offset: 0x00129CB2
		public Row Row
		{
			get
			{
				return this.O.O00oOOo_0oo0.;
			}
		}

		/// <summary>
		/// 触发事件的Col
		/// </summary>
		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x060029ED RID: 10733 RVA: 0x0012BABA File Offset: 0x00129CBA
		public Col Col
		{
			get
			{
				return this.O.O00oOOo_0oo0.;
			}
		}

		/// <summary>
		/// 设置为True，取消本次按键输入
		/// </summary>
		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x060029EE RID: 10734 RVA: 0x0012BAC2 File Offset: 0x00129CC2
		// (set) Token: 0x060029EF RID: 10735 RVA: 0x0012BACA File Offset: 0x00129CCA
		public bool Cancel
		{
			get
			{
				return base.Handled;
			}
			set
			{
				base.Handled = value;
				base.SuppressKeyPress = value;
			}
		}

		/// <summary>
		/// 返回或设置编辑框中选定的内容
		/// </summary>
		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x060029F0 RID: 10736 RVA: 0x0012BADC File Offset: 0x00129CDC
		// (set) Token: 0x060029F1 RID: 10737 RVA: 0x0012BB06 File Offset: 0x00129D06
		public string SelectedText
		{
			get
			{
				string result;
				if (this.O.O00oOOo_0oo0. != null)
				{
					result = this.O.O00oOOo_0oo0..SelectedText;
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				if (this.O.O00oOOo_0oo0. != null)
				{
					this.O.O00oOOo_0oo0..SelectedText = value;
				}
			}
		}

		/// <summary>
		/// 返回或设置编辑框中选定内容的长度
		/// </summary>
		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x060029F2 RID: 10738 RVA: 0x0012BB1C File Offset: 0x00129D1C
		// (set) Token: 0x060029F3 RID: 10739 RVA: 0x0012BB3E File Offset: 0x00129D3E
		public int SelectionLength
		{
			get
			{
				int selectionLength;
				if (this.O.O00oOOo_0oo0. != null)
				{
					selectionLength = this.O.O00oOOo_0oo0..SelectionLength;
				}
				return selectionLength;
			}
			set
			{
				if (this.O.O00oOOo_0oo0. != null)
				{
					this.O.O00oOOo_0oo0..SelectionLength = value;
				}
			}
		}

		/// <summary>
		/// 返回或设置编辑框中选定内容的起始位置
		/// </summary>
		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x060029F4 RID: 10740 RVA: 0x0012BB54 File Offset: 0x00129D54
		// (set) Token: 0x060029F5 RID: 10741 RVA: 0x0012BB76 File Offset: 0x00129D76
		public int SelectionStart
		{
			get
			{
				int selectionStart;
				if (this.O.O00oOOo_0oo0. != null)
				{
					selectionStart = this.O.O00oOOo_0oo0..SelectionStart;
				}
				return selectionStart;
			}
			set
			{
				if (this.O.O00oOOo_0oo0. != null)
				{
					this.O.O00oOOo_0oo0..SelectionStart = value;
				}
			}
		}

		/// <summary>
		/// 返回或设置编辑框中的内容
		/// </summary>
		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x060029F6 RID: 10742 RVA: 0x0012BB8C File Offset: 0x00129D8C
		// (set) Token: 0x060029F7 RID: 10743 RVA: 0x0012BBB6 File Offset: 0x00129DB6
		public string Text
		{
			get
			{
				string result;
				if (this.O.O00oOOo_0oo0. != null)
				{
					result = this.O.O00oOOo_0oo0..Text;
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				if (this.O.O00oOOo_0oo0. != null)
				{
					this.O.O00oOOo_0oo0..Text = value;
				}
			}
		}

		/// <summary>
		/// 如果是在记录窗口编辑，则返回RecordGrid对象
		/// </summary>
		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x060029F8 RID: 10744 RVA: 0x0012BBCC File Offset: 0x00129DCC
		public RecordGrid RecordGrid
		{
			get
			{
				return this.O.O00oOOo_0oo0.;
			}
		}

		/// <summary>
		/// 如果Table位于用户窗口中，可通过此属性获取Form对象
		/// </summary>
		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x060029F9 RID: 10745 RVA: 0x0012BBD4 File Offset: 0x00129DD4
		public Foxtable.WinForm.Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x04001157 RID: 4439
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001158 RID: 4440
		private Row <<EMPTY_NAME>>;

		// Token: 0x04001159 RID: 4441
		private Col <<EMPTY_NAME>>;

		// Token: 0x0400115A RID: 4442
		private System.Windows.Forms.TextBox <<EMPTY_NAME>>;

		// Token: 0x0400115B RID: 4443
		private RecordGrid <<EMPTY_NAME>>;
	}
}
