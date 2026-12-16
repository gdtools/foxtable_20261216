using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000D5 RID: 213
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal partial class O\u3002\u3002 : Form
	{
		// Token: 0x060009C6 RID: 2502 RVA: 0x00050BE0 File Offset: 0x0004EDE0
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0.Oo. != null)
				{
					this.o0.Oo..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x00050C20 File Offset: 0x0004EE20
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O_O.O_o_oO.(new C1Button());
			this.oo0O.o_o_oo_.(new C1Button());
			this.O0o_O._Oo_oOO.(new Label());
			this.O0.__O.(new Label());
			this.oo0O.o_o_oo_.(new C1ComboBox());
			this.O0.__O.(new C1ComboBox());
			((ISupportInitialize)this.OO00oO_.__0oO.()).BeginInit();
			((ISupportInitialize)this.oo0O.o_o_oo_.()).BeginInit();
			((ISupportInitialize)this.oo0O.o_o_oo_.()).BeginInit();
			((ISupportInitialize)this.O_O.O_o_oO.()).BeginInit();
			base.SuspendLayout();
			this.OO00oO_.__0oO.().DialogResult = DialogResult.Cancel;
			this.OO00oO_.__0oO.().ImageAlign = ContentAlignment.MiddleLeft;
			this.OO00oO_.__0oO.().Location = new Point(178, 110);
			this.OO00oO_.__0oO.().Name = "btnCancel";
			this.OO00oO_.__0oO.().Size = new Size(75, 23);
			this.OO00oO_.__0oO.().TabIndex = 31;
			this.OO00oO_.__0oO.().Text = "取消";
			this.OO00oO_.__0oO.().UseVisualStyleBackColor = true;
			this.oo0O.o_o_oo_.().ImageAlign = ContentAlignment.MiddleLeft;
			this.oo0O.o_o_oo_.().Location = new Point(82, 110);
			this.oo0O.o_o_oo_.().Name = "btnOK";
			this.oo0O.o_o_oo_.().Size = new Size(75, 23);
			this.oo0O.o_o_oo_.().TabIndex = 28;
			this.oo0O.o_o_oo_.().Text = "筛选";
			this.oo0O.o_o_oo_.().UseVisualStyleBackColor = true;
			this.O_O.O_o_oO.().AutoSize = true;
			this.O_O.O_o_oO.().Location = new Point(32, 61);
			this.O_O.O_o_oO.().Margin = new Padding(2, 0, 2, 0);
			this.O_O.O_o_oO.().Name = "Label2";
			this.O_O.O_o_oO.().Size = new Size(35, 12);
			this.O_O.O_o_oO.().TabIndex = 29;
			this.O_O.O_o_oO.().Text = "下级:";
			this.oo0O.o_o_oo_.().AutoSize = true;
			this.oo0O.o_o_oo_.().Location = new Point(32, 24);
			this.oo0O.o_o_oo_.().Margin = new Padding(2, 0, 2, 0);
			this.oo0O.o_o_oo_.().Name = "Label1";
			this.oo0O.o_o_oo_.().Size = new Size(35, 12);
			this.oo0O.o_o_oo_.().TabIndex = 27;
			this.oo0O.o_o_oo_.().Text = "上级:";
			this.oo0O.o_o_oo_.().AllowSpinLoop = false;
			this.oo0O.o_o_oo_.().AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			this.oo0O.o_o_oo_.().AutoCompleteSource = AutoCompleteSource.ListItems;
			this.oo0O.o_o_oo_.().Cursor = Cursors.Arrow;
			this.oo0O.o_o_oo_.().DropDownStyle = DropDownStyle.DropDownList;
			this.oo0O.o_o_oo_.().GapHeight = 0;
			this.oo0O.o_o_oo_.().ImagePadding = new Padding(0);
			this.oo0O.o_o_oo_.().ItemsDisplayMember = "";
			this.oo0O.o_o_oo_.().ItemsValueMember = "";
			this.oo0O.o_o_oo_.().Location = new Point(72, 58);
			this.oo0O.o_o_oo_.().Name = "cmbChildCol";
			this.oo0O.o_o_oo_.().Size = new Size(241, 19);
			this.oo0O.o_o_oo_.().TabIndex = 24;
			this.oo0O.o_o_oo_.().Tag = null;
			this.O_O.O_o_oO.().AllowSpinLoop = false;
			this.O_O.O_o_oO.().AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			this.O_O.O_o_oO.().AutoCompleteSource = AutoCompleteSource.ListItems;
			this.O_O.O_o_oO.().Cursor = Cursors.Arrow;
			this.O_O.O_o_oO.().DropDownStyle = DropDownStyle.DropDownList;
			this.O_O.O_o_oO.().GapHeight = 0;
			this.O_O.O_o_oO.().ImagePadding = new Padding(0);
			this.O_O.O_o_oO.().ItemsDisplayMember = "";
			this.O_O.O_o_oO.().ItemsValueMember = "";
			this.O_O.O_o_oO.().Location = new Point(72, 21);
			this.O_O.O_o_oO.().Name = "cmbParentCol";
			this.O_O.O_o_oO.().Size = new Size(241, 19);
			this.O_O.O_o_oO.().TabIndex = 23;
			this.O_O.O_o_oO.().Tag = null;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(334, 155);
			base.Controls.Add(this.OO00oO_.__0oO.());
			base.Controls.Add(this.oo0O.o_o_oo_.());
			base.Controls.Add(this.O_O.O_o_oO.());
			base.Controls.Add(this.oo0O.o_o_oo_.());
			base.Controls.Add(this.oo0O.o_o_oo_.());
			base.Controls.Add(this.O_O.O_o_oO.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o0.00...o";
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "循环引用筛选";
			((ISupportInitialize)this.OO00oO_.__0oO.()).EndInit();
			((ISupportInitialize)this.oo0O.o_o_oo_.()).EndInit();
			((ISupportInitialize)this.oo0O.o_o_oo_.()).EndInit();
			((ISupportInitialize)this.O_O.O_o_oO.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x00051122 File Offset: 0x0004F322
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0o_O._Oo_oOO.;
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x0005112A File Offset: 0x0004F32A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O0o_O._Oo_oOO. = A_0;
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x00051133 File Offset: 0x0004F333
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0.__O.;
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x0005113C File Offset: 0x0004F33C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooOOO.o.);
			C1Button o0.__O. = this.O0.__O.;
			if (o0.__O. != null)
			{
				o0.__O..Click -= value;
			}
			this.O0.__O. = A_0;
			o0.__O. = this.O0.__O.;
			if (o0.__O. != null)
			{
				o0.__O..Click += value;
			}
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x0005117F File Offset: 0x0004F37F
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0o_O._Oo_oOO.;
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x00051187 File Offset: 0x0004F387
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0o_O._Oo_oOO. = A_0;
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x00051190 File Offset: 0x0004F390
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0.__O.;
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x00051198 File Offset: 0x0004F398
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0.__O. = A_0;
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x000511A1 File Offset: 0x0004F3A1
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O0o_O._Oo_oOO.;
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x000511A9 File Offset: 0x0004F3A9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O0o_O._Oo_oOO. = A_0;
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x000511B2 File Offset: 0x0004F3B2
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O0.__O.;
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x000511BA File Offset: 0x0004F3BA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O0.__O. = A_0;
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x000511C4 File Offset: 0x0004F3C4
		public O\u3002\u3002(Table A_0)
		{
			base.Load += this.OO00oO_.__0oO.;
			base.FormClosed += this.oooOOO.o.;
			this.O0o_O._Oo_oOO. = new Dictionary<string, string>();
			this.oo0O.o_o_oo_.();
			this.o0.Oo. = A_0;
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x00051214 File Offset: 0x0004F414
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			C1ComboBox[] array = new C1ComboBox[]
			{
				this.O_O.O_o_oO.(),
				this.oo0O.o_o_oo_.()
			};
			try
			{
				foreach (DataCol dataCol in this.o0.Oo..DataTable.DataCols)
				{
					string text = dataCol.Name;
					if (Operators.CompareString(dataCol.Caption, "", true) > 0 && !this.O0o_O._Oo_oOO..ContainsKey(dataCol.Caption))
					{
						this.O0o_O._Oo_oOO..Add(dataCol.Caption, dataCol.Name);
						text = dataCol.Caption;
					}
					C1ComboBox[] array2 = array;
					checked
					{
						for (int i = 0; i < array2.Length; i++)
						{
							array2[i].Items.Add(text);
						}
					}
					if (Operators.CompareString(text, this.o0.Oo..O00._00., true) == 0)
					{
						this.O_O.O_o_oO.().SelectedIndex = this.O_O.O_o_oO.().Items.Count - 1;
					}
					if (Operators.CompareString(text, this.o0.Oo..O.oo_oOO_O., true) == 0)
					{
						this.oo0O.o_o_oo_.().SelectedIndex = this.oo0O.o_o_oo_.().Items.Count - 1;
					}
				}
			}
			finally
			{
				IEnumerator<DataCol> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x0005137C File Offset: 0x0004F57C
		private string <<EMPTY_NAME>>(string A_0)
		{
			string result;
			if (this.O0o_O._Oo_oOO..ContainsKey(A_0))
			{
				result = this.O0o_O._Oo_oOO.[A_0];
			}
			else
			{
				result = A_0;
			}
			return result;
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x000513AC File Offset: 0x0004F5AC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O_O.O_o_oO.().SelectedItem != null && this.oo0O.o_o_oo_.().SelectedItem != null)
			{
				this.o0.Oo..O00._00. = this.O_O.O_o_oO.().SelectedItem.ToString();
				this.o0.Oo..O.oo_oOO_O. = this.oo0O.o_o_oo_.().SelectedItem.ToString();
				this.o0.Oo..NeedSaveSetting = true;
				this.o0.Oo..LoopFilter(this.O_O.O_o_oO.().SelectedItem.ToString(), this.oo0O.o_o_oo_.().SelectedItem.ToString());
				base.DialogResult = DialogResult.OK;
			}
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x0005144A File Offset: 0x0004F64A
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400038D RID: 909
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400038E RID: 910
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400038F RID: 911
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000390 RID: 912
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000391 RID: 913
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000392 RID: 914
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000393 RID: 915
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000394 RID: 916
		private Table <<EMPTY_NAME>>;

		// Token: 0x04000395 RID: 917
		private Dictionary<string, string> <<EMPTY_NAME>>;
	}
}
